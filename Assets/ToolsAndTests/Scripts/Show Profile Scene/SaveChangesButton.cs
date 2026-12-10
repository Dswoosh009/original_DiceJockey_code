
using System;
using System.Collections;
using System.Collections.Generic;



using TMPro;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ShowProfileScene
    {

    public class SaveChangesButton : MonoBehaviour
        {

     

        public ProfileBioInput profile_bio;
        public ProfileNameInput profile_name;

        public Button save_changes;
        public GameObject MainMenu;
        public TextMeshProUGUI ok;
        public TextMeshProUGUI not_ok;
        public TextMeshProUGUI working;

        // -- Awake
        //
        // Called when the script instance is being loaded.
        //
        // See also:
        // https://docs.unity3d.com/ScriptReference/MonoBehaviour.Awake.html

      

        // OnClick is called when the user clicks on the button.

        public void OnClick()
            {
            // Confirm valid input fields

            if (!profile_bio.IsValid() | !profile_name.IsValid())
                {
                ok.gameObject.SetActive(false);
                not_ok.gameObject.SetActive(false);
                working.gameObject.SetActive(false);
                return;
                }

            // Temporarily disable the Save Changes button
            // hide "ok" / "not_ok"
            // display "working"

            save_changes.interactable = false;

            ok.gameObject.SetActive(false);
            not_ok.gameObject.SetActive(false);
            working.gameObject.SetActive(true);

            // Try to update the player profile

           
     

            }

        // -- Start
        //
        // Called on the frame when a script is enabled just before any of
        // the Update methods are called the first time.
        //
        // See also:
        // https://docs.unity3d.com/ScriptReference/MonoBehaviour.Start.html

        void Start()
            {
            // Initialize status messages

            working.gameObject.SetActive(false);
            working.text = "working";

            ok.gameObject.SetActive(false);
            ok.text = "ok";

            not_ok.gameObject.SetActive(false);
            not_ok.text = "not ok";

            // Retrieve player record & initialize edit fields

          
            }

        }

    }
