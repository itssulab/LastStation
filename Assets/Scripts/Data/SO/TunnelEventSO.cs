using UnityEngine;

namespace LastStation
{
    [CreateAssetMenu(menuName = "LastStation/Tunnel Event", fileName = "Event_")]
    public class TunnelEventSO : ScriptableObject
    {
        public string eventId;
        public string titleKo;
        public string titleEn;
        [TextArea] public string descKo;
        [TextArea] public string descEn;

        [Header("Option 1: Safe / Engineering")]
        public bool requiresMist;
        public int extraFuelCost;
        public MotorcarModule preferredModule = MotorcarModule.None;
        public string safeTextKo;
        public string safeTextEn;

        [Header("Option 2: Push / Gamble")]
        public string pushTextKo;
        public string pushTextEn;
        public int riskChancePct = 40;
        public SpecialistRole specialistMitigator = SpecialistRole.None;
        public int bonusFuel;
        public int bonusParts;
        public float failContamination = 14f;
        public bool failInfectCrew;

        [Header("Option 3: Retreat / Detour")]
        public string retreatTextKo;
        public string retreatTextEn;
    }
}
