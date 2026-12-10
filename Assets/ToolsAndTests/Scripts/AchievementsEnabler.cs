using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AchievementsEnabler : MonoBehaviour
{
    public string Playf;
    // Start is called before the first frame update
    void Start()
    {
        if(PlayerPrefs.GetInt(Playf)>0)
        {
            this.transform.GetChild(0).GetChild(0).GetComponent<Image>().color=Color.green;
            this.transform.GetChild(0).GetChild(1).gameObject.SetActive(true);
        }
    }

    
}
