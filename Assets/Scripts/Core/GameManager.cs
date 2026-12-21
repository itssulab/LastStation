using System;
using System.Collections.Generic;
using UnityEngine;

namespace LastStation
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; }

        public event Action OnStateChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            Instance = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            ContentDatabase.EnsureInit();
        }

        public void NotifyChanged()
        {
            OnStateChanged?.Invoke();
        }

        private static void ClearAllInkSessions()
        {
            StationStoryRunner.ClearSession();
            InkTunnelStoryRunner.ClearSession();
            GateInterrogationRunner.ClearSession();
            AmbientInkMemory.ClearSession();
        }

        public GameState PeekSavedRun()
        {
            var loaded = SaveSystem.Load();
            if (loaded != null && loaded.residents != null && loaded.residents.Count > 0 && loaded.stations != null && loaded.stations.Count == 19)
                return loaded;
            return null;
        }

        public bool TryLoadSavedRun()
        {
            ContentDatabase.EnsureInit();
            var loaded = PeekSavedRun();
            if (loaded == null) return false;

            if (loaded.pendingExpedition == null) loaded.pendingExpedition = new PendingExpeditionData();
            if (loaded.storyFlags == null) loaded.storyFlags = new List<string>();
            if (loaded.echoQueue == null) loaded.echoQueue = new List<PendingEcho>();
            if (loaded.morningJournal == null) loaded.morningJournal = new List<JournalEntry>();
            if (loaded.deadResidentNamesKo == null) loaded.deadResidentNamesKo = new List<string>();
            if (loaded.deadResidentNamesEn == null) loaded.deadResidentNamesEn = new List<string>();
            BalanceConfig.ApplyDifficulty(loaded.difficulty);
            ClearAllInkSessions();
            State = loaded;
            NotifyChanged();
            return true;
        }

        public void LoadOrStartNew()
        {
            if (!TryLoadSavedRun())
                StartNewRun();
        }

        public void StartNewRun(int? customSeed = null, GameDifficulty difficulty = GameDifficulty.Standard)
        {
            ContentDatabase.EnsureInit();
            BalanceConfig.ApplyDifficulty(difficulty);
            BalanceConfig.GetStartingResources(difficulty, out int startFuel, out int startFood, out int startMeds, out int startParts, out int startMist);
            int seed = customSeed ?? Guid.NewGuid().GetHashCode();
            var rng = new System.Random(seed);

            var s = new GameState
            {
                saveVersion = SaveSystem.CurrentSaveVersion,
                difficulty = difficulty,
                seed = seed,
                day = 1,
                phase = DayPhase.MorningGate,
                expeditionDoneToday = false,
                fuel = startFuel,
                maxFuel = 30000,
                food = startFood,
                meds = startMeds,
                parts = startParts,
                mist = startMist,
                waterLevel = 10f,
                contamination = 5f,
                discontent = 10f,
                b1DoorLv = 1,
                b3PlantLv = 1,
                motorcarLv = 1
            };

            GameRng.Init(s, seed);

            // Commander (Stationmaster): fixed at base, cannot board expedition
            s.residents.Add(new ResidentData
            {
                id = "CMD_01",
                nameKo = "역장 (나)",
                nameEn = "Stationmaster",
                tier = PassTier.Blue,
                role = SpecialistRole.None,
                isCommander = true
            });

            var trappedPool = new List<string> { "514", "515", "523", "524", "526", "518" };
            var rolesPool = new List<SpecialistRole> { SpecialistRole.Doctor, SpecialistRole.Guard, SpecialistRole.Engineer };

            for (int i = 0; i < trappedPool.Count; i++)
            {
                int j = rng.Next(i, trappedPool.Count);
                (trappedPool[i], trappedPool[j]) = (trappedPool[j], trappedPool[i]);
            }

            foreach (var so in ContentDatabase.Stations)
            {
                int timer = -1;
                if (so.startsFlooded) timer = 0;
                else if (!so.neverFloods && so.nodeType != StationNodeType.Base)
                {
                    if (so.stationId == "522") timer = rng.Next(3, 6);
                    else timer = rng.Next(5, 13);
                }

                SpecialistRole trapped = SpecialistRole.None;
                for (int r = 0; r < rolesPool.Count; r++)
                {
                    if (trappedPool[r] == so.stationId)
                    {
                        trapped = rolesPool[r];
                        break;
                    }
                }

                s.stations.Add(new StationRuntimeState
                {
                    stationId = so.stationId,
                    isOpened = so.nodeType == StationNodeType.Base,
                    floodTimer = timer,
                    trappedSpecialist = trapped
                });
            }

            FacilitySystem.AddScadaLog(s,
                $"[SCADA 부팅] 521-X 양화나루 비상발전기 가동 ({BalanceConfig.GetDifficultyLabel(difficulty, true)}). 잔여 경유 {s.fuel:N0}L.",
                $"[SCADA BOOT] 521-X Yanghwa auxiliary generator online ({BalanceConfig.GetDifficultyLabel(difficulty, false)}). Diesel reserve: {s.fuel:N0}L."
            );
            RadioBroadcasts.EmitForDay(s);

            QuarantineSystem.GenerateMorningContacts(s);
            ClearAllInkSessions();
            s.lastStoryDay = 1;
            s.activeStoryKnot = StationStoryRunner.HasCompiledStory() ? "OPENING_INTRO" : "";
            s.activeStoryStateJson = "";
            State = s;
            SaveSystem.Save(State);
            NotifyChanged();
        }

        public void SetDay5Policy(B2Policy policy)
        {
            if (State == null || State.phase != DayPhase.Day5PolicyChoice) return;
            State.policy = policy;
            State.phase = DayPhase.MorningGate;
            AudioManager.PlaySfx(AudioManager.SFX_UI_CONFIRM);
            if (policy == B2Policy.StrictElite)
                FacilitySystem.AddScadaLog(State,
                    "[운영 방침] 엄격 배급 · 정예 통제 확정 (야간 경유 -15%, 원정 보상 +20%, 권장 정원 10명).",
                    "[POLICY] Strict Ration Protocol active (-15% fuel, +20% haul, cap 10).");
            else
                FacilitySystem.AddScadaLog(State,
                    "[운영 방침] 개방 구호 · 자치 배급 확정 (식량 절감, 불만 -3%/일, 야간 경유 +10%, 권장 정원 14명).",
                    "[POLICY] Open Shelter Charter active (reduced food, -3% unrest/d, +10% fuel, cap 14).");

            // Queue Day 5 morning story before checking for 0-visitor blizzard skip
            StationStoryRunner.TryQueueMorningStory(State);

            // If Day 5 happened to have 0 morning contacts, move directly to Afternoon
            if (State.currentContactIndex >= State.todayContacts.Count)
            {
                FinishMorningAndGoAfternoon();
                return;
            }
            SaveSystem.Save(State);
            NotifyChanged();
        }

        public void FinishMorningAndGoAfternoon()
        {
            if (State == null || State.phase != DayPhase.MorningGate) return;
            for (int i = 0; i < State.residents.Count; i++)
                State.residents[i].isFatigued = false;

            State.phase = DayPhase.AfternoonExpedition;
            SaveSystem.Save(State);
            NotifyChanged();
        }

        public bool LaunchExpedition(string targetId, List<string> crewIds)
        {
            if (State == null || State.phase != DayPhase.AfternoonExpedition) return false;
            if (!ExpeditionSystem.TryDispatchExpedition(State, targetId, crewIds)) return false;

            AudioManager.PlaySfx(AudioManager.SFX_TRAIN_DEPART);
            State.phase = DayPhase.NightPlant;
            FacilitySystem.AddScadaLog(State,
                "[야간 설비 단계] 원정대는 터널 야영 후 내일 오전 복귀합니다. B3 전력을 조정하세요.",
                "[NIGHT OPS] Crew advances overnight and returns at dawn. Adjust B3 sliders.");
            SaveSystem.Save(State);
            NotifyChanged();
            return true;
        }

        public void ResolveDawnExpeditionChoice(int choiceIndex)
        {
            if (State == null || State.phase != DayPhase.ExpeditionReturn) return;
            if (InkTunnelStoryRunner.TryChoose(State, choiceIndex, out bool finished, out var outcome))
            {
                if (finished)
                    ExpeditionSystem.ResolveReturningExpeditionFromInk(State, outcome);
                SaveSystem.Save(State);
                NotifyChanged();
                return;
            }
            ExpeditionSystem.ResolveReturningExpedition(State, choiceIndex);
            SaveSystem.Save(State);
            NotifyChanged();
        }

        public void CompleteExpeditionReturn()
        {
            if (State == null || State.phase != DayPhase.ExpeditionReturn) return;
            InkTunnelStoryRunner.ClearSession();
            if (State.pendingExpedition != null)
            {
                State.pendingExpedition.active = false;
                State.pendingExpedition.eventResolved = false;
                State.pendingExpedition.inkStateJson = "";
            }
            QuarantineSystem.GenerateMorningContacts(State);
            bool triggerPolicy = State.policy == B2Policy.None && ((State.day >= 4 && State.residents.Count >= 6) || State.day >= 6);
            State.phase = triggerPolicy ? DayPhase.Day5PolicyChoice : DayPhase.MorningGate;
            if (State.phase == DayPhase.MorningGate)
                StationStoryRunner.TryQueueMorningStory(State);
            SaveSystem.Save(State);
            NotifyChanged();
        }

        public bool ChooseStationStory(int choiceIndex, out bool finished, out string summaryText)
        {
            finished = false;
            summaryText = "";
            if (State == null) return false;
            if (!StationStoryRunner.TryChoose(State, choiceIndex, out finished, out summaryText)) return false;
            NotifyChanged();
            return true;
        }

        public bool TrySprayStationMist()
        {
            if (State == null) return false;
            if (FacilitySystem.TrySprayStationMist(State))
            {
                NotifyChanged();
                return true;
            }
            return false;
        }

        public void ProceedToNightPlant()
        {
            if (State == null || State.phase != DayPhase.AfternoonExpedition) return;
            State.phase = DayPhase.NightPlant;
            SaveSystem.Save(State);
            NotifyChanged();
        }

        public void ConfirmNightAndEnterMidnightTrain()
        {
            if (State == null || State.phase != DayPhase.NightPlant) return;
            FacilitySystem.ResolveNightPlant(State);
            if (State.phase != DayPhase.GameOver && State.phase != DayPhase.Victory)
            {
                MidnightTrainSystem.EnterMidnightTrain(State);
            }
            NotifyChanged();
        }

        public void CloseMidnightTrainAndNextDay()
        {
            if (State == null || State.phase != DayPhase.MidnightTrain) return;
            MidnightTrainSystem.AdvanceToNextDay(State);
            NotifyChanged();
        }

        public void CycleFloorSpecialist(int floor)
        {
            if (State == null) return;
            SpecialistRole targetRole = floor == 1 ? SpecialistRole.Guard : (floor == 2 ? SpecialistRole.Doctor : SpecialistRole.Engineer);
            string currentId = floor == 1 ? State.b1GuardId : (floor == 2 ? State.b2DoctorId : State.b3EngineerId);

            // Include fatigued specialists too so clicking doesn't wipe their slot permanently
            var candidates = new List<string> { "" };
            for (int i = 0; i < State.residents.Count; i++)
            {
                var r = State.residents[i];
                if (r.role == targetRole && !r.isQuarantined && !r.isOnExpedition)
                    candidates.Add(r.id);
            }

            int idx = candidates.IndexOf(currentId ?? "");
            string nextId = candidates[(idx + 1) % candidates.Count];
            if (floor == 1) State.b1GuardId = nextId;
            else if (floor == 2) State.b2DoctorId = nextId;
            else State.b3EngineerId = nextId;

            AudioManager.PlaySfx(AudioManager.SFX_SLOT_SWAP);
            SaveSystem.Save(State);
            NotifyChanged();
        }

        public void CycleEquippedModule(int slotIndex)
        {
            if (State == null || State.unlockedModules.Count == 0) return;
            var options = new List<MotorcarModule> { MotorcarModule.None };
            for (int i = 0; i < State.unlockedModules.Count; i++)
                options.Add(State.unlockedModules[i]);

            MotorcarModule cur = slotIndex == 0 ? State.moduleSlotA : State.moduleSlotB;
            MotorcarModule other = slotIndex == 0 ? State.moduleSlotB : State.moduleSlotA;
            int idx = Mathf.Max(0, options.IndexOf(cur));

            for (int step = 1; step <= options.Count; step++)
            {
                MotorcarModule cand = options[(idx + step) % options.Count];
                if (cand == MotorcarModule.None || cand != other)
                {
                    if (slotIndex == 0) State.moduleSlotA = cand;
                    else State.moduleSlotB = cand;
                    break;
                }
            }
            AudioManager.PlaySfx(AudioManager.SFX_SLOT_SWAP);
            SaveSystem.Save(State);
            NotifyChanged();
        }

        public bool TryCraftModule(MotorcarModule mod)
        {
            if (State == null) return false;
            if (FacilitySystem.TryCraftModule(State, mod))
            {
                NotifyChanged();
                return true;
            }
            return false;
        }

        // B2 Option 1: Move unquarantined confirmed-infected resident into open B2 bed (0 Meds!)
        public void TryIsolateFirstUnquarantinedSick()
        {
            if (State == null) return;
            for (int i = 0; i < State.residents.Count; i++)
            {
                var r = State.residents[i];
                if (!r.isOnExpedition && !r.isQuarantined && r.isConfirmedInfected)
                {
                    if (FacilitySystem.TryIsolateResidentToBed(State, r.id))
                    {
                        NotifyChanged();
                        return;
                    }
                }
            }
        }

        // B2 Option 2: Spend 1 Antifungal Meds to cure confirmed-infected first, then observation
        public void TryAdministerMedsFirstAvailable()
        {
            if (State == null || State.meds <= 0) return;
            // Prioritize confirmed spore carriers first!
            for (int i = 0; i < State.residents.Count; i++)
            {
                var r = State.residents[i];
                if (!r.isOnExpedition && r.isConfirmedInfected && FacilitySystem.TryAdministerMeds(State, r.id))
                {
                    NotifyChanged();
                    return;
                }
            }
            // Otherwise allow instant-clearing observation patient if player really wants the bed now
            for (int i = 0; i < State.residents.Count; i++)
            {
                var r = State.residents[i];
                if (!r.isOnExpedition && r.isQuarantined && FacilitySystem.TryAdministerMeds(State, r.id))
                {
                    NotifyChanged();
                    return;
                }
            }
            // Otherwise heal an injured resident immediately
            for (int i = 0; i < State.residents.Count; i++)
            {
                var r = State.residents[i];
                if (!r.isOnExpedition && r.injuryDaysLeft > 0 && FacilitySystem.TryAdministerMeds(State, r.id))
                {
                    NotifyChanged();
                    return;
                }
            }
        }

        // B2 Option 3: Banish confirmed-infected or quarantined patient (0 Meds, frees bed / stops leak)
        public void TryBanishFirstSick()
        {
            if (State == null) return;
            // Prioritize unisolated confirmed infected first, then quarantined confirmed, then observation
            for (int i = 0; i < State.residents.Count; i++)
            {
                var r = State.residents[i];
                if (!r.isCommander && !r.isOnExpedition && !r.isQuarantined && r.isConfirmedInfected && FacilitySystem.TryBanishSickResident(State, r.id))
                {
                    NotifyChanged();
                    return;
                }
            }
            for (int i = 0; i < State.residents.Count; i++)
            {
                var r = State.residents[i];
                if (!r.isCommander && !r.isOnExpedition && r.isQuarantined && FacilitySystem.TryBanishSickResident(State, r.id))
                {
                    NotifyChanged();
                    return;
                }
            }
        }
    }
}
