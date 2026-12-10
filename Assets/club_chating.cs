using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class club_chating : MonoBehaviour
{
    private DatabaseReference databaseReference;
    public TMP_InputField messageInputField;
    public Button sendButton;
    public TMP_Text chatBox;
   // public TMP_Text unreadMessageCounter;
    public string userId;
    public string currentClubID;


    private List<string> messagesList = new List<string>();
    private List<string> currentListners = new List<string>();

    private void OnEnable()
    {
       // print("OnEnableOnEnableOnEnableOnEnable");
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => {
            FirebaseApp app = FirebaseApp.DefaultInstance;
            databaseReference = FirebaseDatabase.DefaultInstance.RootReference;

            // Assume currentClubID is set somewhere here
            currentClubID = PlayerPrefs.GetString("club_unique_id");// Replace with actual logic to get the current club ID


        });
       // databaseReference = FirebaseDatabase.DefaultInstance.RootReference;       
        //userId = PlayerPrefs.GetString("admin_main_key");
         currentClubID = PlayerPrefs.GetString("club_unique_id");

         messagesList.Clear();
         chatBox.text = "";
       // databaseReference = FirebaseDatabase.DefaultInstance.RootReference;
        // ListenForMessagesAcrossClubs();       
    }
    public void switching_club()
    {      
        messagesList.Clear();
        chatBox.text = "";
        currentClubID = PlayerPrefs.GetString("club_unique_id");
        SwitchClub(currentClubID);
        userId = PlayerPrefs.GetString("admin_main_key");
       // currentClubID = PlayerPrefs.GetString("club_unique_id");
        ListenForMessagesAcrossClubs(); 
    }
    public void btn2()
    {
        messagesList.Clear();
        chatBox.text = "";
        SwitchClub(currentClubID);
        userId = PlayerPrefs.GetString("admin_main_key");
        currentClubID = PlayerPrefs.GetString("club_unique_id");
        ListenForMessagesAcrossClubs();      
    }   
    public void SendMessage()
    {

        if (string.IsNullOrEmpty(messageInputField.text))
            return;

        // Get current timestamp
       // long timestamp = System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        IDictionary<string, object> msges = new Dictionary<string, object>();
        msges.Add("userId", userId);
        msges.Add("senderNickname", PlayerPrefs.GetString("Username"));
        msges.Add("text", messageInputField.text);
       // msges.Add("timestamp", timestamp);
        // Create a new message entry
        DatabaseReference messageRef = databaseReference.Child("clubs").Child(currentClubID).Child("messages").Push();
        messageRef.UpdateChildrenAsync(msges);

        // Clear the input field
        messageInputField.text = "";
    }
    private void ListenForMessagesAcrossClubs()
    {

        if (currentListners.Count > 0 && currentListners.Contains(currentClubID))
        {
            GetData();
            return;
        }
        else
        {
            Debug.Log(" create new listner ddddddddddddddddd" + currentClubID);
            currentListners.Add(currentClubID);

            StartCoroutine("InitializeMessagesNode");

            //DatabaseReference messagesRef = databaseReference.Child("clubs").Child(currentClubID).Child("messages");
            
           
           // messagesRef.ChildAdded += (messageSender, messageArgs) => {
           //     HandleNewMessageAdded(currentClubID, messageArgs.Snapshot);
           // };
            
        }
    }

    IEnumerator InitializeMessagesNode()
    {
        yield return new WaitForSeconds(1);
        /*
        if (databaseReference == null || string.IsNullOrEmpty(currentClubID))
        {
            Debug.LogError("Database reference or currentClubID is null. Ensure they are initialized correctly.");
            return;
        }
        */
        DatabaseReference messagesRef = databaseReference.Child("clubs").Child(currentClubID).Child("messages");

        // Check if the 'messages' node exists
        messagesRef.GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                if (!snapshot.Exists)
                {
                    // The 'messages' node does not exist, create it
                    messagesRef.SetValueAsync("initial").ContinueWithOnMainThread(createTask =>
                    {
                        if (createTask.IsCompleted)
                        {
                            Debug.Log("Messages node created successfully.");

                            DatabaseReference messagesRef = databaseReference.Child("clubs").Child(currentClubID).Child("messages");


                            messagesRef.ChildAdded += (messageSender, messageArgs) => {
                                HandleNewMessageAdded(currentClubID, messageArgs.Snapshot);
                            };
                        }
                        else
                        {
                            Debug.LogError("Failed to create messages node: " + createTask.Exception);
                        }
                    });
                }
                else
                {
                    Debug.Log("Messages node already exists.");
                    DatabaseReference messagesRef = databaseReference.Child("clubs").Child(currentClubID).Child("messages");


                    messagesRef.ChildAdded += (messageSender, messageArgs) => {
                        HandleNewMessageAdded(currentClubID, messageArgs.Snapshot);
                    };
                }
            }
            else
            {
                Debug.LogError("Failed to check messages node existence: " + task.Exception);
            }
        });
    }


    private void HandleNewMessageAdded(string clubID, DataSnapshot args)
    {


        // Check if the message is from the currently active club
        if (clubID == currentClubID)
        {
           // Debug.Log("New message in current club: " + args.Key);
          //  Debug.Log("Message data: " + args.GetRawJsonValue());
            string userName = args.Child("senderNickname").Value.ToString();
            string content = args.Child("text").Value.ToString();
           // long timestamp = long.Parse(args.Child("timestamp").Value.ToString());
            // Format message
            string formattedMessage = $"{userName}: {content}";

            // Add to chat box
            messagesList.Add(formattedMessage);
            chatBox.text += formattedMessage + "\n";

            // Process the message data as needed
        }
        else
        {
            Debug.Log("Message from another club ignored: " + clubID);
        }
    }
    public void GetData()
    {
        StartCoroutine(GetMassages(currentClubID));
    }
    IEnumerator GetMassages(string clubID)
    {
        var task = FirebaseDatabase.DefaultInstance
       .GetReference("clubs").Child(clubID).Child("messages")
       .GetValueAsync();
        yield return new WaitUntil(predicate: () => task.IsCompleted);
        {
            if (task.IsFaulted)
            {
                Debug.Log("error");
            }
            else if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                foreach (DataSnapshot eachMassage in snapshot.Children)
                {
                    string userName = eachMassage.Child("senderNickname").Value.ToString();
                    string content = eachMassage.Child("text").Value.ToString();
                  //  long timestamp = long.Parse(eachMassage.Child("timestamp").Value.ToString());
                    // Format message
                    string formattedMessage = $"{userName}: {content}";

                    // Add to chat box
                    messagesList.Add(formattedMessage);
                    chatBox.text += formattedMessage + "\n";
                }
            }

        }
    }
    // Method to switch clubs and update the current club ID
    public void SwitchClub(string newClubID)
    {
        currentClubID = newClubID;
     //   Debug.Log("Switched to club: " + newClubID);
    }
}
