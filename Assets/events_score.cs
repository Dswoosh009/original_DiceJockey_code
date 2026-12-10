using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class events_score : MonoBehaviour
{
    public TMP_Text serialz_numTextZZ;
    public TMP_Text clubeventsZ;
    public TMP_Text data_timeZ;
    public TMP_Text entry_feez;
    public void NewScoreElement(int serialz_numText, string clubevents, string data_time, int entry_fee)
    {
        serialz_numTextZZ.text = serialz_numText+".".ToString();
        clubeventsZ.text = clubevents.ToString();
        data_timeZ.text = data_time.ToString();
        entry_feez.text ="Joining Fee:"+ entry_fee.ToString();
    }
}
