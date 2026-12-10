using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Realtime;
using Photon.Pun;
using UnityEngine.SceneManagement;

public class MultiplayerRoom : MonoBehaviourPunCallbacks
{
    //PhotonRoom room_photon;
    public static MultiplayerRoom room;
    public GameObject battlebutton;
   

    private void Awake()
    {
        room = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        PhotonNetwork.ConnectUsingSettings();

    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Player has connected to the photon server");
        // battlebutton.SetActive(true);
        PhotonNetwork.AutomaticallySyncScene = true;
    }
    public void OnbattleButtonclick()
    {
        battlebutton.SetActive(false);
        PhotonNetwork.JoinRandomRoom();
      
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log("Tried to join a randon game but failed. There must be no open game available");
        createRoom();
    
    
    }

    void createRoom() {
        int randonRoomName = Random.Range(0, 10000);
        RoomOptions roomops = new RoomOptions()
        {
            IsVisible = true,
            IsOpen = true,
            MaxPlayers = 10
        };
        PhotonNetwork.CreateRoom("Room" + randonRoomName, roomops);
        Debug.Log("new room created");
        SceneManager.LoadScene("multiplayerRace");
       
            }

    public override void OnJoinedRoom()
    {
        Debug.Log("We are now in a room");
    }
    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.Log("Tried to join a randon game but failed. There must be no open game available");
        createRoom();
    }


  

    // Update is called once per frame
    void Update()
    {
        
    }
}
