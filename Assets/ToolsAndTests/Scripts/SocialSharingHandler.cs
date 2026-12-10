using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.IO;
using TMPro;
using Firebase;
using Firebase.Database;
using Firebase.Auth;

public class SocialSharingHandler : MonoBehaviour
{
    //Social Sharing Screen
    [SerializeField]
    GameObject sendInvite;
    //[SerializeField]
    //GameObject useRefCodePanel;
    [SerializeField]
    TextMeshProUGUI _messageBox;
    [SerializeField]
    TextMeshProUGUI _myReferralCode_tmp;
    [SerializeField]
    private TMP_InputField refcodeInput;

    private DatabaseReference _databaseReference;
    private DatabaseReference _referralDatabase;
    private FirebaseAuth FirebaseAuth;
    bool useRefCheck = true;

    Text scoreText;

    private string _referralCode;
    private int _isReferralCodeUsed;
    private FindFriendsExample _findFriendsExample;
    [SerializeField]
    private List<string> usersList = new List<string>();
    [SerializeField]
    private Button _claim_btn;

    private bool _isUserFound;

    private void Awake()
    {
        
    }

    private void Start()
    {
      //  Invoke(nameof(InitializeSocialFirebaseData), 0.5f);
    }

    public void InitializeSocialFirebaseData()
    {

        _databaseReference = FirebaseDatabase.DefaultInstance.RootReference;
        
        
        _referralCode = PlayerPrefs.GetString("Username");
        _myReferralCode_tmp.text = _referralCode;
        StartCoroutine(VerifyBonus());
        StartCoroutine(IE_CheckCodeUsed());
        if (_referralCode != "")
        {
            sendInvite.SetActive(true);
            //if (_isReferralCodeUsed == 1)
            //{
            //    refcodeInput.gameObject.SetActive(false);
            //    _claim_btn.gameObject.SetActive(false);
            //    //useRefCodePanel.SetActive(true);
            //}
        }



    }

    public void OnAddReferralCode()
    {
        //StartCoroutine(VerifyRefCode(refcodeInput.text));

        //_referralCode = PlayerPrefs.GetString("RefCode");
        if (_isReferralCodeUsed == 0)
        {
            StartCoroutine(VerifyRefCode(refcodeInput.text));
        }

    }

    public void SendInvite()
    {
        if (_referralCode != "")
        {
            string messageBox = "Hay Play this game using this referal code: " + _referralCode + " and win 10 extra points";
            StartCoroutine(TakeScreenshotAndShare(false, messageBox));
        }
        else
        {
            _messageBox.text = "you need to log in First";
            _messageBox.gameObject.transform.parent.gameObject.SetActive(true);
        }
    }

    public void UseRef()
    {
        if (useRefCheck == true)
        {
            _messageBox.text = "Verifing Code! Wait";
            _messageBox.gameObject.transform.parent.gameObject.SetActive(true);
            useRefCheck = false;
            string refcode = refcodeInput.text;
            StartCoroutine(VerifyRefCode(refcode));
        }
    }

    private void GetUsers(object sender, ValueChangedEventArgs args)
    {   

       // print("get users");
        usersList.Clear();
        DataSnapshot snapshot = args.Snapshot;
        if (snapshot != null/* && snapshot.Exists*/)
        {
            foreach (DataSnapshot topSnapshot in snapshot.Children)
            {
                DataSnapshot ScriptIsnapma = topSnapshot.Child("username");
                string user = ScriptIsnapma != null && ScriptIsnapma.Value != null ? ScriptIsnapma.Value.ToString() : "Unknown Script";
                usersList.Add(user);
                //var bonus = topSnapshot.Child("username").Child("refbounus");
                //Debug.Log(bonus);
                ////if(bonus.Value.ToString() != "")
                ////{

                ////}
                ////else
                ////{
                   
                ////}
                ////var bonusVal = bonus.Value.ToString();
                
            }
        }
    }

