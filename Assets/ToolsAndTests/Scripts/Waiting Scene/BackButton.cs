
using System;
using System.Collections;
using System.Collections.Generic;



using TMPro;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace WaitingScene
    {

    public class BackButton : MonoBehaviour
        {


        public Button back;

        public TextMeshProUGUI ok;
        public TextMeshProUGUI not_ok;
        public TextMeshProUGUI working;


        // OnClick is called when the user clicks on the button.

        public void OnClick()
            {
            // Temporarily disable the Race Now button
            // hide "ok" / "not_ok"
            // display "working"

            back.interactable = false;

            ok.gameObject.SetActive(false);
            not_ok.gameObject.SetActive(false);
            working.gameObject.SetActive(true);

            // Try to leave the queue

      
            }

        // -- Start
        //
        // Called on the frame when a script is enabled just before any of
        // the Update methods are called the first time.
        //
        // See also:
        // https://docs.unity3d.com/ScriptReference/MonoBehaviour.Start.html
        //

        void Start()
            {
            ok.gameObject.SetActive(false);
            not_ok.gameObject.SetActive(false);
            working.gameObject.SetActive(false);
            }


        }

    }
