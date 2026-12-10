using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Google;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Firebase.Database;
using TMPro;

public class AuthManager : MonoBehaviour
{
    public List<string> USernames = new List<string>();
    //Firebase variables
    [Header("Firebase")]
    public DependencyStatus dependencyStatus;
    public FirebaseAuth auth;
    public FirebaseUser User;
    [SerializeField]
    private SocialSharingHandler _socialSharingHandler;
    DatabaseReference databaseRef;
    DatabaseReference databaseRefusers;

    //Login variables
    [Header("Login")]
    public TMP_InputField emailLoginField;
    public TMP_InputField passwordLoginField;

    //Register variables
    [Header("Register")]
    public TMP_InputField usernameRegisterField;
    public TMP_InputField emailRegisterField;
    public TMP_InputField passwordRegisterField;
    public TMP_InputField passwordRegisterVerifyField;
    public GameObject login_panel, main_panel, loadingimage;
    public static AuthManager instance;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        /**
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        */
        /**
        if (PlayerPrefs.GetString("logout_now") == "done")
        {
            ///logout();
            login_panel.SetActive(true);
            main_panel.SetActive(false);
            PlayerPrefs.SetString("logout_now", "no");
        }
        **/
        loadingimage.SetActive(false);
        PlayerPrefs.SetInt("check_changed_firbase", 0);
        dbref = FirebaseDatabase.DefaultInstance.RootReference;
      //   configuration = new GoogleSignInConfiguration { WebClientId = webClientId, RequestEmail = true, RequestIdToken = true };
        //Check that all of the necessary dependencies for Firebase are present on the system
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                //If they are avalible Initialize Firebase
                InitializeFirebase();
            }
            else
            {
                Debug.LogError("Could not resolve all Firebase dependencies: " + dependencyStatus);
            }
        });
      
    }

    private void InitializeFirebase()
    {
        Debug.Log("Setting up Firebase Auth");
        //Set the authentication instance object
        auth = FirebaseAuth.DefaultInstance;
        databaseRef = FirebaseDatabase.DefaultInstance.RootReference;
        databaseRefusers = databaseRef.Child("users");
        //databaseRefusersid = databaseRef.Child("users");       
        databaseRefusers.ValueChanged += HandleusersValueChanged;

    }
    private void HandleusersValueChanged(object sender, ValueChangedEventArgs args)
    {
        if (args.DatabaseError != null)
        {
            Debug.Log("Failed to listen for script: " + args.DatabaseError.Message);
            return;
        }


        DataSnapshot snapshot = args.Snapshot;
        if (snapshot != null && snapshot.Exists)
        {
            USernames.Clear();
            foreach (DataSnapshot topSnapshot in snapshot.Children)
            {
                DataSnapshot ScriptIsnapma = topSnapshot.Child("username");
                USernames.Add(ScriptIsnapma != null && ScriptIsnapma.Value != null ? ScriptIsnapma.Value.ToString() : "Unknown Script");

            }
        }
    }
    public List<string> userids;
    
    //Function for the login button
    public void LoginButton()
    {

        //Call the login coroutine passing the email and password
        StartCoroutine(Login(emailLoginField.text, passwordLoginField.text));

        loadingimage.SetActive(true);
    }
    //Function for the register button
    public void RegisterButton()
    {
        //Call the register coroutine passing the email, password, and username
        for (int i = 0; i < USernames.Count; i++)
        {
            if (usernameRegisterField.text == USernames[i])
            {
                debugger.text = "Username already exist";
                return;

            }
        }        
        StartCoroutine(Register(emailRegisterField.text, passwordRegisterField.text, usernameRegisterField.text));
    }

    private IEnumerator Login(string _email, string _password)
    {
        //Call the Firebase auth signin function passing the email and password
        var LoginTask = auth.SignInWithEmailAndPasswordAsync(_email, _password);
        //Wait until the task completes
        yield return new WaitUntil(predicate: () => LoginTask.IsCompleted);

        if (LoginTask.Exception != null)
        {
            //If there are errors handle them
            Debug.LogWarning(message: $"Failed to register task with {LoginTask.Exception}");
            FirebaseException firebaseEx = LoginTask.Exception.GetBaseException() as FirebaseException;
            AuthError errorCode = (AuthError)firebaseEx.ErrorCode;

            string message = "Login Failed!";
            switch (errorCode)
            {
                case AuthError.MissingEmail:
                    message = "Missing Email";
                    break;
                case AuthError.MissingPassword:
                    message = "Missing Password";
                    break;
                case AuthError.WrongPassword:
                    message = "Wrong Password";
                    break;
                case AuthError.InvalidEmail:
                    message = "Invalid Email";
                    break;
                case AuthError.UserNotFound:
                    message = "Account does not exist";
                    break;
            }
            TestConnect.Instance.connecttophoton();
            loadingimage.SetActive(false);
            debugger.text = message;
        }
        else
        {
            if (!PlayerPrefs.HasKey("autologin"))
            {
                PlayerPrefs.SetString("autologin", "no");
            }           
               // print("first timeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee");
               //User is now logged in
               //Now get the result
               User = LoginTask.Result.User;
            PlayerPrefs.SetString("UserId", LoginTask.Result.User.UserId);
           /// print(User.DisplayName + " DISPLAYNAME===== USERID " + PlayerPrefs.GetString("UserId"));
            PlayerPrefs.SetString("Username", User.DisplayName);
            PlayerPrefs.SetString("RefCode", User.DisplayName);
            PlayerPrefs.SetString("Email", _email);
            PlayerPrefs.SetString("Passsword", _password);
            PlayerPrefs.SetInt("login", 1);
            Debug.LogFormat("User signed in successfully: {0} ({1})", User.DisplayName, User.Email);
            debugger.text = "";
            PlayerPrefs.SetInt("check_changed_firbase", 0);
            PlayerPrefs.SetInt("tropy_gold", 0);
            PlayerPrefs.SetInt("tropy_silver", 0);
            PlayerPrefs.SetInt("tropy_bronze", 0);
            PlayerPrefs.SetInt("total_trophies_win", 0);
            PlayerPrefs.SetInt("all_time_Coins", 0);
            PlayerPrefs.SetFloat("totalsinglegameswin", 0);
            PlayerPrefs.SetFloat("totalMultiplayergamesplayedwin", 0);
            PlayerPrefs.SetFloat("totalsinglegamesplayed", 0);
            PlayerPrefs.SetFloat("totalMultiplayergamesplayed", 0);            
            PlayerPrefs.SetInt("plus_jockey", 0);
            PlayerPrefs.SetInt("plus_horse", 0);
            PlayerPrefs.SetInt("sticker_skin_selected", 0);
            PlayerPrefs.SetInt("tracks_skin_selected", 0); 
            PlayerPrefs.SetInt("tracks_skin_selected_check_count", 0);
            PlayerPrefs.SetInt("Selectedjockey", 0);
            PlayerPrefs.SetInt("Selectedhorse", 0);
            PlayerPrefs.SetInt("avatar_man_selected", 0);
            PlayerPrefs.SetInt("Flag", 0);
            PlayerPrefs.SetInt("RewardClaimed", 0);
            PlayerPrefs.SetInt("Coins", 0);           
            PlayerPrefs.SetInt("tracks_skin_selected_check_count", 0);
            PlayerPrefs.SetInt("check_count_game_played", 0);
            PlayerPrefs.SetString("clubname","");
            PlayerPrefs.SetInt("club_counter", 0);
            PlayerPrefs.SetInt("club_counter_member", 0);
            PlayerPrefs.SetString("admin_only", "false");
            PlayerPrefs.SetString("club_member", "false");           
            PlayerPrefs.SetString("club_unique_id", null);            
            PlayerPrefs.SetString("uniqueid", null);
            PlayerPrefs.SetInt("club_avatar", 0);
            PlayerPrefs.SetInt("Club_Coins_check", 0);
            PlayerPrefs.SetInt("Club_Coins", 0);
            PlayerPrefs.SetInt("club_Counter", 0);
            PlayerPrefs.SetInt("club_coins_individual" + 1, 0);
            PlayerPrefs.SetInt("multiplayergameswin", 0);
            PlayerPrefs.SetInt("multiplayergameswin_CHECK", 0);
            PlayerPrefs.SetInt("alltype_trophies", 0);
            PlayerPrefs.SetInt("EXP",0);
            PlayerPrefs.SetInt("total_club_members",0);
            PlayerPrefs.SetInt("total_events", 0);
            PlayerPrefs.SetInt("total_notifications", 0);
            for (int aa = 0; aa <= 28; aa++)
            {
                PlayerPrefs.SetInt("achievements" + aa, 0);
                PlayerPrefs.SetInt("claim_btn" + aa,0);
                PlayerPrefs.SetInt("achievements_lvl" + aa, 0);
            }
            //Debug.Log(User.DisplayName);
            LoginSucessNextScene();
        }
    }

    private IEnumerator Register(string _email, string _password, string _username)
    {

        if (_username == "")
        {

            //If the username field is blank show a warning
            debugger.text = "Missing Username";
        }
        else if (passwordRegisterField.text != passwordRegisterVerifyField.text)
        {
            //If the password does not match show a warning
            debugger.text = "Password Does Not Match!";
        }
        else
        {
            //Call the Firebase auth signin function passing the email and password
            var RegisterTask = auth.CreateUserWithEmailAndPasswordAsync(_email, _password);
            //Wait until the task completes
            yield return new WaitUntil(predicate: () => RegisterTask.IsCompleted);

            if (RegisterTask.Exception != null)
            {
                //If there are errors handle them
                Debug.LogWarning(message: $"Failed to register task with {RegisterTask.Exception}");
                FirebaseException firebaseEx = RegisterTask.Exception.GetBaseException() as FirebaseException;
                AuthError errorCode = (AuthError)firebaseEx.ErrorCode;

                string message = "Register Failed!";
                switch (errorCode)
                {
                    case AuthError.MissingEmail:
                        message = "Missing Email";
                        break;
                    case AuthError.MissingPassword:
                        message = "Missing Password";
                        break;
                    case AuthError.WeakPassword:
                        message = "Weak Password";
                        break;
                    case AuthError.EmailAlreadyInUse:
                        message = "Email Already In Use";
                        break;
                }
                debugger.text = message;
            }
            else
            {
                PlayerPrefs.SetInt("firstlogin", 0);

                //User has now been created
                //Now get the result
                User = RegisterTask.Result.User;

                if (User != null)
                {
                    //Create a user profile and set the username
                    UserProfile profile = new UserProfile { DisplayName = _username };
                    string userId = User.UserId;

                    databaseRef.Child("users").Child(userId).Child("username").SetValueAsync(_username).ContinueWith(task =>
                    {
                        if (task.IsCanceled || task.IsFaulted)
                        {
                            // If there are errors, handle them
                            Debug.LogWarning("Failed to save username to the database");
                        }
                        else if (task.IsCompleted)
                        {
                            
                            // Username saved to the database
                            Debug.Log("Username saved to the database");
                        }
                    });
                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins")+ 100);
                    PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 100);
                   
                    PlayerPrefs.SetString("UserId", userId);
                    PlayerPrefs.SetString("Email", _email);
                    Debug.Log("email registered");
                    emailLoginField.text = PlayerPrefs.GetString("Email");
                    passwordLoginField.text = PlayerPrefs.GetString("Passsword");
                    PlayerPrefs.SetString("club_unique_id", null);
                    PlayerPrefs.SetString("uniqueid", null);
                    databaseRef.Child("users").Child(userId).Child("Coins").SetValueAsync("100").ContinueWith(task =>
                    {
                        if (task.IsCanceled || task.IsFaulted)
                        {
                            // If there are errors, handle them
                            Debug.LogWarning("Failed to save username to the database");
                        }
                        else if (task.IsCompleted)
                        {

                            // Username saved to the database
                            Debug.Log("Username saved to the database");
                        }
                    });
                    databaseRef.Child("users").Child(userId).Child("all_time_Coins").SetValueAsync("100").ContinueWith(task =>
                    {
                        if (task.IsCanceled || task.IsFaulted)
                        {
                            // If there are errors, handle them
                            Debug.LogWarning("Failed to save username to the database");
                        }
                        else if (task.IsCompleted)
                        {

                            // Username saved to the database
                            Debug.Log("Username saved to the database");
                        }
                    });                                      
                   
                    //Call the Firebase auth update user profile function passing the profile with the username
                    var ProfileTask = User.UpdateUserProfileAsync(profile);
                    //Wait until the task completes
                    yield return new WaitUntil(predicate: () => ProfileTask.IsCompleted);

                    if (ProfileTask.Exception != null)
                    {
                        //If there are errors handle them
                        Debug.LogWarning(message: $"Failed to register task with {ProfileTask.Exception}");
                        FirebaseException firebaseEx = ProfileTask.Exception.GetBaseException() as FirebaseException;
                        AuthError errorCode = (AuthError)firebaseEx.ErrorCode;
                        debugger.text = "Username Set Failed!";
                    }
                    else
                    {
                        //Username is now set
                        //Now return to login screen
                        
                        UIManager.instance.LoginScreen();

                        debugger.text = "";
                    }
                }
            }
        }
    }
    //public InputField phoneNumberInput;

    //public InputField verificationCodeInput;

    public Text debugger;
    private string verificationId;
    private uint phoneAuthTimeoutMs = 60 * 1000;
    PhoneAuthProvider provider;


    public void SendVerificationCode()
    {
        provider = PhoneAuthProvider.GetInstance(auth);
        provider.VerifyPhoneNumber(
          new Firebase.Auth.PhoneAuthOptions
          {
              //PhoneNumber = phoneNumberInput.text,
              TimeoutInMilliseconds = phoneAuthTimeoutMs,
              ForceResendingToken = null
          },
          verificationCompleted: (credential) => {
              // Auto-sms-retrieval or instant validation has succeeded (Android only).
              // There is no need to input the verification code.
              // `credential` can be used instead of calling GetCredential().
          },
          verificationFailed: (error) => {
              // The verification code was not sent.
              // `error` contains a human readable explanation of the problem.
          },
          codeSent: (id, token) => {
              verificationId = id;
              debugger.text = "code sent";
              // Verification code was successfully sent via SMS.
              // `id` contains the verification id that will need to passed in with
              // the code from the user when calling GetCredential().
              // `token` can be used if the user requests the code be sent again, to
              // tie the two requests together.
          },
          codeAutoRetrievalTimeOut: (id) => {
              // Called when the auto-sms-retrieval has timed out, based on the given
              // timeout parameter.
              // `id` contains the verification id of the request that timed out.
          });
    }

    // public void VerifyVerificationCode()
    // {
    //     PhoneAuthCredential credential =
    //// provider.GetCredential(verificationId, verificationCodeInput.text);
    //     auth.SignInAndRetrieveDataWithCredentialAsync(credential).ContinueWith(task => {
    //         if (task.IsFaulted)
    //         {
    //             debugger.text = "SignInAndRetrieveDataWithCredentialAsync encountered an error: " +
    //                            task.Exception;
    //             return;
    //         }

    //         FirebaseUser newUser = task.Result.User;
    //         debugger.text = "User signed in successfully";
    //         LoginSucessNextScene();
    //         // This should display the phone number.
    //         Debug.Log("Phone number: " + newUser.PhoneNumber);
    //         // The phone number providerID is 'phone'.
    //         Debug.Log("Phone provider ID: " + newUser.ProviderId);
    //     });
    // }

    // Callbacks for verification process



  //  private string webClientId = "179263757499-j5bjgdpr8muu0f82srt19oesqqa5h755.apps.googleusercontent.com";

