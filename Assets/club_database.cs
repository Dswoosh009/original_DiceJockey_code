using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using TMPro;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.UI;
using System.Text;
using System.Globalization;

public class club_database : MonoBehaviour
{
    public TMP_InputField name_write, name_write_again, new_name_write, join_name_write;
    public TMP_Text wanting_txt, Club_Name_Title, Club_Name_Title2, created_club_letter, created_club_letter_again, created_club_letter_new, created_club_letter_already, joining_club_letter, club_unique_id_txt, club_unique_id_txt2;
    public bool onetime_call = false;
    public bool onetime_call1 = false;
    public GameObject create_new_club, warning_panel, already_join_panel, joining_notification_sent_panel;
    public GameObject[] random_uniqueid;
    // DatabaseReference databaseRef;
    DatabaseReference database_club;
    DatabaseReference database_club_total_clubs;
    DatabaseReference database_clubs;
    public GameObject creat_join_club, creat_join_club_AGAIN, create_club, create_club_AGAIN, join_club, Total_Joined_Clubs_go;
    public GameObject scoreElement, scoreElementclub, scoreElementclubt, scoreElementclubtt, scoreElementclub_joinedfriend, scoreElement_add_member, scoreElement_noti, scoreElement_events, scoreElementclub_Total_Joined_Clubs;
    public Transform scoreboardContent, scoreboardContentclubt, scoreboardContentclubtt, scoreboardContent_noti, scoreboardContent_add_member, scoreboardContent_events, scoreboardContent_Total_Joined_Clubs;
    public int serial_num = 1;
    public int friends_joining = 1;
    public string unique_club_id;
    public bool firsttime = true;
    public GameObject club_main;
    public GameObject[] club_main_panels, club_main_btns;
    public GameObject avatarz_panel, avatar_icon_btn, club_highlightedbtn, club_btn_line;
    char randomChar;
    public bool onetime_keyget = false;
    public bool onetime_keygetg = false;
    public int rand_counter = 0;
    public GameObject clubbtn;
    public bool club_member_bool = true;
    public GameObject small_loading, small_loading_again, small_loading_NEW, loading_bg_Club, small_loading_creatbtn;
    public GameObject Club_unique_id_generatorz, leaderboard_clubz, leaderboard_clubnMember, leaderboard_clubn_friends, leaderboard_notify, EnterNow_btn, notifi_alert_go, events_alert_go;
    string charsALL = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
    public GameObject club_chating, club_events;
    public string myrandomstring;
    // Start is called before the first frame update
    void OnEnable()
    {

        database_club = FirebaseDatabase.DefaultInstance.RootReference;
        database_clubs = FirebaseDatabase.DefaultInstance.RootReference;
        database_club_total_clubs = FirebaseDatabase.DefaultInstance.RootReference;
        clubbtn.SetActive(false);
        small_loading.SetActive(false);
        club_member_bool = true;
        onetime_keyget = false;
        onetime_keygetg = false;
        creat_join_club.SetActive(false);
        creat_join_club_AGAIN.SetActive(false);
        create_club_AGAIN.SetActive(false);
        create_club.SetActive(false);
        join_club.SetActive(false);
        small_loading.SetActive(true);
        loading_bg_Club.SetActive(false);
        PlayerPrefs.SetInt("events_on", 0);
        firsttime = true;
        EnterNow_btn.SetActive(false);
        notifi_alert_go.SetActive(false);
        events_alert_go.SetActive(false);
        PlayerPrefs.GetString("approval_need", "no");
        onetime_call = false;
        onetime_call1 = false;
        StartCoroutine("ListenForScriptValueChanged_repeationz");
        //DataCollector.instance.set_uniqueid();
    }
    public void avatar_PANEL_fn() ///avatar main icon click
    {
        StartCoroutine("avatrz");


    }
    IEnumerator avatrz()
    {
        //clubavatr_getZ = 0;
           yield return new WaitForSeconds(0);
        Task<DataSnapshot> DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").Child(PlayerPrefs.GetString("admin_main_key")).GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Child("club_avatar").Exists)
                {
                    clubavatr_getZ = int.Parse(childSnapshot.Child("club_avatar").ToString());
                }

            }
            avatar_fun_just_show(clubavatr_getZ);
        }
        for (int aa = 0; aa <= 4; aa++)
        {
            club_main_panels[aa].SetActive(false);
            club_highlightedbtn.transform.GetChild(aa).gameObject.SetActive(false);
            if (aa <= 3)
            {
                club_btn_line.transform.GetChild(aa).gameObject.SetActive(true);
            }
        }

        avatarz_panel.SetActive(true); ///avatar panel open   
        for (int ii = 0; ii <= 8; ii++)
        {
            avatar_icon_btn.transform.GetChild(ii).gameObject.SetActive(false); ///avatar panel open all avatrsa
            if (ii >= 1)
            {
                avatarz_panel.transform.GetChild(0).GetChild(ii).GetChild(0).gameObject.SetActive(false);
            }
        }
        avatar_icon_btn.transform.GetChild(clubavatr_getZ).gameObject.SetActive(true);
        if (clubavatr_getZ >= 1)
        {
            avatarz_panel.transform.GetChild(0).GetChild(clubavatr_getZ).GetChild(0).gameObject.SetActive(true);
        }
    }
   
    public void avatar_PANEL_fn_closed()
    {
        avatarz_panel.SetActive(false);
    }
    public void avatar_fun(int aaa)
    {
        for (int ii = 0; ii <= 8; ii++)
        {
            avatar_icon_btn.transform.GetChild(ii).gameObject.SetActive(false); ///avatar panel open all avatrsa
            if (ii >= 1)
            {
                avatarz_panel.transform.GetChild(0).GetChild(ii).GetChild(0).gameObject.SetActive(false);
            }

        }
        avatar_icon_btn.transform.GetChild(aaa).gameObject.SetActive(true);
        if (aaa >= 1)
        {
            avatarz_panel.transform.GetChild(0).GetChild(aaa).GetChild(0).gameObject.SetActive(true);
        }
        PlayerPrefs.SetInt("club_avatar", aaa);
        StartCoroutine("avatr_updated");
    }
    /// <summary>
    /// //////////////////////////// moin haris at create new 
    /// </summary>
    public string changingz_str;
    public void total_admin_members_myself(string clubid, string clubname, string admin_all, string approved_all, string member_all, string noti_all, string go_on, int club_avatarr,string adminkey)
    {
        PlayerPrefs.SetInt("total_admin", 1);
        PlayerPrefs.SetInt("total_member", 0);

        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubid).Child("clubid").SetValueAsync(clubid).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                    // If there are errors, handle them
                    // Debug.LogWarning("Failed to save username to the database");
                }
            else if (task.IsCompleted)
            {

                    // Username saved to the database
                    //  Debug.Log("Date Data saved to the database");
                }
        });
     
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubid).Child("admin_main_key").SetValueAsync(adminkey).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubid).Child("club_unique_id_original").SetValueAsync(clubid).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubid).Child("clubname").SetValueAsync(clubname).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                    // If there are errors, handle them
                    // Debug.LogWarning("Failed to save username to the database");
                }
            else if (task.IsCompleted)
            {

                    // Username saved to the database
                    //  Debug.Log("Date Data saved to the database");
                }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubid).Child("admin_all").SetValueAsync(admin_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                    // If there are errors, handle them
                    // Debug.LogWarning("Failed to save username to the database");
                }
            else if (task.IsCompleted)
            {

                    // Username saved to the database
                    //  Debug.Log("Date Data saved to the database");
                }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubid).Child("approved_all").SetValueAsync(approved_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                    // If there are errors, handle them
                    // Debug.LogWarning("Failed to save username to the database");
                }
            else if (task.IsCompleted)
            {

                    // Username saved to the database
                    //  Debug.Log("Date Data saved to the database");
                }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubid).Child("member_all").SetValueAsync(member_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                    // If there are errors, handle them
                    // Debug.LogWarning("Failed to save username to the database");
                }
            else if (task.IsCompleted)
            {

                    // Username saved to the database
                    //  Debug.Log("Date Data saved to the database");
                }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubid).Child("noti_all").SetValueAsync(noti_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                    // If there are errors, handle them
                    // Debug.LogWarning("Failed to save username to the database");
                }
            else if (task.IsCompleted)
            {

                    // Username saved to the database
                    //  Debug.Log("Date Data saved to the database");
                }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubid).Child("go_on").SetValueAsync(go_on).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                    // If there are errors, handle them
                    // Debug.LogWarning("Failed to save username to the database");
                }
            else if (task.IsCompleted)
            {

                    // Username saved to the database
                    //  Debug.Log("Date Data saved to the database");
                }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubid).Child("club_avatar").SetValueAsync(club_avatarr).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("total_admin").SetValueAsync(1).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("total_member").SetValueAsync(0).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });

    }
   public void total_admin_members_myself_joining_requestnew(string clubidz_admin, string clubidz_ORG, string clubname_temp, string username, string admin_all, string approved_all, string member_all, string noti_all, string go_on, int club_avatarr, string userid, string adminkey)
    {
        database_club.Child("users").Child(userid).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("userid").SetValueAsync(userid).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });

        database_club.Child("users").Child(userid).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("admin_main_key").SetValueAsync(adminkey).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(userid).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("approved_all").SetValueAsync(approved_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(userid).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("noti_all").SetValueAsync(noti_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
    }
    /// <summary>
    /// ///////////// joining
    /// </summary>
    //(uniqueid_notify, clubidz_ORGG, clubname_noti, username, admin_all, approved_all, member_all, noti_all, go_on, avatarr, userid_notify);
    //
    public void total_admin_members_myself_joining_request(string clubidz_admin,string clubidz_ORG , string clubname_temp, string username, string admin_all, string approved_all, string member_all, string noti_all, string go_on, int club_avatarr, string userid,string adminkey)
    {
        database_club.Child("users").Child(userid).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("userid").SetValueAsync(userid).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });

        database_club.Child("users").Child(userid).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("admin_main_key").SetValueAsync(adminkey).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(userid).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("approved_all").SetValueAsync(approved_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(userid).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("noti_all").SetValueAsync(noti_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("clubid").SetValueAsync(clubidz_admin).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("club_unique_id_original").SetValueAsync(clubidz_ORG).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("username").SetValueAsync(username).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("clubname").SetValueAsync(clubname_temp).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("admin_all").SetValueAsync(admin_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("approved_all").SetValueAsync(approved_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("member_all").SetValueAsync(member_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("noti_all").SetValueAsync(noti_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("go_on").SetValueAsync(go_on).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidz_admin).Child("club_avatar").SetValueAsync(club_avatarr).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        
    }
    /// <summary>
    /// //////////
    /// </summary>
    public void Total_Joined_Clubs()
    {
        Total_Joined_Clubs_go.SetActive(true);
        serial_numclub = 1;
        StartCoroutine("Total_Joined_Clubs_lderboard");
    }
    public GameObject scoreboardElement_Total_Joined_Clubs;
    public int clubavatr_getZ;
    public IEnumerator Total_Joined_Clubs_lderboard()     //1111
    {
        //MainSceneHandler.Instance.SignOut();
        foreach (Transform child in scoreboardContent_Total_Joined_Clubs.transform)
        {
            Destroy(child.gameObject);
        }
        yield return new WaitForSeconds(0.10F);
        clubavatr_getZ = 0;
        serial_numclub_CHECK = 0;     
        Task<DataSnapshot> DBTask;
        DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Child("admin_main_key").Exists)
                {
                    string adminkey = childSnapshot.Child("admin_main_key").Value.ToString();
                    if (childSnapshot.Key == adminkey)
                    {

                        clubavatr_getZ = int.Parse(childSnapshot.Child("club_avatar").Value.ToString());
                       // print("clubavatr_getclubavatr_getclubavatr_getclubavatr_get inn 2     " + "  clubavatr_get");
                    }
                }
              
            }
            avatar_fun_just_show(clubavatr_getZ);           
        }       
        DBTask = database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                serial_numclub_CHECK = serial_numclub_CHECK + 1;
            }
        }

        serial_numclub = 1;
        string go_on;
        foreach (Transform child in scoreboardContent_Total_Joined_Clubs.transform)
        {
            Destroy(child.gameObject);
        }
        yield return new WaitForSeconds(0.20F);

        DBTask = database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                string clubname, clubidz, clubidz_ORG, approved_all, approved_all_check, member_all, noti_all, admin_allz;              
                if (childSnapshot.Child("approved_all").Exists)
                {
                    go_on = childSnapshot.Child("go_on").Value.ToString();
                    approved_all_check = childSnapshot.Child("approved_all").Value.ToString();
                   
                    if (approved_all_check == "true")
                    {
                        //admin_allz = childSnapshot.Child("admin_all").Value.ToString();
                        if (go_on == "true")
                        {
                            //club_avatarr = int.Parse(childSnapshot.Child("club_avatar").Value.ToString());
                            clubname = childSnapshot.Child("clubname").Value.ToString();
                            clubidz = childSnapshot.Key;
                            clubidz_ORG = childSnapshot.Child("club_unique_id_original").Value.ToString();
                            approved_all = childSnapshot.Child("approved_all").Value.ToString();
                            member_all = childSnapshot.Child("member_all").Value.ToString();
                            noti_all = childSnapshot.Child("noti_all").Value.ToString();
                            admin_allz = childSnapshot.Child("admin_all").Value.ToString();
                            avatar_fun_just_show(clubavatr_getZ);

                        }
                        else
                        {
                            // club_avatarr = int.Parse(childSnapshot.Child("club_avatar").Value.ToString());
                            clubname = childSnapshot.Child("clubname").Value.ToString();
                            clubidz = childSnapshot.Child("clubid").Value.ToString();
                            clubidz_ORG = childSnapshot.Child("club_unique_id_original").Value.ToString();
                            approved_all = childSnapshot.Child("approved_all").Value.ToString();
                            member_all = childSnapshot.Child("member_all").Value.ToString();
                            noti_all = childSnapshot.Child("noti_all").Value.ToString();
                            admin_allz = childSnapshot.Child("admin_all").Value.ToString();
                            //  print("clubavatr_getclubavatr_getclubavatr_getclubavatr_get final   " + clubavatr_getZ);
                        }
                        scoreboardElement_Total_Joined_Clubs = Instantiate(scoreElementclub_Total_Joined_Clubs, scoreboardContent_Total_Joined_Clubs);
                        //(int serialz_numText, string clubid ,string clubidz_ORG, string clubname, string admin_all, string approved_all, string member_all,string noti_all,string go_on,int club_avatar)
                        scoreboardElement_Total_Joined_Clubs.transform.GetComponent<ScoreElementClub_Total_Joined_Clubs>().NewScoreElement(serial_numclub, clubidz, clubidz_ORG, clubname, admin_allz, approved_all, member_all, noti_all, go_on, clubavatr_getZ, serial_numclub_CHECK);
                        serial_numclub++;
                    }
                }
            }          
            yield return new WaitForSeconds(0.1f);
        }
        club_chating.GetComponent<club_chating>().enabled = true;
        club_chating.GetComponent<club_chating>().switching_club();
        club_events.GetComponent<ClubEventsManager>().enabled = true;
        club_events.GetComponent<ClubEventsManager>().activated_now();
        
    }
    
    public void ownershipChanged_total_joined_clubs_once(string clubidzz, string clubidzz__ORG, string clubnamee, string go_on, int club_avatarr, string member_all) //2222
    {
        PlayerPrefs.SetString("clubname", clubnamee);
        PlayerPrefs.SetString("club_unique_id", clubidzz);
        PlayerPrefs.SetString("club_unique_id_original", clubidzz__ORG);
        PlayerPrefs.SetString("go_on", "true");
       // PlayerPrefs.SetString("admin_all", "false");
        PlayerPrefs.SetString("club_unique_id_admin", clubidzz);
        // PlayerPrefs.GetString("club_unique_id_admin", PlayerPrefs.GetString("club_unique_id"));
        Club_Name_Title.text = "CLUB NAME:" + clubnamee.ToString();
        Club_Name_Title2.text = clubnamee.ToString();
        club_unique_id_txt.text = "CLUB UNIQUE ID:" + clubidzz.ToString();
        club_unique_id_txt2.text = clubidzz.ToString();
        PlayerPrefs.SetInt("club_avatar", club_avatarr);
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidzz).Child("go_on").SetValueAsync("true").ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        /*
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidzz).Child("admin_all").SetValueAsync("false").ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        */
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidzz).Child("member_all").SetValueAsync(member_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
       
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("club_unique_id").SetValueAsync(clubidzz).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("club_unique_id_original").SetValueAsync(clubidzz__ORG).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("club_avatar").SetValueAsync(club_avatarr).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubname").SetValueAsync(clubnamee).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("go_on").SetValueAsync("true").ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        avatar_fun_just_show(club_avatarr);
       // StartCoroutine("checkevents");

    }
    public void ownershipChanged_total_joined_clubs(string clubidzz, string clubidzz__ORG, string clubnamee, string go_on, int club_avatarr,string member_all)
    {
        PlayerPrefs.SetString("clubname", clubnamee);
        PlayerPrefs.SetString("club_unique_id", clubidzz);
        PlayerPrefs.SetString("club_unique_id_original", clubidzz__ORG);
        PlayerPrefs.SetString("go_on", "true");
        PlayerPrefs.SetString("club_unique_id_admin", clubidzz);
        PlayerPrefs.GetString("club_unique_id_admin", PlayerPrefs.GetString("club_unique_id"));
        Club_Name_Title.text = "CLUB NAME:" + clubnamee.ToString();
        Club_Name_Title2.text = clubnamee.ToString();
        club_unique_id_txt.text = "CLUB UNIQUE ID:" + clubidzz.ToString();
        club_unique_id_txt2.text = clubidzz.ToString();
        club_events.GetComponent<ClubEventsManager>().enabled = true;
        club_events.GetComponent<ClubEventsManager>().activated_now();
        // PlayerPrefs.SetInt("club_avatar", club_avatarr);       
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidzz).Child("go_on").SetValueAsync("true").ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidzz).Child("member_all").SetValueAsync(member_all).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("club_unique_id").SetValueAsync(clubidzz).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("club_unique_id_original").SetValueAsync(clubidzz__ORG).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("club_avatar").SetValueAsync(club_avatarr).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubname").SetValueAsync(clubnamee).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("go_on").SetValueAsync("true").ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });       
        avatar_fun_just_show(club_avatarr);
        changedvalues();
        StartCoroutine("Total_Joined_Clubs_lderboard_delay");
      //  StartCoroutine("checkevents");

    } 
    IEnumerator Total_Joined_Clubs_lderboard_delay()
    {
        yield return new WaitForSeconds(1);
        StartCoroutine("Total_Joined_Clubs_lderboard");
       // PlayerPrefs.SetString("startlistening", "true");
    }
    IEnumerator Total_Joined_Clubs_lderboard_delay2()
    {
        yield return new WaitForSeconds(1.1f);
        StartCoroutine("Total_Joined_Clubs_lderboard");
        // PlayerPrefs.SetString("startlistening", "true");
    }
    public string clubidchandeablee, go_changeablee;

    public void ownershipChanged_total_joined_clubs_changed(string clubidchandeable, string clubidchandeable_org, string go_changeable, int avatar,string clubnamee)
    {
        clubidchandeablee = clubidchandeable;
        go_changeablee = go_changeable;       
        avatar_fun_just_show(avatar);
        club_unique_id_txt.text = "CLUB UNIQUE ID:" + clubidchandeablee.ToString();
        club_unique_id_txt2.text = clubidchandeablee.ToString();
        Club_Name_Title.text = "CLUB NAME:" + clubnamee.ToString();
        Club_Name_Title2.text = clubnamee.ToString();
    }
    public void avatar_fun_just_show(int aaa)
    {
        for (int ii = 0; ii <= 8; ii++)
        {
            avatar_icon_btn.transform.GetChild(ii).gameObject.SetActive(false); ///avatar panel open all avatrsa
            if (ii >= 1)
            {
                avatarz_panel.transform.GetChild(0).GetChild(ii).GetChild(0).gameObject.SetActive(false);
            }

        }
        avatar_icon_btn.transform.GetChild(aaa).gameObject.SetActive(true);
        if (aaa >= 1)
        {
            avatarz_panel.transform.GetChild(0).GetChild(aaa).GetChild(0).gameObject.SetActive(true);
        }
        PlayerPrefs.SetInt("club_avatar", aaa);


    }

    void changedvalues()
    {
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidchandeablee).Child("go_on").SetValueAsync("false").ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });     
    }
    public bool total_events_exist=false;
    public bool member_exist = false;
    IEnumerator checkevents()
    {
        total_events_exist = false;
        member_exist = false;
        Task<DataSnapshot> DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;

            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Child("admin_only").Exists)
                {
                    if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                    {
                        String admin_only = childSnapshot.Child("admin_only").Value.ToString();
                        PlayerPrefs.SetString("admin_only", admin_only);
                    }
                }
            }
        }
        DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;

            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Child("member").Exists)
                {
                    member_exist = true;                   
                }
            }
        }
        if (member_exist  == true)
        {
            DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("member").GetValueAsync();
            yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
            if (DBTask.Exception != null)
            {
                Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
            }
            else
            {
                //Data has been retrieved
                DataSnapshot snapshot = DBTask.Result;

                //Loop through every users UID
                foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                {
                    if (childSnapshot.Child("admin_only").Exists)
                    {
                        if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                        {
                            String admin_only = childSnapshot.Child("admin_only").Value.ToString();
                            PlayerPrefs.SetString("admin_only", admin_only);
                        }
                    }
                }
            }
        }
        yield return new WaitForSeconds(0.10F);
        DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Child("total_events").Exists)
                {
                    total_events_exist = true;
                    int total_events_check = int.Parse(childSnapshot.Child("total_events").Value.ToString());
                    if (total_events_check >= 1)
                    {
                        PlayerPrefs.SetInt("total_events", total_events_check);
                    }
                }
            }
            if(total_events_exist == true)
            {
                if (PlayerPrefs.GetInt("total_events") > 0)
                {
                    events_alert_go.SetActive(true);
                    events_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_events").ToString();
                }

            }
            if (total_events_exist == false)
            {
                events_alert_go.SetActive(false);
            }
        }
        if (PlayerPrefs.GetString("admin_only")== "true")
        {
            admin_writer_only.SetActive(true);
        }
        else
        {
            admin_writer_only.SetActive(false);
        }
    }
    /////////////////////////
    ////////////////////////////////
    public string username_pj, club_unique_id_pj, admin_main_key_pj, clubname_pj, admin_only_pj, userid_pj, currently_admin_memberr;
    public int avatar_num_pj, coin_pj;
    public void check_player_joined() // all club memeber leaderboards  hhhh 3333
    {
        StartCoroutine("LoadScoreboardData_joiningclubs_Latest");
    }
    string status_player;
    public bool admin_watchonly = false;
    IEnumerator LoadScoreboardData_joiningclubs_Latest()
    {
        member_exist = false;
        foreach (Transform child in scoreboardContent.transform)
        {
            Destroy(child.gameObject);
        }
        yield return new WaitForSeconds(0.20F);
        Task<DataSnapshot> DBTask;
        DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {           
            DataSnapshot snapshot = DBTask.Result;           
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                {
                    currently_admin_memberr = "admin";
                }
            }
        }
       
        DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            status_player = "ADMIN";
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            serial_numclub = 1;
            admin_watchonly = false;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                clubname_pj = childSnapshot.Child("clubname").Value.ToString();
                userid_pj = childSnapshot.Key.ToString();
                avatar_num_pj = int.Parse(childSnapshot.Child("club_avatar").Value.ToString());
                admin_only_pj = "true";
                admin_main_key_pj = childSnapshot.Child("admin_main_key").Value.ToString();               
                string username_pj = childSnapshot.Child("Username").Value.ToString();
                string club_unique_id_pj_admin = childSnapshot.Child("club_unique_id_admin").Value.ToString();
                string club_unique_id_pj_org = childSnapshot.Child("club_unique_id_original").Value.ToString();
                coin_pj = int.Parse(childSnapshot.Child("Coins").Value.ToString());
                if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                {                   
                    PlayerPrefs.SetInt("events_on", 1);
                    admin_watchonly = true;
                }
                GameObject scoreboardElement = Instantiate(scoreElement, scoreboardContent);
                scoreboardElement.transform.GetComponent<ScoreElementLoadScoreboardData_joiningclubs>().NewScoreElement(serial_numclub, username_pj, club_unique_id_pj_admin, club_unique_id_pj_org, clubname_pj, status_player, admin_only_pj, avatar_num_pj, userid_pj, coin_pj, admin_main_key_pj, currently_admin_memberr);
                scoreboardElement.transform.GetComponent<color_changer>().enabled = true;
                scoreboardElement.transform.GetComponent<button_controlz>().enabled = true;
                scoreboardElement.transform.GetComponent<button_controlz>().ADMIN_BTN();
                serial_numclub = serial_numclub + 1;
               
            }           
        }
        yield return new WaitForSeconds(0.2f);
       
        DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;

            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Key=="member")
                {
                    member_exist = true;                   
                }
            }
        }
        if (member_exist == true)
        {
            DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("member").GetValueAsync();
            yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
            if (DBTask.Exception != null)
            {
                Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
            }
            else
            {
                DataSnapshot snapshot = DBTask.Result;
                foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                {
                    if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                    {
                        currently_admin_memberr = "member";
                    }
                }
            }
            DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("member").GetValueAsync();
            yield return new WaitUntil(predicate: () => DBTask.IsCompleted);

            if (DBTask.Exception != null)
            {
                Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
            }
            else
            {
                status_player = "MEMBER";
                //Data has been retrieved
                DataSnapshot snapshot = DBTask.Result;
                //Loop through every users UID
                foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                {                    
                    clubname_pj = childSnapshot.Child("clubname").Value.ToString();
                    avatar_num_pj = int.Parse(childSnapshot.Child("club_avatar").Value.ToString());
                    userid_pj = childSnapshot.Key.ToString();
                    admin_only_pj = "false";                  
                    admin_main_key_pj = childSnapshot.Child("admin_main_key").Value.ToString();
                    string username_pj = childSnapshot.Child("Username").Value.ToString();
                    string club_unique_id_pj_admin = childSnapshot.Child("club_unique_id_admin").Value.ToString();
                    string club_unique_id_pj_org = childSnapshot.Child("club_unique_id_original").Value.ToString();
                    coin_pj = int.Parse(childSnapshot.Child("Coins").Value.ToString());                   
                    GameObject scoreboardElement = Instantiate(scoreElement, scoreboardContent);
                    scoreboardElement.transform.GetComponent<ScoreElementLoadScoreboardData_joiningclubs>().NewScoreElement(serial_numclub, username_pj, club_unique_id_pj_admin, club_unique_id_pj_org, clubname_pj, status_player, admin_only_pj, avatar_num_pj, userid_pj, coin_pj, admin_main_key_pj, currently_admin_memberr);
                    scoreboardElement.transform.GetComponent<button_controlz>().enabled = true;
                    scoreboardElement.transform.GetComponent<button_controlz>().MEMBER_BTN();
                    serial_numclub = serial_numclub + 1;
                    /*
                    if (admin_watchonly == true)
                    {
                        PlayerPrefs.SetInt("events_on", 1);
                        scoreboardElement.transform.GetComponent<button_controlz>().ADMIN_BTN();
                 
                    }
                    else
                    {
                        PlayerPrefs.SetInt("events_on", 0);
                        scoreboardElement.transform.GetComponent<button_controlz>().MEMBER_BTN();

                    }
                    */
                }
            }
        }
    }
   
    //username_pj, club_unique_id_pj_admin, club_unique_id_pj_org
    public void delete_member(string username_pj, string club_unique_id_pj_admin,string club_unique_id_pj_org, string clubname_pj, string status_playerj, string admin_only_pj, int avatar_num_pj, string userid_pj, int coin_pj, string admin_main_key_pj)
    {     
        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("member").Child(userid_pj).RemoveValueAsync();
        database_club.Child("users").Child(userid_pj).Child("clubs").Child("all_clubs_ids").Child(club_unique_id_pj_admin).RemoveValueAsync();
        //database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("member").Child(userid_pj).RemoveValueAsync(); haris
        admin_only_pj = "false";
        PlayerPrefs.SetString("userid_pjj", userid_pj);
        StartCoroutine("check_anyone_left_or_not");
        
        database_club.Child("users").Child(userid_pj).Child("club_unique_id").SetValueAsync(club_unique_id_pj_org).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(userid_pj).Child("clubname").SetValueAsync(clubname_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("users").Child(userid_pj).Child("admin_only").SetValueAsync(admin_only_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });

        database_club.Child("users").Child(userid_pj).Child("club_member").SetValueAsync("false").ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });

        database_club.Child("users").Child(userid_pj).Child("Username").SetValueAsync(username_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });

        database_club.Child("users").Child(userid_pj).Child("Coins").SetValueAsync(coin_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });

        database_club.Child("users").Child(userid_pj).Child("admin_main_key").SetValueAsync(admin_main_key_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        club_main.SetActive(false);
        create_club.SetActive(false);
        join_club.SetActive(false);
        creat_join_club.SetActive(false);
        create_club_AGAIN.SetActive(false);
        creat_join_club_AGAIN.SetActive(false);
        StartCoroutine("LoadScoreboardData_joiningclubs_Latest");
    }
    IEnumerator check_anyone_left_or_not()
    {
        yield return new WaitForSeconds(0.50F);
        Task<DataSnapshot> DBTask = database_club.Child("users").Child(PlayerPrefs.GetString("userid_pjj")).GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);

        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;

            if (snapshot.Child("clubs").Exists)
            {
                // alreadybool = true;
                print("clubs exitsss");
            }
            else
            {
                creat_join_club.SetActive(false);
                small_loading.SetActive(false);
                small_loading_again.SetActive(false);
                creat_join_club_AGAIN.SetActive(false);
                club_main.SetActive(false);
                create_club.SetActive(false);
                join_club.SetActive(false);
                create_club_AGAIN.SetActive(false);
            }

        }
    }
    ///username_pj, club_unique_id_pj_admin, club_unique_id_pj_org, clubname_pj, status_playerj, admin_only_pj, avatar_num_pj, userid_pj, coin_pj, admin_main_key_pj)
    public void admin_granted_now(string username_pj, string club_unique_id_pj_admin, string club_unique_id_pj_org, string clubname_pj, string status_playerj, string admin_only_pj, int avatar_num_pj, string userid_pj, int coin_pj, string admin_main_key_pj)
    {
     
        admin_only_pj = "true";
        string club_member = "true";
       
        database_club.Child("users").Child(userid_pj).Child("clubs").Child("all_clubs_ids").Child(club_unique_id_pj_admin).Child("admin_all").SetValueAsync("true").ContinueWith(task =>    
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("users").Child(userid_pj).Child("clubs").Child("all_clubs_ids").Child(club_unique_id_pj_admin).Child("club_avatar").SetValueAsync(avatar_num_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("admin").Child(userid_pj).Child("club_unique_id").SetValueAsync(PlayerPrefs.GetString("club_unique_id")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("admin").Child(userid_pj).Child("admin_only").SetValueAsync(admin_only_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("admin").Child(userid_pj).Child("admin_main_key").SetValueAsync(admin_main_key_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("admin").Child(userid_pj).Child("club_avatar").SetValueAsync(avatar_num_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("admin").Child(userid_pj).Child("Username").SetValueAsync(username_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("admin").Child(userid_pj).Child("club_member").SetValueAsync(club_member).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });


        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("admin").Child(userid_pj).Child("Coins").SetValueAsync(coin_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });

        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("admin").Child(userid_pj).Child("clubname").SetValueAsync(clubname_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        /*
        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("admin").Child(userid_pj).Child("club_avatar").SetValueAsync(avatar_num_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        */
        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("admin").Child(userid_pj).Child("admin_main_key").SetValueAsync(admin_main_key_pj).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("admin").Child(userid_pj).Child("club_unique_id_admin").SetValueAsync(club_unique_id_pj_admin).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });       
        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("admin").Child(userid_pj).Child("club_unique_id_original").SetValueAsync(club_unique_id_pj_org).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });        
        database_club.Child("clubs").Child(club_unique_id_pj_admin).Child("member").Child(userid_pj).RemoveValueAsync();
        StartCoroutine("LoadScoreboardData_joiningclubs_Latest");
    }
   
    public void club_Main_closed()
    {
        create_club_AGAIN.SetActive(false);
        creat_join_club_AGAIN.SetActive(false);
        create_club.SetActive(false);
        join_club.SetActive(false);
        creat_join_club.SetActive(false);
        for (int aa = 0; aa <= 4; aa++)
        {
            club_main_panels[aa].SetActive(false);
            club_main_btns[aa].gameObject.GetComponent<Button>().interactable = true;
          
        }
        club_main.SetActive(false);
        avatarz_panel.gameObject.SetActive(false);
    }

    public void creat_join_club_fun()  //first button _ club feratures REAL
    {
        if (PlayerPrefs.GetString("club_unique_id") != "")
        {
            StartCoroutine("LoadScoreboardData_checking_exixtance");

        }
        else
        {
            small_loading.SetActive(true);
            StartCoroutine(Club_unique_id_generated());
        }
    }
    public void creat_join_club_fun_AGAIN()  //first button _ club feratures H
    {
        creat_join_club_AGAIN.SetActive(true);
        create_club_AGAIN.SetActive(false);
        join_club.SetActive(false);
    }
    public void creat_join_club_fun_closed_again()  //first button _ club feratures H
    {
        creat_join_club_AGAIN.SetActive(false);

    }
    public void creat_club_fun_AGAIN()  //creat
    {
        small_loading_again.SetActive(true);
        PlayerPrefs.SetString("club_unique_id_agin","");
        StartCoroutine("created_new_club_id");
      
    }   
    IEnumerator created_new_club_id()
    {
        yield return new WaitForSeconds(0.01f);
        if (PlayerPrefs.GetString("club_unique_id_agin") != "")
        {
            small_loading_again.SetActive(false);
            create_club_AGAIN.SetActive(true);           
        }
        else
        {
            small_loading_again.SetActive(true);
            StartCoroutine(Club_unique_id_generated_again());
        }
    }
    public void creat_club_fun_AGAIN_closed()
    {
        creat_join_club_AGAIN.SetActive(true);
        create_club_AGAIN.SetActive(false);

    }
    public void club_onlymain_closed()
    {
        creat_join_club_AGAIN.SetActive(true);
        creat_join_club.SetActive(false);
        join_club.SetActive(false);
        create_club.SetActive(false);
        club_main.SetActive(false);
    }
    public void creat_club_again()   //creating new club 0000000 AGAIN
    {
        PlayerPrefs.SetString("club_unique_id", PlayerPrefs.GetString("club_unique_id_agin"));
        PlayerPrefs.SetString("club_unique_id_original", PlayerPrefs.GetString("club_unique_id_agin"));
        PlayerPrefs.SetString("club_unique_id_admin", PlayerPrefs.GetString("club_unique_id_agin"));
        StartCoroutine("go_on_false");
    }
    public bool onebool_ = false;
    IEnumerator go_on_false()
    {
        onebool_ = false;
        yield return new WaitForSeconds(0.10F);
        if (name_write_again.text.ToString() != "" && name_write_again.text.Length > 5 && PlayerPrefs.GetString("club_unique_id_original") != "")
        {
            unique_club_id = PlayerPrefs.GetString("club_unique_id_agin").ToString();
            Task<DataSnapshot> DBTask = database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").GetValueAsync();
                        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
                        if (DBTask.Exception != null)
                        {
                            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
                        }
                        else
                        {
                            //Data has been retrieved
                            DataSnapshot snapshot = DBTask.Result;            
                            //Loop through every users UID
                            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                            {
                                string go_on_falsee = childSnapshot.Child("go_on").Value.ToString();
                                string keyz= childSnapshot.Key.ToString();               
                                database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(keyz).Child("go_on").SetValueAsync("false").ContinueWith(task =>
                                {
                                    if (task.IsCanceled || task.IsFaulted)
                                    {
                                        // If there are errors, handle them
                                        // Debug.LogWarning("Failed to save username to the database");
                                    }
                                    else if (task.IsCompleted)
                                    {

                                        // Username saved to the database
                                        //  Debug.Log("Date Data saved to the database");
                                    }
                                });
                                yield return new WaitForSeconds(0.10F);
                            }
                        }    

       
                PlayerPrefs.SetString("club_name", name_write_again.text.ToString());   //hariscreat 111
                string clubname = name_write_again.text.ToString();
                string clubid = unique_club_id.ToString();
                string admin_all = "true".ToString();
                string approved_all = "true".ToString();
                string member_all = "false".ToString();
                string noti_all = "false".ToString();
                string go_on = "true".ToString();
                int club_avatarr = 0;
                PlayerPrefs.SetString("clubname", clubname);
                PlayerPrefs.SetInt("club_avatar", 0);
                PlayerPrefs.SetInt("total_events", 0);
                PlayerPrefs.SetInt("total_notifications", 0);
                PlayerPrefs.SetInt("events_on", 1);
                PlayerPrefs.SetString("admin_only", "true");
                PlayerPrefs.SetString("club_member", "true");
                PlayerPrefs.SetString("friend_joined", "false");
                PlayerPrefs.SetString("admin_main_key", PlayerPrefs.GetString("UserId"));
                
                string adminkey = PlayerPrefs.GetString("UserId");
                PlayerPrefs.SetInt("club_Counter", PlayerPrefs.GetInt("club_Counter") + 1);
                PlayerPrefs.SetInt("Club_Coins", PlayerPrefs.GetInt("Coins"));
                loading_bg_Club.SetActive(false);
                PlayerPrefs.SetString("club_unique_id",PlayerPrefs.GetString("club_unique_id_admin"));
                creat_join_club.SetActive(false);
                create_club_AGAIN.SetActive(false);
                creat_join_club_AGAIN.SetActive(false); 
                join_club.SetActive(false);
                create_club.SetActive(false);
                warning_panel.SetActive(false);
                club_main.SetActive(true);
            //print("aaaaaaaaa +club_main" + 1);

                club_unique_id_txt.text = "CLUB UNIQUE ID:" + PlayerPrefs.GetString("club_unique_id").ToString();
                club_unique_id_txt2.text = PlayerPrefs.GetString("club_unique_id").ToString();
                avatar_fun_just_show(club_avatarr);
                Club_Name_Title.text = "CLUB NAME:" + PlayerPrefs.GetString("clubname").ToString();
                Club_Name_Title2.text = PlayerPrefs.GetString("clubname").ToString();

                database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(PlayerPrefs.GetString("club_unique_id")).Child("go_on").SetValueAsync("true").ContinueWith(task =>
                {
                    if (task.IsCanceled || task.IsFaulted)
                    {
                        // If there are errors, handle them
                        // Debug.LogWarning("Failed to save username to the database");
                    }
                    else if (task.IsCompleted)
                    {

                        // Username saved to the database
                        //  Debug.Log("Date Data saved to the database");
                    }
                });
            database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin_all").SetValueAsync("true").ContinueWith(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    // If there are errors, handle them
                    // Debug.LogWarning("Failed to save username to the database");
                }
                else if (task.IsCompleted)
                {

                    // Username saved to the database
                    //  Debug.Log("Date Data saved to the database");
                }
            });
            total_admin_members_myself(clubid, clubname, admin_all, approved_all, member_all, noti_all, go_on, club_avatarr, adminkey);
                DataCollector.instance.SetValues();
                save_new_values();
                
                club_chating.GetComponent<club_chating>().enabled = true;
                club_chating.GetComponent<club_chating>().switching_club();
                club_events.GetComponent<ClubEventsManager>().enabled = true;
            club_events.GetComponent<ClubEventsManager>().activated_now();
            StartCoroutine(club_main_btnz_chating());
           // print("aaaaaaaaa " + 1);
        }
        else
        {
                created_club_letter_again.text = "PLEASE ENTER NAME OF MINIMUM 6 LETTERS".ToString();
        }
    }
    public string clubidz_check, clubidz, admin_all;
    public bool alreadybool=false;
    public IEnumerator LoadScoreboardData_checking_exixtance()//for first button
    {
        string mainkey_check, club_uniqueid;
        yield return new WaitForSeconds(0.10F);
        Task<DataSnapshot> DBTask = database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);

        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Key == "clubs")
                {
                    //print("clubs exitsss");
                    alreadybool = true;
                }
            }
            if(alreadybool==false)
            {
                //print("clubs not exitsss "); 
                alreadybool = false;
                creat_join_club.SetActive(true);
                small_loading.SetActive(false);
                small_loading_again.SetActive(false);
            }

        }
        if (alreadybool == true)
        {
            string approvedall_check = "false";
            bool approvedall_check_once = false;
          
            DBTask = database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").GetValueAsync();
            yield return new WaitUntil(predicate: () => DBTask.IsCompleted);

            if (DBTask.Exception != null)
            {
                Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
            }
            else
            {
                //Data has been retrieved
                DataSnapshot snapshot = DBTask.Result;
                //snapshot.ChildrenCount
                //Loop through every users UID

                foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                {
                    if (childSnapshot.Child("approved_all").Exists)
                    {
                        approvedall_check = childSnapshot.Child("approved_all").Value.ToString();                     
                        if (approvedall_check == "true" && approvedall_check_once == false)//already exist
                        {                           
                            creat_join_club.SetActive(false);
                            small_loading.SetActive(false);
                            small_loading_again.SetActive(false);
                            creat_join_club_AGAIN.SetActive(false);
                            club_main.SetActive(true);                            
                            approvedall_check_once = true;
                           // print("aaaaaaaaa +club_main " +0000);
                        } 
                    }
                }
                if (approvedall_check_once == false )//|| approvedall_check == "false")//new
                {                   
                    creat_join_club.SetActive(true);
                    small_loading.SetActive(false);
                    small_loading_again.SetActive(false);
                    club_main.SetActive(false);
                }
               
            }
            //print("approvedall_check_once bahr" + approvedall_check_once);
            if (approvedall_check_once == true)
            {
                //print("approvedall_check_once "+ approvedall_check_once);
                DBTask = database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").GetValueAsync();
                    yield return new WaitUntil(predicate: () => DBTask.IsCompleted);

                    if (DBTask.Exception != null)
                    {
                        Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
                    }
                    else
                    {
                        //Data has been retrieved
                        DataSnapshot snapshot = DBTask.Result;
                        //snapshot.ChildrenCount
                        //Loop through every users UID

                        foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                        {
                                if (childSnapshot.Key == PlayerPrefs.GetString("club_unique_id"))
                                {
                                    //print("aasassssssssssssss innnn");
                                    mainkey_check = childSnapshot.Child("admin_main_key").Value.ToString();
                                    PlayerPrefs.SetString("admin_main_key", mainkey_check);
                                    string clubname = childSnapshot.Child("clubname").Value.ToString();
                                    string clubname_ORG = childSnapshot.Child("club_unique_id_original").Value.ToString();
                                    PlayerPrefs.SetString("club_unique_id_original",clubname_ORG);
                                    clubidz = childSnapshot.Child("clubid").Value.ToString();
                                    //PlayerPrefs.SetString("admin_main_key", childSnapshot.Child("admin_main_key").Value.ToString());
                                    string approved_all = childSnapshot.Child("approved_all").Value.ToString();
                                    string member_all = childSnapshot.Child("member_all").Value.ToString();
                                    string noti_all = childSnapshot.Child("noti_all").Value.ToString();
                                    admin_all = childSnapshot.Child("admin_all").Value.ToString();
                                    string go_on = childSnapshot.Child("go_on").Value.ToString();
                                    int club_avatarr = int.Parse(childSnapshot.Child("club_avatar").Value.ToString());
                                   // club_unique_id_txt.text = "CLUB UNIQUE ID:" + clubname_ORG.ToString();
                                   // club_unique_id_txt2.text = clubname_ORG.ToString();
                                    club_unique_id_txt.text = "CLUB UNIQUE ID:" + clubidz.ToString();
                                    club_unique_id_txt2.text = clubidz.ToString();
                                    Club_Name_Title.text = "CLUB NAME:" + clubname.ToString();
                                    Club_Name_Title2.text = clubname.ToString();                     
                                    serial_numclub++;
                                    //print("admin_alladmin_alladmin_alladmin_alladmin_all " + admin_all);
                                }
                        }
                    }
                    yield return new WaitForSeconds(0.10F);
                    if (admin_all == "true")
                    {
                       // print("adminnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnn");
                         DBTask = database_club.Child("clubs").Child(clubidz).Child("admin").GetValueAsync();
                        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);

                        if (DBTask.Exception != null)
                        {
                            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
                        }
                        else
                        {
                            //Data has been retrieved
                            DataSnapshot snapshot = DBTask.Result;

                            //Loop through every users UID
                            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                            {
                               // if (childSnapshot.Child("club_unique_id").Exists)
                                //{
                                //if (childSnapshot.Child("club_unique_id").Value.ToString() == clubidz)
                                if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                                {
                                   // print("adminnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnn innnnnnnnnnnnnnnnnnnn");
                                        PlayerPrefs.SetInt("events_on", 1);
                                        PlayerPrefs.SetInt("club_avatar", int.Parse(childSnapshot.Child("club_avatar").Value.ToString()));
                                        string clubname = childSnapshot.Child("clubname").Value.ToString();
                                        clubidz_check = childSnapshot.Child("club_unique_id").Value.ToString();
                                        PlayerPrefs.SetString("club_unique_id", clubidz_check);
                                        int ticketCountz = int.Parse(childSnapshot.Child("Coins").Value.ToString());
                                        PlayerPrefs.SetString("admin_only", "true");
                                        PlayerPrefs.SetString("club_member", "true");
                                        PlayerPrefs.SetString("clubname", clubname);
                                        PlayerPrefs.SetString("admin_main_key", childSnapshot.Child("admin_main_key").Value.ToString());
                                        Club_Name_Title.text = "CLUB NAME:" + clubname.ToString();
                                        Club_Name_Title2.text = clubname.ToString();
                                        club_unique_id_txt.text = "CLUB UNIQUE ID:" + PlayerPrefs.GetString("club_unique_id").ToString();
                                        club_unique_id_txt2.text = PlayerPrefs.GetString("club_unique_id").ToString();
                                        club_main.SetActive(true);
                                        //print("aaaaaaaaa +club_main" + 2);

                                        small_loading.SetActive(false);
                                        avatar_fun(PlayerPrefs.GetInt("club_avatar"));
                                        StartCoroutine("CHECK_total_notifications");
                                        //StartCoroutine("CHECK_total_events");
                                        if (PlayerPrefs.GetInt("total_events") > 0)
                                        {
                                            events_alert_go.SetActive(true);
                                            events_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_events").ToString();
                                        }
                                        else
                                        {
                                            events_alert_go.SetActive(false);
                                        }
                                        if (PlayerPrefs.GetInt("total_notifications") > 0)
                                        {
                                            notifi_alert_go.SetActive(true);
                                            notifi_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_notifications").ToString();
                                        }
                                        else
                                        {
                                            notifi_alert_go.SetActive(false);
                                        }
                                        club_chating.GetComponent<club_chating>().enabled = true;
                                        club_chating.GetComponent<club_chating>().switching_club();
                                        club_events.GetComponent<ClubEventsManager>().enabled = true;
                                        club_events.GetComponent<ClubEventsManager>().activated_now();
                                        StartCoroutine(club_main_btnz_chating());
                                       // print("aaaaaaaaa " + 2);
                                }
                            }

                            //}
                            yield return new WaitForSeconds(0.1f);
                        }
                    }
                    else if (admin_all == "false")
                    {
                    //print("adminnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnn falseeeeeeeeeeeeeeeeeeeee");
                    DBTask = database_club.Child("clubs").Child(clubidz).Child("member").GetValueAsync();
                        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);

                        if (DBTask.Exception != null)
                        {
                            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
                        }
                        else
                        {
                            //Data has been retrieved
                            DataSnapshot snapshot = DBTask.Result;
                            //Loop through every users UID
                            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                            {
                                //if (childSnapshot.Child("club_unique_id").Exists)
                               // {
                                // if (childSnapshot.Child("club_unique_id").Value.ToString() == clubidz)
                                if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                                {
                                   // print("adminnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnn falseeeeeeeeeeeeeeeeeeeee innnnnnnnnnn");
                                    // print("innnnnnnnnnnnnnnnnnnnn 222 " + PlayerPrefs.GetString("club_unique_id"));
                                    PlayerPrefs.SetInt("events_on", 0);
                                        PlayerPrefs.SetInt("club_avatar", int.Parse(childSnapshot.Child("club_avatar").Value.ToString()));
                                        string clubname = childSnapshot.Child("clubname").Value.ToString();
                                        clubidz_check = childSnapshot.Child("club_unique_id").Value.ToString();
                                        PlayerPrefs.SetString("club_unique_id", clubidz_check);
                                        int ticketCountz = int.Parse(childSnapshot.Child("Coins").Value.ToString());
                                        PlayerPrefs.SetString("admin_only", "false");
                                        PlayerPrefs.SetString("club_member", "true");
                                        PlayerPrefs.SetString("clubname", clubname);
                                        PlayerPrefs.SetString("admin_main_key", childSnapshot.Child("admin_main_key").Value.ToString());
                                        Club_Name_Title.text = "CLUB NAME:" + clubname.ToString();
                                        Club_Name_Title2.text = clubname.ToString();
                                        club_unique_id_txt.text = "CLUB UNIQUE ID:" + PlayerPrefs.GetString("club_unique_id").ToString();
                                        club_unique_id_txt2.text = PlayerPrefs.GetString("club_unique_id").ToString();
                                        club_main.SetActive(true);
                                       // print("aaaaaaaaa +club_main" + 3);
                                        small_loading.SetActive(false);
                                        avatar_fun(PlayerPrefs.GetInt("club_avatar"));
                                        StartCoroutine("CHECK_total_notifications");
                                       // StartCoroutine("CHECK_total_events");
                                        if (PlayerPrefs.GetInt("total_events") > 0)
                                        {
                                            events_alert_go.SetActive(true);
                                            events_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_events").ToString();
                                        }
                                        else
                                        {
                                            events_alert_go.SetActive(false);
                                        }
                                        if (PlayerPrefs.GetInt("total_notifications") > 0)
                                        {
                                            notifi_alert_go.SetActive(true);
                                            notifi_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_notifications").ToString();
                                        }
                                        else
                                        {
                                            notifi_alert_go.SetActive(false);
                                        }
                                        club_chating.GetComponent<club_chating>().enabled = true;
                                        club_chating.GetComponent<club_chating>().switching_club();
                                        club_events.GetComponent<ClubEventsManager>().enabled = true;
                                        club_events.GetComponent<ClubEventsManager>().activated_now();
                                        StartCoroutine(club_main_btnz_chating());
                                       // print("aaaaaaaaa " + 3);
                                }
                            }
                           
                        }
                    }
            }
        }        

        DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Child("admin_main_key").Exists)
                {
                    string adminkey = childSnapshot.Child("admin_main_key").Value.ToString();
                    if (childSnapshot.Key == adminkey)
                    {
                        clubavatr_getZ = int.Parse(childSnapshot.Child("club_avatar").Value.ToString());
                        // print("clubavatr_getclubavatr_getclubavatr_getclubavatr_get inn 2     " + "  clubavatr_get");
                    }
                }

            }
            avatar_fun_just_show(clubavatr_getZ);
        }
    
    } 
        IEnumerator CHECK_total_notifications()
        {    
        yield return new WaitForSeconds(0.5f);       
        Task<DataSnapshot> DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("admin_main_key")).Child("notifications").Child("total_notifications").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;

            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Child("total_notificationsz").Exists)
                {
                    int total_notifications = int.Parse(childSnapshot.Child("total_notificationsz").Value.ToString());
                    PlayerPrefs.SetInt("total_notifications", total_notifications);
                }
            }
            if (PlayerPrefs.GetInt("total_notifications") > 0)
            {
                notifi_alert_go.SetActive(true);
                notifi_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_notifications").ToString();
            }
            else
            {
                notifi_alert_go.SetActive(false);
            }
        }
    }
    IEnumerator CHECK_total_events()
    {
        yield return new WaitForSeconds(0.5f);
        Task<DataSnapshot> DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("admin_main_key")).Child("events").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;

            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                int total_events = int.Parse(childSnapshot.Child("total_events").Value.ToString());
                PlayerPrefs.SetInt("total_events", total_events);
            }
            if (PlayerPrefs.GetInt("total_events") > 0)
            {
                events_alert_go.SetActive(true);
                events_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_events").ToString();
            }
            else
            {
                events_alert_go.SetActive(false);
            }
        }
    }
     
