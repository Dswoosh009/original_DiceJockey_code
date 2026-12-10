using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
public class horseselection : MonoBehaviour
{
    public GameObject Message;
    public List<Text> names_text;
    private List<PlayerListing> listings = new List<PlayerListing>();
    private void Start()
    {
        Dictionary<string, int> horsenumber = new Dictionary<string, int>() { { PhotonNetwork.NickName, Random.Range(0, names_text.Count) } };

        GetComponent<PhotonView>().RPC("Getnumber", RpcTarget.All, (horsenumber));
    }
    

    [PunRPC]
    public void Getnumber(Dictionary<string,int> horsenumber)
    {
        string playername="";
        int playernumber=0;
        foreach (KeyValuePair<string, int> author in horsenumber)
        {
            playername = author.Key;
           //Debug.Log(playername);
             playernumber = author.Value;
            //Debug.Log(playernumber);
        }
       

        PlayerListing listing = names_text[playernumber].GetComponent<PlayerListing>();
        listing.player_horsenum = playernumber;
        names_text.RemoveAt(playernumber);

        if (listing != null)
        {
         //   listing.GetComponent<PlayerListing>().setPlayerText(playername);
            listings.Add(listing);
        }
    }
}
        
        


