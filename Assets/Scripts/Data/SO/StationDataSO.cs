using UnityEngine;

namespace LastStation
{
    [CreateAssetMenu(menuName = "LastStation/Station Data", fileName = "Station_")]
    public class StationDataSO : ScriptableObject
    {
        public string stationId;
        public string shortKo;
        public string shortEn;
        public string nameKo;
        public string nameEn;
        public StationNodeType nodeType;
        public string[] pathFromBase;
        public int baseFuel;
        public int baseParts;
        public int baseFood;
        public int baseMeds;
        public bool neverFloods;
        public bool startsFlooded;
        public Vector2 mapPos; // 0..1 normalized UI coordinates
    }
}
