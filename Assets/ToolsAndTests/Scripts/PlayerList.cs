using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using Photon.Realtime;
public class PlayerList : MonoBehaviourPunCallbacks
{
    //public PlayerListing prefab;
    public static PlayerList instance;
    public List<Text> names_text;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        getCurrentRoomPlayers();

    }
    public GameObject PContent;
    private List<PlayerListing> listings = new List<PlayerListing>();
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        getCurrentRoomPlayers();

        base.OnPlayerLeftRoom(otherPlayer);
    }
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
       // Debug.Log("player entered");
        getCurrentRoomPlayers();

        // addPlayerListing(newPlayer);
        //GameObject Player = Instantiate(prefab, Vector3.zero, Quaternion.identity, GameObject.Find("PContent").transform);
        //Player.GetComponent<PlayerListing>().Playername.text =newPlayer.NickName;
    }
    //public override void OnEnable()
    //{
    //    getCurrentRoomPlayers();
    //}
    public void getCurrentRoomPlayers()
    {
        for (int i = 0; i < names_text.Count; i++)
        {
            names_text[i].text = "Waiting ..";
        }
        int k = 0;
       // Debug.Log("player entered get curr");

        if (!PhotonNetwork.IsConnected)
            return;
        //if (PhotonNetwork.CurrentRoom == null || PhotonNetwork.CurrentRoom.Players == null)
        //    return;
        if(PhotonNetwork.CurrentRoom.Players!=null)
        foreach (KeyValuePair<int, Player> playerinfo in PhotonNetwork.CurrentRoom.Players)
        {
            
            int index = listings.FindIndex(x => x.Player == playerinfo.Value);
            if (index != -1)
            {
                listings[index].setPlayerText(playerinfo.Value);
             
            }
            else
            {
               
                PlayerListing listing = names_text[k].GetComponent<PlayerListing>();

                if (listing != null)
                {
                    listing.GetComponent<PlayerListing>().setPlayerText(playerinfo.Value);
                listings.Add(listing);

                   
                }

            }
            k++;

        }
    }

    //private void addPlayerListing(Player player)
    //{
    //    int index = listings.FindIndex(x => x.Player == player);
    //    if (index != -1)
    //    {
    //        listings[index].SetPlayerinfo(player);
    //    }
    //    else
    //    {
            
    //        PlayerListing listing =  names_text[k].GetComponent<PlayerListing>();

    //        if (listing != null)
    //        {
    //            listing.GetComponent<PlayerListing>().SetPlayerinfo(player);
    //            listings.Add(listing);
    //        }
    //    }
    //}


}