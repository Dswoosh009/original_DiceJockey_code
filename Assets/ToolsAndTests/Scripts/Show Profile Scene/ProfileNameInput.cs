
using System.Collections;
using System.Collections.Generic;

using TMPro;

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace ShowProfileScene
    {

    public class ProfileNameInput : MonoBehaviour
        {

        public TMP_InputField profile_name;
        public TextMeshProUGUI ok;
        public TextMeshProUGUI not_ok;

        // -- IsValid
        //
        // Check whether the input field contains a valid email address.
        //

        public bool IsValid()
            {
            // If input field is empty, that's not valid,
            // but don't show any validation messages ...

            if (profile_name.text.Length == 0)
                {
                ok.gameObject.SetActive(false);
                not_ok.gameObject.SetActive(false);

                return false;
                }

            // TODO: additional validation for player name ...

            // Show / hide validation messages ...
            not_ok.gameObject.SetActive(false);
            ok.gameObject.SetActive(true);

            return true;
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
            ok.gameObject.SetActive(false);
            ok.text = "ok";

            not_ok.gameObject.SetActive(false);
            not_ok.text = "ok";

            profile_name.text = "";
            }

        // text - Proxy for profile_name.text

        public string text
            {
            get
                {
                return profile_name.text;
                }
            set
                {
                profile_name.text = value;
                }
            }

        }

    }