IEnumerator Club_unique_id_generated()
    {
        string charsALL = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        myrandomstring = "";
        for (int aa = 0; aa <= 5; aa++)
        {
            int rand = UnityEngine.Random.Range(0, 61);
            myrandomstring = myrandomstring + charsALL[rand];
           
        }
        yield return new WaitForSeconds(0.10f);

        if (myrandomstring.Length == 6)
        {
            PlayerPrefs.SetString("club_unique_id_original", myrandomstring);
            PlayerPrefs.SetString("club_unique_id_admin", myrandomstring);
            PlayerPrefs.SetString("club_unique_id", myrandomstring); 
            DataCollector.instance.set_club_unique_id();                 
            small_loading.SetActive(false);
            creat_join_club_fun();
        }
        else
        {
            small_loading.SetActive(false);
        }
    }
    IEnumerator Club_unique_id_generated_again()
    {
        //////////////////////////////////
        string charsALL = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        myrandomstring = "";
        for (int aa = 0; aa <= 5; aa++)
        {
            int rand = UnityEngine.Random.Range(0, 61);
            myrandomstring = myrandomstring + charsALL[rand];

        }
        yield return new WaitForSeconds(0.10f);

        if (myrandomstring.Length == 6)
        {
            PlayerPrefs.SetString("club_unique_id_agin", myrandomstring);
            StartCoroutine("created_new_club_id");           
        }        
    }
    public void create_club_fun()  //create_club_fun first time
    {
        small_loading_creatbtn.SetActive(true);
        StartCoroutine("creatingclub_new");
    }
    public IEnumerator creatingclub_new()
    {
        yield return new WaitForSeconds(0.1F);    
        creat_join_club.SetActive(false);
        create_club.SetActive(true);
        join_club.SetActive(false);
        small_loading_creatbtn.SetActive(false);
    }
    public void Enternow_fn()
    {
        StartCoroutine("Enternow_fn_cro");
    }
    public IEnumerator Enternow_fn_cro()
    {
        yield return new WaitForSeconds(0.2f);
        Task<DataSnapshot> DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").GetValueAsync();
        yield return new WaitForSeconds(0.5F);
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            DataSnapshot snapshot = DBTask.Result;
            foreach (DataSnapshot childSnapshot in snapshot.Children)
            {
                if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                {
                    PlayerPrefs.SetInt("events_on", 1);
                    string admin_only = childSnapshot.Child("admin_only").Value.ToString();
                    string username = childSnapshot.Child("Username").Value.ToString();
                    string clubid = childSnapshot.Child("club_unique_id").Value.ToString();
                    PlayerPrefs.SetInt("club_avatar", int.Parse(childSnapshot.Child("club_avatar").Value.ToString()));
                    PlayerPrefs.SetString("clubname", childSnapshot.Child("clubname").Value.ToString());
                    PlayerPrefs.SetString("admin_main_key", childSnapshot.Child("admin_main_key").Value.ToString());
                    PlayerPrefs.SetString("admin_only", admin_only);
                    PlayerPrefs.SetString("club_member", "true");
                    PlayerPrefs.SetString("Username", username);
                    Club_Name_Title.text = "CLUB NAME:" + PlayerPrefs.GetString("clubname").ToString();
                    Club_Name_Title2.text = PlayerPrefs.GetString("clubname").ToString();
                    PlayerPrefs.SetInt("Club_Coins", PlayerPrefs.GetInt("Coins"));

                    PlayerPrefs.SetString("club_unique_id", clubid);
                    club_unique_id_txt.text = "CLUB UNIQUE ID:" + clubid.ToString();
                    club_unique_id_txt2.text = clubid.ToString();
                    PlayerPrefs.SetString("friend_joined", "false");
                    avatar_fun(PlayerPrefs.GetInt("club_avatar"));
                }

            }
        }
        create_club_AGAIN.SetActive(false);
        creat_join_club_AGAIN.SetActive(false);
        creat_join_club.SetActive(false);
        join_club.SetActive(false);
        create_club.SetActive(false);
        warning_panel.SetActive(false);
        club_main.SetActive(true);
       // print("aaaaaaaaa +club_main" + 5);
        loading_bg_Club.SetActive(false);
        if (PlayerPrefs.GetInt("total_events") > 0)
        {
            events_alert_go.SetActive(true);
            events_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_events").ToString();
        }
        else
        {
            events_alert_go.SetActive(false);
        }
        if (PlayerPrefs.GetInt("total_notifications") > 0)
        {
            notifi_alert_go.SetActive(true);
            notifi_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_notifications").ToString();
        }
        else
        {
            notifi_alert_go.SetActive(false);
        }
        club_chating.GetComponent<club_chating>().enabled = true;
        club_chating.GetComponent<club_chating>().switching_club();
        club_events.GetComponent<ClubEventsManager>().enabled = true;
        club_events.GetComponent<ClubEventsManager>().activated_now();
        StartCoroutine(club_main_btnz_chating());
       // print("aaaaaaaaa " + 5);
    }
    public void join_club_fun()
    {
        creat_join_club.SetActive(false);
        join_club.SetActive(true);
        create_club.SetActive(false);
        joining_club_letter.text = "ENTER A CLUB UNIQUE ID TO JOIN NEW CLUB".ToString();
    }
    public void clubid_message_updated()
    {
        joining_club_letter.text = "ENTER A CLUB UNIQUE ID TO JOIN NEW CLUB".ToString();
    }
    public void creat_join_club_fun_closed()
    {
        creat_join_club.SetActive(false);
    }
    public void create_club_fun_closed()
    {
        creat_join_club.SetActive(true);
        create_club.SetActive(false);
    }
    public void join_club_fun_closed()
    {
        creat_join_club.SetActive(true);
        join_club.SetActive(false);
    }
    IEnumerator ListenForScriptValueChanged_repeationz()
    {
        yield return new WaitForSeconds(3.0f);
      
        StartCoroutine("small_loading_off");
    }
    public void close_warning_panel()
    {
        warning_panel.SetActive(false);
    }
    public void close_already_join_panel()
    {
        already_join_panel.SetActive(false);
    }

    public void creat_club()   //creating new club 00000
    {
        if (name_write.text.ToString() != "" && name_write.text.Length > 5)
        { 
            unique_club_id = PlayerPrefs.GetString("club_unique_id").ToString();
            unique_club_id = PlayerPrefs.GetString("club_unique_id_original").ToString();
            DataCollector.instance.set_club_unique_id();
            if ((unique_club_id != name_write.text.ToString()) && name_write.text.ToString() != "" && PlayerPrefs.GetString("club_unique_id") != "")
            {
                PlayerPrefs.SetString("club_name", name_write.text.ToString());   //hariscreat
                string clubname = name_write.text.ToString();
                string clubid = unique_club_id.ToString();
                string admin_all = "true".ToString();
                string approved_all = "true".ToString();
                string member_all = "false".ToString();
                string noti_all = "false".ToString();
                string go_on = "true".ToString();
                int club_avatarr = 0;
                PlayerPrefs.SetString("clubname", clubname);
                club_unique_id_txt.text = "CLUB UNIQUE ID:" + PlayerPrefs.GetString("club_unique_id").ToString();
                club_unique_id_txt2.text = PlayerPrefs.GetString("club_unique_id").ToString();

                Club_Name_Title.text = "CLUB NAME:" + PlayerPrefs.GetString("clubname").ToString();
                Club_Name_Title2.text = PlayerPrefs.GetString("clubname").ToString();
                PlayerPrefs.SetInt("club_avatar", 0);
                PlayerPrefs.SetInt("total_events", 0);
                PlayerPrefs.SetInt("total_notifications", 0);
                PlayerPrefs.SetInt("events_on", 1);

                PlayerPrefs.SetString("admin_only", "true");
                PlayerPrefs.SetString("club_member", "true");
                PlayerPrefs.SetString("friend_joined", "false");
                PlayerPrefs.SetString("admin_main_key", PlayerPrefs.GetString("UserId"));
                string adminkey = PlayerPrefs.GetString("UserId");
                PlayerPrefs.SetInt("club_Counter", PlayerPrefs.GetInt("club_Counter") + 1);
                PlayerPrefs.SetInt("Club_Coins", PlayerPrefs.GetInt("Coins"));
                loading_bg_Club.SetActive(false);

                creat_join_club.SetActive(false);      
                create_club_AGAIN.SetActive(false);
                creat_join_club_AGAIN.SetActive(false);               
                join_club.SetActive(false);
                create_club.SetActive(false);
                warning_panel.SetActive(false);
                club_main.SetActive(true);
                print("aaaaaaaaa +club_main" + 4);
                avatar_fun_just_show(club_avatarr);
                PlayerPrefs.SetString("club_unique_id_original", PlayerPrefs.GetString("club_unique_id"));
                club_unique_id_txt.text = "CLUB UNIQUE ID:" + PlayerPrefs.GetString("club_unique_id").ToString();
                club_unique_id_txt2.text = PlayerPrefs.GetString("club_unique_id").ToString();

                Club_Name_Title.text = "CLUB NAME:" + PlayerPrefs.GetString("clubname").ToString();
                Club_Name_Title2.text = PlayerPrefs.GetString("clubname").ToString();
                database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(PlayerPrefs.GetString("club_unique_id")).Child("go_on").SetValueAsync("true").ContinueWith(task =>
                {
                    if (task.IsCanceled || task.IsFaulted)
                    {
                        // If there are errors, handle them
                        // Debug.LogWarning("Failed to save username to the database");
                    }
                    else if (task.IsCompleted)
                    {

                        // Username saved to the database
                        //  Debug.Log("Date Data saved to the database");
                    }
                });
                database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin_all").SetValueAsync("true").ContinueWith(task =>
                {
                    if (task.IsCanceled || task.IsFaulted)
                    {
                        // If there are errors, handle them
                        // Debug.LogWarning("Failed to save username to the database");
                    }
                    else if (task.IsCompleted)
                    {

                        // Username saved to the database
                        //  Debug.Log("Date Data saved to the database");
                    }
                });
                total_admin_members_myself(clubid, clubname, admin_all, approved_all, member_all, noti_all, go_on, club_avatarr, adminkey);
                DataCollector.instance.SetValues();
                save_new_values();
                
                club_chating.GetComponent<club_chating>().enabled = true;
                club_chating.GetComponent<club_chating>().switching_club();
                club_events.GetComponent<ClubEventsManager>().enabled = true;
                club_events.GetComponent<ClubEventsManager>().activated_now();
                StartCoroutine(club_main_btnz_chating());
                print("aaaaaaaaa " + 4);
            }
            
        }
        else
        {
            created_club_letter.text = "PLEASE ENTER NAME OF MINIMUM 6 LETTERS".ToString();
        }
    }
    public IEnumerator checking_club_available_for_newid()
    {
        yield return new WaitForSeconds(0.1f);
        PlayerPrefs.SetInt("club_avatar", 0);
        PlayerPrefs.SetInt("total_events", 0);
        PlayerPrefs.SetInt("total_notifications", 0);
        PlayerPrefs.SetInt("events_on", 1);

        PlayerPrefs.SetString("admin_only", "true");
        PlayerPrefs.SetString("club_member", "true");
        PlayerPrefs.SetString("friend_joined", "false");
        PlayerPrefs.SetString("admin_main_key", PlayerPrefs.GetString("UserId"));

        PlayerPrefs.SetInt("club_Counter", PlayerPrefs.GetInt("club_Counter") + 1);
        PlayerPrefs.SetInt("Club_Coins", PlayerPrefs.GetInt("Coins"));
        loading_bg_Club.SetActive(false);

        create_club_AGAIN.SetActive(false);
        creat_join_club_AGAIN.SetActive(false);
        creat_join_club.SetActive(false);
        join_club.SetActive(false);
        create_club.SetActive(false);
        warning_panel.SetActive(false);
        club_main.SetActive(true);
        print("aaaaaaaaa +club_main" + 6);

        club_unique_id_txt.text = "CLUB UNIQUE ID:" + PlayerPrefs.GetString("club_unique_id").ToString();
        club_unique_id_txt2.text = PlayerPrefs.GetString("club_unique_id").ToString();

        Club_Name_Title.text = "CLUB NAME:" + PlayerPrefs.GetString("clubname").ToString();
        Club_Name_Title2.text = PlayerPrefs.GetString("clubname").ToString();
        DataCollector.instance.SetValues();
        save_new_values();
        StartCoroutine(club_main_btnz_chating());
        print("aaaaaaaaa " + 6);
    }   
    public void create_new_club_fn_closed()
    {
        create_new_club.SetActive(false);
    }
    public string admin_newid;
    public void close_leaderboard_clubn_friends()
    {
        leaderboard_clubn_friends.SetActive(false);

    }
    public void close_leaderboard_clubnMember()
    {
        leaderboard_clubnMember.SetActive(false);
    }
    public void Admin_want_delete(string memberkey) {///
        leaderboard_clubn_friends.SetActive(false);
        leaderboard_clubnMember.SetActive(true);
        admin_newid = memberkey;
        StartCoroutine("shownmember_panelOf_that_club");
    }
    IEnumerator shownmember_panelOf_that_club()
    {
        yield return new WaitForSeconds(0.5f);
        Task<DataSnapshot> DBTask = database_club.Child("clubs").Child(admin_newid).Child("member").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);

        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            serial_numclub = 1;
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {

                //if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                //{
                string username = childSnapshot.Child("Username").Value.ToString();
                string clubidz = childSnapshot.Key.ToString();
                // int ticketCountz = int.Parse(childSnapshot.Child("Coins").Value.ToString());
                GameObject scoreboardElement = Instantiate(scoreElement_add_member, scoreboardContent_add_member);
                scoreboardElement.transform.GetComponent<ScoreElement_add_club_members>().NewScoreElement(serial_numclub, username, clubidz);
                //scoreboardElement.transform.GetComponent<ScoreElement_add_club_members>().admin_membership_transfer();
                serial_numclub = serial_numclub + 1;
                //}

            }
        }
    }
    public void deletevalue_admin_reject()
    {
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").Child(PlayerPrefs.GetString("UserId")).RemoveValueAsync();
    }
    public void convert_member_into_admin(string member_key)
    {
        creat_join_club.SetActive(false);
        join_club.SetActive(false);
        create_club.SetActive(false);
        warning_panel.SetActive(false);
        club_main.SetActive(false);
        club_unique_id_txt.text = "CLUB UNIQUE ID:" + PlayerPrefs.GetString("club_unique_id").ToString();
        club_unique_id_txt2.text = PlayerPrefs.GetString("club_unique_id").ToString();
        //PlayerPrefs.SetString("clubname", name_write.text.ToString());
        Club_Name_Title.text = "CLUB NAME:" + PlayerPrefs.GetString("clubname").ToString();
        Club_Name_Title2.text = PlayerPrefs.GetString("clubname").ToString();
        PlayerPrefs.SetString("admin_only", "true");
        PlayerPrefs.SetString("club_member", "true");
        PlayerPrefs.SetString("friend_joined", "false");
        PlayerPrefs.SetString("admin_main_key", member_key);
        PlayerPrefs.SetInt("events_on", 1);
        save_new_values();
        delete_admin_oldkey();
    }
    public void delete_admin_oldkey()
    {
        creat_join_club.SetActive(false);
        join_club.SetActive(false);
        leaderboard_clubnMember.SetActive(false);
        leaderboard_clubn_friends.SetActive(false);
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").Child(PlayerPrefs.GetString("UserId")).RemoveValueAsync();
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("member").Child(PlayerPrefs.GetString("admin_main_key")).RemoveValueAsync();
    }
    public void join_club_funz_FROMSCOREELEMENT(string clubidz)   //joining club
    {
        PlayerPrefs.SetString("club_unique_id_temp", clubidz);
        StartCoroutine(checking_club_available());
    }
    public string club_unique_id_temp, admin_main_key_temp, clubname_temp, admin_only_temp, club_member_temp, friend_joined_temp, approval_need_temp;
    public int avatar_num_temp, events_on_temp;
    public void join_club_funz()   //joining club first time 111111111
    {
        if (join_name_write.text.ToString() != "" && join_name_write.text.Length == 6)
        {          
            unique_club_id = join_name_write.text.ToString(); /// ENTER THE CLUB UNIQUE ID
            PlayerPrefs.SetString("club_unique_id_temp", unique_club_id);
            StartCoroutine(checking_club_available());
            joining_club_letter.text = "".ToString();
        }
        else
        {
            joining_club_letter.text = "PLEASE ENTER UNIQUE KEY OF 6 LETTERS".ToString();
        }
    }
    public bool club_exist_already = false;
    public bool onetime_keygetnext = false;
    public int approved_all_count = 0;
    public string go_on_TEMP, approved_all__TEMP, admin_all_TEMP, clubid_TEMP, clubname__TEMP, member_all_TEMP, noti_all__TEMP, username_TEMP;
    public int avatar_num_TEMP;
    public IEnumerator checking_club_available()   //for joining purpose
    {        
        int avatar_num =0;
        onetime_keygetnext = false;
        yield return new WaitForSeconds(0.1F);
        Task<DataSnapshot> DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("admin").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {

            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            foreach (DataSnapshot childSnapshot in snapshot.Children)
            {
                if (childSnapshot.Child("club_unique_id").Exists)
                {
                    if (PlayerPrefs.GetString("club_unique_id_temp") == childSnapshot.Child("club_unique_id").Value.ToString())
                    {
                        avatar_num = int.Parse(childSnapshot.Child("club_avatar").Value.ToString());
                        clubname_temp = childSnapshot.Child("clubname").Value.ToString();
                        avatar_num_temp = avatar_num;
                        admin_main_key_temp = childSnapshot.Key.ToString();
                       
                        onetime_keygetnext = true;
                    }
                }
            }
        }
        if (onetime_keygetnext == true)
        {
            
            bool check_approved_all_bool = false;
            bool check_go_on_bool = false;
            int check_approved_all_count = 0;
            DBTask = database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").GetValueAsync();
            yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
            if (DBTask.Exception != null)
            {
                Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
            }
            else
            {
                //Data has been retrieved
                DataSnapshot snapshot = DBTask.Result;
                //Loop through every users UID
                foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                {
                    if (childSnapshot.Child("approved_all").Exists)
                    {                     
                        if (childSnapshot.Child("approved_all").Value.ToString() == "true")
                        {
                            check_approved_all_count = check_approved_all_count + 1;
                               check_approved_all_bool = true;
                        }
                        if (childSnapshot.Child("go_on").Value.ToString() == "true")
                        {
                            check_go_on_bool = true;
                        }
                    } 
                }
            }
            if (check_approved_all_bool == false && check_approved_all_count==0)
            {
                go_on_TEMP = "true".ToString();
            }
            else if (check_approved_all_bool == true && check_approved_all_count >= 1)
            {
                go_on_TEMP = "false".ToString();
            }
            if (check_go_on_bool == true)
            {
                go_on_TEMP = "false".ToString();
            }
            approval_need_temp = "yes";
            string admin_all = "false";
            string username = PlayerPrefs.GetString("Username").ToString();
            string clubid_original = PlayerPrefs.GetString("club_unique_id").ToString();
            string clubidadmin_id = PlayerPrefs.GetString("club_unique_id_temp").ToString();
            string approved_all = "false".ToString();
            string member_all = "false".ToString();
            string noti_all = "true".ToString();
        
            string userid = PlayerPrefs.GetString("UserId").ToString();
            total_admin_members_myself_joining_request(clubidadmin_id, clubid_original, clubname_temp, username, admin_all, approved_all, member_all, noti_all, go_on_TEMP, avatar_num, userid, admin_main_key_temp);//issuessssssssssssssssss
            leaderboard_clubz.SetActive(false);
            leaderboard_clubnMember.SetActive(false);
            leaderboard_clubn_friends.SetActive(false);
            friend_joined_temp = "true";
            admin_only_temp = "false";
            club_member_temp = "true";
            creat_join_club.SetActive(false);
            warning_panel.SetActive(false);
            join_club.SetActive(false);
            club_main.SetActive(false);
            events_on_temp = 0;
            creat_join_club_AGAIN.SetActive(false);
            create_club_AGAIN.SetActive(false);
            joining_notification_sent_panel.SetActive(true);
            PlayerPrefs.SetInt("total_notifications", PlayerPrefs.GetInt("total_notifications") + 1);
            StartCoroutine(notification_Sent());
        }
        else if (onetime_keygetnext == false)
        {
            joining_club_letter.text = "PLEASE ENTER THE RIGHT CLUB UNIQUE ID OF 6 LETTERS".ToString();
        }
    }
    //(string clubidzz, string clubnamee, string go_on, int club_avatarr)
    public void joining_vales_gain(string clubidzz, string clubnamee, string go_on, int club_avatarr,string member_all,string username,string admin_all)
    {///(clubid_TEMP, clubname__TEMP, go_on_TEMP, avatar_num_TEMP, member_all_TEMP, username_TEMP, admin_all_TEMP);
        PlayerPrefs.SetString("clubname", clubnamee);
        PlayerPrefs.SetString("club_unique_id", clubidzz);
        PlayerPrefs.SetString("club_unique_id_original", clubidzz);
        PlayerPrefs.SetString("go_on", "true");
        PlayerPrefs.SetString("club_unique_id_admin", clubidzz);

        Club_Name_Title.text = "CLUB NAME:" + clubnamee.ToString();
        Club_Name_Title2.text = clubnamee.ToString();
        club_unique_id_txt.text = "CLUB UNIQUE ID:" + clubidzz.ToString();
        club_unique_id_txt2.text = clubidzz.ToString();
        PlayerPrefs.SetInt("club_avatar", club_avatarr);
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(clubidzz).Child("go_on").SetValueAsync("true").ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("club_unique_id").SetValueAsync(clubidzz).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("club_avatar").SetValueAsync(club_avatarr).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubname").SetValueAsync(clubnamee).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("go_on").SetValueAsync("true").ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });
        avatar_fun_just_show(club_avatarr);
       // StartCoroutine("checkevents");
    }
    public IEnumerator notification_Sent()
    {
        yield return new WaitForSeconds(1);      
              
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("notifications").Child(PlayerPrefs.GetString("UserId")).Child("club_avatar").SetValueAsync(avatar_num_temp).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("notifications").Child(PlayerPrefs.GetString("UserId")).Child("club_unique_id_temp").SetValueAsync(PlayerPrefs.GetString("club_unique_id_temp")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("notifications").Child(PlayerPrefs.GetString("UserId")).Child("approval_need").SetValueAsync(approval_need_temp).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("notifications").Child(PlayerPrefs.GetString("UserId")).Child("Username").SetValueAsync(PlayerPrefs.GetString("Username")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("notifications").Child(PlayerPrefs.GetString("UserId")).Child("clubname").SetValueAsync(clubname_temp).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("notifications").Child(PlayerPrefs.GetString("UserId")).Child("Coins").SetValueAsync(PlayerPrefs.GetInt("Coins")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("notifications").Child(PlayerPrefs.GetString("UserId")).Child("club_member").SetValueAsync(club_member_temp).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("notifications").Child(PlayerPrefs.GetString("UserId")).Child("adminkey").SetValueAsync(admin_main_key_temp).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
      
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("notifications").Child(PlayerPrefs.GetString("UserId")).Child("club_unique_id").SetValueAsync(PlayerPrefs.GetString("club_unique_id_temp")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("notifications").Child(PlayerPrefs.GetString("UserId")).Child("club_unique_id_original").SetValueAsync(PlayerPrefs.GetString("club_unique_id")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("notifications").Child(PlayerPrefs.GetString("UserId")).Child("admin_only").SetValueAsync(admin_only_temp).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_temp")).Child("notifications").Child("total_notifications").Child(PlayerPrefs.GetString("admin_main_key")).Child("total_notificationsz").SetValueAsync(PlayerPrefs.GetInt("total_notifications")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        if (PlayerPrefs.GetInt("total_notifications") > 0)
        {
            notifi_alert_go.SetActive(true);
            notifi_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_notifications").ToString();
        }
        else
        {
            notifi_alert_go.SetActive(false);
        }
    }
    public void joining_notification_sent_panel_closed()
    {
        joining_notification_sent_panel.SetActive(false);
    }
    public void leaderboard_notification()
    {
        StartCoroutine("notification_all");
    }
    public IEnumerator notification_all() ///5555
    {   
        foreach (Transform child in scoreboardContent_noti.transform)
        {
            Destroy(child.gameObject);
        }
        serial_numclub = 1;
        yield return new WaitForSeconds(0.50F);
        Task<DataSnapshot> DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("notifications").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);

        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;

            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {               
                if (childSnapshot.Child("Username").Exists)
                {
                   
                    string username = childSnapshot.Child("Username").Value.ToString();
                    string clubname = childSnapshot.Child("clubname").Value.ToString();
                    string admin_only = childSnapshot.Child("admin_only").Value.ToString();
                    string client_userid = childSnapshot.Key.ToString();
                    string clubidz = childSnapshot.Child("club_unique_id_temp").Value.ToString();
                    string clubidz_ORG = childSnapshot.Child("club_unique_id_original").Value.ToString();
                    string adminkey = childSnapshot.Child("adminkey").Value.ToString();
                    int clubavatar= int.Parse(childSnapshot.Child("club_avatar").Value.ToString());
                    int coins = int.Parse(childSnapshot.Child("Coins").Value.ToString());
                    GameObject scoreboardElement = Instantiate(scoreElement_noti, scoreboardContent_noti);                   
                    scoreboardElement.transform.GetComponent<ScoreElementClub_noti>().NewScoreElement(serial_numclub, clubname, username, clubidz, client_userid, coins, clubidz_ORG, clubavatar, adminkey);
                    if (adminkey == PlayerPrefs.GetString("UserId"))
                    {                       
                        scoreboardElement.transform.GetComponent<ScoreElementClub_noti>().action_for_admin();
                    }
                    serial_numclub = serial_numclub + 1;
                }
            }
            PlayerPrefs.SetInt("total_notifications", serial_numclub-1);
            yield return new WaitForSeconds(0.2f);           
            if (PlayerPrefs.GetInt("total_notifications") > 0)
            {
                notifi_alert_go.SetActive(true);
                notifi_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_notifications").ToString();
            }
            else
            {
                notifi_alert_go.SetActive(false);
            }
        }       
    }  
    public void Admin_NOTIFY_delete(string uniqueid, string userid_notify, string username, int Coins ,string clubidz_ORGG)
    {      
        PlayerPrefs.SetInt("total_notifications", PlayerPrefs.GetInt("total_notifications") - 1);
        database_club.Child("clubs").Child(uniqueid).Child("notifications").Child("total_notifications").Child(PlayerPrefs.GetString("admin_main_key")).Child("total_notificationsz").SetValueAsync(PlayerPrefs.GetInt("total_notifications")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(uniqueid).Child("notifications").Child(userid_notify).RemoveValueAsync();
        leaderboard_notification();
    }
    //Admin_NOTIFY_accept(Notify_uniqueid, Notify_clubname, Notify_userid, Notify_username,  Notify_coins, clubidz_ORGG, clubnum_noti);
    public void Admin_NOTIFY_accept(string uniqueid_notify, string clubname_noti, string userid_notify, string username, int Coins, string clubidz_ORGG,int avatarr,string admin_main_key_noti)//////bugssssssssssss
    {
        bool admin_only_notify = false;
        bool club_member_notify = true;

        unique_club_id = uniqueid_notify; /// ENTER THE CLUB UNIQUE ID
        PlayerPrefs.SetString("club_unique_id_temp", unique_club_id);
          
        string admin_all = "false".ToString();
        string approved_all = "true".ToString();
        string member_all = "true".ToString();
        string noti_all = "false".ToString();
        string go_on = "false".ToString();
        //clubidadmin_id, clubid_original
        //         clubidadmin_id, clubid_original, clubname_temp, username, admin_all, approved_all, member_all, noti_all, go_on, avatar_num, userid, admin_main_key_temp);
        total_admin_members_myself_joining_requestnew(uniqueid_notify, clubidz_ORGG, clubname_noti, username, admin_all, approved_all, member_all, noti_all, go_on, avatarr, userid_notify, admin_main_key_noti); //isssues here
        
        database_club.Child("clubs").Child(uniqueid_notify).Child("member").Child(userid_notify).Child("club_unique_id_original").SetValueAsync(clubidz_ORGG).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        
        database_club.Child("clubs").Child(uniqueid_notify).Child("member").Child(userid_notify).Child("club_unique_id_admin").SetValueAsync(PlayerPrefs.GetString("club_unique_id")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(uniqueid_notify).Child("member").Child(userid_notify).Child("admin_only").SetValueAsync(admin_only_notify).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(uniqueid_notify).Child("member").Child(userid_notify).Child("Username").SetValueAsync(username).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(uniqueid_notify).Child("member").Child(userid_notify).Child("club_member").SetValueAsync(club_member_notify).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });


        database_club.Child("clubs").Child(uniqueid_notify).Child("member").Child(userid_notify).Child("Coins").SetValueAsync(Coins).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });

        database_club.Child("clubs").Child(uniqueid_notify).Child("member").Child(userid_notify).Child("clubname").SetValueAsync(clubname_noti).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(uniqueid_notify).Child("member").Child(userid_notify).Child("club_avatar").SetValueAsync(avatarr).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(uniqueid_notify).Child("member").Child(userid_notify).Child("admin_main_key").SetValueAsync(admin_main_key_noti).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(uniqueid_notify).Child("member").Child(userid_notify).Child("club_unique_id").SetValueAsync(PlayerPrefs.GetString("club_unique_id")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });     
        /*
        ////number of clubs added
        database_club.Child("users").Child(userid_notify).Child("club_Counter").SetValueAsync(PlayerPrefs.GetInt("club_Counter")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //Debug.Log("Username saved to the database");
            }
        });
        */
        /*
        database_club.Child("users").Child(userid_notify).Child("club_unique_id").SetValueAsync(PlayerPrefs.GetString("club_unique_id")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //Debug.Log("Username saved to the database");
            }
        });
        */
        Admin_NOTIFY_delete(uniqueid_notify, userid_notify, username, Coins, clubidz_ORGG);
    }   

    public int total_admin_counts = 0;
   
    IEnumerator club_btn_on()
    {
        yield return new WaitForSeconds(0.50F);
        small_loading.SetActive(false);
        clubbtn.SetActive(true);      
    }
    public IEnumerator checking_clubscore() ///addding clUb players score
    {
        yield return new WaitForSeconds(1);
        Task<DataSnapshot> DBTask = database_club.Child(PlayerPrefs.GetString("club_unique_id")).OrderByChild("Coins").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            //Destroy any existing scoreboard elements
            foreach (Transform child in scoreboardContent.transform)
            {
                Destroy(child.gameObject);
            }
            //serial_num = 1;
            int ticketCountz = 0;
            PlayerPrefs.SetInt("Club_Coins_check", 0);
            PlayerPrefs.SetInt("Club_Coins", 0);
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children) //foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                ticketCountz = int.Parse(childSnapshot.Child("Coins").Value.ToString());
                PlayerPrefs.SetInt("Club_Coins_check", PlayerPrefs.GetInt("Club_Coins_check") + ticketCountz);
            }
            PlayerPrefs.SetInt("Club_Coins", PlayerPrefs.GetInt("Club_Coins_check"));
            yield return new WaitForSeconds(1.0f);
            StartCoroutine(Club_Coins_saved());
            loading_bg_Club.SetActive(false);
        }
    }
    private IEnumerator Club_Coins_saved()
    {
        yield return new WaitForSeconds(1.0f);
        database_club.Child("Total_Clubs").Child(PlayerPrefs.GetString("admin_main_key")).Child("Club_Coins").SetValueAsync(PlayerPrefs.GetInt("Club_Coins")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //Debug.Log("Username saved to the database");
            }
        });
    }
    public void loadfrom_instantiatedobj()
    {
        StartCoroutine("LoadScoreboardData_joiningclubs");
    }
    public void loadfrom_instantiatedobj_deleted(string uniqueid)
    {
        //database_club = FirebaseDatabase.DefaultInstance.RootReference.Child("clubs").Child(uniqueid).Child("member").Child(PlayerPrefs.GetString("UserId"));
        //database_club.RemoveValueAsync();
        //database_club.SetValueAsync(null);
        database_club.Child("clubs").Child(uniqueid).Child("member").Child(PlayerPrefs.GetString("UserId")).SetValueAsync(null);
    }
    public int serial_numclub = 1;
    public int serial_numclub_CHECK = 0;
    

    //////////////////////////////clubnamee, clubidzz, usernamee, client_useridd, adminkeyy, club_avatarr, admin_onlyy);
    public void ownershipChanged(string clubnamee, string clubidzz, string usernamee, string client_useridd, string adminkeyy, int club_avatarr, string admin_onlyy)
    {
        PlayerPrefs.SetString("clubname", clubnamee);
        PlayerPrefs.SetString("club_unique_id", clubidzz);
        PlayerPrefs.SetString("Username", usernamee);
        //PlayerPrefs.SetString("club_unique_id", client_useridd);
        PlayerPrefs.SetString("admin_main_key", adminkeyy);
        PlayerPrefs.SetInt("club_avatar", club_avatarr);
        PlayerPrefs.SetString("admin_only", admin_onlyy);
        Club_Name_Title.text = "CLUB NAME:" + PlayerPrefs.GetString("clubname").ToString();
        Club_Name_Title2.text = PlayerPrefs.GetString("clubname").ToString();
        avatarupdatedd(PlayerPrefs.GetInt("club_avatar"));
       // club_leaderboard_already_joined();

    }
   
    public void avatarupdatedd(int aaa)
    {
        for (int ii = 0; ii <= 8; ii++)
        {
            avatar_icon_btn.transform.GetChild(ii).gameObject.SetActive(false); ///avatar panel open all avatrsa
        }
        avatar_icon_btn.transform.GetChild(aaa).gameObject.SetActive(true);
       // print("clubnameclubname   ggg2     " + aaa);
       
    } 
    private IEnumerator clubnamed()
    {
        yield return new WaitForSeconds(1.0f);
        var task = database_club.Child(PlayerPrefs.GetString("club_unique_id")).Child(PlayerPrefs.GetString("admin_main_key")).Child("clubname").GetValueAsync();

        yield return new WaitForSeconds(1.0f);
        yield return new WaitUntil(predicate: () => task.IsCompleted);
        {
            if (task.IsFaulted)
            {
                Debug.Log("faulted");
            }
            else if (task.IsCompleted)
            {
                DataSnapshot codeUsedSnapshot = task.Result;
                Club_Name_Title.text = "CLUB NAME:" + codeUsedSnapshot.Value.ToString();
                Club_Name_Title2.text = codeUsedSnapshot.Value.ToString();
                PlayerPrefs.SetString("clubname", codeUsedSnapshot.Value.ToString());
            }
        } 
    }
    private IEnumerator clubnamedz()
    {
        yield return new WaitForSeconds(1.0f);
        var task = database_club.Child(PlayerPrefs.GetString("club_unique_id")).Child(PlayerPrefs.GetString("admin_main_key")).Child("clubname").GetValueAsync();

        yield return new WaitForSeconds(1.0f);
        yield return new WaitUntil(predicate: () => task.IsCompleted);
        {
            if (task.IsFaulted)
            {
                Debug.Log("faulted");
            }
            else if (task.IsCompleted)
            {
                DataSnapshot codeUsedSnapshot = task.Result;
                // Debug.Log("clubname check "+codeUsedSnapshot.Value.ToString());
                Club_Name_Title.text = "CLUB NAME:" + codeUsedSnapshot.Value.ToString();
                Club_Name_Title2.text = codeUsedSnapshot.Value.ToString();
                PlayerPrefs.GetString("clubname", codeUsedSnapshot.Value.ToString());
                loading_bg_Club.SetActive(false);
            }
        }
    }
    public bool club_avat_check;
    List<string> key_saved = new List<string>();
    public int key_count = 0;
    public IEnumerator avatr_updated()
    {
        key_saved.Clear();
        int key_count = 0;
        club_avat_check = false;
        Task<DataSnapshot> DBTask = database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            
                //Loop through every users UID
                foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                {
                    if (childSnapshot.Child("clubs").Exists)
                    {
                    club_avat_check = true;
                    }
                }
        }
        if (club_avat_check == true)
        {

            DBTask = database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").GetValueAsync();
            yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
            if (DBTask.Exception != null)
            {
                Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
            }
            else
            {
                //Data has been retrieved
                DataSnapshot snapshot = DBTask.Result;
                //Loop through every users UID
                foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                {
                    serial_numclub_CHECK = serial_numclub_CHECK + 1;
                }
            }
        }
        onetime_keyget = false;
        yield return new WaitForSeconds(0.10F);
        DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;

            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Child("admin_only").Exists)
                {
                    string usernamed = childSnapshot.Child("admin_only").Value.ToString();

                    if (usernamed == "true" && onetime_keyget == false)
                    {                        
                        onetime_keyget = true;
                        PlayerPrefs.SetString("admin_main_key", childSnapshot.Key.ToString()); //666666
                        //if (PlayerPrefs.GetString("UserId") == childSnapshot.Key)
                        //{
                        //    PlayerPrefs.SetString("admin_main_key", childSnapshot.Key.ToString());
                       // }
                        key_saved.Add(childSnapshot.Key);                       
                        key_count = key_count + 1;
                    }
                }
            }
        }
        
        for (int aa=0;aa< key_saved.Count;aa++)
        {
            //print("keysaveddddddddddddddddddd double in " + key_saved[aa]);
            database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").Child(key_saved[aa]).Child("club_avatar").SetValueAsync(PlayerPrefs.GetInt("club_avatar")).ContinueWith(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    // If there are errors, handle them
                    // Debug.LogWarning("Failed to save username to the database");
                }
                else if (task.IsCompleted)
                {

                    // Username saved to the database
                    // Debug.Log("Username saved to the database");
                }
            });
        }
        
        //print("club id + " + PlayerPrefs.GetString("club_unique_id") + " club_avatar " + PlayerPrefs.GetInt("club_avatar") + " ADMINMAIN KEY "+ PlayerPrefs.GetString("admin_main_key"));
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").Child(PlayerPrefs.GetString("admin_main_key")).Child("club_avatar").SetValueAsync(PlayerPrefs.GetInt("club_avatar")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
       
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(PlayerPrefs.GetString("club_unique_id")).Child("club_avatar").SetValueAsync(PlayerPrefs.GetInt("club_avatar")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });      
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("club_avatar").SetValueAsync(PlayerPrefs.GetInt("club_avatar")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        key_saved.Clear();
    }
    int club_unique_id_check = 0;
   
    public void save_new_values() // NNNNN
    {     
       
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_original")).Child("notifications").Child("total_notifications").Child(PlayerPrefs.GetString("admin_main_key")).Child("total_notificationsz").SetValueAsync(PlayerPrefs.GetInt("total_notifications")).ContinueWith(task =>       
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
       

        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_original")).Child("admin").Child(PlayerPrefs.GetString("UserId")).Child("admin_only").SetValueAsync(PlayerPrefs.GetString("admin_only")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        
              database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_original")).Child("admin").Child(PlayerPrefs.GetString("UserId")).Child("club_unique_id").SetValueAsync(PlayerPrefs.GetString("club_unique_id_admin")).ContinueWith(task =>
              {
                  if (task.IsCanceled || task.IsFaulted)
                  {
                      // If there are errors, handle them
                      // Debug.LogWarning("Failed to save username to the database");
                  }
                  else if (task.IsCompleted)
                  {

                      // Username saved to the database
                      // Debug.Log("Username saved to the database");
                  }
              });
       
        
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_original")).Child("admin").Child(PlayerPrefs.GetString("UserId")).Child("club_unique_id_original").SetValueAsync(PlayerPrefs.GetString("club_unique_id_original")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
     
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_original")).Child("admin").Child(PlayerPrefs.GetString("UserId")).Child("UserID").SetValueAsync(PlayerPrefs.GetString("UserId")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_original")).Child("admin").Child(PlayerPrefs.GetString("UserId")).Child("club_member").SetValueAsync(PlayerPrefs.GetString("club_member")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_original")).Child("admin").Child(PlayerPrefs.GetString("UserId")).Child("Username").SetValueAsync(PlayerPrefs.GetString("Username")).ContinueWith(task =>
                {
                    if (task.IsCanceled || task.IsFaulted)
                    {
                        // If there are errors, handle them
                        // Debug.LogWarning("Failed to save username to the database");
                    }
                    else if (task.IsCompleted)
                    {

                        // Username saved to the database
                        // Debug.Log("Username saved to the database");
                    }
                });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_original")).Child("admin").Child(PlayerPrefs.GetString("UserId")).Child("clubname").SetValueAsync(PlayerPrefs.GetString("clubname")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                    // If there are errors, handle them
                    // Debug.LogWarning("Failed to save username to the database");
                }
            else if (task.IsCompleted)
            {

                    // Username saved to the database
                    // Debug.Log("Username saved to the database");
                }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_original")).Child("admin").Child(PlayerPrefs.GetString("UserId")).Child("Coins").SetValueAsync(PlayerPrefs.GetInt("Coins")).ContinueWith(task =>
                {
                    if (task.IsCanceled || task.IsFaulted)
                    {
                        // If there are errors, handle them
                        // Debug.LogWarning("Failed to save username to the database");
                    }
                    else if (task.IsCompleted)
                    {

                        // Username saved to the database
                        // Debug.Log("Username saved to the database");
                    }
                });
        
           
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_original")).Child("admin").Child(PlayerPrefs.GetString("UserId")).Child("club_unique_id_admin").SetValueAsync(PlayerPrefs.GetString("club_unique_id_admin")).ContinueWith(task =>//PlayerPrefs.GetInt("club_counter")
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                        // If there are errors, handle them
                        // Debug.LogWarning("Failed to save username to the database");
                    }
            else if (task.IsCompleted)
            {

                        // Username saved to the database
                        // Debug.Log("Username saved to the database");
                    }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_original")).Child("admin").Child(PlayerPrefs.GetString("UserId")).Child("admin_main_key").SetValueAsync(PlayerPrefs.GetString("admin_main_key")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id_original")).Child("admin").Child(PlayerPrefs.GetString("UserId")).Child("club_avatar").SetValueAsync(PlayerPrefs.GetInt("club_avatar")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(PlayerPrefs.GetString("club_unique_id")).Child("club_avatar").SetValueAsync(PlayerPrefs.GetInt("club_avatar")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                //  Debug.Log("Date Data saved to the database");
            }
        });

        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubname").SetValueAsync(PlayerPrefs.GetString("clubname")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("club_unique_id").SetValueAsync(PlayerPrefs.GetString("club_unique_id_admin")).ContinueWith(task =>//PlayerPrefs.GetInt("club_counter")
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("club_Counter").SetValueAsync(PlayerPrefs.GetInt("club_Counter")).ContinueWith(task =>//PlayerPrefs.GetInt("club_counter")
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        ////save in user///


        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("admin_only").SetValueAsync(PlayerPrefs.GetString("admin_only")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });

        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("admin_main_key").SetValueAsync(PlayerPrefs.GetString("admin_main_key")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("club_member").SetValueAsync(PlayerPrefs.GetString("club_member")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("Username").SetValueAsync(PlayerPrefs.GetString("Username")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });
        database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("Coins").SetValueAsync(PlayerPrefs.GetInt("Coins")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                // Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                // Debug.Log("Username saved to the database");
            }
        });

      

        if (PlayerPrefs.GetInt("total_events") > 0)
        {
            events_alert_go.SetActive(true);
            events_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_events").ToString();
        }
        else
        {
            events_alert_go.SetActive(false);
        }
        if (PlayerPrefs.GetInt("total_notifications") > 0)
        {
            notifi_alert_go.SetActive(true);
            notifi_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_notifications").ToString();
        }
        else
        {
            notifi_alert_go.SetActive(false);
        }
   
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").ValueChanged += HandleuserdataValueChanged_clubs_events;  //haris       
        if (onebool_ == false)
        {
            StartCoroutine("Total_Joined_Clubs_lderboard_delay2");//2222
            onebool_ = true;
        }
        DataCollector.instance.set_club_unique_id();

    }
    private void HandleuserdataValueChanged_clubs_events(object sender, ValueChangedEventArgs args)
    {
        if (onetime_call == false)
        {
            onetime_call = true;
            if (args.DatabaseError != null)
            {
                Debug.Log("Failed to listen for script: " + args.DatabaseError.Message);
                return;
            }
            DataSnapshot snapshot = args.Snapshot;
            if (snapshot != null && snapshot.Exists)
            {
                foreach (DataSnapshot topSnapshot in snapshot.Children)
                {
                    if (PlayerPrefs.GetString("UserId") == topSnapshot.Key)
                    {
                        DataSnapshot ScriptIsnapma = topSnapshot.Child("events_message");
                        PlayerPrefs.SetString("events_message", ScriptIsnapma != null && ScriptIsnapma.Value != null ? ScriptIsnapma.Value.ToString() : (PlayerPrefs.GetString("events_message")).ToString());
                    }
                }
            }
            if (PlayerPrefs.GetInt("total_events") > 0)
            {
                events_alert_go.SetActive(true);
                events_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_events").ToString();
            }
            else
            {
                events_alert_go.SetActive(false);
            }
           // print("HARRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRRR");
        }
    }   

    public IEnumerator small_loading_off()
    {
        yield return new WaitForSeconds(0.1f);
        Club_Name_Title.text = "CLUB NAME:" + PlayerPrefs.GetString("clubname").ToString();
        Club_Name_Title2.text = PlayerPrefs.GetString("clubname").ToString();
        club_unique_id_txt.text = "CLUB UNIQUE ID:" + PlayerPrefs.GetString("club_unique_id").ToString();
        club_unique_id_txt2.text = PlayerPrefs.GetString("club_unique_id").ToString();
        loading_bg_Club.SetActive(false);
        StartCoroutine("club_btn_on");
        
    }    
    IEnumerator club_main_btnz_chating()
    {
        for(int aa = 0; aa <= 3; aa++)
        {
            yield return new WaitForSeconds(0f);
        }
      
        club_main_btnz(3);
    }
    public void club_main_btnz(int zz)
    {
        for (int aa = 0; aa <= 4; aa++)
        {
            club_main_panels[aa].SetActive(false);
            club_highlightedbtn.transform.GetChild(aa).gameObject.SetActive(false);
            if (aa <= 3)
            {
                club_btn_line.transform.GetChild(aa).gameObject.SetActive(true);
            }
        }
       // print("zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz   " + zz);
        club_main_panels[zz].SetActive(true);
        club_highlightedbtn.transform.GetChild(zz).gameObject.SetActive(true);

        avatarz_panel.gameObject.SetActive(false);
        if (zz == 0)
        {
            club_btn_line.transform.GetChild(0).gameObject.SetActive(false);         
        }
        if (zz == 1)
        {
            club_btn_line.transform.GetChild(0).gameObject.SetActive(false);
            club_btn_line.transform.GetChild(1).gameObject.SetActive(false);
        }
        if (zz == 2)
        {
            club_btn_line.transform.GetChild(1).gameObject.SetActive(false);
            club_btn_line.transform.GetChild(2).gameObject.SetActive(false);
        }
        if (zz == 3)
        {
            club_btn_line.transform.GetChild(3).gameObject.SetActive(false);
            club_btn_line.transform.GetChild(2).gameObject.SetActive(false);
        }
        if (zz == 4)
        {
            club_btn_line.transform.GetChild(3).gameObject.SetActive(false);
        }
        if (zz == 3)
        {            
         //   club_chating.GetComponent<club_chating>().enabled = true;
         //   club_chating.GetComponent<club_chating>().switching_club();
        }
    }

    public IEnumerator checking_friend_leaderboard_creation()
    {
        yield return new WaitForSeconds(0.5f);
        Task<DataSnapshot> DBTask = database_club.Child(PlayerPrefs.GetString("club_unique_id")).GetValueAsync();
        yield return new WaitForSeconds(0.5f);
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            friends_joining = 0;
            foreach (DataSnapshot childSnapshot in snapshot.Children)
            {
                friends_joining = friends_joining + 1;
            }
            // StartCoroutine(Club_Coins_saved());
        }
    }

    public void Club_unique_id_generatorz_fn()
    {
        Club_unique_id_generatorz.SetActive(false);
        Invoke("Club_unique_id_generatorz_fn_on", 4);
    }
    public void Club_unique_id_generatorz_fn_on()
    {
        Club_unique_id_generatorz.SetActive(true);
    }
    public void deletevalue_reject()
    {
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("member").Child(PlayerPrefs.GetString("UserId")).RemoveValueAsync();
    }
    void HandleChildAdded(object sender, ChildChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.LogError(args.DatabaseError.Message);
            return;
        }
        // Do something with the data in args.Snapshot
    }

    void HandleChildChanged(object sender, ChildChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.LogError(args.DatabaseError.Message);
            return;
        }
        // Do something with the data in args.Snapshot
    }

    void HandleChildRemoved(object sender, ValueChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.LogError(args.DatabaseError.Message);
            return;
        }
        //PlayerPrefs.SetString("club_member", "false");

        // print("im hereeeeeeeeeeeeeeeeeeeeeeeeeeeeeee");
        args.Snapshot.Reference.RemoveValueAsync();
        // Do something with the data in args.Snapshot
    }

    void HandleChildMoved(object sender, ChildChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.LogError(args.DatabaseError.Message);
            return;
        }
        // Do something with the data in args.Snapshot
    }
    // Update is called once per frame
    void Update()
    {
        //print("club_avatarRRRRRRRRRRRRRRRRRRddddddddddd " + PlayerPrefs.GetInt("club_avatar"));
        //   print("eventonnnnnnnnnnnnnnnnnnnnnnnnnnnn " + PlayerPrefs.GetInt("events_on"));
    }
    public GameObject admin_writer_only, input_field_active;
    public string admin_message_only;
    public TMP_Text notification_txt, notification_txt_date, notification_txt_time, notification_warning;
    public TMP_InputField event_text;
    public void events_fn()//222222
    {
        notification_txt.text = "".ToString();
        if (PlayerPrefs.GetInt("events_on") == 1)
        {
            admin_writer_only.SetActive(true);
        }
        else
        {
            admin_writer_only.SetActive(false);
        }

        StartCoroutine("getmessages");
    }
    public void events_fn_member()
    {
        notification_txt.text = "".ToString();
        if (PlayerPrefs.GetInt("events_on") == 1)
        {
            admin_writer_only.SetActive(true);
        }
        else
        {
            admin_writer_only.SetActive(false);
        }

         StartCoroutine("getmessages");


    }
    private bool eventscheck = false;
    public int eventmessages;
    IEnumerator getmessages()
    {
        eventscheck = false;
        yield return new WaitForSeconds(0.10f);
        Task<DataSnapshot> DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").GetValueAsync();

        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);

        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            
  
              DataSnapshot snapshot = DBTask.Result;
           
                //Loop through every users UID
                foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                {
                    if (childSnapshot.Child("total_events").Exists)
                    {
                        if (childSnapshot.Key == PlayerPrefs.GetString("admin_main_key"))
                        {
                            eventmessages = int.Parse(childSnapshot.Child("total_events").Value.ToString());
                            PlayerPrefs.SetInt("total_events", eventmessages);
                            eventscheck = true;
                        }
                    }
                }
                if(eventscheck == false)
                {
                    PlayerPrefs.SetInt("total_events", eventmessages);
                }
            leaderboard_events.SetActive(true);
            StartCoroutine("events_LEADERBOARD");
        }
    }
    public GameObject leaderboard_events;
    public string events_Textt;
    public string date_Textt;
    public string time_textt;
    public int totaleventss;



        public void input_field_active_fn() // event organiser
        {
            input_field_active.SetActive(true);
        }
    public void input_field_event_closed()
    {
        input_field_active.SetActive(false);
    }
   
    public void input_field_active_fn_closed()
    {   //hariss
        date_Text_field.text = this.gameObject.GetComponent<Time_DateFiller>().GetSelectedDate();
        time_text_field.text = this.gameObject.GetComponent<Time_DateFiller>().GetSelectedTime();
        if (events_Text_field.text != "")
        {
            editpanel_events.SetActive(false);           
            edit_one_event(serial_numclub_edit, events_Text_field.text, time_text_field.text, date_Text_field.text, totalevents_edit, numberz_edit);
        }
        else
        {
            warningtext_edit_.text = "FIELD IS MISSING".ToString();
        }
        PlayerPrefs.SetString("events_message", event_text.text.ToString());
        PlayerPrefs.SetString("events_date", date_Text_field.text.ToString());
        PlayerPrefs.SetString("events_time", time_text_field.text.ToString());
        notification_txt.text = event_text.text.ToString();
        notification_txt_date.text = date_Text_field.text.ToString();
        notification_txt_time.text = time_text_field.text.ToString();
     
        if (notification_txt.text != "" && notification_txt_date.text != "" && notification_txt_time.text != "")
        {           
            notification_warning.text = "".ToString();
            input_field_active.SetActive(false);
            if (PlayerPrefs.GetInt("total_events") == 0)
            {
                database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("total_events").SetValueAsync(PlayerPrefs.GetInt("total_events")).ContinueWith(task =>
                {
                    if (task.IsCanceled || task.IsFaulted)
                    {
                        // If there are errors, handle them
                        Debug.LogWarning("Failed to save username to the database");
                    }
                    else if (task.IsCompleted)
                    {

                        // Username saved to the database
                        Debug.Log("HorseUnlock saved to the database");
                    }
                });

            }        
            StartCoroutine("retriveing_totalevents"); 
        }
        else
        {
            notification_warning.text = "FIELD IS MISSING".ToString();

        }       
    }
    public bool onetimeZZ=false;
   IEnumerator retriveing_totalevents()
    {
        yield return new WaitForSeconds(0.20F);
        onetimeZZ = false;
        Task<DataSnapshot> DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").GetValueAsync();

        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);

        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Key == PlayerPrefs.GetString("admin_main_key") && onetimeZZ == false)
                {
                    onetimeZZ = true;
                    int total_events = int.Parse(childSnapshot.Child("total_events").Value.ToString());
                    PlayerPrefs.SetInt("total_events", total_events + 1);
                }               
                yield return new WaitForSeconds(0.5F);
            }
            if (PlayerPrefs.GetInt("total_events") > 0)
            {
                events_alert_go.SetActive(true);
                events_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_events").ToString();
            }
            else
            {
                events_alert_go.SetActive(false);
            }
           // print("total_ INNNNNNNNNNNNNNNNN   " + PlayerPrefs.GetInt("total_events"));
            StartCoroutine("club_brodcast_msg");
        }
    }   
    public void input_field_closed(){

        input_field_active.SetActive(false);
    }
