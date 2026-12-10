using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using Photon.Realtime;
public class RoomList : MonoBehaviourPunCallbacks
{
    public GameObject prefab;
    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        for(int i=0; i< roomList.Count;i++)
        {
           
            GameObject Room = Instantiate(prefab, Vector3.zero, Quaternion.identity, GameObject.Find("Content").transform);
            Room.GetComponent<Room>().Name.text = roomList[i].Name;
        }
    }
}
