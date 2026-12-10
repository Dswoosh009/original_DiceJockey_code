using System.Collections.Generic;
using UnityEngine;
using Photon.Realtime;
using Photon.Pun;
using System.Linq;

public class FindFriendsExample : MonoBehaviourPunCallbacks
{   
    public List<string> FriendList { get => _friendList; }

    private List<string> _friendList;

    public void OnAddFriends(string referralCode)
    {
        for(int i = 0; i < PhotonNetwork.PlayerList.Length; i++)
        {
            if(PhotonNetwork.PlayerList[i].UserId == referralCode)
            {
                if(!_friendList.Contains(referralCode))
                {
                    _friendList.Add(referralCode);
                }
            }
        }
    }

    public bool FindFriends(string[] friendsUserIds)
    {
        return PhotonNetwork.FindFriends(friendsUserIds);
    }

    public override void OnFriendListUpdate(List<FriendInfo> friendsInfo)
    {
        for (int i = 0; i < friendsInfo.Count; i++)
        {
            FriendInfo friend = friendsInfo[i];
            Debug.LogFormat("{0}", friend);
        }
    }
}