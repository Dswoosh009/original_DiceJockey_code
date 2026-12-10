
using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LogInScene
    {

    public class GoogleButton : MonoBehaviour
        {

        public Button google;

        // OnClick is called when the user clicks on the button.

        public void OnClick()
            {
            SceneManager.LoadScene("Google Log In Scene");
            }

        }

    }
