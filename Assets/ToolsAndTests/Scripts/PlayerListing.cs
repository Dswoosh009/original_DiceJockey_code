using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using Photon.Realtime;
public class PlayerListing : MonoBehaviourPunCallbacks
{
    public int player_horsenum;
    public Text Playername;
   
    public Player Player { get; private set; }
    public void SetPlayerinfo(Player player)
    {
        Player = player;
        setPlayerText(player);
        
    }

    public void setPlayerText(Player player)
    {

       // Debug.Log("player enterednameset");
        Playername.text = player.NickName;

       // Debug.Log(player.NickName);
    }


}

    

