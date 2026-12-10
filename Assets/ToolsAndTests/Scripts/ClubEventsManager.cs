using UnityEngine;
using UnityEngine.UI;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using System;
using System.Collections.Generic;
using TMPro;
using System.Globalization;
using System.Collections;
using UnityEditor;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using Photon.Pun;
using Photon.Realtime;


public class ClubEventsManager : MonoBehaviour
{
    // Time Dropdowns
    public TMP_Dropdown hoursDropdown, hoursDropdown1;
    public TMP_Dropdown minutesDropdown, minutesDropdown1;
    public TMP_Dropdown amPmDropdown, amPmDropdown1;

    // Date Dropdowns
    public TMP_Dropdown daysDropdown, daysDropdown1;
    public TMP_Dropdown monthsDropdown, monthsDropdown1;
    public TMP_Dropdown yearsDropdown, yearsDropdown1;
    //
    public Button createEventButton;
    public GameObject eventEntryPrefab, date_time_panel, events_lderboard, edited_panel;
    public TMP_InputField Prize_winners, Prize_winners1, events_Text_field, events_Text_field1, event_fee_field, event_fee_field1;
    public string events_STRING;
    public int event_fee;
    public Transform eventListParent;

    public TMP_Text edited_text,  warningMessage, warningMessage1;   
   
    DatabaseReference database_club;
    public bool isAdmin = false;
    public string star_btn_for_all = "false";
    public String currentClubID;
    public GameObject Club_Database;
    public string  more_uniqunes;
    public string start_btn_check_closed = "false";
    public string winner_check = "false";
    public string edited_stringz, eventName_string, eventDateTimeUTC_string;
    private void Start()
    {        // Check the current status of the Photon network
        CheckPhotonStatus();
        FirebaseApp app = FirebaseApp.DefaultInstance;
            database_club = FirebaseDatabase.DefaultInstance.RootReference;
            // Example usage after initialization          
        star_btn_for_all = "false";
        winner_check = "false";
        start_btn_check_closed = "false";
        PlayerPrefs.SetString("private_room_stargame", "false");
        PlayerPrefs.SetString("private_room_admin", "false");
        PlayerPrefs.SetString("private_room_member", "false");
        PlayerPrefs.SetString("started_match_now", "false");
        PlayerPrefs.SetInt("prize_winners_check", 0);
        UpdateDateTimeListForNew();
        if (PlayerPrefs.GetString("photonconnected") == "true")
        {
            Club_Database.SetActive(true);
            //TestConnect.Instance.connecttophoton();
            PlayerPrefs.SetString("photonconnected", "false");
            StartCoroutine("clubbtnon");
        }
             
    }
    IEnumerator clubbtnon()
    {
        yield return new WaitForSeconds(3);
        Club_Database.SetActive(true);
    }
    void CheckPhotonStatus()
    {
        switch (PhotonNetwork.NetworkClientState)
        {
            case ClientState.ConnectedToMasterServer:
                Debug.Log("Photon is connected to the master server.ttttttttttttttttt");
                break;
            case ClientState.Disconnected:
                Debug.Log("Photon is disconnected. Attempting to reconnect...ttttttttttttt");
                ReconnectPhoton();
                break;
          //  case ClientState.Connecting:
            //    Debug.Log("Photon is currently connecting. Please wait...");
                // Optionally, you can trigger a UI element to indicate that the connection is in progress.
              //  break;
            default:
                Debug.Log("Photon is in state: " + PhotonNetwork.NetworkClientState);
                break;
        }
    }

    void ReconnectPhoton()
    {
        if (!PhotonNetwork.IsConnected)
        {
            Debug.Log("Attempting to connect to Photon...ttttttttttttttttttttttt");
            PhotonNetwork.ConnectUsingSettings(); // Attempt to reconnect to Photon
        }
    }

   /// <summary>
   /// /////////////////////////
   /// </summary>
    public void activated_now()
    {
        events_Text_field.text = "".ToString();
        // Assuming the current club is already set
        currentClubID = GetCurrentClubID();
        currentClubID = PlayerPrefs.GetString("club_unique_id");
        StartCoroutine(CheckAndCreateDefaultEvent());
        //print("yyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyyy");
    }
   public void event_btn()
    {
       
        currentClubID = PlayerPrefs.GetString("club_unique_id");
        StartCoroutine(CheckAdminMemberCoroutine());
        events_lderboard.SetActive(true);
        date_time_panel.SetActive(false);
        date_time_panel.SetActive(false);
       
    }
    
    private IEnumerator CheckAdminMemberCoroutine()
    {
        if (database_club == null)
        {
            Debug.LogError("database_club is not initialized!");
            yield break;
        }

        string clubUniqueId = PlayerPrefs.GetString("club_unique_id", null);
        if (string.IsNullOrEmpty(clubUniqueId))
        {
            Debug.LogError("Club unique ID is not set in PlayerPrefs!");
            yield break;
        }

        string userId = PlayerPrefs.GetString("UserId");
        bool isUserChecked = false;

        // Check if the user is an admin
        Task<DataSnapshot> adminCheckTask = database_club.Child("clubs").Child(clubUniqueId).Child("admin").GetValueAsync();
        yield return new WaitUntil(() => adminCheckTask.IsCompleted);

        if (adminCheckTask.Exception != null)
        {
            Debug.LogWarning($"Failed to check admin status: {adminCheckTask.Exception}");
        }
        else
        {
            DataSnapshot adminSnapshot = adminCheckTask.Result;
            foreach (DataSnapshot childSnapshot in adminSnapshot.Children.Reverse<DataSnapshot>())
            {
                if (childSnapshot.Key == userId)
                {
                    isAdmin = true;
                    isUserChecked = true;
                    break;
                }
            }
        }

        // If user is not an admin, check if the user is a member
        if (!isUserChecked)
        {
            Task<DataSnapshot> memberCheckTask = database_club.Child("clubs").Child(clubUniqueId).Child("member").GetValueAsync();
            yield return new WaitUntil(() => memberCheckTask.IsCompleted);

            if (memberCheckTask.Exception != null)
            {
                Debug.LogWarning($"Failed to check member status: {memberCheckTask.Exception}");
            }
            else
            {
                DataSnapshot memberSnapshot = memberCheckTask.Result;
                foreach (DataSnapshot childSnapshot in memberSnapshot.Children.Reverse<DataSnapshot>())
                {
                    if (childSnapshot.Key == userId)
                    {
                        isAdmin = false; // User is a member, not an admin
                        isUserChecked = true;
                        break;
                    }
                }
            }
        }

        // Set UI elements based on the user's role
        if (isAdmin)
        {
            Debug.Log("User is an admin.");
            createEventButton.gameObject.SetActive(true);
        }
        else if (isUserChecked)
        {
            Debug.Log("User is a member.");
            createEventButton.gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("User is neither an admin nor a member.");
            createEventButton.gameObject.SetActive(false); // Or any default behavior for non-member
        }

        // Load events after checking the role
        StartCoroutine(LoadEvents());
    }

