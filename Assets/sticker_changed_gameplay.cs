using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sticker_changed_gameplay : MonoBehaviour
{
    public GameObject sticker_object;
    public Material[] sp;
    // Start is called before the first frame update
    void Start()
    {
        if (PlayerPrefs.GetInt("sticker_skin_selected") == 0)
        {          
            sticker_object.GetComponent<MeshRenderer>().material = sp[PlayerPrefs.GetInt("sticker_skin_selected")];
        }
        else
        {
            sticker_object.GetComponent<MeshRenderer>().material = sp[PlayerPrefs.GetInt("sticker_skin_selected")];
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
