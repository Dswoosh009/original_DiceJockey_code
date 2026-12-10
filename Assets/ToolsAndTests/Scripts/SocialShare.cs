using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class SocialShare : MonoBehaviourPunCallbacks
{
    public void ShareScore()
    {
        string userID = PhotonNetwork.LocalPlayer.UserId;
        Application.OpenURL(userID);
    }
}