    IEnumerator CheckAndCreateDefaultEvent()
    {
        yield return new WaitForSeconds(2.2f);
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").GetValueAsync().ContinueWith(task =>
        {
            if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                // If no events exist, create a default event
                if (!snapshot.HasChildren)
                {
                    //print("nnnnnnnnnnnnnnnnnnnnnnnnn");
                    StartCoroutine("CreateDefaultEvent_n");
                }
                else
                {                   
                   // StartCoroutine(CheckAdminMemberCoroutine());
                }               
            }
        });
    }
   
    IEnumerator CreateDefaultEvent_n()

    {
        yield return new WaitForSeconds(1);
        DatabaseReference clubEventsRefz = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events");
        clubEventsRefz.GetValueAsync().ContinueWith(task =>
        {
            if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                if (!snapshot.Exists)
                {
                    // The 'messages' node does not exist, create it
                    clubEventsRefz.SetValueAsync("initial").ContinueWith(createTask =>
                    {
                        if (createTask.IsCompleted)
                        {
                            Debug.Log("events node created successfully.");
                            DatabaseReference clubEventsRefz = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events");
                        }
                        else
                        {
                            Debug.LogError("Failed to create events node: " + createTask.Exception);
                        }
                    });
                }
                else
                {
                    // Proceed to load events (either the default or real events)
                    StartCoroutine(CheckAdminMemberCoroutine());
                }
            }
            else
            {
                Debug.LogError("Failed to check messages node existence: " + task.Exception);
            }
        });
    }
    public class EventData
    {
        public string eventName;
        public string eventDateTime;
        public string createdBy;
        public string entryfee;
        //public Dictionary<string, bool> participants;
    }
   
    public void event_created_btn()
    {
        date_time_panel.SetActive(true);
    }
    public void close()
    {
        date_time_panel.SetActive(false);
    }
    public void save_close()
    {

        if (events_Text_field.text != "")
        {
            events_lderboard.SetActive(true);
            date_time_panel.SetActive(false);
            StartCoroutine(CheckAdminMemberCoroutine());
        }
        else
        {
            edited_text.text = "Please Enter The Event Name and Entry Fee Correctly";
        }

    }
    public void CreateEvent()
    {
        events_STRING = events_Text_field.text;
        int eventFee;
        int eventwinner;
        bool isValid = true;
        // Validate Entry Fee
        if (string.IsNullOrEmpty(event_fee_field.text))
        {
            warningMessage.text = "ENTRY FEE CAN NOT BE EMPTY";
            isValid = false;
        }
        else if (!int.TryParse(event_fee_field.text, out eventFee))
        {
            // Show a warning if the input is not a valid integer
            warningMessage.text = "PLEASE ENTER A VALID ENTRY FEE (MINIMUM SHOULD BE 10)";
            isValid = false;
        }
        else if (eventFee < 10)
        {
            // Show a warning if the fee is less than the minimum limit
            warningMessage.text = "THE MINIMUM ENTRY FEE SHOULD BE 10";
            isValid = false;
        }

        // Validate Number of Winners
        if (string.IsNullOrEmpty(Prize_winners.text))
        {
            warningMessage.text = "THE NUMBER OF WINNERS CAN NOT BE EMPTY";
            isValid = false;
        }
        else if (!int.TryParse(Prize_winners.text, out eventwinner))
        {
            // Show a warning if the input is not a valid integer
            warningMessage.text = "PLEASE ENTER A NUMBER OF WINNERS (1-3)";
            isValid = false;
        }
        else if (eventwinner < 1 || eventwinner > 3)
        {
            // Show a warning if the number of winners is not between 1 and 3
            warningMessage.text = "THE NUMBER OF WINNERS MUST BE BETWEEN 1 & 3";
            isValid = false;
        }

        // Validate Event Name
        if (string.IsNullOrEmpty(events_STRING))
        {
            warningMessage.text = "PLEASE ENTER A VALID EVENT NAME";
            isValid = false;
        }
        // Proceed if all inputs are valid
        if (isValid)
        {
                     // Proceed with your logic if it's a valid integer
                     warningMessage.text = ""; // Clear the warning message if input is valid
                    int event_fee = int.Parse(event_fee_field.text);
                    int prize_winners = int.Parse(Prize_winners.text);
                    // Get date and time from dropdowns
                    int day = int.Parse(daysDropdown.options[daysDropdown.value].text);
                    int month = int.Parse(monthsDropdown.options[monthsDropdown.value].text);
                    int year = int.Parse(yearsDropdown.options[yearsDropdown.value].text);
                    int hour = int.Parse(hoursDropdown.options[hoursDropdown.value].text);
                    int minute = int.Parse(minutesDropdown.options[minutesDropdown.value].text);
                    string ampm = amPmDropdown.options[amPmDropdown.value].text;
                    // Adjust hour based on AM/PM
                    if (ampm == "PM" && hour < 12)
                    {
                        hour += 12; // Convert PM hour to 24-hour format
                    }
                    else if (ampm == "AM" && hour == 12)
                    {
                        hour = 0; // Convert 12 AM to 00 in 24-hour format
                    }                  

                    // Create a DateTime object from the selected values
                    DateTime localDateTime = new DateTime(year, month, day, hour, minute, 0);
                    // Convert to UTC
                    DateTime utcDateTime = localDateTime.ToUniversalTime();
                    // DateTime eventDateTime = new DateTime(year, month, day, hour, minute, 0, DateTimeKind.Utc);
                    DateTime eventDateTime = utcDateTime;
                    // Create a new event in Firebase
                    string newEventID = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Push().Key;
            var newEvent = new Dictionary<string, object>
                    {
                        { "eventName", events_STRING }, // You can collect this from a UI input field
                        { "eventDateTime", eventDateTime.ToString("o") }, // Store in ISO 8601 format
                        { "createdBy", GetCurrentUserID() },
                        { "event_fee", event_fee },
                        { "star_btn_for_all", "false"},
                        { "start_btn_check_closed", "false"},
                        {"winner_check","false" },
                        {"winner1","name" },
                        {"winner2","name" },
                        {"winner3","name" },
                        {"winner1_prize",1 },
                        {"winner2_prize",1 },
                        {"winner3_prize",1 },
                        {"prize_winners",prize_winners },
                        {"event_runningz","false" },
                        {"event_cancelled","false" }

                    };
                    database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(newEventID).SetValueAsync(newEvent);
                    save_close();




           

        }
    }
    public void loadevents_btn()
    {
        StartCoroutine(CheckAdminMemberCoroutine());
    }
    IEnumerator LoadEvents()
    {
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
                Debug.Log("childSnapshot.Key " + childSnapshot.Key);               
            }

        }


        yield return new WaitForSeconds(0.1F);
        int events_num = 0;
        foreach (Transform child in eventListParent.transform)
        {
            Destroy(child.gameObject);
        }       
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
            foreach (DataSnapshot childSnapshot in snapshot.Children)
            {               
                events_num = events_num + 1;
                string eventID = childSnapshot.Key;
                string createdBy= childSnapshot.Child("createdBy").Value.ToString();
                string eventName = childSnapshot.Child("eventName").Value.ToString();
                string eventDateTimeUTC = childSnapshot.Child("eventDateTime").Value.ToString();
                int event_fee =int.Parse(childSnapshot.Child("event_fee").Value.ToString());
                string star_btn_for_all= childSnapshot.Child("star_btn_for_all").Value.ToString();
                string winner_check = childSnapshot.Child("winner_check").Value.ToString();
                 start_btn_check_closed = childSnapshot.Child("start_btn_check_closed").Value.ToString();

                string winner1 = childSnapshot.Child("winner1").Value.ToString();
                int winner1_prize = int.Parse(childSnapshot.Child("winner1_prize").Value.ToString());

                string winner2 = childSnapshot.Child("winner2").Value.ToString();
                int winner2_prize = int.Parse(childSnapshot.Child("winner2_prize").Value.ToString());

                string winner3 = childSnapshot.Child("winner3").Value.ToString();
                int winner3_prize = int.Parse(childSnapshot.Child("winner3_prize").Value.ToString());
      
                int prize_winners = int.Parse(childSnapshot.Child("prize_winners").Value.ToString());

                string event_runningz = childSnapshot.Child("event_runningz").Value.ToString();
                string event_cancelled = childSnapshot.Child("event_cancelled").Value.ToString();
                DateTime eventDateTime = DateTime.Parse(eventDateTimeUTC, null, System.Globalization.DateTimeStyles.RoundtripKind);
                // Convert event time to local time
                DateTime localEventDateTime = eventDateTime.ToLocalTime();               
                GameObject eventEntryZ;
                //DONE               
                eventEntryZ = Instantiate(eventEntryPrefab, eventListParent);               
                // Instantiate event entry in the UI 
                eventEntryZ.transform.GetComponent<events_score>().NewScoreElement(events_num, eventName, localEventDateTime.ToString("f"), event_fee);
            
                // Show Edit and Remove buttons for admin
                if (isAdmin==true && star_btn_for_all=="false")
                {
                    if (PlayerPrefs.GetString("UserId") == createdBy)//new
                    {
                        //Button editButton = eventEntryZ.transform.Find("EditButton").GetComponent<Button>();
                        Button editButton = eventEntryZ.transform.GetChild(4).transform.GetComponent<Button>();
                        editButton.gameObject.SetActive(true);
                        editButton.onClick.AddListener(() => EditEvent(eventID, eventName, eventDateTimeUTC, event_fee, prize_winners));

                        //Button removeButton = eventEntryZ.transform.Find("RemoveButton").GetComponent<Button>();
                        Button removeButton = eventEntryZ.transform.GetChild(5).transform.GetComponent<Button>();
                        removeButton.gameObject.SetActive(true);
                        removeButton.onClick.AddListener(() => RemoveEvent(eventID));

                        //Button start_match = eventEntryZ.transform.Find("start_match").GetComponent<Button>();
                        Button start_match = eventEntryZ.transform.GetChild(7).transform.GetComponent<Button>();
                        start_match.gameObject.SetActive(true);
                        start_match.onClick.AddListener(() => startMatchEvent(eventID, eventName, prize_winners));
                    }
                    else
                    {
                        Button editButton = eventEntryZ.transform.GetChild(4).transform.GetComponent<Button>();
                        editButton.gameObject.SetActive(false);

                        Button removeButton = eventEntryZ.transform.GetChild(5).transform.GetComponent<Button>();
                        removeButton.gameObject.SetActive(false);

                        Button start_match = eventEntryZ.transform.GetChild(7).transform.GetComponent<Button>();
                        start_match.gameObject.SetActive(false);

                        Button join_match = eventEntryZ.transform.GetChild(9).transform.GetComponent<Button>();
                        join_match.gameObject.SetActive(false);
                     
                    }
                }
                if (star_btn_for_all == "true" && isAdmin == false)
                {                  
                    Button editButton = eventEntryZ.transform.GetChild(4).transform.GetComponent<Button>();
                    editButton.gameObject.SetActive(false);
                    Button removeButton = eventEntryZ.transform.GetChild(5).transform.GetComponent<Button>();
                    removeButton.gameObject.SetActive(false);
                    Button join_match = eventEntryZ.transform.GetChild(9).transform.GetComponent<Button>();
                    join_match.gameObject.SetActive(true);
                    join_match.onClick.AddListener(() => startMatchEvent(eventID, eventName, prize_winners));
                }
                if (star_btn_for_all == "true" && isAdmin == true)//new
                {
                    if (PlayerPrefs.GetString("UserId") == createdBy)
                    {
                        Button editButton = eventEntryZ.transform.GetChild(4).transform.GetComponent<Button>();
                        editButton.gameObject.SetActive(false);

                        Button removeButton = eventEntryZ.transform.GetChild(5).transform.GetComponent<Button>();
                        removeButton.gameObject.SetActive(false);

                        Button start_match = eventEntryZ.transform.GetChild(7).transform.GetComponent<Button>();
                        start_match.gameObject.SetActive(false);

                        Button join_match = eventEntryZ.transform.GetChild(9).transform.GetComponent<Button>();
                        join_match.gameObject.SetActive(false);
                    }
                    else
                    {
                        Button editButton = eventEntryZ.transform.GetChild(4).transform.GetComponent<Button>();
                        editButton.gameObject.SetActive(false);
                        Button removeButton = eventEntryZ.transform.GetChild(5).transform.GetComponent<Button>();
                        removeButton.gameObject.SetActive(false);
                        Button join_match = eventEntryZ.transform.GetChild(9).transform.GetComponent<Button>();
                        join_match.gameObject.SetActive(true);
                        join_match.onClick.AddListener(() => startMatchEvent(eventID, eventName, prize_winners));
                    }
                 
                }
              
                if (start_btn_check_closed == "true")
                {
                    
                    Button editButton = eventEntryZ.transform.GetChild(4).transform.GetComponent<Button>();
                    editButton.gameObject.SetActive(false);

                    Button removeButton = eventEntryZ.transform.GetChild(5).transform.GetComponent<Button>();
                    removeButton.gameObject.SetActive(false);

                    Button start_match = eventEntryZ.transform.GetChild(7).transform.GetComponent<Button>();
                    start_match.gameObject.SetActive(false);

                }
               
                if (event_runningz == "true")
                {
                    Button editButton = eventEntryZ.transform.GetChild(4).transform.GetComponent<Button>();
                    editButton.gameObject.SetActive(false);

                    Button removeButton = eventEntryZ.transform.GetChild(5).transform.GetComponent<Button>();
                    removeButton.gameObject.SetActive(false);

                    Button start_match = eventEntryZ.transform.GetChild(7).transform.GetComponent<Button>();
                    start_match.gameObject.SetActive(false);

                    Button join_match = eventEntryZ.transform.GetChild(9).transform.GetComponent<Button>();
                    join_match.gameObject.SetActive(false);

                    Button winner_btn = eventEntryZ.transform.GetChild(8).transform.GetComponent<Button>();
                    winner_btn.gameObject.SetActive(false);

                    Button runningButton = eventEntryZ.transform.GetChild(10).transform.GetComponent<Button>();
                    runningButton.gameObject.SetActive(true);

                    Button cancelledButton = eventEntryZ.transform.GetChild(11).transform.GetComponent<Button>();
                    cancelledButton.gameObject.SetActive(false);
                }
               
                if (winner_check == "true")
                {
                    Button editButton = eventEntryZ.transform.GetChild(4).transform.GetComponent<Button>();
                    editButton.gameObject.SetActive(false);

                    // Button removeButton = eventEntryZ.transform.GetChild(5).transform.GetComponent<Button>();
                    // removeButton.gameObject.SetActive(false);

                    Button start_match = eventEntryZ.transform.GetChild(7).transform.GetComponent<Button>();
                    start_match.gameObject.SetActive(false);

                    Button join_match = eventEntryZ.transform.GetChild(9).transform.GetComponent<Button>();
                    join_match.gameObject.SetActive(false);

                    Button winner_btn = eventEntryZ.transform.GetChild(8).transform.GetComponent<Button>();
                    winner_btn.gameObject.SetActive(true);
                    winner_btn.onClick.AddListener(() => WinnerEvent(eventID, eventName, eventDateTimeUTC, winner1, winner1_prize, winner2, winner2_prize, winner3, winner3_prize, prize_winners));
                    if (PlayerPrefs.GetString("UserId") == createdBy)
                    {
                        Button removeButton = eventEntryZ.transform.GetChild(5).transform.GetComponent<Button>();
                        removeButton.gameObject.SetActive(true);
                        removeButton.onClick.AddListener(() => RemoveEvent(eventID));
                    }
                    else
                    {
                        Button removeButton = eventEntryZ.transform.GetChild(5).transform.GetComponent<Button>();
                        removeButton.gameObject.SetActive(false);
                    }
                    Button runningButton = eventEntryZ.transform.GetChild(10).transform.GetComponent<Button>();
                    runningButton.gameObject.SetActive(false);

                    Button cancelledButton = eventEntryZ.transform.GetChild(11).transform.GetComponent<Button>();
                    cancelledButton.gameObject.SetActive(false);
                }
                if (event_cancelled == "true")
                {
                    Button editButton = eventEntryZ.transform.GetChild(4).transform.GetComponent<Button>();
                    editButton.gameObject.SetActive(false);
                    if (PlayerPrefs.GetString("UserId") == createdBy)
                    {
                        Button removeButton = eventEntryZ.transform.GetChild(5).transform.GetComponent<Button>();
                        removeButton.gameObject.SetActive(true);
                        removeButton.onClick.AddListener(() => RemoveEvent(eventID));
                    }
                    else
                    {
                        Button removeButton = eventEntryZ.transform.GetChild(5).transform.GetComponent<Button>();
                        removeButton.gameObject.SetActive(false);
                    }

                    Button start_match = eventEntryZ.transform.GetChild(7).transform.GetComponent<Button>();
                    start_match.gameObject.SetActive(false);

                    Button join_match = eventEntryZ.transform.GetChild(9).transform.GetComponent<Button>();
                    join_match.gameObject.SetActive(false);

                    Button winner_btn = eventEntryZ.transform.GetChild(8).transform.GetComponent<Button>();
                    winner_btn.gameObject.SetActive(false);

                    Button runningButton = eventEntryZ.transform.GetChild(10).transform.GetComponent<Button>();
                    runningButton.gameObject.SetActive(false);

                    Button cancelledButton = eventEntryZ.transform.GetChild(11).transform.GetComponent<Button>();
                    cancelledButton.gameObject.SetActive(true);
                }
            }
        }       
    }
    public GameObject winnerpanel;
    public TMP_Text winner1_txt, winner2_txt, winner3_txt, winner_date_txt;
    public string win1_t, win2_t, win3_t;
    public void WinnerEvent(string eventID, string eventName, string eventDateTimeUTC,string winner1, int winner1_prize, string winner2, int winner2_prize, string winner3, int winner3_prize, int prize_winners)
    {
        winnerpanel.SetActive(true);
        if (prize_winners == 1)
        {
            win1_t = "FIRST WINNER:";
            win2_t = "";
            win3_t = "";
            winner1_txt.text = win1_t+" " + winner1 + "     PRIZE MONEY: " + winner1_prize.ToString();
            winner2_txt.text = win2_t.ToString();
            winner3_txt.text = win3_t.ToString();
        }
        else if (prize_winners == 2)
        {
            win1_t = "FIRST WINNER:";
            win2_t = "SECOND WINNER:";
            win3_t = "";      

            winner1_txt.text = win1_t + " " + winner1 + "     PRIZE MONEY: " + winner1_prize.ToString();
            winner2_txt.text = win2_t + " " + winner2 + "     PRIZE MONEY: " + winner2_prize.ToString();
            winner3_txt.text = win3_t.ToString();
        }
        else if (prize_winners == 3)
        {
            win1_t = "FIRST WINNER:";
            win2_t = "SECOND WINNER:";
            win3_t = "THIRD WINNER:";

            winner1_txt.text = win1_t + " " + winner1 + "     PRIZE MONEY: " + winner1_prize.ToString();
            winner2_txt.text = win2_t + " " + winner2 + "     PRIZE MONEY: " + winner2_prize.ToString();
            winner3_txt.text = win3_t + " " + winner3 + "     PRIZE MONEY: " + winner3_prize.ToString();
        }   

        DateTime eventDateTime = DateTime.Parse(eventDateTimeUTC, null, System.Globalization.DateTimeStyles.RoundtripKind);
        // Convert event time to local time
        DateTime localEventDateTime = eventDateTime.ToLocalTime();
        winner_date_txt.text = "DATE & TIME:" + localEventDateTime.ToString();       
    }
    public void winnerpanel_closed()
    {
        winnerpanel.SetActive(false);
    }
    public bool eventfee_bool=false;
    public GameObject pane_less_coin, pane_start_game_check;
    public void pane_less_coin_closed()
    {
        pane_less_coin.SetActive(false);
    }
    public void pane_start_game_check_closed()
    {
        pane_start_game_check.SetActive(false);
        StartCoroutine(CheckAdminMemberCoroutine());
    }
    public string start_btn_check_closed_once="false";   
    public void startMatchEvent(string eventID, string eventName ,int prize_winners)
    {
        start_btn_check_closed_once = "false";
        eventfee_bool = false;

        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(eventID).GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;

                // Check if event_fee exists in the snapshot
                if (snapshot.HasChild("event_fee"))
                {
                    start_btn_check_closed_once = snapshot.Child("start_btn_check_closed").Value.ToString();
                    int eventFee = int.Parse(snapshot.Child("event_fee").Value.ToString());

                    // Retrieve the creator of the event
                    string eventCreatorID = snapshot.Child("createdBy").Value.ToString(); // Assuming createdBy is stored in the event data
                    string currentUserID = PlayerPrefs.GetString("UserId");

                    // Check and match all admin user IDs with the createdBy ID
                    database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("admin").GetValueAsync().ContinueWithOnMainThread(adminTask =>
                    {
                        if (adminTask.IsCompleted)
                        {
                            DataSnapshot adminSnapshot = adminTask.Result;
                            bool isCreatorStillAdmin = false;

                            // Iterate through all admins and check if the event creator is still an admin
                            foreach (DataSnapshot admin in adminSnapshot.Children)
                            {
                                string adminID = admin.Key; // Assuming admin IDs are keys under the admins node
                                if (adminID == eventCreatorID)
                                {
                                    isCreatorStillAdmin = true;
                                    break;
                                }
                            }

                            // If the creator is no longer an admin, reassign the event to the next available admin
                            if (!isCreatorStillAdmin)
                            {
                                print("creator is no longer an admin");
                                eventCreatorID = ReassignEventToNextAdmin(adminSnapshot, eventID);
                            }

                            // Proceed with event start or join logic
                            HandleEventStartOrJoin(eventCreatorID, eventID, eventName, eventFee, currentUserID, prize_winners);
                        }
                        else
                        {
                            Debug.LogError("Failed to retrieve admin data: " + adminTask.Exception);
                        }
                    });
                }
                else
                {
                    Debug.LogWarning("event_fee not found for event: " + eventID);
                }
            }
            else
            {
                Debug.LogError("Failed to retrieve event data: " + task.Exception);
            }
        });
    }

    // Method to handle event start or join logic based on admin status and creator ID
    private void HandleEventStartOrJoin(string eventCreatorID, string eventID, string eventName, int eventFee, string currentUserID,int prize_winners)
    {     
       if (start_btn_check_closed_once == "false")
        {
            if (eventFee <= PlayerPrefs.GetInt("Coins") && eventfee_bool == false)
            {
                eventfee_bool = true;
               // print("isAdminisAdminisAdmin  " + isAdmin);
                if (isAdmin == true)
                {
                   // print("currentUserIDcurrentUserID  "+ currentUserID +  "   "+ eventCreatorID);
                    if (currentUserID == eventCreatorID)
                    {
                        // Only the event creator admin can start the match
                        //print("admin can start the match mmmmmmmmmmmmmmmmmmmmmmmmm ");
                        PlayerPrefs.SetString("eventID_saved", eventID);
                        PlayerPrefs.SetString("eventName_saved", eventName);
                        PlayerPrefs.SetInt("eventFee", eventFee);
                        PlayerPrefs.SetString("started_match_now", "true");
                        PlayerPrefs.SetString("eventID", eventID);
                        PlayerPrefs.SetString("private_room_stargame", "true");
                        PlayerPrefs.SetString("private_room_admin", "true");
                        PlayerPrefs.SetInt("prize_winners", prize_winners);
                        more_uniqunes = eventID + "_" + PlayerPrefs.GetString("club_unique_id");
                       // String more_uniqunes = eventID;
                        TestConnect.Instance.admin_start_game(eventName, more_uniqunes);
                        DataCollector.instance.set_event_id(eventID, eventName, currentUserID);
                        DataCollector.instance.unsub();
                    }
                    else
                    {
                        // Other admins can only join
                        PlayerPrefs.SetString("private_room_member", "true");
                        PlayerPrefs.SetString("private_room_stargame", "true");
                        PlayerPrefs.SetString("eventID_saved", eventID);
                        PlayerPrefs.SetString("eventName_saved", eventName);
                        PlayerPrefs.SetInt("eventFee", eventFee);
                        PlayerPrefs.SetInt("prize_winners", prize_winners);
                        PlayerPrefs.SetString("eventID", eventID);
                        PlayerPrefs.SetString("started_match_now", "true");
                        more_uniqunes = eventID + "_" + PlayerPrefs.GetString("club_unique_id");
                        TestConnect.Instance.member_start_game(eventName, more_uniqunes); // Joining the match
                        DataCollector.instance.unsub();
                    }
                }
                else
                {
                    // Members can only join the match
                    PlayerPrefs.SetString("private_room_member", "true");
                    PlayerPrefs.SetString("private_room_stargame", "true");
                    PlayerPrefs.SetString("eventID_saved", eventID);
                    PlayerPrefs.SetString("eventName_saved", eventName);
                    PlayerPrefs.SetInt("eventFee", eventFee);
                    PlayerPrefs.SetInt("prize_winners", prize_winners);
                    PlayerPrefs.SetString("eventID", eventID);
                    PlayerPrefs.SetString("started_match_now", "true");
                    more_uniqunes = eventID + "_" + PlayerPrefs.GetString("club_unique_id");
                    TestConnect.Instance.member_start_game(eventName, more_uniqunes); // Joining the match
                    DataCollector.instance.unsub();
                }
                DataCollector.instance.SetValues();
            }
            else
            {
                pane_less_coin.SetActive(true);
            }
        }
        else
        {
            pane_start_game_check.SetActive(true);
          
        }
    }

    // Method to reassign the event to the next available admin
    private string ReassignEventToNextAdmin(DataSnapshot adminSnapshot, string eventID)
    {
        // Iterate through the adminSnapshot to find the next available admin
        foreach (DataSnapshot admin in adminSnapshot.Children)
        {
            string newAdminID = admin.Key; // Assuming admin IDs are keys under the admins node
                                           // Update the event's creator_id to the new admin's ID
            database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(eventID).Child("createdBy").SetValueAsync(newAdminID);
            return newAdminID; // Return the new admin ID
        }
        return null; // No available admin found (this case should be handled separately if needed)
    }
   
    public void EditEvent(string eventID, string eventName, string eventDateTimeUTC,int event_fee,int Prize_winners)
    {
        edited_stringz = eventID;
        eventName_string = eventName;
        eventDateTimeUTC_string = eventDateTimeUTC;
       // print("eventID " + eventID+ " eventName"+ eventName);
        edited_panel.SetActive(true);
        events_Text_field1.text = eventName.ToString();
        event_fee_field1.text= event_fee.ToString();
        Prize_winners1.text = Prize_winners+"".ToString();
        // hoursDropdown1        
        //StartCoroutine(editedpanel_edit(eventID));
        // Implement the logic to edit an event, similar to CreateEvent but updating existing data
        // You can load the existing event data, allow the admin to modify it, and then save the changes

    }
   
  
    public void edited_close()
    {
        edited_panel.SetActive(false);
    }
    public void edited_event_close()
    {
        StartCoroutine("edited_event_close_s");
    }
    IEnumerator edited_event_close_s()
    {
        yield return new WaitForSeconds(0);
        int eventwinner;
        int eventFee;
        
        bool isValid = true;
        string events_Text_fieldzz = events_Text_field1.text;
        if (string.IsNullOrEmpty(event_fee_field1.text))
        {
            warningMessage1.text = "ENTRY FEE CAN NOT BE EMPTY";
            isValid = false;
        }
        else if (!int.TryParse(event_fee_field1.text, out eventFee))
        {
            // Show a warning if the input is not a valid integer
            warningMessage1.text = "PLEASE ENTER A VALID ENTRY FEE (MINIMUM SHOULD BE 10)";
            isValid = false;
        }
        else if (eventFee < 10)
        {
            // Show a warning if the fee is less than the minimum limit
            warningMessage1.text = "THE MINIMUM ENTRY FEE SHOULD BE 10";
            isValid = false;
        }

        // Validate Number of Winners
        if (string.IsNullOrEmpty(Prize_winners1.text))
        {
            warningMessage1.text = "THE NUMBER OF WINNERS CAN NOT BE EMPTY";
            isValid = false;
        }
        else if (!int.TryParse(Prize_winners1.text, out eventwinner))
        {
            // Show a warning if the input is not a valid integer
            warningMessage1.text = "PLEASE ENTER A NUMBER OF WINNERS (1-3)";
            isValid = false;
        }
        else if (eventwinner < 1 || eventwinner > 3)
        {
            // Show a warning if the number of winners is not between 1 and 3
            warningMessage1.text = "THE NUMBER OF WINNERS MUST BE BETWEEN 1 & 3";
            isValid = false;
        }

        if (string.IsNullOrEmpty(events_Text_field1.text))
        {
            warningMessage1.text = "PLEASE ENTER A VALID EVENT NAME";
            isValid = false;
        }

        if (isValid)
        {  
            int event_fee = int.Parse(event_fee_field1.text);
            int prize_winners = int.Parse(Prize_winners1.text);
            warningMessage1.text = "";          
            edited_panel.SetActive(false);
           // print("edited_stringz haris           " + edited_stringz);
           // print("event_fee haris           " + event_fee);
           // print("prize_winners haris           " + prize_winners);
            
            int day = int.Parse(daysDropdown1.options[daysDropdown1.value].text);
            int month = int.Parse(monthsDropdown1.options[monthsDropdown1.value].text);
            int year = int.Parse(yearsDropdown1.options[yearsDropdown1.value].text);
            int hour = int.Parse(hoursDropdown1.options[hoursDropdown1.value].text);
            int minute = int.Parse(minutesDropdown1.options[minutesDropdown1.value].text);
            string ampm = amPmDropdown1.options[amPmDropdown1.value].text;
            // Adjust hour based on AM/PM
            if (ampm == "PM" && hour < 12)
            {
                hour += 12; // Convert PM hour to 24-hour format
            }
            else if (ampm == "AM" && hour == 12)
            {
                hour = 0; // Convert 12 AM to 00 in 24-hour format
            }
            // Create a DateTime object from the selected values
            DateTime localDateTime = new DateTime(year, month, day, hour, minute, 0);
            // Convert to UTC
            DateTime utcDateTime = localDateTime.ToUniversalTime();
            DateTime eventDateTime = utcDateTime;

            // Create a new event in Firebase
            //string newEventID = database_club.Push().Key;
            var newEvent = new Dictionary<string, object>
                    {
                        { "eventName", events_Text_fieldzz }, // You can collect this from a UI input field
                        { "eventDateTime", eventDateTime.ToString("o")}, // Store in ISO 8601 format
                        { "createdBy", GetCurrentUserID() },
                        { "event_fee", event_fee },
                        {"star_btn_for_all","false"},
                        { "start_btn_check_closed", "false"},
                        {"winner_check","false"},
                        {"winner1","name" },
                        {"winner2","name" },
                        {"winner3","name" },
                        {"winner1_prize",1 },
                        {"winner2_prize",1 },
                        {"winner3_prize",1 },
                        {"prize_winners",prize_winners},
                        {"event_runningz","false" },
                        {"event_cancelled","false" }
             };


          
            // database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(edited_stringz).SetValueAsync(newEvent);
            // Update the event in Firebase
            var eventRef = database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(edited_stringz);
            yield return eventRef.SetValueAsync(newEvent).ContinueWith(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    // Handle errors
                    Debug.LogWarning("Failed to update event in the database");
                }
                else if (task.IsCompleted)
                {
                    // Successfully updated event
                    Debug.Log("Event successfully updated in the database");
                }
            });
            // save_close();
          /*
            database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(edited_stringz).Child("eventName").SetValueAsync(events_Text_fieldzz).ContinueWith(task =>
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
            yield return new WaitForSeconds(0.1f);
            StartCoroutine(CheckAdminMemberCoroutine());  
        }
    }   
    public void event_edited_btn()
    {
        date_time_panel.SetActive(true);
    }
    public void RemoveEvent(string eventID)
    {
        // Remove event from Firebase
        database_club.Child("clubs").Child(PlayerPrefs.GetString("club_unique_id")).Child("events").Child(eventID).RemoveValueAsync();
        StartCoroutine(CheckAdminMemberCoroutine());
    }
    private string GetCurrentUserID()
    {
        // Return the current user's ID
        return PlayerPrefs.GetString("UserId"); // Placeholder logic
    }

    private string GetCurrentClubID()
    {
        // Return the current club's ID
        //return "club123"; // Placeholder logic
        return PlayerPrefs.GetString("club_unique_id");
    }
    /// <summary>
    /// ////////////////////////////
    /// time date filler
    /// </summary>
    public void UpdateDateTimeListForNew()
    {
        PopulateHours();
        PopulateMinutes();
        PopulateAmPm();

        PopulateMonths();
        PopulateYears();

        // Add listeners to month and year dropdowns
        monthsDropdown.onValueChanged.AddListener(delegate { UpdateDaysDropdown(); });
        yearsDropdown.onValueChanged.AddListener(delegate { UpdateDaysDropdown(); });

        monthsDropdown1.onValueChanged.AddListener(delegate { UpdateDaysDropdown(); });
        yearsDropdown1.onValueChanged.AddListener(delegate { UpdateDaysDropdown(); });
        // Populate days after months and years are populated
        UpdateDaysDropdown();
    }


    public void SetDateTime_Fixture(string _date, string _time)
    {
        SetDate(_date);
        SetTime(_time);
    }
    void SetDate(string dateString)
    {

        DateTime inputDate;
        if (!DateTime.TryParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out inputDate))
        {
            Debug.LogError("Invalid date format. Please use 'dd/MM/yyyy'.");
            return;
        }


        //   DateTime today = DateTime.Now.Date;

        //if (inputDate >= today)
        // {
        PopulateDropdownsForDate(inputDate);
        //   }
        //  else
        //{
        //    PopulateDropdownsForDate(today);
        // }
    }

    void PopulateDropdownsForDate(DateTime date)
    {
        // Populate months and years
        PopulateMonths();
        PopulateYears();
        UpdateDaysDropdown();

        StartCoroutine(SelectTimeDate(date));
        // Select the specific month and year in the dropdowns
        // monthsDropdown.value = monthsDropdown.options.FindIndex(option => option.text == date.Month.ToString("D2"));

    }
    IEnumerator SelectTimeDate(DateTime date)
    {
        yield return new WaitForSeconds(.5f);
        string month;
        if (date.Month < 10)
        {
            month = "0" + date.Month;
        }
        else
            month = date.Month + "";



        int optionIndex = monthsDropdown.options.FindIndex(option => option.text == month);
        int optionIndex1 = monthsDropdown1.options.FindIndex(option => option.text == month);
        if (optionIndex != -1)
        {
            // Option exists, select it
            monthsDropdown.value = optionIndex;
        }
        if (optionIndex1 != -1)
        {
            // Option exists, select it
            monthsDropdown1.value = optionIndex1;
        }
        //  yearsDropdown.value = yearsDropdown.options.FindIndex(option => option.text == date.Year.ToString());

        optionIndex = yearsDropdown.options.FindIndex(option => option.text == date.Year.ToString());
        optionIndex1 = yearsDropdown1.options.FindIndex(option => option.text == date.Year.ToString());

        if (optionIndex != -1)
        {
            // Option exists, select it
            yearsDropdown.value = optionIndex;
        }
        if (optionIndex1 != -1)
        {
            // Option exists, select it
            yearsDropdown1.value = optionIndex1;
        }

        // Update days dropdown based on the selected month and year
        UpdateDaysDropdown();

        // Select the specific day in the dropdown
        // daysDropdown.value = daysDropdown.options.FindIndex(option => option.text == date.Day.ToString("D2"));

        string day;
        if (date.Day < 10)
        {
            day = "0" + date.Day;
        }
        else
            day = date.Day + "";

        Debug.Log(day);

        optionIndex = daysDropdown.options.FindIndex(option => option.text == day);
        optionIndex1 = daysDropdown1.options.FindIndex(option => option.text == day);

        if (optionIndex != -1)
        {
            // Option exists, select it
            daysDropdown.value = optionIndex;
        }
        if (optionIndex1 != -1)
        {
            // Option exists, select it
            daysDropdown1.value = optionIndex1;
        }
    }

    void SetTime(string timeString)
    {
        DateTime inputTime;
        //if (!DateTime.TryParseExact(timeString, "hh:mm tt", null, System.Globalization.DateTimeStyles.None, out inputTime))
        if (!DateTime.TryParseExact(timeString, "hh:mm tt", null, System.Globalization.DateTimeStyles.AdjustToUniversal, out inputTime))
        {
            Debug.LogError("Invalid time format. Please use 'HH:MM AM/PM'.");
            return;
        }

        // Populate hours, minutes, and AM/PM
        PopulateHours();
        PopulateMinutes();
        PopulateAmPm();

        StartCoroutine(setTimeWait(inputTime));


    }
    IEnumerator setTimeWait(DateTime inputTime)
    {
        yield return new WaitForSeconds(0.2f);
        // Select the specific hour, minute, and AM/PM in the dropdowns
        hoursDropdown.value = hoursDropdown.options.FindIndex(option => option.text == inputTime.ToString("hh"));
        minutesDropdown.value = minutesDropdown.options.FindIndex(option => option.text == inputTime.ToString("mm"));
        amPmDropdown.value = amPmDropdown.options.FindIndex(option => option.text == inputTime.ToString("tt"));

        hoursDropdown1.value = hoursDropdown1.options.FindIndex(option => option.text == inputTime.ToString("hh"));
        minutesDropdown1.value = minutesDropdown1.options.FindIndex(option => option.text == inputTime.ToString("mm"));
        amPmDropdown1.value = amPmDropdown1.options.FindIndex(option => option.text == inputTime.ToString("tt"));

    }
    void PopulateHours()
    {
        List<string> hoursOptions = new List<string>();
        for (int i = 1; i <= 12; i++)
        {
            hoursOptions.Add(i.ToString("D2"));
        }
        List<string> hoursOptions1 = new List<string>();
        for (int i = 1; i <= 12; i++)
        {
            hoursOptions1.Add(i.ToString("D2"));
        }
        if (hoursDropdown != null)
        {
            hoursDropdown.ClearOptions();
            hoursDropdown.AddOptions(hoursOptions);
        }
        if (hoursDropdown1 != null)
        {
            hoursDropdown1.ClearOptions();
            hoursDropdown1.AddOptions(hoursOptions1);
        }
    }

    void PopulateMinutes()
    {
        List<string> minutesOptions = new List<string>();
        for (int i = 0; i < 60; i++)
        {
            minutesOptions.Add(i.ToString("D2"));
        }
        if (minutesDropdown != null)
        {
            minutesDropdown.ClearOptions();
            minutesDropdown.AddOptions(minutesOptions);
        }

        List<string> minutesOptions1 = new List<string>();
        for (int i = 0; i < 60; i++)
        {
            minutesOptions1.Add(i.ToString("D2"));
        }
        if (minutesDropdown1 != null)
        {
            minutesDropdown1.ClearOptions();
            minutesDropdown1.AddOptions(minutesOptions1);
        }
    }

    void PopulateAmPm()
    {
        List<string> amPmOptions = new List<string> { "AM", "PM" };
        if (amPmDropdown != null)
        {
            amPmDropdown.ClearOptions();
            amPmDropdown.AddOptions(amPmOptions);
        }

        List<string> amPmOptions1 = new List<string> { "AM", "PM" };
        if (amPmDropdown1 != null)
        {
            amPmDropdown1.ClearOptions();
            amPmDropdown1.AddOptions(amPmOptions1);
        }
    }

    void PopulateMonths()
    {
        List<string> monthsOptions = new List<string>();
        int currentMonth = DateTime.Now.Month;

        for (int i = currentMonth; i <= 12; i++)
        {
            monthsOptions.Add(i.ToString("D2"));
        }
        if (monthsDropdown != null)
        {
            monthsDropdown.ClearOptions();
            monthsDropdown.AddOptions(monthsOptions);
        }

        List<string> monthsOptions1 = new List<string>();
        int currentMonth1 = DateTime.Now.Month;

        for (int i = currentMonth1; i <= 12; i++)
        {
            monthsOptions1.Add(i.ToString("D2"));
        }
        if (monthsDropdown1 != null)
        {
            monthsDropdown1.ClearOptions();
            monthsDropdown1.AddOptions(monthsOptions1);
        }
    }

    void PopulateYears()
    {
        List<string> yearsOptions = new List<string>();
        int currentYear = DateTime.Now.Year;

        yearsOptions.Add(currentYear.ToString());
        yearsOptions.Add((currentYear + 1).ToString());
        if (yearsDropdown != null)
        {
            yearsDropdown.ClearOptions();
            yearsDropdown.AddOptions(yearsOptions);
        }
        List<string> yearsOptions1 = new List<string>();
        int currentYear1 = DateTime.Now.Year;

        yearsOptions1.Add(currentYear1.ToString());
        yearsOptions1.Add((currentYear1 + 1).ToString());
        if (yearsDropdown1 != null)
        {
            yearsDropdown1.ClearOptions();
            yearsDropdown1.AddOptions(yearsOptions1);
        }
    }

    public void UpdateDaysDropdown()
    {
        int selectedMonth = int.Parse(monthsDropdown.options[monthsDropdown.value].text);
        int selectedYear = int.Parse(yearsDropdown.options[yearsDropdown.value].text);

        int daysInMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);

        int selectedMonth1 = int.Parse(monthsDropdown1.options[monthsDropdown1.value].text);
        int selectedYear1 = int.Parse(yearsDropdown1.options[yearsDropdown1.value].text);

        int daysInMonth1 = DateTime.DaysInMonth(selectedYear1, selectedMonth1);

        List<string> daysOptions = new List<string>();
        int currentDay = DateTime.Now.Day;

        // Populate days based on current month and year
        int startDay = (selectedMonth == DateTime.Now.Month && selectedYear == DateTime.Now.Year) ? currentDay : 1;

        List<string> daysOptions1 = new List<string>();
        int currentDay1 = DateTime.Now.Day;

        // Populate days based on current month and year
        int startDay1 = (selectedMonth1 == DateTime.Now.Month && selectedYear1 == DateTime.Now.Year) ? currentDay1 : 1;

        for (int i = startDay; i <= daysInMonth; i++)
        {
            daysOptions.Add(i.ToString("D2"));
        }
        for (int i = startDay1; i <= daysInMonth1; i++)
        {
            daysOptions1.Add(i.ToString("D2"));
        }
        if (daysDropdown != null)
        {
            daysDropdown.ClearOptions();
            daysDropdown.AddOptions(daysOptions);
        }
        if (daysDropdown1 != null)
        {
            daysDropdown1.ClearOptions();
            daysDropdown1.AddOptions(daysOptions1);
        }
    }

    public string GetSelectedDate()
    {
        string selectedDate = daysDropdown.options[daysDropdown.value].text + "/" + monthsDropdown.options[monthsDropdown.value].text + "/" + yearsDropdown.options[yearsDropdown.value].text;
        return selectedDate;
    }
    public string GetSelectedTime()
    {
        string selectedTime = hoursDropdown.options[hoursDropdown.value].text + ":" + minutesDropdown.options[minutesDropdown.value].text + " " + amPmDropdown.options[amPmDropdown.value].text;
        return selectedTime;
    }
    public string GetSelectedDate2()
    {
        string selectedDate1 = daysDropdown1.options[daysDropdown1.value].text + "/" + monthsDropdown1.options[monthsDropdown1.value].text + "/" + yearsDropdown1.options[yearsDropdown1.value].text;
        return selectedDate1;
    }
    public string GetSelectedTime2()
    {
        string selectedTime1 = hoursDropdown1.options[hoursDropdown1.value].text + ":" + minutesDropdown1.options[minutesDropdown1.value].text + " " + amPmDropdown1.options[amPmDropdown1.value].text;
        return selectedTime1;
    }
    private void Update()
    {
      //  print("more_uniqunesmore_uniqunes      " + more_uniqunes);
    }
}