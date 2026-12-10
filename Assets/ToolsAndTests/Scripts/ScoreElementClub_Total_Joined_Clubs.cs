using System.Collections;
using UnityEngine;
using TMPro;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.UI;
using System.Text;

public class ScoreElementClub_Total_Joined_Clubs : MonoBehaviour
{
    public TMP_Text serialz_numTextZZ;
    public TMP_Text clubnameText;
    public TMP_Text killsText, statusText;
    public GameObject yes_no_panel, tickimg;
    public string clubnamee, clubidzz, clubidzz__ORG, admin_alll, approved_alll, member_alll, noti_alll, go_onn;
    public int club_avatarr;
    public bool onetime=false;
    //erial_numclub, clubidz, clubname, admin_all, approved_all, member_all, noti_all, go_on, club_avatarr
    //serial_numclub, clubid, clubname, admin_all, approved_all, member_all, noti_all
    public void NewScoreElement(int serialz_numText, string clubid ,string clubidz_ORG, string clubname, string admin_all, string approved_all, string member_all,string noti_all,string go_on,int club_avatar,int serial_numclub_CHECK)
    {
        serialz_numTextZZ.text = serialz_numText + ".".ToString();
        go_onn = go_on;
        clubnameText.text = clubname.ToString();
        clubnamee = clubname;
        clubidzz = clubid;
        clubidzz__ORG = clubidz_ORG;
        admin_alll = admin_all;
        approved_alll = approved_all;
        member_alll = member_all;
        noti_alll = noti_all;
        club_avatarr = club_avatar;
        this.transform.GetComponent<Button>().interactable = true;        
        if (go_onn == "true")
        {
           // print("go_onngo_onngo_onngo_onn  " + club_avatarr);
            club_avatarr = club_avatar;
            this.transform.GetComponent<Button>().interactable = false;
            tickimg.SetActive(true);
            GameObject.Find("Club_Database").gameObject.GetComponent<club_database>().ownershipChanged_total_joined_clubs_changed(clubidzz, clubidzz__ORG, go_onn, club_avatarr, clubnamee);
        }
        else
        {
            //print("go_onngo_onngo_onngo_onn  nooooooooooooooooooooooo");
            this.transform.GetComponent<Button>().interactable = true;
            tickimg.SetActive(false);
        }
        if (serial_numclub_CHECK == 1 && onetime==false)
        {
            //print("go_onngo_onngo_onngo_onn  uuuuuuuuuuuuuuuuuuuuuuu");
            onetime = true;
            go_onn = "true";
            member_alll = "true";
            club_avatarr = club_avatar;
            this.transform.GetComponent<Button>().interactable = false;
            tickimg.SetActive(true);
            GameObject.Find("Club_Database").gameObject.GetComponent<club_database>().ownershipChanged_total_joined_clubs_once(clubidzz, clubidzz__ORG, clubnamee, go_onn, club_avatarr, member_alll);
            
        }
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
    {
        tickimg.SetActive(true);
        go_onn = "true";
        GameObject.Find("Club_Database").gameObject.GetComponent<club_database>().ownershipChanged_total_joined_clubs(clubidzz, clubidzz__ORG, clubnamee, go_onn, club_avatarr, member_alll);
    }
}
