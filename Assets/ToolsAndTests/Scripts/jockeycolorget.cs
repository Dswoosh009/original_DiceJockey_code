using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class jockeycolorget : MonoBehaviour
{
    public Material[] materials;
    public GameObject bodyhorse;
    // Start is called before the first frame update
    void Start()
    {
        bodyhorse.GetComponent<MeshRenderer>().material = materials[PlayerPrefs.GetInt("Selectedjockey")];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
