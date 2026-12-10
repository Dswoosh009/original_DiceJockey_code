using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Database;
using System;
using System.Linq;
using Firebase.Auth;
using System.Threading.Tasks;


public class NewBehaviourScript : MonoBehaviour
{

    bool taskV = false;
    private void Start()
    {
           
            WriteSomeThing();
      //  }
    }

    public void WriteSomeThing()
    {
        Debug.Log("testing 12 :  " + FirebaseDatabase.DefaultInstance.RootReference);
        StartCoroutine(WriteOnDataBase());
    }
    IEnumerator WriteOnDataBase()
    {
        Debug.Log("start wait:  " + FirebaseDatabase.DefaultInstance.RootReference);
        yield return new WaitForSeconds(10f);
        Debug.Log("start call  " + FirebaseDatabase.DefaultInstance.RootReference);
        FirebaseDatabase.DefaultInstance.RootReference.Child("testChild").Child("dummyChild").SetValueAsync("testValue");

    }
}
