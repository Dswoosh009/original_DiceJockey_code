using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreElement : MonoBehaviour
{
    public TMP_Text serialz_numTextZZ;
    public TMP_Text usernameText;
    public TMP_Text killsText;
    public TMP_Text countryText;
  //  public TMP_Text xpText;
/**
    public void NewScoreElement (string _username, int _kills, int _deaths, int _xp)
    {
        usernameText.text = _username;
        killsText.text = _kills.ToString();
        deathsText.text = _deaths.ToString();
        xpText.text = _xp.ToString();
    }
**/
    public void NewScoreElement(int serialz_numText, string _username, int _kills, string _country)
    {
        serialz_numTextZZ.text = serialz_numText+".".ToString();
        usernameText.text = _username;
        killsText.text = _kills.ToString();
        countryText.text = _country;
    }
}
