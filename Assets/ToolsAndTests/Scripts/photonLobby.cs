using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.SceneManagement;
public class photonLobby : MonoBehaviourPunCallbacks
{


    public static photonLobby lobby;

    private void Awake()
    {
        lobby = this;
    }

    private void Start()
    {
        PhotonNetwork.NickName = PlayerPrefs.GetString("Username");
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
    }


    public override void OnConnectedToMaster()
    {
        Debug.Log("player has connected to the photon master server");
    }

    public void OnBattleButtonClicked()
    {
        PhotonNetwork.JoinRandomRoom();
       
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log("Tried to join random game but failed. There must be open game available");
        CreateRoom();

    }
    public GameObject waiting;
    void CreateRoom()
    {
        int randonRoomName = Random.Range(0, 10000);
        RoomOptions roomops = new RoomOptions()
        {
            IsVisible = true,
            IsOpen = true,
            MaxPlayers = 10
        };
        PhotonNetwork.CreateRoom("Room" + randonRoomName, roomops);
        Debug.Log("new room created");
        waiting.SetActive( true);
    }
    public override void OnJoinedRoom()
    {
        Debug.Log("We are now in a room");
        waiting.SetActive(true);
    }
    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.Log("Tried to create a room but failed, there must already be a room with the same name");
        CreateRoom();
    }
    private void Update()
    {
        
    }

}
