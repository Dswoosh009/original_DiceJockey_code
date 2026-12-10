
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ShowProfileScene
    {

    public class MainMenuButton : MonoBehaviour
        {

        public Button main_menu;

        // OnClick is called when the user clicks on the button.

        public void OnClick()
            {
            SceneManager.LoadScene("Main Menu Scene");
            }

        }

    }