IEnumerator club_brodcast_msg()
    {
        yield return new WaitForSeconds(0.2f);
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_message"+ PlayerPrefs.GetInt("total_events")).SetValueAsync(PlayerPrefs.GetString("events_message")).ContinueWith(task =>
      
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                Debug.Log("HorseUnlock saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_date" + PlayerPrefs.GetInt("total_events")).SetValueAsync(PlayerPrefs.GetString("events_date")).ContinueWith(task =>

        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                Debug.Log("HorseUnlock saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_time" + PlayerPrefs.GetInt("total_events")).SetValueAsync(PlayerPrefs.GetString("events_time")).ContinueWith(task =>

        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                Debug.Log("HorseUnlock saved to the database");
            }
        });       
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("total_events").SetValueAsync(PlayerPrefs.GetInt("total_events")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                Debug.Log("HorseUnlock saved to the database");
            }
        });
       // print("total_SAVEDDDDDDDDDDDDDDDDDDDDD    " + PlayerPrefs.GetInt("total_events"));
        leaderboard_events.SetActive(true);
        StartCoroutine("events_LEADERBOARD");
    }
    IEnumerator events_LEADERBOARD()
    {

        total_events_exist = false;
        member_exist = false;
       
       


        Task<DataSnapshot> DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;

            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Child("admin_only").Exists)
                {
                    if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                    {
                        String admin_only = childSnapshot.Child("admin_only").Value.ToString();
                        PlayerPrefs.SetString("admin_only", admin_only);
                    }
                }
            }
        }
        DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;

            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Child("member").Exists)
                {
                    member_exist = true;
                }
            }
        }
        if (member_exist == true)
        {
            DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("member").GetValueAsync();
            yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
            if (DBTask.Exception != null)
            {
                Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
            }
            else
            {
                //Data has been retrieved
                DataSnapshot snapshot = DBTask.Result;

                //Loop through every users UID
                foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                {
                    if (childSnapshot.Child("admin_only").Exists)
                    {
                        if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                        {
                            String admin_only = childSnapshot.Child("admin_only").Value.ToString();
                            PlayerPrefs.SetString("admin_only", admin_only);
                        }
                    }
                }
            }
        }

        foreach (Transform child in scoreboardContent_events.transform)
        {
            Destroy(child.gameObject);
        }
        yield return new WaitForSeconds(0.10F);
       DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {          
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            serial_numclub = 1;       
            string event_textt, event_datee, event_timee;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            { 
               
                if (childSnapshot.Child("total_events").Exists )
                {
                    int total_events_check = int.Parse(childSnapshot.Child("total_events").Value.ToString());
                    if (total_events_check >= 1)
                    {
                        for (int aa = 1; aa <= PlayerPrefs.GetInt("total_events"); aa++)
                        {
                            if (childSnapshot.Child("events_message" + aa).Exists)
                            {
                                event_textt = childSnapshot.Child("events_message" + aa).Value.ToString();
                                event_datee = childSnapshot.Child("events_date" + aa).Value.ToString();
                                event_timee = childSnapshot.Child("events_time" + aa).Value.ToString();
                                totaleventss = PlayerPrefs.GetInt("total_events");
                                GameObject scoreboardElementevents = Instantiate(scoreElement_events, scoreboardContent_events);
                                scoreboardElementevents.transform.GetComponent<ScoreElement_EVENTS>().NewScoreEvents(serial_numclub, event_textt, event_datee, event_timee, totaleventss, aa);
                                if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                                {
                                    PlayerPrefs.SetInt("events_on", 1);
                                    scoreboardElementevents.transform.GetComponent<ScoreElement_EVENTS>().deletbtnfn();
                                }                                
                                serial_numclub = serial_numclub + 1;
                            }
                            yield return new WaitForSeconds(0.1F);
                        }
                    }
                }
            }            
        }

        if (total_events_exist == true)
        {
            if (PlayerPrefs.GetInt("total_events") > 0)
            {
                events_alert_go.SetActive(true);
                events_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_events").ToString();
            }

        }
        if (total_events_exist == false)
        {
            events_alert_go.SetActive(false);
        }
    
        if (PlayerPrefs.GetString("admin_only")== "true")
        {
            admin_writer_only.SetActive(true);
        }
        else
        {
            admin_writer_only.SetActive(false);
        }
    }
    public int swapingvalues = 0;
    public int swapingvalues_totalevents = 0;
    public void delete_one_event(int serial_numclub, string events_Text, string date_Text, string time_text, int totalevents,int numberz)
    {
        swapingvalues = numberz;      
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_message" + numberz).RemoveValueAsync();
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_date" + numberz).RemoveValueAsync();
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_time" + numberz).RemoveValueAsync();
        PlayerPrefs.SetInt("total_events", totalevents - 1);
        swapingvalues_totalevents = totalevents;
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("total_events").SetValueAsync(PlayerPrefs.GetInt("total_events")).ContinueWith(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                Debug.Log("HorseUnlock saved to the database");
            }
        });

        StartCoroutine("swaping_values_getting_swaping");
        if (PlayerPrefs.GetInt("total_events") > 0)
        {
            events_alert_go.SetActive(true);
            events_alert_go.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "" + PlayerPrefs.GetInt("total_events").ToString();
        }
        else
        {
            events_alert_go.SetActive(false);
        }
    }
   
    IEnumerator swaping_values_getting_swaping()
    {

        yield return new WaitForSeconds(1.0F);
        foreach (Transform child in scoreboardContent_events.transform)
        {
            Destroy(child.gameObject);
        }
        Task<DataSnapshot> DBTask = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").GetValueAsync();
        yield return new WaitUntil(predicate: () => DBTask.IsCompleted);
        if (DBTask.Exception != null)
        {
            Debug.LogWarning(message: $"Failed to register task with {DBTask.Exception}");
        }
        else
        {
            int bb = 0;
            //Data has been retrieved
            DataSnapshot snapshot = DBTask.Result;
            serial_numclub = 1;
            string event_textt, event_datee, event_timee;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                for (int aa = swapingvalues+1; aa <= swapingvalues_totalevents; aa++)
                {
                    bb = aa - 1;
                    event_textt = childSnapshot.Child("events_message" + aa).Value.ToString();
                    event_datee = childSnapshot.Child("events_date" + aa).Value.ToString();
                    event_timee = childSnapshot.Child("events_time" + aa).Value.ToString();
                   // print("bbbb=  " + bb + "      aa =" + aa + "   event_textt =" + event_textt + " event_datee=" + event_datee + " event_timee " + event_timee);
                    swaped_saving(event_textt, event_datee, event_timee, bb);
                    yield return new WaitForSeconds(0.2F);
                }
                yield return new WaitForSeconds(1.5F);
                //print("saved done 0000=");
                 database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_message" + swapingvalues_totalevents).RemoveValueAsync();
                 database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_date" + swapingvalues_totalevents).RemoveValueAsync();
                 database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_time" + swapingvalues_totalevents).RemoveValueAsync();
                 yield return new WaitForSeconds(1.0F);
                 events_fn();
            }

        }
    }
   public void swaped_saving(string event_texttz, string event_dateez, string event_timeez,int bb)
    {       
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_message" + bb).SetValueAsync(event_texttz).ContinueWith(task =>

        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                Debug.Log("HorseUnlock saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_date" + bb).SetValueAsync(event_dateez).ContinueWith(task =>

        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                Debug.Log("HorseUnlock saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_time" + bb).SetValueAsync(event_timeez).ContinueWith(task =>

        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                Debug.Log("HorseUnlock saved to the database");
            }
        });
       
      
    }
    public GameObject editpanel_events;
    public int serial_numclub_edit, totalevents_edit, numberz_edit;
    public string events_Text_edit,  date_Text_edit,  time_text_edit;
    public TMP_InputField events_Text_field, date_Text_field, time_text_field;
   // public TMP_Dropdown hour_dp, minute_dp, ampm_dp,day_dp,month_dp,year_dp;
    public TMP_Text warningtext_edit_;
    public void edit_panel_open(int serial_numclub, string events_Text, string date_Text, string time_text, int totalevents,int numberz)
    {
        editpanel_events.SetActive(true);
        serial_numclub_edit = serial_numclub;
        totalevents_edit = totalevents;
        events_Text_edit = events_Text;
        //date_Text_edit = date_Text;
        //time_text_edit = time_text;
     
        //events_Text_field.text = events_Text;
        date_Text_field.text = this.gameObject.GetComponent<Time_DateFiller>().GetSelectedDate2();
        time_text_field.text = this.gameObject.GetComponent<Time_DateFiller>().GetSelectedTime2();
        numberz_edit = numberz;
       // print("DDDDDDDDDDDDDDDDDDDD " + this.gameObject.GetComponent<Time_DateFiller>().GetSelectedDate2());
       // print("TTTTTTTTTTTTTTT " + this.gameObject.GetComponent<Time_DateFiller>().GetSelectedTime2());
    }
    public void edit_panel_open_save_closed()
    {
        date_Text_field.text = this.gameObject.GetComponent<Time_DateFiller>().GetSelectedDate2();
        time_text_field.text = this.gameObject.GetComponent<Time_DateFiller>().GetSelectedTime2();
       // print("DDDDDDDDDDDDDDDDDDDD 2" + this.gameObject.GetComponent<Time_DateFiller>().GetSelectedDate2());
      //  print("TTTTTTTTTTTTTTT2 " + this.gameObject.GetComponent<Time_DateFiller>().GetSelectedTime2());
        if (events_Text_field.text != "" )
        {      
            editpanel_events.SetActive(false);
            edit_one_event(serial_numclub_edit, events_Text_field.text, time_text_field.text, date_Text_field.text, totalevents_edit, numberz_edit);
        }
        else
        {
            warningtext_edit_.text = "FIELD IS MISSING".ToString();
        }
    }
    public void input_field_event_edit_closed()
    {
        editpanel_events.SetActive(false);
    }
    public void close_editpanel()
    {
       // editpanel_events.SetActive(false);
    }
    public void edit_one_event(int serial_numclub, string events_Text, string date_Text, string time_text, int totalevents , int numberz_edit)
    {
       
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_message" + numberz_edit).SetValueAsync(events_Text).ContinueWith(task =>

        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                Debug.Log("HorseUnlock saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_date" + numberz_edit).SetValueAsync(date_Text).ContinueWith(task =>

        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                Debug.Log("HorseUnlock saved to the database");
            }
        });
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(PlayerPrefs.GetString("admin_main_key")).Child("events_time" + numberz_edit).SetValueAsync(time_text).ContinueWith(task =>

        {
            if (task.IsCanceled || task.IsFaulted)
            {
                // If there are errors, handle them
                Debug.LogWarning("Failed to save username to the database");
            }
            else if (task.IsCompleted)
            {

                // Username saved to the database
                Debug.Log("HorseUnlock saved to the database");
            }
        });
        events_fn();
    } 
  
    public void events_fn_closed()
        {
           // events_GO.SetActive(false);
        }
    public GameObject Club_name_changed_panel;//666
        public TMP_InputField clab_name_changed;
        public TMP_Text clab_name_changed_noti;
        public void Club_name_changed_fn()
        {
            clab_name_changed_noti.text = "".ToString();
            Club_name_changed_panel.SetActive(true);   
        }
        public void Club_name_changed_fn_closed_WITHOUTCHANGE()
        {
            Club_name_changed_panel.SetActive(false);
        }
        public void Club_name_changed_fn_closed()   ////66666
        {
            if (clab_name_changed.text.ToString() != "" && clab_name_changed.text.Length > 5)
            {
                Club_name_changed_panel.SetActive(false);
                clab_name_changed_noti.text = "GREAT!".ToString();
                PlayerPrefs.SetString("clubname", clab_name_changed.text.ToString());
                Club_Name_Title.text = "CLUB NAME:" + PlayerPrefs.GetString("clubname").ToString();
                Club_Name_Title2.text = PlayerPrefs.GetString("clubname").ToString();

               
                database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubs").Child("all_clubs_ids").Child(PlayerPrefs.GetString("club_unique_id")).Child("clubname").SetValueAsync(PlayerPrefs.GetString("clubname")).ContinueWith(task =>
                {
                    if (task.IsCanceled || task.IsFaulted)
                    {
                        // If there are errors, handle them
                        // Debug.LogWarning("Failed to save username to the database");
                    }
                    else if (task.IsCompleted)
                    {

                        // Username saved to the database
                        // Debug.Log("Username saved to the database");
                    }
                });
                database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").Child(PlayerPrefs.GetString("admin_main_key")).Child("clubname").SetValueAsync(PlayerPrefs.GetString("clubname")).ContinueWith(task =>
                {
                    if (task.IsCanceled || task.IsFaulted)
                    {
                        // If there are errors, handle them
                        // Debug.LogWarning("Failed to save username to the database");
                    }
                    else if (task.IsCompleted)
                    {

                        // Username saved to the database
                        // Debug.Log("Username saved to the database");
                    }
                });               
                database_club.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("clubname").SetValueAsync(PlayerPrefs.GetString("clubname")).ContinueWith(task =>
                        {
                            if (task.IsCanceled || task.IsFaulted)
                            {
                                // If there are errors, handle them
                                // Debug.LogWarning("Failed to save username to the database");
                            }
                            else if (task.IsCompleted)
                            {

                                // Username saved to the database
                                // Debug.Log("Username saved to the database");
                            }
                        });
                StartCoroutine(Club_Coins_saved());

            
               
            }
            else
            {
                clab_name_changed_noti.text = "PLEASE ENTER MINIMUM 6 CHARACTER".ToString();
            }
        }   
}