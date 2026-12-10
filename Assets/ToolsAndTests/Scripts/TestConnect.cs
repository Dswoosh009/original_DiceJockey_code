using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Realtime;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEditor;

public class TestConnect : MonoBehaviourPunCallbacks
{
    public TextMeshProUGUI message_text;
    [SerializeField]
    private TMP_Text _roomAlreadyExistText;
    public static TestConnect Instance;
    public GameObject message_panel;
    public TextMeshProUGUI create_room,  join_room;
    public LoadingBar loading;
    public GameObject loading_backgrnd;

    private bool _isRoomNameExists;
    public static bool isRoomPrivate;
    public bool onetime = false;
    private void Start()
    {
        connecttophoton();
        /////////////////////
        Color currentColor = create_room.color;
        currentColor.a = 1f;
        create_room.color = currentColor;
        ///////////////////////
        Color currentColor1 = join_room.color;
        currentColor1.a = 1f;
        join_room.color = currentColor1;
        onetime = false;
    }
    private void Awake()
    {      
        if (Instance == null)
        {
            Instance = this;
        }
    }
    public override void OnJoinedLobby()
    {
        Debug.Log("connected to lobby");

    }
    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();
        Debug.Log("connected to photon");
    }
    public void Onclick_CreateRoom()
    {
        PhotonNetwork.JoinRandomRoom();
        message_panel.SetActive(true);
        isRoomPrivate = false;      
    }
    public override void OnJoinedRoom()
    {

        Debug.Log("roomjoined");
        loading_backgrnd.SetActive(true);
        
        loading.LoadLevel("Multiplayer");
       
    }
    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        base.OnJoinRoomFailed(returnCode, message);
        message_text.text = "Room not Found!";       
    }
    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        
        CreateRoom();
    }
    void CreateRoom()
    {
        int randomRoomName = Random.Range(0,10000);
        RoomOptions roomops = new RoomOptions() { IsVisible = true, IsOpen = true, MaxPlayers = 10 };
        PhotonNetwork.CreateRoom("Room" + randomRoomName, roomops);
        
        message_text.text = "Joining Room";
      
    }       
    public void connecttophoton()
    {


        PhotonNetwork.NickName = PlayerPrefs.GetString("Username");
        PhotonNetwork.AutomaticallySyncScene = true;
        //PhotonNetwork.GameVersion = "1";
        //if(!PhotonNetwork.IsConnected)
        //{
        PhotonNetwork.ConnectUsingSettings();
        //}
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
       
        CreateRoom();
    }
   
  public void admin_start_game(string eventName,string eventid)
    {
       /// print("eventid eventid eventid admin " + eventid);
        create_room.text = eventid.ToString();
        Color currentColor = create_room.color;

        // Set the alpha to 0 (fully transparent)
        currentColor.a = 0f;

        // Apply the color back to the Text component
        create_room.color = currentColor;
        OnClickCreateRoomPrivate();
    }
    public void OnClickCreateRoomPrivate()
    {

        foreach (RoomInfo room in _roomList)
        {
            Debug.Log("<color=blue>Room Name: " + room.Name +
                      " | Players: " + room.PlayerCount + "/" + room.MaxPlayers +
                      " | Is Open: " + room.IsOpen +
                      " | Is Visible: " + room.IsVisible + "</color>");
           // print("eventid eventid eventid admin new" + create_room.text);
            _isRoomNameExists = create_room.text == room.Name ? true : false;

            Debug.Log("<color=yellow>Is Room Exists ?  = </color>" + _isRoomNameExists);
        }

        _roomAlreadyExistText.text = "";
        message_panel.SetActive(true);
        message_text.text = "Creating Room";
       
        Invoke(nameof(CreatePrivateRoom), 2f);
    }


    private void CreatePrivateRoom()
    {

        if (!_isRoomNameExists)
        {
           // print("<color=red>wtf if its already created</color>");
            PhotonNetwork.CreateRoom(create_room.text);

            _roomAlreadyExistText.text = "";
            isRoomPrivate = true;
            if (PlayerPrefs.GetString("private_room_stargame") == "true" && onetime == false && PlayerPrefs.GetString("private_room_admin") =="true")
            {
                PlayerPrefs.SetString("private_room_admin", "false");
                onetime = true;
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - PlayerPrefs.GetInt("eventFee"));
                DataCollector.instance.setCoins();
                DataCollector.instance.SetValues();
                Invoke("onetime_fn", 0.5f);
            }
        }
        else
        {
            message_panel.SetActive(false);
            _roomAlreadyExistText.text = "Name Already Exist Try This Name Instead." + "\r\n\"\"" + create_room.text + Random.Range(0, 9999) + "\"";
        }

    }

    private List<RoomInfo> _roomList;

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        // Called when the room list is updated
        Debug.Log("<color=blue>Room list updated</color>");
        base.OnRoomListUpdate(roomList);
        _roomList = roomList; 
        // Loop through the roomList and print information about each room
       

    }
    public void member_start_game(string eventName, string eventid)
    {
       
       // print("eventid eventid eventid memberrrrrrrrrrr " + eventid);
        join_room.text = eventid.ToString();
        Color currentColor = join_room.color;

        // Set the alpha to 0 (fully transparent)
        currentColor.a = 0f;

        // Apply the color back to the Text component
        join_room.color = currentColor;
        JoinRoom();
    }

    public void JoinRoom()
    {        
        PhotonNetwork.JoinRoom(join_room.text);
        message_panel.SetActive(true);
        message_text.text = "Joining Room";
        isRoomPrivate = true;
        if (PlayerPrefs.GetString("private_room_stargame") == "true" && onetime==false  && PlayerPrefs.GetString("private_room_member") == "true")
        {
            PlayerPrefs.SetString("private_room_member", "false");
            onetime = true;
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - PlayerPrefs.GetInt("eventFee"));           
            DataCollector.instance.setCoins();
            DataCollector.instance.SetValues();
            Invoke("onetime_fn", 3);
        }      
    }
    void onetime_fn()
    {
        onetime = false;
    }
    
}