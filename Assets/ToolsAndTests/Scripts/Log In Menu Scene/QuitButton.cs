
using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LogInScene
    {

    public class QuitButton : MonoBehaviour
        {

        public Button quit;

        // OnClick is called when the user clicks on the button.

        public void OnClick()
            {
            Application.Quit();
            }

        }

    }
