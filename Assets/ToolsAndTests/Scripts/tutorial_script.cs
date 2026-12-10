using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class tutorial_script : MonoBehaviour
{
    public GameObject tutorial_go;
    // Start is called before the first frame update
    void Start()
    {
        PlayerPrefs.SetString("firsttime", "no");//tutorial off for testing
        if (!PlayerPrefs.HasKey("firsttime"))
        {
            PlayerPrefs.SetString("firsttime", "yes");
        }
        if (PlayerPrefs.GetString("firsttime") == "yes")
        {
            tutorial_go.SetActive(true);
            for (int aa = 0; aa <= 29; aa++)
            {
                tutorial_go.transform.GetChild(aa).transform.gameObject.SetActive(false);
            }
            tutorial_go.transform.GetChild(0).transform.gameObject.SetActive(true);
        }
        else
        {
            tutorial_go.SetActive(false);
        }
    }
    public void help_button()
    {
        PlayerPrefs.SetString("firsttime", "yes");
        tutorial_go.SetActive(true);
        if (!PlayerPrefs.HasKey("firsttime"))
        {
            PlayerPrefs.SetString("firsttime", "yes");
        }
        if (PlayerPrefs.GetString("firsttime") == "yes")
        {
            for (int aa = 0; aa <= 29; aa++)
            {
                tutorial_go.transform.GetChild(aa).transform.gameObject.SetActive(false);
            }
            tutorial_go.transform.GetChild(0).transform.gameObject.SetActive(true);
        }
        else
        {
            tutorial_go.SetActive(false);
        }
    }

    public void tutorial_fun(int counter)
    {
        if (PlayerPrefs.GetString("firsttime") == "yes")
        {
            if (counter == 30)
            {
                for (int aa = 0; aa <= 29; aa++)
                {
                    tutorial_go.transform.GetChild(aa).transform.gameObject.SetActive(false);
                }
                tutorial_go.SetActive(false);
                PlayerPrefs.SetString("firsttime", "no");
            }
            for (int aa = 0; aa <= 29; aa++)
            {
                if (counter == aa)
                {
                    tutorial_go.transform.GetChild(counter).transform.gameObject.SetActive(true);
                }
                else
                {
                    tutorial_go.transform.GetChild(aa).transform.gameObject.SetActive(false);
                }
            }
        } 
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
