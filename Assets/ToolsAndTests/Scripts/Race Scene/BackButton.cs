
using Photon.Pun;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;


using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RaceScene
    {

    public class BackButton : MonoBehaviour
        {

        public Button back;

        // OnClick is called when the user clicks on the button.

        public void OnClick()
        {
            if (SceneManager.GetActiveScene().name == "Multiplayer ")
            {
                PhotonNetwork.LeaveRoom();
            }
            SceneManager.LoadScene("Main Menu Scene");
        }

        }

    }
