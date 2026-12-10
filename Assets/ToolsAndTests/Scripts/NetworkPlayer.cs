using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class NetworkPlayer : MonoBehaviour
{
    public int PlayersInGame;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void MasterLoadedGame()
    {
       // PhotonView.RPC("RPC_LoadedGameScene", PhotonTargets.MasterClient);
        //PhotonView.RPC("RPC_LoadGameOthers", PhotonTargets.others);
    }

    private void NonMasterLoadedGame()
    {
        //PhotonView.RPC("RPC_LoadedGameScene", PhotonTargets.MasterClient);
    }
    [PunRPC]
    private void RPC_LoadGameOthers()
    {
        PhotonNetwork.LoadLevel(2);
    }
    [PunRPC]
    private void RPC_LoadedGameScene()
    {
        PlayersInGame++;
        if(PlayersInGame == PhotonNetwork.PlayerList.Length)
        {
            print("All Players are in the game scene");
        }
    }


}
