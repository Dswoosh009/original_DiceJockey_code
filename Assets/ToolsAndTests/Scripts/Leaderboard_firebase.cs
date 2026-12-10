using System.Collections;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using TMPro;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.UI;

public class Leaderboard_firebase : MonoBehaviour
{
    public FirebaseUser User;
    DatabaseReference databaseRef;
    public GameObject scoreElement ;
    public Transform scoreboardContent;
    public DatabaseReference DBreference;
    public int serial_num = 1;
    public GameObject world_btn, country_btn, friend_btn;
    public static Leaderboard_firebase instance;
    // Start is called before the first frame update
    void Awake()
    {   
        if (instance == null)
        {
            instance = this;
        }
    }
    public void ldr_all(int aa=0)
    {
        if (aa == 0)
        {
            PlayerPrefs.SetString("leaderboard_detection", "world");
        }
        else if (aa == 1)
        {
            PlayerPrefs.SetString("leaderboard_detection", "country");
        }
        else if (aa == 2)
        {
            PlayerPrefs.SetString("leaderboard_detection", "friends");
        }
        check_now();
    }
    public void check_now()
    {
        databaseRef = FirebaseDatabase.DefaultInstance.RootReference;
        if (!PlayerPrefs.HasKey("leaderboard_detection"))
        {
            PlayerPrefs.SetString("leaderboard_detection", "world");
        }

        if(PlayerPrefs.GetString("leaderboard_detection")== "world")
        {
            world_btn.transform.GetComponent<Button>().interactable = false;
            country_btn.GetComponent<Button>().interactable = true;
            friend_btn.GetComponent<Button>().interactable = true;
            StartCoroutine("LoadScoreboardData_world");
        }
        else if (PlayerPrefs.GetString("leaderboard_detection") == "country")
        {
            world_btn.transform.GetComponent<Button>().interactable = true;
            country_btn.GetComponent<Button>().interactable = false;
            friend_btn.GetComponent<Button>().interactable = true;
            StartCoroutine("LoadScoreboardData_country");
        }
        else if (PlayerPrefs.GetString("leaderboard_detection") == "friends")
        {
            world_btn.transform.GetComponent<Button>().interactable = true;
            country_btn.GetComponent<Button>().interactable = true;
            friend_btn.GetComponent<Button>().interactable = false;
            StartCoroutine("LoadScoreboardData_friends");
        }
    }   
  
    public IEnumerator LoadScoreboardData_world()
    {        for(int aa = 0; aa <= 10; aa++)
            {
                yield return new WaitForSeconds(0);
            } 
        
       // Task<DataSnapshot> DBTask = databaseRef.Child("users").OrderByChild("Coins").LimitToLast(10).GetValueAsync();
        Task<DataSnapshot> DBTask = databaseRef.Child("users").OrderByChild("Coins").GetValueAsync();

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
                serial_num = 1;
                //Loop through every users UID
                foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
                {
                        string username = childSnapshot.Child("username").Value.ToString();
                        int ticketCountz = int.Parse(childSnapshot.Child("Coins").Value.ToString());
                        string countries = childSnapshot.Child("countryname").Value.ToString();                
                        if (serial_num<=10)
                        {              
                            GameObject scoreboardElement = Instantiate(scoreElement, scoreboardContent);
                            scoreboardElement.transform.GetComponent<ScoreElement>().NewScoreElement(serial_num, username, ticketCountz, countries);
                            if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                            {
                                scoreboardElement.transform.GetComponent<color_changer>().enabled = true;
                            }
                        } 
                        if (serial_num>10)
                        {
                        // print( childSnapshot.Key + "YESSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSS");                    
                            if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                            {

                                GameObject scoreboardElement = Instantiate(scoreElement, scoreboardContent);
                                scoreboardElement.transform.GetComponent<ScoreElement>().NewScoreElement(serial_num, username, ticketCountz, countries);
                                scoreboardElement.transform.GetComponent<color_changer>().enabled = true;
                            }                    
                        }                    
                        serial_num = serial_num + 1;
                }             
            }             
    }
    public IEnumerator LoadScoreboardData_country()
    {
        for (int aa = 0; aa <= 10; aa++)
        {
            yield return new WaitForSeconds(0);
        }

        // Task<DataSnapshot> DBTask = databaseRef.Child("users").OrderByChild("Coins").LimitToLast(10).GetValueAsync();
        Task<DataSnapshot> DBTask = databaseRef.Child("users").OrderByChild("Coins").GetValueAsync();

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
            serial_num = 1;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                string username = childSnapshot.Child("username").Value.ToString();
                int ticketCountz = int.Parse(childSnapshot.Child("Coins").Value.ToString());
                string countries = childSnapshot.Child("countryname").Value.ToString();
                if (childSnapshot.Child("countryname").Value.ToString() == PlayerPrefs.GetString("countryname"))
                {
                    if (serial_num <= 10)
                    { 
                        GameObject scoreboardElement = Instantiate(scoreElement, scoreboardContent);
                        scoreboardElement.transform.GetComponent<ScoreElement>().NewScoreElement(serial_num, username, ticketCountz, countries);
                        if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                        {
                            scoreboardElement.transform.GetComponent<color_changer>().enabled = true;
                        }
                    }
                    if (serial_num > 10)
                    {
                        if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                        {
                                GameObject scoreboardElement = Instantiate(scoreElement, scoreboardContent);
                                scoreboardElement.transform.GetComponent<ScoreElement>().NewScoreElement(serial_num, username, ticketCountz, countries);
                                scoreboardElement.transform.GetComponent<color_changer>().enabled = true;
                        }
                    }
                    serial_num = serial_num + 1;
                }              
            }
        }
    }
    public IEnumerator LoadScoreboardData_friends()
    {
        for (int aa = 0; aa <= 10; aa++)
        {
            yield return new WaitForSeconds(0);
        }

        // Task<DataSnapshot> DBTask = databaseRef.Child("users").OrderByChild("Coins").LimitToLast(10).GetValueAsync();
        Task<DataSnapshot> DBTask = databaseRef.Child("users").OrderByChild("Coins").GetValueAsync();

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
            serial_num = 1;
            //Loop through every users UID
            foreach (DataSnapshot childSnapshot in snapshot.Children.Reverse<DataSnapshot>())
            {
                string username = childSnapshot.Child("username").Value.ToString();
                int ticketCountz = int.Parse(childSnapshot.Child("Coins").Value.ToString());
                string countries = childSnapshot.Child("countryname").Value.ToString();
                if (childSnapshot.Child("countryname").Value.ToString() == PlayerPrefs.GetString("countryname"))
                {
                    if (serial_num <= 10)
                    {
                        GameObject scoreboardElement = Instantiate(scoreElement, scoreboardContent);
                        scoreboardElement.transform.GetComponent<ScoreElement>().NewScoreElement(serial_num, username, ticketCountz, countries);
                        if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                        {
                            scoreboardElement.transform.GetComponent<color_changer>().enabled = true;
                        }
                    }
                    if (serial_num > 10)
                    {
                        if (childSnapshot.Key == PlayerPrefs.GetString("UserId"))
                        {
                            GameObject scoreboardElement = Instantiate(scoreElement, scoreboardContent);
                            scoreboardElement.transform.GetComponent<ScoreElement>().NewScoreElement(serial_num, username, ticketCountz, countries);
                            scoreboardElement.transform.GetComponent<color_changer>().enabled = true;
                        }
                    }
                    serial_num = serial_num + 1;
                }
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}