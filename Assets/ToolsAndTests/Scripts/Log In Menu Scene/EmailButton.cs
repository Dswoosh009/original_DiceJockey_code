
using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LogInScene
    {

    public class EmailButton : MonoBehaviour
        {

        public Button email;

        // OnClick is called when the user clicks on the button.

        public void OnClick()
            {
            SceneManager.LoadScene("Email Log In Scene");
            }

        }

    }