//    private GoogleSignInConfiguration configuration;





//    public void SignInWithGoogle() { OnSignIn(); }
//    public void SignOutFromGoogle() { OnSignOut(); }

    private void OnSignIn()
    {
     //   GoogleSignIn.Configuration = configuration;
     //   GoogleSignIn.Configuration.UseGameSignIn = false;
     //   GoogleSignIn.Configuration.RequestIdToken = true;
        AddToInformation("Calling SignIn");

     //   GoogleSignIn.DefaultInstance.SignIn().ContinueWith(OnAuthenticationFinished);
    }

    public void OnSignOut()
    {
        AddToInformation("Calling SignOut");
    //    GoogleSignIn.DefaultInstance.SignOut();
    }

    public void OnDisconnect()
    {
        AddToInformation("Calling Disconnect");
    //    GoogleSignIn.DefaultInstance.Disconnect();
    }

    
    private void SignInWithGoogleOnFirebase(string idToken)
    {
        PlayerPrefs.SetString("googlelogin", idToken);
        Credential credential = GoogleAuthProvider.GetCredential(idToken, null);

        auth.SignInWithCredentialAsync(credential).ContinueWith(task =>
        {
            AggregateException ex = task.Exception;
            if (ex != null)
            {
                if (ex.InnerExceptions[0] is FirebaseException inner && (inner.ErrorCode != 0))
                    AddToInformation("\nError code = " + inner.ErrorCode + " Message = " + inner.Message);
            }
            else
            {
                //User = task.credential.User;
                //Debug.Log(task.Result.user);
                PlayerPrefs.SetString("UserId", task.Result.UserId);

                PlayerPrefs.SetString("Username", task.Result.DisplayName);
                Debug.Log("usernamegoogle" + task.Result.DisplayName);
                    PlayerPrefs.SetString("RefCode", task.Result.DisplayName);
                bool alreadyexist=false;
                for (int i = 0; i < USernames.Count; i++)
                {
                if (USernames[i]== task.Result.DisplayName)
                    {
                        alreadyexist = true;
                    }
                }
                if (!alreadyexist)
                {
                    databaseRef.Child("users").Child(task.Result.UserId).Child("username").SetValueAsync(task.Result.DisplayName).ContinueWith(task =>
                    {
                        if (task.IsCanceled || task.IsFaulted)
                        {
                            // If there are errors, handle them
                            Debug.LogWarning("Failed to save username to the database");
                        }
                        else if (task.IsCompleted)
                        {
                            // Username saved to the database
                            Debug.Log("Username saved to the database");
                        }
                    });
                    Debug.Log("google registered");
                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins")+100);
                    PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 100);
                    
                    databaseRef.Child("users").Child(task.Result.UserId).Child("Coins").SetValueAsync("100").ContinueWith(task =>
                    {
                        if (task.IsCanceled || task.IsFaulted)
                        {
                             // If there are errors, handle them
                             Debug.LogWarning("Failed to save username to the database");
                        }
                        else if (task.IsCompleted)
                        {

                             // Username saved to the database
                             Debug.Log("Username saved to the database");
                        }
                    });
                    databaseRef.Child("users").Child(task.Result.UserId).Child("all_time_Coins").SetValueAsync("100").ContinueWith(task =>
                    {
                        if (task.IsCanceled || task.IsFaulted)
                        {
                            // If there are errors, handle them
                            Debug.LogWarning("Failed to save username to the database");
                        }
                        else if (task.IsCompleted)
                        {

                            // Username saved to the database
                            Debug.Log("Username saved to the database");
                        }
                    });
                }


                if (PlayerPrefs.GetString("Username") != "")
                {
                    PlayerPrefs.SetInt("login", 2);
                    LoginSucessNextScene();
                    AddToInformation("Sign In Successful.");
                   // Debug.Log("autooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooooo");
                }
            }
        });
    }

    

    public void logout()
    {
        Logoutsuccess();

        if (auth != null && User != null)
        {
            auth.SignOut();
            Logoutsuccess();
           
            Debug.Log("logout sccessfully");
        }
        if (PlayerPrefs.GetInt("login") == 2)
        {
            PlayerPrefs.SetInt("login", 0);
         //   SignOutFromGoogle();
        }
        PlayerPrefs.SetInt("login", 0);

    }
    private void Start()
    {
        UIManager.instance.LoginScreen();

        if (PlayerPrefs.GetInt("login") == 1)
        {
            emailLoginField.text = PlayerPrefs.GetString("Email");
            passwordLoginField.text = PlayerPrefs.GetString("Passsword");
           // print("secondddd timeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee login1");
            PlayerPrefs.SetString("autologin", "done");
           // LoginButton();
            login_panel.SetActive(true);
            //loading_panel.SetActive(true);
            //main_panel.SetActive(true);
        }else if(PlayerPrefs.GetInt("login") == 2)
        {
            //  OnSignInSilently();
            //SignInWithGoogleOnFirebase(PlayerPrefs.GetString("googlelogin"));
            emailLoginField.text = PlayerPrefs.GetString("Email");
            // print("secondddd timeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee login2");
            LoginButton();
            //login_panel.SetActive(false);
            //loading_panel.SetActive(true);
            //main_panel.SetActive(true);
        }
        else
        {
            emailLoginField.text = PlayerPrefs.GetString("Email");
            // print("secondddd timeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee else");
            login_panel.SetActive(true);
            main_panel.SetActive(false);          
        }
    }
    private DatabaseReference dbref;

    public void SetReferralCode()
    {
        //    var components = new Firebase.DynamicLinks.DynamicLinkComponents(
        //// The base Link.
        //new System.Uri("https://www.example.com/"),
        //// The dynamic link URI prefix.
        //"https://example.page.link")
        //    {
        //        IOSParameters = new Firebase.DynamicLinks.IOSParameters("com.example.ios"),
        //        AndroidParameters = new Firebase.DynamicLinks.AndroidParameters(
        //    "com.example.android.package_name"),
        //    };
    }


    

    private void AddToInformation(string str) { debugger.text = str; }
    public void Logoutsuccess()
    {
        UIManager.instance.LoginScreen();
    }
    public GameObject loading_panel;
    public void LoginSucessNextScene()
    {
        //PlayerPrefs.SetInt("login", 1);
        if(PlayerPrefs.GetInt("firstlogin")!=1)
        {
            PlayerPrefs.SetInt("firstlogin", 1);
            //DataCollector.instance.setCoins();
            
        }

        databaseRefusers.ValueChanged += HandleusersValueChanged;

        loading_panel.SetActive(true);
        TestConnect.Instance.connecttophoton();


        Debug.Log("login scc");
        //        DataCollector.instance.Startgetter();
        //Debug.Log("1sttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttt");
        _socialSharingHandler.InitializeSocialFirebaseData();
        StartCoroutine(DailyReward.Instance.InitializeDailyReward());
        DataCollector.instance.Startgetter(true);       
    }

    public void ListUsers()
    {


    }
}
