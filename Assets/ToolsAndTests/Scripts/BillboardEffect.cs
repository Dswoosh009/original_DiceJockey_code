using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BillboardEffect : MonoBehaviour
{
    private void OnEnable()
    {
        InvokeRepeating("LookAt", 0f, 5f);
    }

    private void LookAt()
    {
        Transform target = Camera.main.transform;
        Vector3 targetPostition = new Vector3(target.position.x,
                                       this.transform.position.y,
                                       target.position.z);
        this.transform.LookAt(targetPostition);
    }
}
