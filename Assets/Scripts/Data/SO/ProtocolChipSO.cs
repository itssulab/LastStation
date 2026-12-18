using UnityEngine;

namespace LastStation
{
    [CreateAssetMenu(menuName = "LastStation/Protocol Chip", fileName = "Chip_")]
    public class ProtocolChipSO : ScriptableObject
    {
        public string chipId;
        public string nameKo;
        public string nameEn;
        [TextArea] public string descKo;
        [TextArea] public string descEn;
    }
}
