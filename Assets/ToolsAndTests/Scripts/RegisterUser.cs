using System.Collections;
using UnityEngine;
using Firebase.Auth;
using Firebase;
using UnityEngine.UI;
using Firebase.Database;
//using Firebase.Unity.Editor;
using UnityEngine.SceneManagement;
using System;

public class RegisterUser : MonoBehaviour
{
    [SerializeField]
    InputField emailF;
    [SerializeField]
    InputField passF;
    [SerializeField]
    DatabaseReference reference;
    [SerializeField]
    Text confirmationText;
    [SerializeField]
    Text confirmationBText;
    public Text userNameText;

    public GameObject loginBtn;

    [SerializeField]
    GameObject logoutBtn;
    // public GameObject signUpPanel;
    //public GameObject loginPanel;
    
    public GameObject waitForResponse;
    public GameObject multiplayerlevelSelection;
    public GameObject loginSignUpScreens;


  

    private void Awake()
    {
       // PlayerPrefs.SetInt("TinvitedFriend", 0);
    }
    // Start is called before the first frame update
    void Start()
    {
        

        // Set up the Editor before calling into the realtime database.
    //    FirebaseApp.DefaultInstance.SetEditorDatabaseUrl(PlayerPrefManager.GetPath());

        // Get the root reference location of the database.
        reference = FirebaseDatabase.DefaultInstance.RootReference;

        initilize();

    }
    void initilize()
    {
        
        var auth = FirebaseAuth.DefaultInstance;
        if (auth.CurrentUser != null && PlayerPrefs.GetString("Username") != "")
        {
            loginBtn.SetActive(false);
            logoutBtn.SetActive(true);
            CheckRefCodeUsed();
        }
        else
        {
            loginBtn.SetActive(true);
            logoutBtn.SetActive(false);
        }
    }
    public void CheckAlreadySignin()
    {
        var auth = FirebaseAuth.DefaultInstance;
        if (auth.CurrentUser != null && PlayerPrefs.GetString("Username") != "")
        {
            multiplayerlevelSelection.SetActive(true);
        }
        else
        {
            loginSignUpScreens.SetActive(true);
        }
    }
    public bool CheckAccountStatus()
    {
        var auth = FirebaseAuth.DefaultInstance;
        if (auth.CurrentUser != null && PlayerPrefs.GetString("Username") != "")
        {
            return true;
        }
        else
        {
            return false;
        }
    }

  
   
 
  
    
    int count = 0;

