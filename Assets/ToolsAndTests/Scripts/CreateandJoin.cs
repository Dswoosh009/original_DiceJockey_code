using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using Photon.Realtime;
public class CreateandJoin : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private Text _roomName;

    public void OnClick_CreateRoom()
    {
        PhotonNetwork.JoinRandomRoom();
    }
    public override void OnJoinedRoom()
    {
        Debug.Log("We are now in a room");
       // waiting.SetActive(true);
    }
    public override void OnCreatedRoom()
    {
        Debug.Log("Room created");
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.Log("room created failed");
    }
    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log("Tried to join random game but failed. There must be open game available");
        OnCreatedRoom();

    }
    //public void Connect()
    //{
    //    if (!PhotonNetwork.IsConnected)
    //    {
    //        PhotonNetwork.ConnectUsingSettings();
    //        // UIManager.instence.loading.SetActive(true);
    //    }
    //}
    //public override void OnConnectedToMaster()
    //{
    //    Debug.Log("Connected To server");
    //    PhotonNetwork.JoinLobby();
    //}
    //public void OnClickbutton()
    //{
    //    PhotonNetwork.JoinRandomRoom();
    //}
    //public void CreateRoom()
    //{

    //    //PhotonNetwork.CreateRoom(createtext.text, new RoomOptions() { MaxPlayers = 4, IsVisible = true , IsOpen = true } , TypedLobby.Default, null); ;
    //    int randonRoomName = Random.Range(0, 10000);
    //    RoomOptions roomops = new RoomOptions()
    //    {
    //        IsVisible = true,
    //        IsOpen = true,
    //        MaxPlayers = 10
    //    };
    //    PhotonNetwork.CreateRoom("Room" + randonRoomName, roomops);
    //    Debug.Log("new room created");
    //    //waiting.SetActive(true);
    //}
    //public override void OnJoinRandomFailed(short returnCode, string message)
    //{
    //    Debug.Log("Tried to join random game but failed. There must be open game available");
    //    CreateRoom();

    //}
    //public void joinRoom()
    //{
    //    PhotonNetwork.JoinRoom(jointext.text);
    //}
    //public override void OnJoinedRoom()
    //{
    //    Debug.Log("RooMJoined");
    //    PlayerList.instance.getCurrentRoomPlayers();
    //}
    //public void JoinroominList(string RoomName)
    //{
    //    PhotonNetwork.JoinRoom(RoomName);
    //}

}
