using System.Collections;
using UnityEngine;
using TMPro;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.UI;
using System.Text;

public class ScoreElementClub_noti : MonoBehaviour
{
    public TMP_Text serialz_numTextZZ;
    public TMP_Text usernameText;
    public TMP_Text killsText, statusText;
    public GameObject yesGO, notGO;
    public string uniqueidddd;
    public string Notify_username;
    public string Notify_uniqueid;
    public string Notify_userid;
    public string Notify_clubname, clubidz_ORGG, admin_main_key_notii;
    public int Notify_coins, clubavatar_noti;

                                // NewScoreElement(serial_numclub, clubname, username, clubidz, client_userid, coins, clubidz_ORG, clubavatar);
    public void NewScoreElement(int serialz_numText, string clubname, string _username, string club_uniqueid, string client_userid,int coins, string clubidz_ORG ,int clubavatar_notii, string admin_main_key_noti)
    {
        serialz_numTextZZ.text = serialz_numText + ".".ToString();
        usernameText.text = _username.ToString();     
        Notify_uniqueid = club_uniqueid;
        Notify_userid = client_userid;      
        Notify_username = _username;
        Notify_coins = coins;
        clubidz_ORGG = clubidz_ORG;
        clubavatar_noti = clubavatar_notii;
        Notify_clubname = clubname;
        admin_main_key_notii = admin_main_key_noti;
    }
    public void action_for_admin()
    {
        yesGO.SetActive(true);
        notGO.SetActive(true);
    }
    public void action_for_members()
    {
        yesGO.SetActive(false);
        notGO.SetActive(false);
    }
    //(string uniqueid, string userid_notify, string username, string clubname, int Coins)
    public void Admin_want_delete()
    {//string uniqueid_admin, string userid_notify, string username, int Coins ,string clubidz_ORGG)
        GameObject.Find("Club_Database").gameObject.GetComponent<club_database>().Admin_NOTIFY_delete(Notify_uniqueid, Notify_userid, Notify_username, Notify_coins, clubidz_ORGG);
       // Destroy(this.gameObject);
    }
    public void ENTER_Fun()
    {
        GameObject.Find("Club_Database").gameObject.GetComponent<club_database>().Admin_NOTIFY_accept(Notify_uniqueid, Notify_clubname, Notify_userid, Notify_username,  Notify_coins, clubidz_ORGG, clubavatar_noti, admin_main_key_notii);
       // Destroy(this.gameObject);
    }   
}
