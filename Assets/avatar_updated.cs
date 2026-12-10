using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class avatar_updated : MonoBehaviour
{
    // Start is called before the first frame update 
    public GameObject avatarz, avatarz2;
    private void Start()
    {
       Invoke("ChangeSprite",2);
    }

public void ChangeSprite()
    {
        for (int aa = 0; aa <= 11; aa++)
        {
            if(aa== PlayerPrefs.GetInt("avatar_man_selected"))
            {
                avatarz.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).transform.gameObject.SetActive(true);
                avatarz2.transform.GetChild(PlayerPrefs.GetInt("avatar_man_selected")).transform.gameObject.SetActive(true);
            }
            else
            {
                avatarz.transform.GetChild(aa).transform.gameObject.SetActive(false);
                avatarz2.transform.GetChild(aa).transform.gameObject.SetActive(false);
            }
        } 
    }
}