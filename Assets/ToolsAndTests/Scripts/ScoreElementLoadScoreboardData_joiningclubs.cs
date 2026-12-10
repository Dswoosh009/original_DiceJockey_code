using System.Collections;
using UnityEngine;
using TMPro;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.UI;
using System.Text;


public class ScoreElementLoadScoreboardData_joiningclubs : MonoBehaviour
{
    public TMP_Text serialz_numTextZZ;
    public TMP_Text usernameText;
    public TMP_Text killsText;
    public TMP_Text statusText;
    public GameObject trophy,delete_panel,admin_panel, avatar_icon_btn, admin_btn_touch,deletebtn;

    public string clubname_pj, club_unique_id_pj_admin, club_unique_id_pj_org, username_pj, status_playerj, admin_only_pj, clubid_pj, admin_main_key_pj, currently_admin_memberr, userid_pj;
    public int avatar_num_pj , coin_pj;
    //serial_numclub, username_pj, club_unique_id_pj_admin, club_unique_id_pj_org, clubname_pj, status_player, admin_only_pj, avatar_num_pj, userid_pj, coin_pj, admin_main_key_pj, currently_admin_memberr
    public void NewScoreElement(int serialz_numText, string username_pjj, string club_unique_id_pj_adminn, string club_unique_id_pj_orgg, string clubname_pjj, string status_playerjj, string admin_only_pjj, int avatar_num_pjj,string userid_pjj, int coin_pjj,string admin_main_key_pjj, string currently_admin_member)
    {
        currently_admin_memberr = currently_admin_member;
        serialz_numTextZZ.text = serialz_numText+".".ToString();
        usernameText.text = username_pjj.ToString();
        coin_pj = coin_pjj;
        statusText.text = status_playerjj;
        clubname_pj = clubname_pjj;
        //club_unique_id_pj_admin = club_unique_id_pj_adminn;
        club_unique_id_pj_admin = PlayerPrefs.GetString("club_unique_id_admin");
        club_unique_id_pj_org= club_unique_id_pj_orgg;
        username_pj = username_pjj;
        status_playerj = status_playerjj;
        admin_only_pj = admin_only_pjj;
        // avatar_num_pj = avatar_num_pjj;// cheeckkkk

        avatar_num_pj= PlayerPrefs.GetInt("club_avatar");
        userid_pj = userid_pjj;
        club_unique_id_pj_admin = club_unique_id_pj_adminn;
        admin_main_key_pj = admin_main_key_pjj;
        avatarupdatedd(avatar_num_pjj);
        if (status_playerjj == "ADMIN")
        {
            deletebtn.SetActive(false);
            admin_btn_touch.transform.GetComponent<Button>().interactable = false;
        }
        else
        {
            admin_btn_touch.transform.GetComponent<Button>().interactable = true;
        }
           if (currently_admin_memberr == "admin")
            {
                deletebtn.SetActive(true);
                if (status_playerjj == "ADMIN")
                {
                    deletebtn.SetActive(false);
                }
            }
        }
    public void avatarupdatedd(int aaa)
    {
        for (int ii = 0; ii <= 8; ii++)
        {
            avatar_icon_btn.transform.GetChild(ii).gameObject.SetActive(false); ///avatar panel open all avatrsa
        }
        avatar_icon_btn.transform.GetChild(aaa).gameObject.SetActive(true);
    }
    public void deletepanelfun()
    {
        delete_panel.SetActive(true);
    }
    public void deletepanelfun_closed()
    {
        delete_panel.SetActive(false);
    }
    public void delete_member()
    {
        delete_panel.SetActive(false);
        GameObject.Find("Club_Database").gameObject.GetComponent<club_database>().delete_member(username_pj, club_unique_id_pj_admin, club_unique_id_pj_org, clubname_pj,  status_playerj,  admin_only_pj,  avatar_num_pj, userid_pj, coin_pj, admin_main_key_pj);       
        Destroy(this.gameObject,1);
    }
    public void adminpanelfun()
    {
        if (currently_admin_memberr == "admin")
        {
            admin_panel.SetActive(true);
        }
        else
        {
            admin_panel.SetActive(false);
        }
       // admin_panel.SetActive(true);
    }
    public void adminpanelfun_closed()
    {
        admin_panel.SetActive(false);
    }
    public void admin_granted()
    {
        avatarupdatedd(avatar_num_pj);
        admin_panel.SetActive(false); 
        GameObject.Find("Club_Database").gameObject.GetComponent<club_database>().admin_granted_now(username_pj, club_unique_id_pj_admin, club_unique_id_pj_org, clubname_pj, status_playerj, admin_only_pj, avatar_num_pj, userid_pj, coin_pj, admin_main_key_pj);
    }

}
