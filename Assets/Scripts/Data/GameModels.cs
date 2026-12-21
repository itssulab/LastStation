using System;
using System.Collections.Generic;

namespace LastStation
{
    [Serializable]
    public class ResidentData
    {
        public string id;
        public string nameKo;
        public string nameEn;
        public PassTier tier = PassTier.Green;
        public SpecialistRole role = SpecialistRole.None;
        public bool isCommander;
        public bool isInfectedLatent;
        public int latentDaysLeft;
        public bool isConfirmedInfected;
        public bool isObservationOnly;
        public bool isQuarantined;
        public int quarantineDaysLeft;
        public bool isFatigued;
        public bool isOnExpedition;
        public int injuryDaysLeft;
        public SporeStage sporeStage = SporeStage.Clean;
        public int sporeStageDays;
        public SanityState sanity = SanityState.Stable;
        public string infectedByNameKo;
        public string infectedByNameEn;
        public int infectedDay;
        public bool isMystery;
        public int mysteryVisualType;
    }

    [Serializable]
    public class StationRuntimeState
    {
        public string stationId;
        public bool isOpened;
        public int visitCount;
        public int floodTimer = -1; // -1: immune, 0: flooded, >0: days remaining
        public SpecialistRole trappedSpecialist = SpecialistRole.None;
        public bool specialistRescued;
        public bool hasRegenIncident;
        public string regenTitleKo;
        public string regenTitleEn;
        public int regenFuel;
        public int regenParts;
    }

    [Serializable]
    public class GateContactData
    {
        public GateContactType contactType;
        public string titleKo;
        public string titleEn;
        public string descKo;
        public string descEn;
        public string scanClueKo;
        public string scanClueEn;
        public string cargoSummaryKo;
        public string cargoSummaryEn;
        public bool isGroup;
        public int groupSize = 1;
        public bool hasSingleFeverMember;
        public SpecialistRole leadRole = SpecialistRole.None;
        public bool leadActuallyInfected;
        public int carryFuel;
        public int carryFood;
        public int carryParts;
        public int carryMeds;
        public int carryMist;
        public int raidPower;
        public ResourceType giveType;
        public int giveAmount;
        public ResourceType receiveType;
        public int receiveAmount;
        public string suspectResidentId;
        public bool isRaiderSpy;
        public bool interrogated;
        public string interrogationNoteKo;
        public string interrogationNoteEn;
        public string storyFlagOnAccept;
        public string storyFlagOnAnyResolve;
        public int mysteryVisualType;
    }

    [Serializable]
    public class TrainInvoiceData
    {
        public string slotCode;
        public bool isAnomalyMystery;
        public ResourceType costType;
        public int costAmount;
        public int rewardFood;
        public int rewardMist;
        public int rewardParts;
        public int rewardFuel;
        public bool grantsChip;
        public bool acceptedTonight;
    }

    [Serializable]
    public class PendingTrainDelivery
    {
        public int dueDay;
        public bool isAnomalyMystery;
        public int food;
        public int mist;
        public int parts;
        public int fuel;
        public bool grantsChip;
        public string noteKo;
        public string noteEn;
    }

    [Serializable]
    public class PendingExpeditionData
    {
        public bool active;
        public int departDay;
        public string targetStationId;
        public List<string> crewIds = new List<string>();
        public int fuelCost;
        public bool missingDrainPenalty;
        public bool isManualSalvage;
        public string eventId;
        public bool eventResolved;
        public string inkStateJson;
        public string summaryKo;
        public string summaryEn;
    }

    [Serializable]
    public class PendingEcho
    {
        public int triggerDay;
        public int originDay;
        public string echoId;
        public string actorNameKo;
        public string actorNameEn;
    }

    [Serializable]
    public class JournalEntry
    {
        public int priority; // Higher = shown first on Morning Journal
        public int severity; // 0 = Info, 1 = Warning, 2 = Critical/Death
        public string textKo;
        public string textEn;
    }

    [Serializable]
    public class GameState
    {
        public int saveVersion = SaveSystem.CurrentSaveVersion;
        public GameDifficulty difficulty = GameDifficulty.Standard;
        public int seed;
        public uint rngState;
        public int day = 1;
        public DayPhase phase = DayPhase.MorningGate;
        public bool expeditionDoneToday;

        public int fuel = 3000;
        public int maxFuel = 30000;
        public int food = 32;
        public int meds = 2;
        public int parts = 2;
        public int mist = 2;

        public float waterLevel = 10f;
        public float contamination = 5f;
        public float discontent = 10f;

        public int b1DoorLv = 1;
        public int b3PlantLv = 1;
        public int motorcarLv = 1;
        public List<MotorcarModule> unlockedModules = new List<MotorcarModule>();
        public MotorcarModule moduleSlotA = MotorcarModule.None;
        public MotorcarModule moduleSlotB = MotorcarModule.None;

        public string b1GuardId;
        public string b2DoctorId;
        public string b3EngineerId;

        public PendingExpeditionData pendingExpedition = new PendingExpeditionData();

        public B2Policy policy = B2Policy.None;

        public float pumpRatio = 1f;
        public float ventRatio = 1f;
        public float heatRatio = 1f;
        public int blackoutDays;
        public int famineDays;
        public int aloneDays;
        public int raidFailCount;
        public int totalDeaths;
        public int plagueDeaths;
        public string lastPlagueSourceKo;
        public string lastPlagueSourceEn;
        public bool pendingMorningJournal;

        public bool pendingReturningSuspect;
        public string pendingSuspectResidentId;
        public int line0AnomalyCount;
        public int banishCount;
        public int trustEng;
        public int trustDoc;
        public int trustGuard;
        public string namedEngId;
        public string namedDocId;
        public string namedGuardId;
        public int lastStoryDay;
        public string activeStoryKnot;
        public string activeStoryStateJson;
        public string ambientInkStateJson;
        public string tonightTrainWhisperKo;
        public string tonightTrainWhisperEn;
        public List<string> storyFlags = new List<string>();

        public CrisisType activeCrisis = CrisisType.None;
        public int activeCrisisDaysLeft;
        public CrisisType upcomingCrisis = CrisisType.None;
        public int upcomingCrisisEtaDays;

        public List<ResidentData> residents = new List<ResidentData>();
        public List<StationRuntimeState> stations = new List<StationRuntimeState>();
        public List<string> unlockedChips = new List<string>();
        public List<GateContactData> todayContacts = new List<GateContactData>();
        public int currentContactIndex;
        public List<TrainInvoiceData> tonightInvoices = new List<TrainInvoiceData>();
        public List<PendingTrainDelivery> pendingDeliveries = new List<PendingTrainDelivery>();
        public List<string> scadaLogs = new List<string>();
        public List<string> radioLogs = new List<string>();
        public List<PendingEcho> echoQueue = new List<PendingEcho>();
        public List<JournalEntry> morningJournal = new List<JournalEntry>();
        public List<string> deadResidentNamesKo = new List<string>();
        public List<string> deadResidentNamesEn = new List<string>();

        public string endTitleKo;
        public string endTitleEn;
        public string endDescKo;
        public string endDescEn;
    }
}