    //void GenrateRefCode()
    //{
    //    if (FirebaseAuth.DefaultInstance.CurrentUser != null)
    //    {
    //        string randCode="";
    //        string abc = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    //        for(int i=0;i<6;i++)
    //        {
    //            int randCheck = UnityEngine.Random.Range(0, 2);
    //            if (randCheck == 1)
    //            {
    //                int rand = UnityEngine.Random.Range(0, 26);
    //                randCode = randCode + abc[rand];
    //            }
    //            else
    //            {
    //                int rand = UnityEngine.Random.Range(0, 10);
    //                randCode = randCode + rand;
    //            }
    //        }
    //        string uname = PlayerPrefManager.GetplayerName();
    //        PlayerPrefManager.SetRefCode(randCode);
    //        reference.Child("refrels").Child(randCode).Child("username").SetValueAsync(PlayerPrefManager.GetplayerName());
    //        GameObject.Find("GameManager").GetComponent<SocialSharingHandler>().shareInitialized();
    //    }
    //}
    public void GetRewardRequest(string refCode)
    {
        StartCoroutine(GetReward(refCode));
    }
    IEnumerator GetReward(string referalCode)
    {
        if (FirebaseAuth.DefaultInstance.CurrentUser != null)
        {
            var task = FirebaseDatabase.DefaultInstance
       .GetReference("users")
       .GetValueAsync();
            yield return new WaitUntil(predicate: () => task.IsCompleted);
            {
                if (task.IsFaulted)
                {
                    
                }
                else if (task.IsCompleted)
                {
                    DataSnapshot snapshot = task.Result;
                    if(snapshot.HasChild(referalCode))
                    {
                        var senderName = reference.Child("users").Child(referalCode).GetValueAsync();
                        yield return new WaitUntil(predicate: () => senderName.IsCompleted);
                        if (senderName.IsCompleted)
                        {
                            DataSnapshot data = senderName.Result;
                            IDictionary dictUser = (IDictionary)data.Value;
                            string tempuserName = "" + dictUser["username"];
                            PlayerPrefs.SetInt("EXP", PlayerPrefs.GetInt("EXP") + 10);
                            //StartCoroutine(RefNotification("Invitation code successful ! 10 Points Rewarded"));
                            StartCoroutine(GiveRewardToSender(tempuserName));
                        }
                    }
                    
                }

            }
        }
    }
    IEnumerator GiveRewardToSender(string senderName)
    {
        if (FirebaseAuth.DefaultInstance.CurrentUser != null)
        {
            var task = FirebaseDatabase.DefaultInstance
       .GetReference("users")
       .GetValueAsync();
            yield return new WaitUntil(predicate: () => task.IsCompleted);
            {
                if (task.IsFaulted)
                {

                }
                else if (task.IsCompleted)
                {
                    DataSnapshot snapshot = task.Result;
                    if (snapshot.HasChild(senderName))
                    {
                        var personalData = reference.Child("users").Child(senderName).GetValueAsync();
                        yield return new WaitUntil(predicate: () => personalData.IsCompleted);
                        if (personalData.IsCompleted)
                        {
                            DataSnapshot data = personalData.Result;
                            IDictionary dictUser = (IDictionary)data.Value;
                            string bounus = "" + dictUser["refbounus"];
                            int addBounce = int.Parse(bounus)+10;
                            reference.Child("users").Child(senderName).Child("refbounus").SetValueAsync(addBounce+"");

                        }
                    }

                }

            }
        }
    }
    bool getreward = false;
    public void CheckRefCodeUsed()
    {
        StartCoroutine(CheckCodeUsed());
    }
    IEnumerator CheckCodeUsed()
    {
        
        yield return new WaitForSeconds(2f);
        if (FirebaseAuth.DefaultInstance.CurrentUser != null)
        {
            var currentUser = FirebaseAuth.DefaultInstance.CurrentUser;
            string userId = currentUser.UserId;
            int rewardreccived = 0;
            var task = FirebaseDatabase.DefaultInstance
           .GetReference("users").Child(PlayerPrefs.GetString("Username"))
           .GetValueAsync();
            yield return new WaitUntil(predicate: () => task.IsCompleted);
            {
                if (task.IsFaulted)
                {
                }
                else if (task.IsCompleted)
                {
                    DataSnapshot snapshot = task.Result;
                    IDictionary dictUser = (IDictionary)snapshot.Value;
                    string bonus = "" + dictUser["refbounus"];
                    rewardreccived = int.Parse(bonus);
                    // Debug.Log(rewardreccived + "Not Null " + PlayerPrefManager.GetplayerName());

                    if (rewardreccived > 0 && getreward == false)
                    {
                        getreward = true;
                        int countRefUsed = (int.Parse(bonus)) / 10;
                        StartCoroutine(RefNotification("Invitation Code Redeem " + countRefUsed + " Time." + rewardreccived + " Points Rewarded."));
                        PlayerPrefs.SetInt("RefCode", 1);
                        //PlayerPrefManagerAchivment.SetInvitedFriendsCount(countRefUsed);
                        PlayerPrefs.SetInt("EXP", (rewardreccived));
                        reference.Child("users").Child(PlayerPrefs.GetString("Username")).Child("refbounus").SetValueAsync(0);
                    }
                }

            }
        }
        yield return new WaitForSeconds(2f);
        getreward = false;


    }
    [SerializeField]
    GameObject notificationBox;

    [SerializeField]
    Text notificationText;
    IEnumerator RefNotification(string notificationMsg)
    {
        notificationText.text = notificationMsg;
        notificationBox.SetActive(true);
        yield return new WaitForSeconds(4f);
        notificationBox.SetActive(false);
    }
}
