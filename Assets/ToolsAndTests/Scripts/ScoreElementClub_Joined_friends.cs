using System.Collections;
using UnityEngine;
using TMPro;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.UI;
using System.Text;


public class ScoreElementClub_Joined_friends : MonoBehaviour
{
    public TMP_Text serialz_numTextZZ;
    public TMP_Text clubnameText;
    public TMP_Text killsText, statusText;
    public GameObject yes_no_panel,tickimg;
    public string clubnamee, clubidzz, usernamee, client_useridd, adminkeyy, admin_onlyy;
    public int club_avatarr;
    
    //serial_numclub, clubname, clubidz, username, client_userid, adminkey, club_avatar, admin_only
    public void NewScoreElement(int serialz_numText, string clubname, string clubidz, string username, string client_userid, string adminkey, int club_avatar,string admin_only)
    {
        serialz_numTextZZ.text = serialz_numText + ".".ToString();
        clubnameText.text = clubname.ToString();
        clubnamee = clubname;
        clubidzz = clubidz;
        usernamee = username;
        client_useridd = client_userid;
        adminkeyy = adminkey;
        club_avatarr = club_avatar;
        admin_onlyy = admin_only;
       // if (serialz_numText <= 1)
        //{
        //    this.transform.GetComponent<Button>().interactable = false;
       // }
        //else
       // {
            this.transform.GetComponent<Button>().interactable = true;
       // }
    }    
    public void yes_no_panel_fn()
    {
        if (!tickimg.activeSelf)
        {
            yes_no_panel.SetActive(true);
        }
    }   
    public void tickimg_fn()
    {
        tickimg.SetActive(true);
    }
    public void tickimg_off_fn()
    {        
       this.transform.GetComponent<Button>().interactable = false;       
        tickimg.SetActive(true);
    }

    public void close_fun()
    {
        yes_no_panel.SetActive(false);
    }
    public void ownershipChange_Fun()
    {        //string clubnamee, string clubidzz, string usernamee, string client_useridd, string adminkeyy, int club_avatarr,string adminonlyy
        GameObject.Find("Club_Database").gameObject.GetComponent<club_database>().ownershipChanged(clubnamee, clubidzz, usernamee, client_useridd, adminkeyy, club_avatarr, admin_onlyy);
    }
}