    public IEnumerator VerifyBonus()
    {
        _databaseReference = FirebaseDatabase.DefaultInstance.RootReference;


        if (FirebaseAuth.DefaultInstance.CurrentUser != null)
        {
            var task = FirebaseDatabase.DefaultInstance
            .GetReference("ReferralCode").Child(PlayerPrefs.GetString("Username"))
            .GetValueAsync();
            //var reference = FirebaseDatabase.DefaultInstance
            //.GetReference("users");
            yield return new WaitForSeconds(5f);
            yield return new WaitUntil(predicate: () => task.IsCompleted);
            {
                if (task.IsFaulted)
                {

                }
                else if (task.IsCompleted)
                {   
                    
                    DataSnapshot snapshot = task.Result.Child("refbounus");
                    if(snapshot.Exists)
                    {   
                        if(Convert.ToInt32(snapshot.Value.ToString()) > 0)
                        {
                            _messageBox.transform.parent.gameObject.SetActive(true);
                            _messageBox.text = "You Received " + snapshot.Value.ToString() + " extra points by using referral code";
                            Debug.Log("Referral Received");
                            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + Convert.ToInt32(snapshot.Value.ToString()));
                            PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") +Convert.ToInt32(snapshot.Value.ToString()));
                            DataCollector.instance.setCoins();
                            DataCollector.instance.SetValues();
                            _databaseReference.Child("ReferralCode").Child(PlayerPrefs.GetString("Username")).Child("refbounus").SetValueAsync(0 + "");
                            yield return new WaitForSeconds(2f);
                            _messageBox.transform.parent.gameObject.SetActive(false);
                        }     
                    }
                }
            }
        }
    }

    public IEnumerator IE_CheckCodeUsed()
    {
        yield return new WaitForSeconds(1f);
        if (PlayerPrefs.GetInt("RefCodeUsed") == 0)
        {
            _claim_btn.gameObject.SetActive(true);
            refcodeInput.gameObject.SetActive(true);
        }
        else
        {
            _claim_btn.gameObject.SetActive(false);
            refcodeInput.gameObject.SetActive(false);
        }

        var task = _databaseReference.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("RefferalCodeUsed").GetValueAsync();
        yield return new WaitForSeconds(1f);

        yield return new WaitUntil(predicate: () => task.IsCompleted);
        {
            if (task.IsFaulted)
            {
                Debug.Log("faulted");
            }
            else if (task.IsCompleted)
            {
                DataSnapshot codeUsedSnapshot = task.Result;
                Debug.Log(codeUsedSnapshot);
                if(codeUsedSnapshot.Exists)
                {
                    Debug.Log("CodeUsedDataExists");
                    int dataValue = Convert.ToInt32(codeUsedSnapshot.Value.ToString());
                    if(dataValue == 1)
                    {
                        _claim_btn.gameObject.SetActive(false);
                        refcodeInput.gameObject.SetActive(false);
                        PlayerPrefs.SetInt("RefCodeUsed", 1);
                    }
                    else
                    {
                        _claim_btn.gameObject.SetActive(true);
                        refcodeInput.gameObject.SetActive(true);
                        PlayerPrefs.SetInt("RefCodeUsed", 0);
                    }

                }
                else
                {
                    _claim_btn.gameObject.SetActive(true);
                    refcodeInput.gameObject.SetActive(true);
                }
            }
        }

       
    }

    IEnumerator VerifyRefCode(string refcode)
    {
        if (refcode == PlayerPrefs.GetString("Username"))
        {
            _messageBox.transform.parent.gameObject.SetActive(true);
            _messageBox.text = "You cannot use your own Referral Code";
            yield return new WaitForSeconds(2f);
            _messageBox.transform.parent.gameObject.SetActive(false);
            yield break;
        }

        var task = FirebaseDatabase.DefaultInstance.GetReference("users").GetValueAsync();
        //yield return new WaitForSeconds(2f);
        yield return new WaitUntil(predicate: () => task.IsCompleted);
        {
            if (task.IsFaulted)
            {

            }
            else if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                yield return new WaitForSeconds(2);
                if(snapshot.HasChild("username"))
                {
                    Debug.Log("Child found");
                }


                foreach(DataSnapshot data in snapshot.Children)
                {
                    DataSnapshot userSnapshot = data.Child("username");

                    Debug.Log(userSnapshot);
                    if(userSnapshot.Exists)
                    {
                        if (userSnapshot.Value.ToString() == refcode)
                        {
                            Debug.Log("Refcode used");
                            Debug.Log("UserVerified");
                            _messageBox.gameObject.transform.parent.gameObject.SetActive(true);
                            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 10);
                            PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") +10);
                            DataCollector.instance.SetValues();
                            //DataCollector.instance.setCoins();
                            _messageBox.text = "Yahoo! you got 10 extra points";
                            StartCoroutine(GiveRewardToSender(refcode));
                            _isReferralCodeUsed = 1;
                            _claim_btn.gameObject.SetActive(false);
                            refcodeInput.gameObject.SetActive(false);
                            PlayerPrefs.SetInt("RefCodeUsed", _isReferralCodeUsed);
                            _databaseReference.Child("users").Child(PlayerPrefs.GetString("UserId")).Child("RefferalCodeUsed").SetValueAsync(_isReferralCodeUsed).ContinueWith(task =>
                            {
                                if (task.IsCanceled || task.IsFaulted)
                                {
                                    // If there are errors, handle them
                                    Debug.LogWarning("Failed to save username to the database");
                                }
                                else if (task.IsCompleted)
                                {

                                    // Refferal code used
                                    Debug.Log("Referral code used and saved");
                                }
                            });

                            yield return new WaitForSeconds(2f);
                            _messageBox.gameObject.transform.parent.gameObject.SetActive(false);
                            _isUserFound = true;
                            break;
                        }    
                        else
                        {
                            _isUserFound = false;
                            continue;
                        }
                    }  
                }

                if(_isUserFound == false)
                {
                    _messageBox.transform.parent.gameObject.SetActive(true);
                    _messageBox.text = "This Referral Code " + refcode + " does not exist";
                    yield return new WaitForSeconds(2f);
                    _messageBox.transform.parent.gameObject.SetActive(false);
                }
            }
        }

      
        //regUser.GetRewardRequest(refcode);
        /*
        Debug.Log("UserVerified");
        _messageBox.gameObject.transform.parent.gameObject.SetActive(true);
        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 10);
        _messageBox.text = "Yahoo! you got 10 extra points";
        StartCoroutine(GiveRewardToSender(refcode));
        PlayerPrefs.SetInt("RefCodeUsed", 1);

        yield return new WaitForSeconds(2f);
        _messageBox.gameObject.transform.parent.gameObject.SetActive(false);
        */
        
    }



    public void ShareScore()
    {
        string _messageBox = "Play this game and beat my score if you can " + PlayerPrefs.GetInt("EXP");
        try
        {
            StartCoroutine(TakeScreenshotAndShare(false, _messageBox));
        }
        catch (System.Exception ex)
        {
            //   temptext.text = "ex" + ex;
        }
    }


    public void ShareReferralCode()
    {
        string _messageBox = "Invite me using this code " + _referralCode;
        try
        {
            StartCoroutine(TakeScreenshotAndShare(false, _messageBox));
        }
        catch (System.Exception ex)
        {
            //   temptext.text = "ex" + ex;
        }
    }

    private IEnumerator GiveRewardToSender(string senderName)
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

                    foreach(DataSnapshot data in snapshot.Children)
                    {
                        DataSnapshot user = data.Child("username");
                        if (user.Exists)
                        {
                            if (senderName == user.Value.ToString())
                            {

                                var getSenderData = _databaseReference.Child("ReferralCode").Child(senderName).Child("refbounus").GetValueAsync();
                                yield return new WaitForSeconds(2f);
                                if (getSenderData.IsCompleted)
                                {
                                    DataSnapshot dataSnapshot = getSenderData.Result;
                                    
                                    int prevBonus = dataSnapshot.Exists ? Convert.ToInt32(dataSnapshot.Value.ToString()) : 0;
                                    int addBonus = prevBonus + 10;
                                    _databaseReference.Child("ReferralCode").Child(senderName).Child("refbounus").SetValueAsync(addBonus + "");
                                   // print("send");
                                    break;
                                }

                            }
                        }
                    }
                }

            }
        }
    }

    private IEnumerator TakeScreenshotAndShare(bool sendImage, string message)
    {
        string applink = " app link";
        yield return new WaitForEndOfFrame();
        if (sendImage == true)
        {
            Texture2D ss = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            ss.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
            ss.Apply();

            string filePath = Path.Combine(Application.temporaryCachePath, "shared img.png");
            File.WriteAllBytes(filePath, ss.EncodeToPNG());

            // To avoid memory leaks
            Destroy(ss);
            new NativeShare().AddFile(filePath)
            .SetSubject("Subject goes here").SetText(message + applink)
            .SetCallback((result, shareTarget) => Debug.Log("Share result: " + result + ", selected app: " + shareTarget))
            .Share();
        }
        else
        {
            try
            {
                new NativeShare()
                    .SetSubject("Subject goes here").SetText(message + applink)
                    .SetCallback((result, shareTarget) => Debug.Log("Share result: " + result + ", selected app: " + shareTarget))
                    .Share();
            }
            catch (System.Exception ex)
            {
                // temptext.text = "ex" + ex;
            }

        }

        // Share on WhatsApp only, if installed (Android only)
        //if( NativeShare.TargetExists( "com.whatsapp" ) )
        //	new NativeShare().AddFile( filePath ).AddTarget( "com.whatsapp" ).Share();
    }
    public void RateUS()
    {
        Application.OpenURL("");
    }
}
