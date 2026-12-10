using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using Photon.Realtime;
public class Room : MonoBehaviourPunCallbacks
{
    public Text Name;
    public void JoinRoom()
    {
       // GameObject.Find("Createorjoin").GetComponent<CreateandJoin>().JoinroominList(Name.text);
        PlayerList.instance.getCurrentRoomPlayers();
    }
}
