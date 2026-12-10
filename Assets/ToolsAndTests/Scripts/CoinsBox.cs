using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CoinsBox : MonoBehaviour
{
    [SerializeField]
    private Text _coinText;
    private void OnEnable()
    {
        //print("OnEnable");
        _coinText.text = PlayerPrefs.GetInt("Coins").ToString();
    }
}
