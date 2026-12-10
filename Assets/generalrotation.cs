using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class generalrotation : MonoBehaviour
{
    public float x, y, z, speed;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //if (PlayerPrefs.GetString("tirerotation")== "Done")
       // {
            this.transform.Rotate(x * speed, y * speed, z * speed, Space.Self);
       // }
        
    }
}
