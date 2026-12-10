using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[CreateAssetMenu(fileName = "Reward", menuName = "RewardData")]
public class RewardData : ScriptableObject
{
    public List<DayData> DataList = new List<DayData>();
    public string GenericMessage;

    public DayData GetDay(int id)
    {
        DayData dayData = DataList.FirstOrDefault(x => x.DayID == id);
        return dayData;
    }


    [System.Serializable]
    public struct DayData
    {
        public int DayID;
        public int Coins;
        public string RewardMsg;
    }
}
