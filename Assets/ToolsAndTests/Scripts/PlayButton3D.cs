using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

using RaceScene;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;
using System.IO;
using UnityEngine.SceneManagement;
using Firebase.Database;
using System.Linq;

enum GameState
{
    TimeToRoll,
    Rolled
};

public class PlayButton3D : MonoBehaviourPunCallbacks
{
    public List<string> rannames;
    #region ref
    [SerializeField]
    private AnimateWheel _animateWheel;
    [SerializeField]
    private TMP_Text _playerJoinedNotification;
    [SerializeField]
    private Text _waitingRoomTitle;
    [SerializeField]
    private TMP_Text _roomTypeText;
    [SerializeField]
    private Button _startRoundBtn;
    [SerializeField]
    private Button _deleteRoundBtn;
    [SerializeField]
    private GameObject _warningRoomDeletedPopup;
    public TextMeshProUGUI username;
    [SerializeField] TextMeshProUGUI _rolCountText;
    bool RoomClose;
    Dictionary<string, int> Playersdetails;
    public bool leaverrom = true;
    public bool leaverrom1 = true;
    public Text countDown;
    public List<int> winershorses;
    public UnityEngine.AudioSource cannonAudioSource;
    public UnityEngine.GameObject cannonGameObject;
    public UnityEngine.AudioSource chargeAudioSource;
    public UnityEngine.AudioSource crowdNoiseAudioSource;

    public UnityEngine.GameObject die1GameObject;
    public UnityEngine.GameObject die2GameObject;

    public UnityEngine.AudioSource horse2Advances1AudioSource;
    public UnityEngine.AudioSource horse2Advances2AudioSource;
    public UnityEngine.GameObject horse2GameObject;
    public UnityEngine.AudioSource horse2VictoryAudioSource;

    public UnityEngine.AudioSource horse3Advances1AudioSource;
    public UnityEngine.AudioSource horse3Advances2AudioSource;
    public UnityEngine.AudioSource horse3Advances3AudioSource;
    public UnityEngine.GameObject horse3GameObject;
    public UnityEngine.AudioSource horse3VictoryAudioSource;

    public UnityEngine.AudioSource horse4Advances1AudioSource;
    public UnityEngine.AudioSource horse4Advances2AudioSource;
    public UnityEngine.AudioSource horse4Advances3AudioSource;
    public UnityEngine.AudioSource horse4Advances4AudioSource;
    public UnityEngine.GameObject horse4GameObject;
    public UnityEngine.AudioSource horse4VictoryAudioSource;
    public UnityEngine.AudioSource horse5Advances1AudioSource;
    public UnityEngine.AudioSource horse5Advances2AudioSource;
    public UnityEngine.AudioSource horse5Advances3AudioSource;
    public UnityEngine.AudioSource horse5Advances4AudioSource;
    public UnityEngine.AudioSource horse5Advances5AudioSource;
    public UnityEngine.GameObject horse5GameObject;
    public UnityEngine.AudioSource horse5VictoryAudioSource;

    public UnityEngine.AudioSource horse6Advances1AudioSource;
    public UnityEngine.AudioSource horse6Advances2AudioSource;
    public UnityEngine.AudioSource horse6Advances3AudioSource;
    public UnityEngine.AudioSource horse6Advances4AudioSource;
    public UnityEngine.AudioSource horse6Advances5AudioSource;
    public UnityEngine.AudioSource horse6Advances6AudioSource;
    public UnityEngine.GameObject horse6GameObject;
    public UnityEngine.AudioSource horse6VictoryAudioSource;

    public UnityEngine.AudioSource horse7Advances1AudioSource;
    public UnityEngine.AudioSource horse7Advances2AudioSource;
    public UnityEngine.AudioSource horse7Advances3AudioSource;
    public UnityEngine.AudioSource horse7Advances4AudioSource;
    public UnityEngine.AudioSource horse7Advances5AudioSource;
    public UnityEngine.AudioSource horse7Advances6AudioSource;
    public UnityEngine.AudioSource horse7Advances7AudioSource;
    public UnityEngine.GameObject horse7GameObject;
    public UnityEngine.AudioSource horse7VictoryAudioSource;

    public UnityEngine.AudioSource horse8Advances1AudioSource;
    public UnityEngine.AudioSource horse8Advances2AudioSource;
    public UnityEngine.AudioSource horse8Advances3AudioSource;
    public UnityEngine.AudioSource horse8Advances4AudioSource;
    public UnityEngine.AudioSource horse8Advances5AudioSource;
    public UnityEngine.AudioSource horse8Advances6AudioSource;
    public UnityEngine.GameObject horse8GameObject;
    public UnityEngine.AudioSource horse8VictoryAudioSource;

    public UnityEngine.AudioSource horse9Advances1AudioSource;
    public UnityEngine.AudioSource horse9Advances2AudioSource;
    public UnityEngine.AudioSource horse9Advances3AudioSource;
    public UnityEngine.AudioSource horse9Advances4AudioSource;
    public UnityEngine.AudioSource horse9Advances5AudioSource;
    public UnityEngine.GameObject horse9GameObject;
    public UnityEngine.AudioSource horse9VictoryAudioSource;

    public UnityEngine.AudioSource horse10Advances1AudioSource;
    public UnityEngine.AudioSource horse10Advances2AudioSource;
    public UnityEngine.AudioSource horse10Advances3AudioSource;
    public UnityEngine.AudioSource horse10Advances4AudioSource;
    public UnityEngine.GameObject horse10GameObject;
    public UnityEngine.AudioSource horse10VictoryAudioSource;

    public UnityEngine.AudioSource horse11Advances1AudioSource;
    public UnityEngine.AudioSource horse11Advances2AudioSource;
    public UnityEngine.AudioSource horse11Advances3AudioSource;
    public UnityEngine.GameObject horse11GameObject;
    public UnityEngine.AudioSource horse11VictoryAudioSource;

    public UnityEngine.AudioSource horse12Advances1AudioSource;
    public UnityEngine.AudioSource horse12Advances2AudioSource;
    public UnityEngine.GameObject horse12GameObject;
    public UnityEngine.AudioSource horse12VictoryAudioSource;

    public UnityEngine.UI.Image hudDie1Image;
    public UnityEngine.UI.Image hudDie2Image;
    public UnityEngine.UI.Image hudDie3Image;
    public UnityEngine.UI.Image hudDie4Image;
    public UnityEngine.UI.Image hudDie5Image;
    public UnityEngine.UI.Image hudDie6Image;
    DatabaseReference databaseRef;

    public UnityEngine.AudioSource raceBGMAudioSource;
    public UnityEngine.AudioSource victoryBGMAudioSource;
    public int prize_money=0;
    //public TMPro.TMP_Text victoryText;
    public Animator animator;
    public Animator jockey_animator;
    public RaceScene.SceneHandler sceneHandler;
    // PhotonRoom room_photon;
    Vector3 cameraOriginalPosition;
    Quaternion cameraOriginalRotation;
    bool chargeAudioSourcePlayedOnce = false;
    public GameObject horsesprefab, horseparent, waiting_panel;
    int die1;
    int die2;
    GameState gameState = GameState.TimeToRoll;
    public int[] horseHasAdvancedArray = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
    int maxval = 0;
    int maxval1 = 0;
    int maxval2 = 0;
    int maxval3 = 0;
    int max = -7;
    int[] horseHasWonArray = { 3, 4, 5, 6, 7, 8, 7, 6, 5, 4, 3 };
    public int[] playerposition = { 0, -1, -2, -3, -4, -5, -4, -3, -2, -1, 0 };
    Vector3[] initialPositions;
    bool returnCameraToOriginalPosition = true;
    float timeElapsed = 0.0f;
    float timeToNextUpdate = updateOnTime;
    const float updateOnTime = 1.0f;
    bool victoryBGMLoop = false;
    public Text winner, second, third, postion1, postion2, postion3, postion4;
    public TMP_Text prize_money_TEXT, prize_money_TEXT1, prize_money_TEXT2, total_coins_TEXT;
    public GameObject waitingPanel, multi_waitingpanel;
    private float _timer;
    private bool onetime_achive_lvl1 = false;
    private bool onetime_achive_lvl4 = false;
    private bool onetime_achive_lvl7 = false;
    private bool onetime_achive_lvl15 = false; 
    public bool multiplayergameswin = true;
    public bool alltype_trophies_bool = true;
    public GameObject bg_for_second_winner, bg_for_third_winner,loading_bg;
    #endregion


    public void OnButtonPress()
    {
        waiting_panel.SetActive(false);
        sceneHandler.StartGame();
        playerposition = new int[] { 0, -1, -2, -3, -4, -5, -4, -3, -2, -1, 0 };
    }

    public void gamestart()
    {
        if (SceneManager.GetActiveScene().name == "SinglePlayer")
        {


            PlayerPrefs.SetFloat("totalsinglegamesplayed", (PlayerPrefs.GetFloat("totalsinglegamesplayed") + 1));
            newobj.GetComponent<horsenumber>().chngecolor(PlayerPrefs.GetInt("Selectedhorse"), PlayerPrefs.GetInt("Selectedjockey"), true);
            for(int aa = 0; aa <= 10; aa++)
            {
                if (aa+2  == playershorse)
                {
                    // print("horsesssssssssssssssssssssssss " + playershorse);
                  //  horseslist[aa].GetComponent<horsenumber>().chngecolor_jockey();
                }
                else
                {            
                    horseslist[aa].GetComponent<horsenumber>().random_color_jockey();
                    horseslist[aa].GetComponent<horsenumber>().chngecolor_otherhorses(aa);
                }
             
            }
        }
        else
        {
            PlayerPrefs.SetInt("achievements" + 3, 1);   //ACHIEVEMENT 4        
            if (onetime_achive_lvl4 == false)//ACHIEVEMENT 5  
            {
                onetime_achive_lvl4 = true;
                PlayerPrefs.SetInt("achievements_lvl" + 4, PlayerPrefs.GetInt("achievements_lvl" + 4) + 1);
                if (PlayerPrefs.GetInt("achievements_lvl" + 4) == 10)
                {
                    PlayerPrefs.SetInt("achievements" + 4, 1);
                }               
            }
            PlayerPrefs.SetFloat("totalMultiplayergamesplayed", (PlayerPrefs.GetFloat("totalMultiplayergamesplayed") + 1));
            newround_button.SetActive(false);

        }

        _animateWheel.gameObject.SetActive(false);
        OnButtonPress();
        waitingPanel.SetActive(false);
        DataCollector.instance.SetValues();
        DataCollector.instance.setCoins();
        prize_money_TEXT.text = "".ToString();
        prize_money_TEXT1.text = "".ToString();
        prize_money_TEXT2.text = "".ToString();
        total_coins_TEXT.text = "".ToString();
    }

    public void OnResetButtonPress()
    {
        sceneHandler.ResetGame();

        Camera mainCamera = Camera.main;
        UnityEngine.GameObject[] horses = { horse2GameObject, horse3GameObject, horse4GameObject, horse5GameObject, horse6GameObject, horse7GameObject, horse8GameObject, horse9GameObject, horse10GameObject, horse11GameObject, horse12GameObject };

        // Reset the game back to the way it was at the beginning:
        DOTween.KillAll();
        chargeAudioSourcePlayedOnce = false;
        for (int i = 0; i < horses.Length; i++)
        {
            ref UnityEngine.GameObject theHorse = ref horses[i];

            theHorse.transform.DOMoveX(initialPositions[i].x, updateOnTime / 2.0f);
        }
        timeElapsed = 0.0f;
        timeToNextUpdate = updateOnTime;
        //victoryText.text = "";
        for (int i = 0; i < horseHasAdvancedArray.Length; i++)
        {
            ref int horseHasAdvanced = ref horseHasAdvancedArray[i];

            horseHasAdvanced = 0;
        }
        die1GameObject.GetComponent<Renderer>().enabled = false;
        die2GameObject.GetComponent<Renderer>().enabled = false;
        mainCamera.transform.DOMove(cameraOriginalPosition, 1.0f);
        mainCamera.transform.DORotate(cameraOriginalRotation.eulerAngles, 1.0f);
        returnCameraToOriginalPosition = false;
        hudDie1Image.enabled = false;
        hudDie2Image.enabled = false;
        hudDie3Image.enabled = false;
        hudDie4Image.enabled = false;
        hudDie5Image.enabled = false;
        hudDie6Image.enabled = false;
        crowdNoiseAudioSource.Stop();
        raceBGMAudioSource.Stop();
        victoryBGMAudioSource.Stop();
        victoryBGMLoop = false;
    }

    public Text honumber;
    [SerializeField]
    private GameObject newobj;
    public int playershorse;
    public List<GameObject> horseslist;
    public int cooldowns;
    // Start is called before the first frame update
    void Start()
    {
        leaverrom = true;
        leaverrom1 = true;
        onetime_achive_lvl1 = false;
        onetime_achive_lvl4 = false;
        onetime_achive_lvl7 = false;
        onetime_achive_lvl15 = false;
        alltype_trophies_bool = true;
        databaseRef = FirebaseDatabase.DefaultInstance.RootReference;
        //horsesprefab.GetComponent<horsenumber>().chngecolor(PlayerPrefs.GetInt("Selectedhorse"), PlayerPrefs.GetInt("Selectedjockey"), true);
        //horsenumber.instance.chngecolor(PlayerPrefs.GetInt("Selectedhorse"), PlayerPrefs.GetInt("Selectedjockey"),true);
        ScoreRef = databaseRef.Child("LeaderBoard");
        username.text = PlayerPrefs.GetString("Username");
        if (SceneManager.GetActiveScene().name == "SinglePlayer")
        {
            waitingPanel.SetActive(true);
            //horsenumber.instance.jo_anim.Play("idle");
            Invoke("gamestart", 5f);
            int spawnpicker = Random.Range(0, SceneHandler.Sch.spawnpoints.Length);    //spawnpicker telling player position        
            newobj = Instantiate(horsesprefab, SceneHandler.Sch.spawnpoints[spawnpicker].position, SceneHandler.Sch.spawnpoints[spawnpicker].rotation);
            newobj.transform.parent = horseparent.transform.GetChild(spawnpicker);
            newobj.GetComponent<horsenumber>().numberR.text = (spawnpicker + 2).ToString();
            newobj.GetComponent<horsenumber>().numbrL.text = (spawnpicker + 2).ToString();
            animator = newobj.GetComponent<Animator>();
            jockey_animator = newobj.GetComponent<horsenumber>().jo_anim;
           // print("SceneHandler.Sch.spawnpoints.Length "+ SceneHandler.Sch.spawnpoints.Length);//telling length 11 horses
            //print("spawnpicker "+ spawnpicker +"  " + SceneHandler.Sch.spawnpoints.Length + " position    "+ SceneHandler.Sch.spawnpoints[spawnpicker].position+" rotation    " + SceneHandler.Sch.spawnpoints[spawnpicker].rotation);
            honumber.text = "";
            _animateWheel.gameObject.SetActive(true);
            _animateWheel.WheelSpin(spawnpicker, honumber);
            playershorse = spawnpicker + 2;   //player position
            newobj.GetComponent<horsenumber>().chngecolor(PlayerPrefs.GetInt("Selectedhorse"), PlayerPrefs.GetInt("Selectedjockey"), true); //player horse selected
           // print("selectedddddddd " + PlayerPrefs.GetInt("Selectedhorse"));
           // print("jockey selected " + PlayerPrefs.GetInt("Selectedjockey"));
            
            for (int i = 0; i < 11; i++)
            {
                if (i != spawnpicker) //other then players
                {
                   // print("spawnpicker_in " + spawnpicker + "  i "+i);
  
                      GameObject newobjai = Instantiate(horsesprefab, SceneHandler.Sch.spawnpoints[i].position, SceneHandler.Sch.spawnpoints[i].rotation);
                    newobjai.GetComponent<horsenumber>().chngecolor_otherhorses(i);
                    newobjai.transform.parent = horseparent.transform.GetChild(i);
                    newobjai.GetComponent<horsenumber>().numberR.text = (i + 2).ToString();
                    newobjai.GetComponent<horsenumber>().numbrL.text = (i + 2).ToString();

                    newobjai.GetComponent<horsenumber>().chngecolor_otherhorses(i);
                    horseslist.Add(newobjai);                 
                }
                else
                {
                   // print("spawnpicker_inserttt " + spawnpicker + "  i " + i);//player
                    horseslist.Insert(spawnpicker, newobj);                 
                }

            }


            //    horsesprefab.GetComponent<horsenumber>().chngecolor(PlayerPrefs.GetInt("Selectedhorse"), PlayerPrefs.GetInt("Selectedjockey"));

            //victoryText.text = "";
            // Remember the initial positions for when we reset the board later:
            initialPositions = new Vector3[] { horse2GameObject.transform.position, horse3GameObject.transform.position, horse4GameObject.transform.position, horse5GameObject.transform.position, horse6GameObject.transform.position, horse7GameObject.transform.position, horse8GameObject.transform.position, horse9GameObject.transform.position, horse10GameObject.transform.position, horse11GameObject.transform.position, horse12GameObject.transform.position };
            cameraOriginalPosition = Camera.main.transform.position;
            cameraOriginalRotation = Camera.main.transform.rotation;
            // Hide the dice from view until the game gets started:
            die1GameObject.GetComponent<Renderer>().enabled = false;
            die2GameObject.GetComponent<Renderer>().enabled = false;
            // Cap the frame rate at the screen's frame rate so we don't overtax the GPU with constant redraws, which wastes energy:
            Application.targetFrameRate = Screen.currentResolution.refreshRate;
        }
        else
        {
            multiplayergameswin = true;
            //PlayerPrefs.SetInt("achievements" + 3, 1);
            multi_waitingpanel.SetActive(true);
            RoomClose = false;
            int spawnpicker = Random.Range(0, SceneHandler.Sch.spawnpoints.Length);
            /*  GameObject*/

            for (int i = 0; i < 11; i++)
            {

                GameObject newobjai = Instantiate(horsesprefab, SceneHandler.Sch.spawnpoints[i].position, SceneHandler.Sch.spawnpoints[i].rotation);

                newobjai.transform.parent = horseparent.transform.GetChild(i);
                newobjai.GetComponent<horsenumber>().numberR.text = (i + 2).ToString();
                newobjai.GetComponent<horsenumber>().numbrL.text = (i + 2).ToString();
                horseslist.Add(newobjai);
            }        

            Time.timeScale = 1;
            //victoryText.text = "";
            // Remember the initial positions for when we reset the board later:
            initialPositions = new Vector3[] { horse2GameObject.transform.position, horse3GameObject.transform.position, horse4GameObject.transform.position, horse5GameObject.transform.position, horse6GameObject.transform.position, horse7GameObject.transform.position, horse8GameObject.transform.position, horse9GameObject.transform.position, horse10GameObject.transform.position, horse11GameObject.transform.position, horse12GameObject.transform.position };
            cameraOriginalPosition = Camera.main.transform.position;
            cameraOriginalRotation = Camera.main.transform.rotation;
            // Hide the dice from view until the game gets started:
            die1GameObject.GetComponent<Renderer>().enabled = false;
            die2GameObject.GetComponent<Renderer>().enabled = false;
            // Cap the frame rate at the screen's frame rate so we don't overtax the GPU with constant redraws, which wastes energy:
            Application.targetFrameRate = Screen.currentResolution.refreshRate;

            IntiliziteWaitingRoom(TestConnect.isRoomPrivate);



        }
    }
    public void IntiliziteWaitingRoom(bool isRoomPrivate)
    {

        _waitingRoomTitle.text = PhotonNetwork.CurrentRoom.Name;
        if (PlayerPrefs.GetString("started_match_now") == "true")
        {
            /////////////////////
            Color currentColor = _waitingRoomTitle.color;
            currentColor.a = 1f;
            _waitingRoomTitle.color = currentColor;
            ///////////////////////
            _waitingRoomTitle.text = PlayerPrefs.GetString("eventName_saved").ToString();
        }
        countDown.gameObject.SetActive(!isRoomPrivate);

        if (isRoomPrivate)
        {
            _roomTypeText.text = "Private Room";
        }
        else
        {
            if (PhotonNetwork.IsMasterClient)
            {
                StartCoroutine(StartCooldown(60)); //public
            }
                _roomTypeText.text = "Public Room";
            
        }

        if (PhotonNetwork.IsMasterClient)
        {
            _deleteRoundBtn.gameObject.SetActive(isRoomPrivate);
            _startRoundBtn.gameObject.SetActive(isRoomPrivate);
        }

    }
    [PunRPC]
    public void playanim()
    {
        if (SceneManager.GetActiveScene().name == "SinglePlayer")
        {
            animator.SetTrigger("jump");
            jockey_animator.SetTrigger("jump");
        }
        else
        {
            GetComponent<PhotonView>().RPC("Animatehorse", RpcTarget.All, OwnHorseNumber);
        }


    }
    int count = 0;
    [PunRPC]
    public void Animatehorse(int horsenmber)
    {
        horseslist[horsenmber].GetComponent<horsenumber>().jo_anim.SetTrigger("jump");
        horseslist[horsenmber].GetComponent<Animator>().SetTrigger("jump");
    }

    private void stopjump()
    {
        animator.SetBool("jump", false);
        jockey_animator.SetBool("jump", false);
    }
    // Update is called once per frame
    void Update()
    {
       // print("coinsssssssssssssssssssssssssssssssss " + PlayerPrefs.GetInt("Coins"));
        // print("PPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPP " + PlayerPrefs.GetInt("achievements" + 3));
        // print("gggggggggggggggggggggggg   " + PlayerPrefs.GetInt("Selectedhorse"));
        if (sceneHandler.started)
        {

            UnityEngine.AudioSource[] horse2AdvancesSources = { horse2Advances1AudioSource, horse2Advances2AudioSource };
            UnityEngine.AudioSource[] horse3AdvancesSources = { horse3Advances1AudioSource, horse3Advances2AudioSource, horse3Advances3AudioSource };
            UnityEngine.AudioSource[] horse4AdvancesSources = { horse4Advances1AudioSource, horse4Advances2AudioSource, horse4Advances3AudioSource, horse4Advances4AudioSource };
            UnityEngine.AudioSource[] horse5AdvancesSources = { horse5Advances1AudioSource, horse5Advances2AudioSource, horse5Advances3AudioSource, horse5Advances4AudioSource, horse5Advances5AudioSource };
            UnityEngine.AudioSource[] horse6AdvancesSources = { horse6Advances1AudioSource, horse6Advances2AudioSource, horse6Advances3AudioSource, horse6Advances4AudioSource, horse6Advances5AudioSource, horse6Advances6AudioSource };
            UnityEngine.AudioSource[] horse7AdvancesSources = { horse7Advances1AudioSource, horse7Advances2AudioSource, horse7Advances3AudioSource, horse7Advances4AudioSource, horse7Advances5AudioSource, horse7Advances6AudioSource, horse7Advances7AudioSource };
            UnityEngine.AudioSource[] horse8AdvancesSources = { horse8Advances1AudioSource, horse8Advances2AudioSource, horse8Advances3AudioSource, horse8Advances4AudioSource, horse8Advances5AudioSource, horse8Advances6AudioSource };
            UnityEngine.AudioSource[] horse9AdvancesSources = { horse9Advances1AudioSource, horse9Advances2AudioSource, horse9Advances3AudioSource, horse9Advances4AudioSource, horse9Advances5AudioSource };
            UnityEngine.AudioSource[] horse10AdvancesSources = { horse10Advances1AudioSource, horse10Advances2AudioSource, horse10Advances3AudioSource, horse10Advances4AudioSource };
            UnityEngine.AudioSource[] horse11AdvancesSources = { horse11Advances1AudioSource, horse11Advances2AudioSource, horse11Advances3AudioSource };
            UnityEngine.AudioSource[] horse12AdvancesSources = { horse12Advances1AudioSource, horse12Advances2AudioSource };
            Camera mainCamera = Camera.main;

            // Start the crowd noise, if necessary:
            if (!crowdNoiseAudioSource.isPlaying)
                crowdNoiseAudioSource.Play();

            // Play the "Charge!" sound at the beginning:
            if (!chargeAudioSource.isPlaying && !chargeAudioSourcePlayedOnce)
            {
                chargeAudioSource.Play();
                chargeAudioSourcePlayedOnce = true;
                mainCamera.transform.SetPositionAndRotation(cameraOriginalPosition - new Vector3(0f, -2f, 2f), Quaternion.Euler(0.0f, 0.0f, 0.0f));
                mainCamera.transform.DORotate(Quaternion.Euler(40.0f, 0.0f, 0.0f).eulerAngles, 2.0f);
                mainCamera.transform.DOMoveZ(3f, chargeAudioSource.clip.length);
                mainCamera.transform.DOMoveY(cameraOriginalPosition.y, 2.0f);
                returnCameraToOriginalPosition = true;
            }

            timeElapsed += Time.deltaTime;
            // Once "Charge!" is over, if it's time to update, then let's update:
            if (timeElapsed >= timeToNextUpdate && !chargeAudioSource.isPlaying)
            {
                if (!raceBGMAudioSource.isPlaying)
                {
                    raceBGMAudioSource.Play();
                }

                if (returnCameraToOriginalPosition) // after "Charge!", move the camera back
                {
                    mainCamera.transform.DOMove(cameraOriginalPosition, 1f);
                    mainCamera.transform.DORotate(cameraOriginalRotation.eulerAngles, 1f);
                    returnCameraToOriginalPosition = false;
                }

                if (gameState == GameState.TimeToRoll)  // is it time to roll the dice?
                {
                    winneragain = false;
                    // Roll the dice
                    // If the dice roll fails for some reason, wait a second & try again.
                    // TODO: report dice roll errors to the user? wait longer between retries? give up?
                    bool isPaused = false;
                    if(_timer <= 0)
                    {
                        isPaused = false;
                    }
                    else
                    {
                        isPaused = true;
                        _timer -= timeElapsed * Time.deltaTime;
                    }

                    if (!sceneHandler.GetDiceRoll(out die1, out die2, isPaused))
                    {
                        timeToNextUpdate = timeElapsed + 1.0f;
                        return;
                    }

                    Animator die1Animator = die1GameObject.GetComponent<Animator>();
                    Animator die2Animator = die2GameObject.GetComponent<Animator>();
                    string[] dieAnimatorStateNames = { "Roll 1", "Roll 2", "Roll 3", "Roll 4", "Roll 5", "Roll 6" };

                    // Animate the dice, then get ready to update the board once the roll animation is over:
                    cannonAudioSource.Play();
                    die1GameObject.GetComponent<Renderer>().enabled = true;
                    die2GameObject.GetComponent<Renderer>().enabled = true;
                    //die1Animator.Play(dieAnimatorStateNames[die1 - 1], -1, 0.0f);
                    //die2Animator.Play(dieAnimatorStateNames[die2 - 1], -1, 0.0f);
                    timeToNextUpdate = timeElapsed + DiceTweener.Instance.Duration + DiceTweener.Instance.RotateDuration + 0.5f; // 0.5f sec for extra wait before
                    gameState = GameState.Rolled;
                    playerposition[(die1 + die2) - 2]++;

                    DiceTweener.Instance.AnimateDices3D(die1, die2);
                    //DiceUIAnimator.Instance.AnimateUIDices(die1, die2);
                    //DiceAnimator.Instance.Dice_1_Roll = die1;
                    //DiceAnimator.Instance.Dice_2_Roll = die2;
                    //DiceAnimator.Instance.IsAnimate = true;
                    //DiceAnimator.Instance.AnimateDices();
                    // Debug.Log(count++);
                    count++;
                    _rolCountText.text = count+"";
                }
                else    // is it time to update the board?
                {
                    
                    int arrayPos = die1 + die2 - 2;

               
                    for (int i = 0; i < winershorses.Count; i++)
                    {
                        //Debug.Log(i);
                        ///Debug.Log(horseslist[i].name);
                        //horseslist[i].GetComponentInChildren<horsenumber>().WinParticle.SetActive(true);
                       
                        if (arrayPos == winershorses[i])
                        {
                            
                            for (int j = 0; j < playdetail.Count; j++)
                            {

                            if (playdetail[j].horsenumber == (winershorses[i] + 2))
                            {

                                    if (i == 0)
                                    {
                                    //Debug.Log("You are winner!");
                                  
                                        winner.text = playdetail[j].playername;
                                    
                                    }

                                     if (i == 1)
                                     {                                       
                                        winner.text = playdetail[j].playername;
                                    
                                    }


                                    if (i == 2)
                                    {
                                            //Debug.Log("You are third!");                                   
                                            winner.text = playdetail[j].playername;
                                     
                                    }



                                }
                            }

                            gameState = GameState.TimeToRoll;
                            winneragain = true;
                        }
                    }
                    if (!winneragain)
                    {
                        UnityEngine.GameObject[] horses = { horse2GameObject, horse3GameObject, horse4GameObject, horse5GameObject, horse6GameObject, horse7GameObject, horse8GameObject, horse9GameObject, horse10GameObject, horse11GameObject, horse12GameObject };
                        ref UnityEngine.GameObject theHorse = ref horses[arrayPos];
                        float audioLength = 0.0F;
                        // Update the dice HUD:
                        string[] dieResourceNames = { "Sprites/Dice/one", "Sprites/Dice/two", "Sprites/Dice/three", "Sprites/Dice/four", "Sprites/Dice/five", "Sprites/Dice/six" };

                        if (hudDie3Image.enabled && hudDie4Image.enabled)
                        {
                            hudDie5Image.enabled = true;
                            hudDie5Image.sprite = hudDie3Image.sprite;
                            hudDie6Image.enabled = true;
                            hudDie6Image.sprite = hudDie4Image.sprite;
                        }
                        if (hudDie1Image.enabled && hudDie2Image.enabled)
                        {
                            hudDie3Image.enabled = true;
                            hudDie3Image.sprite = hudDie1Image.sprite;
                            hudDie4Image.enabled = true;
                            hudDie4Image.sprite = hudDie2Image.sprite;
                        }
                        hudDie1Image.enabled = true;
                        hudDie2Image.enabled = true;
                        hudDie1Image.sprite = Resources.Load<Sprite>(dieResourceNames[die1 - 1]);
                        hudDie2Image.sprite = Resources.Load<Sprite>(dieResourceNames[die2 - 1]);

                        // Animate moving the horse:
                        {
                            theHorse.transform.DOMoveX(theHorse.transform.position.x - 0.7f, updateOnTime / 0.4f);
                            theHorse.transform.GetChild(1).GetComponent<Animator>().SetTrigger("walk");
                            isWalking = true;
                        }
                        isWalking = false;
                        max = -7;
                        if (winershorses.Count < 1)
                        {
                            for (int i = 0; i < playerposition.Length; i++)
                            {
                                if (playerposition[i] > max)
                                {
                                    max = playerposition[i];
                                    maxval = i;
                                    if (playershorse == maxval + 2)
                                    {                                        
                                        postion1.text = "1." + PlayerPrefs.GetString("Username");
                                    }
                                    else
                                    {
                                        postion1.text = "1.Horse:" + (maxval + 2).ToString();
                                    }

                                    if (SceneManager.GetActiveScene().name == "Multiplayer")
                                    {
                                        for (int u = 0; u < playdetail.Count; u++)
                                        {
                                            if (playdetail[u].horsenumber == maxval)
                                            {
                                                postion1.text = "1." + playdetail[u].playername.ToString();
                                               
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        max = -7;
                        if (winershorses.Count < 2)
                        {
                            for (int i = 0; i < playerposition.Length; i++)
                            {
                                if (i != maxval)
                                {
                                    if (playerposition[i] > max)
                                    {
                                        max = playerposition[i];
                                        maxval1 = i;
                                        //  Debug.Log(maxval1);
                                        if (playershorse == maxval1 + 2)
                                        {
                                            postion2.text = "2." + PlayerPrefs.GetString("Username");
                                        }
                                        else
                                        {
                                            postion2.text = "2.Horse:" + (maxval1 + 2).ToString();
                                        }
                                        //if (SceneManager.GetActiveScene().name == "RaceScene")
                                        //{

                                        //}
                                        if (SceneManager.GetActiveScene().name == "Multiplayer")
                                        {
                                            for (int u = 0; u < playdetail.Count; u++)
                                            {
                                                if (playdetail[u].horsenumber == maxval1)
                                                {
                                                    postion2.text = "2." + playdetail[u].playername.ToString();
                                                }
                                            }
                                           

                                        }
                                    }
                                }
                            }
                        }
                        max = -7;
                        if (winershorses.Count < 3)
                        {
                            for (int i = 0; i < playerposition.Length; i++)
                            {
                                if (i != maxval && i != maxval1)
                                {
                                    if (playerposition[i] > max)
                                    {
                                        max = playerposition[i];
                                        maxval2 = i;
                                        // Debug.Log(maxval2);
                                        if (playershorse == (maxval2) + 2)
                                        {

                                            postion3.text = "3." + PlayerPrefs.GetString("Username");
                                           
                                        }
                                        else
                                        {

                                            postion3.text = "3.Horse:" + (maxval2 + 2).ToString();
                                       
                                        }
                                        //if (SceneManager.GetActiveScene().name == "RaceScene")
                                        //{

                                        //}
                                        if (SceneManager.GetActiveScene().name == "Multiplayer")
                                        {
                                            for (int u = 0; u < playdetail.Count; u++)
                                            {
                                                if (playdetail[u].horsenumber == maxval2)
                                                {
                                                    postion3.text = "3." + playdetail[u].playername.ToString();

                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        max = -7;
                        for (int i = 0; i < playerposition.Length; i++)
                        {
                            if (i != maxval && i != maxval1 && i != maxval2)
                            {
                                if (playerposition[i] > max)
                                {
                                    max = playerposition[i];
                                    maxval3 = i;
                                    //  Debug.Log(maxval3);
                                    if (playershorse == (maxval3) + 2)
                                    {
                                        postion4.text = "4." + PlayerPrefs.GetString("Username");
                                    }
                                    else
                                    {

                                        postion4.text = "4.Horse:" + (maxval3 + 2).ToString();
                                    }
                                    //if (SceneManager.GetActiveScene().name == "RaceScene")
                                    //{

                                    //}
                                    postion4.text = "4.Horse:" + (maxval3 + 2).ToString();

                                    if (SceneManager.GetActiveScene().name == "Multiplayer")
                                    {
                                        for (int u = 0; u < playdetail.Count; u++)
                                        {
                                            if (playdetail[u].horsenumber == maxval3)
                                            {
                                                postion4.text = "4." + playdetail[u].playername.ToString();
                                            }

                                        }

                                    }
                                }
                            }
                        }
                        if (horseHasAdvancedArray[arrayPos] + 1 == horseHasWonArray[arrayPos])  // did it win?
                        {
                            UnityEngine.AudioSource[] horseVictorySources = { horse2VictoryAudioSource, horse3VictoryAudioSource, horse4VictoryAudioSource, horse5VictoryAudioSource, horse6VictoryAudioSource, horse7VictoryAudioSource, horse8VictoryAudioSource, horse9VictoryAudioSource, horse10VictoryAudioSource, horse11VictoryAudioSource, horse12VictoryAudioSource };
                            ref UnityEngine.AudioSource theAudioSource = ref horseVictorySources[arrayPos];
                            winershorses.Add(arrayPos);

                            if (winershorses.Count > 0)
                            {
                                horsenumber horseInstance = horseslist[winershorses[winershorses.Count - 1]].GetComponentInChildren<horsenumber>();
                                horseInstance.WinParticle.SetActive(true);
                                horseInstance.Trophies[winershorses.Count - 1].transform.parent.gameObject.SetActive(true);
                                horseInstance.Trophies[winershorses.Count - 1].SetActive(true);                   
                                horseInstance.Position_tmp.gameObject.SetActive(true);
                                switch(winershorses.Count)
                                {
                                    case 1:
                                        horseInstance.Position_tmp.text = "1st";
                                        theAudioSource.Play();
                                        if (SceneManager.GetActiveScene().name == "Multiplayer" && PlayerPrefs.GetString("started_match_now") == "true")                                            
                                        {
                                            PlayerPrefs.SetString("private_room_stargame", "false");

                                            DataCollector.instance.event_runningz_fn_closed(PlayerPrefs.GetString("eventID"));
                                            if (playershorse == winershorses[0] + 2)
                                            {
                                                winner.text = PlayerPrefs.GetString("Username");
                                                //print("1stttttttttttttt   =1st  winner.text tttttt" + winner.text);
                                                bg_for_second_winner.SetActive(false);
                                                bg_for_third_winner.SetActive(false);


                                                PlayerPrefs.SetInt("prize_winners_check", PlayerPrefs.GetInt("prize_winners_check") + 1);
                                                    if (PlayerPrefs.GetInt("prize_winners_check") <= PlayerPrefs.GetInt("prize_winners"))
                                                    {


                                                       

                                                            int entryfee = PlayerPrefs.GetInt("eventFee");
                                                            if (PlayerPrefs.GetInt("prize_winners_check") == PlayerPrefs.GetInt("prize_winners"))
                                                            {
                                                                prize_money = (int)((PlayerPrefs.GetInt("eventFee") * 11 * 100) / 100);
                                                             
                                                            }
                                                            else
                                                            {
                                                                prize_money = (int)((PlayerPrefs.GetInt("eventFee") * 11 * 70) / 100);
                                                               

                                                            }
                                                            prize_money_TEXT.text = "CONGRATULATIONS! " + winner.text + " IS AT NO. 01  & EARNED CLUB PRIZE MONEY " + prize_money + " COINS".ToString();
                                                            prize_money_TEXT1.text = "".ToString();
                                                            prize_money_TEXT2.text = "".ToString();
                                                            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + prize_money);
                                                            PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + prize_money);
                                                    DataCollector.instance.setCoins();
                                                    DataCollector.instance.SetValues();
                                                            DataCollector.instance.winner1_update(PlayerPrefs.GetString("eventID"), winner.text, prize_money);
                                                                                                             

                                                    }
                                                    if (PlayerPrefs.GetInt("prize_winners_check") == PlayerPrefs.GetInt("prize_winners"))
                                                    {
                                                        endgame_fast();
                                                        break;
                                                    }
                                                
                                            }
                                            else
                                            {
                                                winner.text = "Horse" + (winershorses[0] + 2);
                                                for (int i = 0; i < playdetail.Count; i++)
                                                {
                                                    if (playdetail[i].horsenumber == winershorses[0])
                                                    {

                                                        winner.text = playdetail[i].playername.ToString();
                                                        // print("1stttttttttttttt   =1st  winner.text ttttttssssXXXXX" + winner.text);
                                                        bg_for_second_winner.SetActive(false);
                                                        bg_for_third_winner.SetActive(false);
                                                        PlayerPrefs.SetInt("prize_winners_check", PlayerPrefs.GetInt("prize_winners_check") + 1);
                                                        if (PlayerPrefs.GetInt("prize_winners_check") <= PlayerPrefs.GetInt("prize_winners"))
                                                        {                                                            

                                                                int entryfee = PlayerPrefs.GetInt("eventFee");
                                                                if (PlayerPrefs.GetInt("prize_winners_check") == PlayerPrefs.GetInt("prize_winners"))
                                                                {
                                                                    prize_money = (int)((PlayerPrefs.GetInt("eventFee") * 11 * 100) / 100);                                                                 
                                                                }
                                                                else
                                                                {
                                                                    prize_money = (int)((PlayerPrefs.GetInt("eventFee") * 11 * 70) / 100);

                                                                }
                                                                prize_money_TEXT.text = "CONGRATULATIONS! " + winner.text + " IS AT NO. 01  & EARNED CLUB PRIZE MONEY " + prize_money + " COINS".ToString();
                                                                prize_money_TEXT1.text = "".ToString();
                                                                prize_money_TEXT2.text = "".ToString();
                                                                if (winner.text == PlayerPrefs.GetString("Username"))
                                                                {
                                                                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + prize_money);
                                                                    PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + prize_money);
                                                                }
                                                            DataCollector.instance.setCoins();
                                                            DataCollector.instance.SetValues();
                                                                DataCollector.instance.winner1_update(PlayerPrefs.GetString("eventID"), winner.text, prize_money);
                                                            
                                                            //prize_money_TEXT.text = "CONGRATULATIONS! " + winner.text + " YOU ARE AT NO. 01  & EARNED CLUB PRIZE MONEY " + prize_money + " COINS".ToString();
                                                            // total_coins_TEXT.text = "YOUR TOTAL COINS ARE " + PlayerPrefs.GetInt("Coins").ToString();
                                                        }
                                                        if (PlayerPrefs.GetInt("prize_winners_check") == PlayerPrefs.GetInt("prize_winners"))
                                                        {
                                                            endgame_fast();
                                                            break;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                            break;
                                    case 2:
                                        horseInstance.Position_tmp.text = "2nd";
                                        theAudioSource.Play();
                                        if (SceneManager.GetActiveScene().name == "Multiplayer" && PlayerPrefs.GetString("started_match_now") == "true")
                                        {
                                            DataCollector.instance.event_runningz_fn_closed(PlayerPrefs.GetString("eventID"));
                                            PlayerPrefs.SetString("private_room_stargame", "false");
                                            if (playershorse == winershorses[1] + 2)
                                            {
                                                    second.text = PlayerPrefs.GetString("Username");
                                                    //print("secondddddddddddddddd   =2nd tttttt" + second.text);
                                                bg_for_second_winner.SetActive(true);
                                                bg_for_third_winner.SetActive(false);
                                                PlayerPrefs.SetInt("prize_winners_check", PlayerPrefs.GetInt("prize_winners_check") + 1);

                                                    if ( PlayerPrefs.GetInt("prize_winners_check") <= PlayerPrefs.GetInt("prize_winners"))
                                                    {
                                                        int entryfee = PlayerPrefs.GetInt("eventFee");
                                                        if (PlayerPrefs.GetInt("prize_winners_check") == PlayerPrefs.GetInt("prize_winners"))
                                                        {
                                                            prize_money = (int)((PlayerPrefs.GetInt("eventFee") * 11 * 30) / 100);
                                                        }
                                                        else
                                                        {
                                                            prize_money = (int)((PlayerPrefs.GetInt("eventFee") * 11 * 20) / 100);
                                                        }
                                                    prize_money_TEXT1.text = second.text + " IS AT NO. 02  & EARNED CLUB PRIZE MONEY " + prize_money + " COINS".ToString();
                                                    prize_money_TEXT2.text = "".ToString();
                                                   
                                                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + prize_money);
                                                        PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + prize_money);
                                                    DataCollector.instance.setCoins();
                                                    DataCollector.instance.SetValues();
                                                        DataCollector.instance.winner2_update(PlayerPrefs.GetString("eventID"), second.text, prize_money);
                                                       
                                                    }
                                                    if (PlayerPrefs.GetInt("prize_winners_check") == PlayerPrefs.GetInt("prize_winners"))
                                                    {
                                                        endgame_fast();
                                                        break;
                                                    }
                                                
                                            }
                                            else
                                            {

                                                second.text = "Horse" + (winershorses[1] + 2);                                               
                                                for (int i = 0; i < playdetail.Count; i++)
                                                {
                                                    if (playdetail[i].horsenumber == winershorses[1])
                                                    {

                                                            second.text = playdetail[i].playername.ToString();
                                                           // print("2NDDDDDDDD    winner.text ttttttssssXXXXX" + second.text);
                                                        bg_for_second_winner.SetActive(true);
                                                        bg_for_third_winner.SetActive(false);
                                                        PlayerPrefs.SetInt("prize_winners_check", PlayerPrefs.GetInt("prize_winners_check") + 1);

                                                            if ( PlayerPrefs.GetInt("prize_winners_check") <= PlayerPrefs.GetInt("prize_winners"))
                                                            {
                                                                int entryfee = PlayerPrefs.GetInt("eventFee");
                                                                if (PlayerPrefs.GetInt("prize_winners_check") == PlayerPrefs.GetInt("prize_winners"))
                                                                {
                                                                    prize_money = (int)((PlayerPrefs.GetInt("eventFee") * 11 * 30) / 100);
                                                                }
                                                                else
                                                                {
                                                                    prize_money = (int)((PlayerPrefs.GetInt("eventFee") * 11 * 20) / 100);
                                                                }
                                                                prize_money_TEXT1.text = second.text + " IS AT NO. 02  & EARNED CLUB PRIZE MONEY " + prize_money + " COINS".ToString();
                                                                prize_money_TEXT2.text = "".ToString();
                                                            if (second.text == PlayerPrefs.GetString("Username"))
                                                            {
                                                                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + prize_money);
                                                                PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + prize_money);
                                                            }
                                                            DataCollector.instance.setCoins();
                                                            DataCollector.instance.SetValues();
                                                                DataCollector.instance.winner2_update(PlayerPrefs.GetString("eventID"), second.text, prize_money);
                                                                // if (playdetail[i].playername == PhotonNetwork.LocalPlayer.NickName)
                                                                //{
                                                                //  prize_money_TEXT.text = "CONGRATULATIONS! " + second.text + " YOU ARE AT NO. 02  & EARNED CLUB PRIZE MONEY " + prize_money + " COINS".ToString();
                                                                //  total_coins_TEXT.text = "YOUR TOTAL COINS ARE " + PlayerPrefs.GetInt("Coins").ToString();
                                                                //}
                                                            }
                                                            if (PlayerPrefs.GetInt("prize_winners_check") == PlayerPrefs.GetInt("prize_winners"))
                                                            {
                                                                endgame_fast();
                                                                break;
                                                            }
                                                        
                                                    }
                                                }
                                            }
                                        }
                                            
                                        break;
                                    case 3:
                                        horseInstance.Position_tmp.text = "3rd";
                                        theAudioSource.Play();
                                        if (SceneManager.GetActiveScene().name == "Multiplayer" && PlayerPrefs.GetString("started_match_now") == "true")
                                        {
                                            DataCollector.instance.event_runningz_fn_closed(PlayerPrefs.GetString("eventID"));
                                            PlayerPrefs.SetString("private_room_stargame", "false");
                                            if (playershorse == winershorses[2] + 2)
                                            {
                                                third.text = PlayerPrefs.GetString("Username");
                                                //print("THIRD   =3RD tttttt" + third.text);
                                                
                                                bg_for_third_winner.SetActive(true);
                                                third.text = PlayerPrefs.GetString("Username");
                                                    PlayerPrefs.SetInt("prize_winners_check", PlayerPrefs.GetInt("prize_winners_check") + 1);

                                                    if (PlayerPrefs.GetInt("prize_winners_check") <= PlayerPrefs.GetInt("prize_winners"))
                                                    {
                                                        int entryfee = PlayerPrefs.GetInt("eventFee");
                                                        if (PlayerPrefs.GetInt("prize_winners_check") == PlayerPrefs.GetInt("prize_winners"))
                                                        {
                                                            prize_money = (int)((PlayerPrefs.GetInt("eventFee") * 11 * 10) / 100);
                                                        }
                                                        else
                                                        {
                                                            prize_money = (int)((PlayerPrefs.GetInt("eventFee") * 11 * 10) / 100);
                                                        }
                                                    prize_money_TEXT2.text = third.text + " IS AT NO. 03  & EARNED CLUB PRIZE MONEY " + prize_money + " COINS".ToString();
                                                    
                                                        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + prize_money);
                                                        PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + prize_money);
                                                    DataCollector.instance.setCoins();
                                                    DataCollector.instance.SetValues();
                                                        DataCollector.instance.winner3_update(PlayerPrefs.GetString("eventID"), third.text, prize_money);
                                                    }
                                                    if (PlayerPrefs.GetInt("prize_winners_check") == PlayerPrefs.GetInt("prize_winners"))
                                                    {
                                                        endgame_fast();
                                                        break;
                                                    }
                                                
                                            }
                                            else
                                            {

                                                third.text = "Horse" + (winershorses[2] + 2);
                                                for (int i = 0; i < playdetail.Count; i++)
                                                {
                                                    if (playdetail[i].horsenumber == winershorses[2])
                                                    {

                                                        third.text = playdetail[i].playername.ToString();
                                                        //print("3RD    winner.text ttttttssssXXXXX" + third.text);
                                                        bg_for_third_winner.SetActive(true);
                                                        third.text = playdetail[i].playername.ToString();
                                                            //print("winerrrrrrrrrrrrthird.text " + third.text);
                                                            PlayerPrefs.SetInt("prize_winners_check", PlayerPrefs.GetInt("prize_winners_check") + 1);

                                                            if ( PlayerPrefs.GetInt("prize_winners_check") <= PlayerPrefs.GetInt("prize_winners"))
                                                            {
                                                                int entryfee = PlayerPrefs.GetInt("eventFee");
                                                                if (PlayerPrefs.GetInt("prize_winners_check") == PlayerPrefs.GetInt("prize_winners"))
                                                                {
                                                                    prize_money = (int)((PlayerPrefs.GetInt("eventFee") * 11 * 10) / 100);
                                                                }
                                                                else
                                                                {
                                                                    prize_money = (int)((PlayerPrefs.GetInt("eventFee") * 11 * 10) / 100);
                                                                }
                                                                prize_money_TEXT2.text = third.text + " IS AT NO. 03  & EARNED CLUB PRIZE MONEY " + prize_money + " COINS".ToString();
                                                                if (third.text == PlayerPrefs.GetString("Username"))
                                                                {
                                                                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + prize_money);
                                                                    PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + prize_money);
                                                                }
                                                            DataCollector.instance.setCoins();
                                                            DataCollector.instance.SetValues();
                                                                DataCollector.instance.winner3_update(PlayerPrefs.GetString("eventID"), third.text, prize_money);
                                                            }
                                                            if (PlayerPrefs.GetInt("prize_winners_check") == PlayerPrefs.GetInt("prize_winners"))
                                                            {
                                                                endgame_fast();
                                                                break;
                                                            }
                                                        
                                                    }
                                                }
                                            }
                                        }
                                        break;
                                }

                                _timer = 5f;
                            }
                            // Move camera to winning horse
                            if (winershorses.Count == 3)
                            {
                                if (alltype_trophies_bool == true)
                                {
                                    PlayerPrefs.SetInt("alltype_trophies", PlayerPrefs.GetInt("alltype_trophies") + 1);
                                    alltype_trophies_bool = false;
                                }
                                if (playershorse == winershorses[0] + 2)
                                {                                   
                                    PlayerPrefs.SetInt("achievements" + 0, 1);//achievement 1
                                    PlayerPrefs.SetInt("complete_three_withoutwinning", 0);
                                    PlayerPrefs.SetInt("achievements" + 27, 1);//ACHIEVEMENT 28
                                    PlayerPrefs.SetInt("onewin", 1);
                                    winner.text = PlayerPrefs.GetString("Username");
                                    //print("winerrrrrrrrrrrrUsernameUsername  " + PlayerPrefs.GetString("Username"));
                                    if (onetime_achive_lvl1 == false)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 0, 1);//achievement 1
                                        onetime_achive_lvl1 = true;
                                        PlayerPrefs.SetInt("achievements_lvl" + 1, PlayerPrefs.GetInt("achievements_lvl" + 1)+1);
                                        if (PlayerPrefs.GetInt("achievements_lvl" + 1) == 20)
                                        {
                                            PlayerPrefs.SetInt("achievements" + 1, 1);
                                        }
                                        if (PlayerPrefs.GetInt("achievements_lvl" + 1) == 25)
                                        {
                                            PlayerPrefs.SetInt("achievements" + 2, 1);
                                        }
                                    }
                                    if (PlayerPrefs.GetInt("achievements" + 23)== 0 )//achievement 25
                                    {
                                        PlayerPrefs.SetInt("achievements" + 24, 1);//achievement 25
                                    }
                                    if (PlayerPrefs.GetInt("achievements" + 23) == 1)//achievement 26
                                    {
                                        PlayerPrefs.SetInt("achievements" + 25, 1);//achievement 26
                                    }
                                    PlayerPrefs.SetInt("achievements_lvl" + 0, 1);
                                    PlayerPrefs.SetInt("tropy_gold", PlayerPrefs.GetInt("tropy_gold") + 1);
                                    PlayerPrefs.SetFloat("totalsinglegameswin", (PlayerPrefs.GetFloat("totalsinglegameswin") + 1f));
                                        PlayerPrefs.SetInt("EXP", PlayerPrefs.GetInt("EXP") + 10);
                                        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 100);
                                    PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") +100);
                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 10000 && PlayerPrefs.GetInt("all_time_Coins") < 50000)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 11, 1);//ACHIEVEMENT 12 
                                    }
                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 50000 && PlayerPrefs.GetInt("all_time_Coins") < 100000)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 12, 1);//ACHIEVEMENT 13 
                                    }
                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 100000)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 13, 1);//ACHIEVEMENT 14 
                                    }
                                    if (PlayerPrefs.GetInt("achievements_lvl" + 15) == 1)
                                    {
                                        PlayerPrefs.SetInt("tracks_skin_selected_check_count" + 3, 1);
                                        // PlayerPrefs.SetInt("achievements" + 15, 1);//ACHIEVEMENT 16
                                    }
                                    if (PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 3) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 4) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 5) == 1)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 15, 1);//ACHIEVEMENT 16
                                    }
                                    DataCollector.instance.SetValues();
                                    DataCollector.instance.setCoins();

                                }
                                else
                                {
                                    
                                    if(onetime_achive_lvl15 == false)
                                    {
                                        
                                        PlayerPrefs.SetInt("complete_three_withoutwinning", PlayerPrefs.GetInt("complete_three_withoutwinning") + 1);
                                        PlayerPrefs.SetInt("check_count_game_played", PlayerPrefs.GetInt("check_count_game_played") + 1);
                                        onetime_achive_lvl15 = true;
                                    }
                                    if (PlayerPrefs.GetInt("check_count_game_played") >= 3)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 14, 1);//achievement 15
                                    }
                                    if (PlayerPrefs.GetInt("complete_three_withoutwinning") >= 3)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 26, 1);//achievement 27
                                    }                                   
                                    winner.text = "Horse" + (winershorses[0] + 2);
                                   // print("winerrrrrrrrrrrrhorse 11111111111 " + winner.text);
                                }

                                if (playershorse == winershorses[1] + 2)
                                {
                                    PlayerPrefs.SetInt("complete_three_withoutwinning", 0);
                                    if (onetime_achive_lvl1 == false)
                                    {
                                        onetime_achive_lvl1 = true;
                                        PlayerPrefs.SetInt("achievements" + 0, 1);//achievement 1
                                        PlayerPrefs.SetInt("achievements_lvl" + 1, PlayerPrefs.GetInt("achievements_lvl" + 1) + 1);
                                        if (PlayerPrefs.GetInt("achievements_lvl" + 1) == 20)
                                        {
                                            PlayerPrefs.SetInt("achievements" + 1, 1);//achievement 2
                                        }
                                        if (PlayerPrefs.GetInt("achievements_lvl" + 1) == 25)
                                        {
                                            PlayerPrefs.SetInt("achievements" + 2, 1);//achievement 3
                                        }
                                    }
                                    if (PlayerPrefs.GetInt("achievements" + 23) == 0)//achievement 25
                                    {
                                        PlayerPrefs.SetInt("achievements" + 24, 1);//achievement 25
                                    }
                                    if (PlayerPrefs.GetInt("achievements" + 23) == 1)//achievement 26
                                    {
                                        PlayerPrefs.SetInt("achievements" + 25, 1);//achievement 26
                                    }
                                    PlayerPrefs.SetInt("achievements_lvl" + 0, 1);
                                    second.text = PlayerPrefs.GetString("Username");
                                    PlayerPrefs.SetInt("tropy_silver", PlayerPrefs.GetInt("tropy_silver") + 1);
                                    PlayerPrefs.SetFloat(("totalsinglegameswin"), PlayerPrefs.GetFloat("totalsinglegameswin") + 0.7f);
                                        PlayerPrefs.SetInt("EXP", PlayerPrefs.GetInt("EXP") + 5);
                                        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 50);
                                    PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 50);
                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 10000 && PlayerPrefs.GetInt("all_time_Coins") < 50000)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 11, 1);//ACHIEVEMENT 12 
                                    }
                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 50000 && PlayerPrefs.GetInt("all_time_Coins") < 100000)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 12, 1);//ACHIEVEMENT 13 
                                    }
                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 100000)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 13, 1);//ACHIEVEMENT 14 
                                    }
                                    if (PlayerPrefs.GetInt("achievements_lvl" + 15)==1)   
                                    {
                                        PlayerPrefs.SetInt("tracks_skin_selected_check_count" + 4, 1);
                                        // PlayerPrefs.SetInt("achievements" + 15, 1);//ACHIEVEMENT 16
                                    }
                                    if (PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 3) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 4) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 5) == 1)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 15, 1);//ACHIEVEMENT 16
                                    }
                                    DataCollector.instance.SetValues();
                                    DataCollector.instance.setCoins();

                                }
                                else
                                {
                                    if (onetime_achive_lvl15 == false)
                                    {
                                        PlayerPrefs.SetInt("complete_three_withoutwinning", PlayerPrefs.GetInt("complete_three_withoutwinning") + 1);
                                        PlayerPrefs.SetInt("check_count_game_played", PlayerPrefs.GetInt("check_count_game_played") + 1);
                                        onetime_achive_lvl15 = true;
                                    }
                                    if (PlayerPrefs.GetInt("complete_three_withoutwinning") >= 3)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 26, 1);//achievement 27
                                    }
                                    if (PlayerPrefs.GetInt("check_count_game_played") >= 3)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 14, 1);//achievement 15
                                    }
                                    second.text = "Horse" + (winershorses[1] + 2);
                                   // print("winerrrrrrrrrrrrhorse seconddddddddddddddddddd  " + second.text);
                                }
                                if (playershorse == winershorses[2] + 2)
                                {
                                    PlayerPrefs.SetInt("complete_three_withoutwinning", 0);
                                    if (onetime_achive_lvl1 == false)
                                    {
                                        onetime_achive_lvl1 = true;
                                        PlayerPrefs.SetInt("achievements_lvl" + 1, PlayerPrefs.GetInt("achievements_lvl" + 1) + 1); //ACHIEVEMENT 2 
                                        if (PlayerPrefs.GetInt("achievements_lvl" + 1) == 20)
                                        {
                                            PlayerPrefs.SetInt("achievements" + 1, 1);
                                        }
                                        if (PlayerPrefs.GetInt("achievements_lvl" + 1) == 25)
                                        {
                                            PlayerPrefs.SetInt("achievements" + 2, 1);
                                        }
                                    }
                                    PlayerPrefs.SetInt("achievements_lvl" + 0, 1);//ACHIEVEMENT 1 
                                    if (PlayerPrefs.GetInt("achievements" + 23) == 0)//achievement 25
                                    {
                                        PlayerPrefs.SetInt("achievements" + 24, 1);//achievement 25
                                    }
                                    if (PlayerPrefs.GetInt("achievements" + 23) == 1)//achievement 26
                                    {
                                        PlayerPrefs.SetInt("achievements" + 25, 1);//achievement 26
                                    }
                                    third.text = PlayerPrefs.GetString("Username");
                                   // print("winerrrrrrrrrrrrhorse thirddddddddddddddddd  " + third.text);
                                    PlayerPrefs.SetInt("tropy_bronze", PlayerPrefs.GetInt("tropy_bronze") + 1);
                                    PlayerPrefs.SetFloat("totalsinglegameswin", (PlayerPrefs.GetFloat("totalsinglegameswin") + .5f));
                                    PlayerPrefs.SetInt("EXP", PlayerPrefs.GetInt("EXP") + 2);
                                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 25);
                                    PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 25);
                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 10000 && PlayerPrefs.GetInt("all_time_Coins") < 50000)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 11, 1);//ACHIEVEMENT 12 
                                    }
                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 50000 && PlayerPrefs.GetInt("all_time_Coins") < 100000)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 12, 1);//ACHIEVEMENT 13 
                                    }
                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 100000 )
                                    {
                                        PlayerPrefs.SetInt("achievements" + 13, 1);//ACHIEVEMENT 14 
                                    }
                                    if (PlayerPrefs.GetInt("achievements_lvl" + 15) == 1)
                                    {
                                        PlayerPrefs.SetInt("tracks_skin_selected_check_count" + 5, 1);
                                        // PlayerPrefs.SetInt("achievements" + 15, 1);//ACHIEVEMENT 16
                                    }
                                    if (PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 3) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 4) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 5) == 1)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 15, 1);//ACHIEVEMENT 16
                                    }
                                    DataCollector.instance.SetValues();
                                    DataCollector.instance.setCoins();
                                }
                                else
                                {
                                    if (onetime_achive_lvl15 == false)
                                    {
                                        PlayerPrefs.SetInt("complete_three_withoutwinning", PlayerPrefs.GetInt("complete_three_withoutwinning") + 1);
                                        PlayerPrefs.SetInt("check_count_game_played", PlayerPrefs.GetInt("check_count_game_played") + 1);
                                        onetime_achive_lvl15 = true;
                                    }
                                    if (PlayerPrefs.GetInt("check_count_game_played") >= 3)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 14, 1);//achievement 15
                                    }
                                    if (PlayerPrefs.GetInt("complete_three_withoutwinning") >= 3)
                                    {
                                        PlayerPrefs.SetInt("achievements" + 26, 1);//achievement 27
                                    }
                                    third.text = "Horse" + (winershorses[2] + 2);

                                }
                                if (SceneManager.GetActiveScene().name == "Multiplayer")
                                {                                   
                                    winner.text = "Horse" + (winershorses[0] + 2);
                                   
                                    for (int i = 0; i < playdetail.Count; i++)
                                    {
                                        if (playdetail[i].horsenumber == winershorses[0])
                                        {
                                            
                                            winner.text = playdetail[i].playername.ToString();
                                          
                                            if (playdetail[i].playername == PhotonNetwork.LocalPlayer.NickName)
                                            {
                                               // prize_money_TEXT.text = "CONGRATULATIONS! YOU ARE AT NO. 01  & EARNED CLUB PRIZE MONEY " + prize_money + " COINS".ToString();
                                               // total_coins_TEXT.text = "YOUR TOTAL COINS ARE " + PlayerPrefs.GetInt("Coins").ToString();
                                               

                                                if (onetime_achive_lvl7 == false)
                                                {
                                                    if (multiplayergameswin == true)
                                                    {
                                                        PlayerPrefs.SetInt("multiplayergameswin", PlayerPrefs.GetInt("multiplayergameswin") + 1);
                                                        multiplayergameswin = false;
                                                    }
                                                    if (alltype_trophies_bool == true)
                                                    {
                                                        PlayerPrefs.SetInt("alltype_trophies", PlayerPrefs.GetInt("alltype_trophies") + 1);
                                                        alltype_trophies_bool = false;
                                                    }
                                                    PlayerPrefs.SetInt("complete_three_withoutwinning", 0);
                                                    PlayerPrefs.SetInt("achievements" + 27, 1);//ACHIEVEMENT 28
                                                    onetime_achive_lvl7 = true;
                                                    PlayerPrefs.SetInt("achievements_lvl" + 6, PlayerPrefs.GetInt("achievements_lvl" + 6) + 1); //ACHIEVEMENT 7 
                                                    if (PlayerPrefs.GetInt("achievements_lvl" + 6) == 10)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 6, 1); //ACHIEVEMENT 7 
                                                    }
                                                    if (PlayerPrefs.GetInt("achievements_lvl" + 7) == 25) //ACHIEVEMENT 8 
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 7, 1);
                                                    }

                                                    PlayerPrefs.SetInt("achievements" + 5, 1);   //ACHIEVEMENT 6   
                                                    if (PlayerPrefs.GetInt("achievements" + 23) == 0)//achievement 25
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 24, 1);//achievement 25
                                                    }
                                                    if (PlayerPrefs.GetInt("achievements" + 23) == 1)//achievement 26
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 25, 1);//achievement 26
                                                    }
                                                    PlayerPrefs.SetInt("tropy_gold", PlayerPrefs.GetInt("tropy_gold") + 1);
                                                    PlayerPrefs.SetInt("EXP", PlayerPrefs.GetInt("EXP") + 10);
                                                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 100);
                                                    PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 100);
                                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 10000 && PlayerPrefs.GetInt("all_time_Coins") < 50000)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 11, 1);//ACHIEVEMENT 12 
                                                    }
                                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 50000 && PlayerPrefs.GetInt("all_time_Coins") < 100000)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 12, 1);//ACHIEVEMENT 13 
                                                    }
                                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 100000)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 13, 1);//ACHIEVEMENT 14 
                                                    }
                                                    PlayerPrefs.SetFloat("totalMultiplayergamesplayedwin", (PlayerPrefs.GetFloat("totalMultiplayergamesplayedwin") + 1f));
                                                    if (PlayerPrefs.GetInt("achievements_lvl" + 15) == 1)
                                                    {
                                                        PlayerPrefs.SetInt("tracks_skin_selected_check_count" + 3, 1);

                                                    }
                                                    if (PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 3) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 4) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 5) == 1)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 15, 1);//ACHIEVEMENT 16
                                                    }
                                                    DataCollector.instance.SetValues();
                                                    DataCollector.instance.setCoins();
                                                }
                                            }
                                           
                                        }
                                    }

                                    for (int i = 0; i < playdetail.Count; i++)
                                    {
                                        if (playdetail[i].horsenumber == winershorses[1])
                                        {
                                            second.text = playdetail[i].playername.ToString();                                          
                                            if (playdetail[i].playername == PhotonNetwork.LocalPlayer.NickName)
                                            {
                                                //prize_money_TEXT.text = "CONGRATULATIONS! YOU ARE AT NO. 02  & EARNED CLUB PRIZE MONEY " + prize_money + " COINS".ToString();
                                                //total_coins_TEXT.text = "YOUR TOTAL COINS ARE " + PlayerPrefs.GetInt("Coins").ToString();
                                               
                                                if (onetime_achive_lvl7 == false)
                                                {
                                                    if (multiplayergameswin == true)
                                                    {
                                                        PlayerPrefs.SetInt("multiplayergameswin", PlayerPrefs.GetInt("multiplayergameswin") + 1);
                                                        multiplayergameswin = false;
                                                    }
                                                    if (alltype_trophies_bool == true)
                                                    {
                                                        PlayerPrefs.SetInt("alltype_trophies", PlayerPrefs.GetInt("alltype_trophies") + 1);
                                                        alltype_trophies_bool = false;
                                                    }
                                                    PlayerPrefs.SetInt("complete_three_withoutwinning", 0);
                                                    onetime_achive_lvl7 = true;
                                                    PlayerPrefs.SetInt("achievements_lvl" + 6, PlayerPrefs.GetInt("achievements_lvl" + 6) + 1); //ACHIEVEMENT 7 
                                                    if (PlayerPrefs.GetInt("achievements_lvl" + 6) == 10)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 6, 1); //ACHIEVEMENT 7 
                                                    }
                                                    if (PlayerPrefs.GetInt("achievements_lvl" + 7) == 25) //ACHIEVEMENT 8 
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 7, 1);
                                                    }

                                                    PlayerPrefs.SetInt("achievements" + 5, 1);   //ACHIEVEMENT 6   
                                                    PlayerPrefs.SetInt("tropy_silver", PlayerPrefs.GetInt("tropy_silver") + 1);
                                                    PlayerPrefs.SetInt("EXP", PlayerPrefs.GetInt("EXP") + 10);
                                                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 100);
                                                    PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 100);
                                                    if (PlayerPrefs.GetInt("achievements" + 23) == 0)//achievement 25
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 24, 1);//achievement 25
                                                    }
                                                    if (PlayerPrefs.GetInt("achievements" + 23) == 1)//achievement 26
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 25, 1);//achievement 26
                                                    }
                                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 10000 && PlayerPrefs.GetInt("all_time_Coins") < 50000)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 11, 1);//ACHIEVEMENT 12 
                                                    }
                                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 50000 && PlayerPrefs.GetInt("all_time_Coins") < 100000)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 12, 1);//ACHIEVEMENT 13 
                                                    }
                                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 100000)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 13, 1);//ACHIEVEMENT 14 
                                                    }
                                                    PlayerPrefs.SetFloat("totalMultiplayergamesplayedwin", (PlayerPrefs.GetFloat("totalMultiplayergamesplayedwin") + .7f));
                                                    if (PlayerPrefs.GetInt("achievements_lvl" + 15) == 1)
                                                    {
                                                        PlayerPrefs.SetInt("tracks_skin_selected_check_count" + 4, 1);
                                                        // PlayerPrefs.SetInt("achievements" + 15, 1);//ACHIEVEMENT 16
                                                    }
                                                    if (PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 3) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 4) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 5) == 1)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 15, 1);//ACHIEVEMENT 16
                                                    }
                                                    DataCollector.instance.SetValues();
                                                    DataCollector.instance.setCoins();
                                                }
                                            }
                                           
                                        }
                                    }

                                    third.text = "Horse" + (winershorses[2] + 2);
                                    for (int i = 0; i < playdetail.Count; i++)
                                    {
                                        if (playdetail[i].horsenumber == winershorses[2])
                                        {
                                            third.text = playdetail[i].playername.ToString();                                           
                                            if (playdetail[i].playername == PhotonNetwork.LocalPlayer.NickName)
                                            {
                                               // prize_money_TEXT.text = "CONGRATULATIONS! YOU ARE AT NO. 03  & EARNED CLUB PRIZE MONEY " + prize_money + " COINS".ToString();
                                               // total_coins_TEXT.text = "YOUR TOTAL COINS ARE " + PlayerPrefs.GetInt("Coins").ToString();
                                                if (onetime_achive_lvl7 == false)
                                                {
                                                    
                                                    if (multiplayergameswin == true)
                                                    {
                                                        PlayerPrefs.SetInt("multiplayergameswin", PlayerPrefs.GetInt("multiplayergameswin") + 1);
                                                        multiplayergameswin = false;
                                                    }
                                                    if (alltype_trophies_bool == true)
                                                    {
                                                        PlayerPrefs.SetInt("alltype_trophies", PlayerPrefs.GetInt("alltype_trophies") + 1);
                                                        alltype_trophies_bool = false;
                                                    }
                                                    PlayerPrefs.SetInt("complete_three_withoutwinning", 0);
                                                    onetime_achive_lvl7 = true;
                                                    PlayerPrefs.SetInt("achievements_lvl" + 6, PlayerPrefs.GetInt("achievements_lvl" + 6) + 1); //ACHIEVEMENT 7 
                                                    if (PlayerPrefs.GetInt("achievements_lvl" + 6) == 10)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 6, 1); //ACHIEVEMENT 7 
                                                    }
                                                    if (PlayerPrefs.GetInt("achievements_lvl" + 7) == 25) //ACHIEVEMENT 8 
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 7, 1);
                                                    }
                                                    PlayerPrefs.SetInt("achievements" + 5, 1);   //ACHIEVEMENT 6   
                                                    PlayerPrefs.SetInt("tropy_bronze", PlayerPrefs.GetInt("tropy_bronze") + 1);
                                                    PlayerPrefs.SetInt("EXP", PlayerPrefs.GetInt("EXP") + 10);
                                                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 100);
                                                    PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 100);
                                                    if (PlayerPrefs.GetInt("achievements" + 23) == 0)//achievement 25
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 24, 1);//achievement 25
                                                    }
                                                    if (PlayerPrefs.GetInt("achievements" + 23) == 1)//achievement 26
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 25, 1);//achievement 26
                                                    }
                                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 10000 && PlayerPrefs.GetInt("all_time_Coins") < 50000)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 11, 1);//ACHIEVEMENT 12 
                                                    }
                                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 50000 && PlayerPrefs.GetInt("all_time_Coins") < 100000)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 12, 1);//ACHIEVEMENT 13 
                                                    }
                                                    if (PlayerPrefs.GetInt("all_time_Coins") >= 100000)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 13, 1);//ACHIEVEMENT 14 
                                                    }
                                                    PlayerPrefs.SetFloat("totalMultiplayergamesplayedwin", (PlayerPrefs.GetFloat("totalMultiplayergamesplayedwin") + .5f));
                                                    if (PlayerPrefs.GetInt("achievements_lvl" + 15) == 1)
                                                    {
                                                        PlayerPrefs.SetInt("tracks_skin_selected_check_count" + 5, 1);
                                                        // PlayerPrefs.SetInt("achievements" + 15, 1);//ACHIEVEMENT 16
                                                    }
                                                    if (PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 3) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 4) == 1 && PlayerPrefs.GetInt("tracks_skin_selected_check_count" + 5) == 1)
                                                    {
                                                        PlayerPrefs.SetInt("achievements" + 15, 1);//ACHIEVEMENT 16
                                                    }
                                                    DataCollector.instance.SetValues();
                                                    DataCollector.instance.setCoins();
                                                }
                                            }
                                           

                                        }
                                    }

                                }

                               
                                //Debug.Log(arrayPos);
                                sceneHandler.EndGame();

                                Invoke("winwait", 5f);
                                roundcounter.text = PlayerPrefs.GetInt("Rounds").ToString();
                                SetLeaderBoard();


                            }
                            //Vector3 horseLocation = theHorse.transform.position + new Vector3(-0.15f, 0.20f, -0.3f);
                            //mainCamera.transform.DOMove(horseLocation, 4.0f);
                            //mainCamera.transform.DORotate(Quaternion.Euler(20.0f, 0.0f, 0.0f).eulerAngles, 3.0f);

                            //sceneHandler.EndGame();

                            //victoryBGMLoop = true;
                            //victoryText.text = "Horse " + (die1 + die2) + " has won the race!";
                            //theAudioSource.Play();

                            //raceBGMAudioSource.Stop();
                            //victoryBGMAudioSource.Play();
                        }
                        else
                        {
                            ref int horseHasAdvanced = ref horseHasAdvancedArray[arrayPos];
                            UnityEngine.AudioSource[][] horseAdvanceSources = { horse2AdvancesSources, horse3AdvancesSources, horse4AdvancesSources, horse5AdvancesSources, horse6AdvancesSources, horse7AdvancesSources, horse8AdvancesSources, horse9AdvancesSources, horse10AdvancesSources, horse11AdvancesSources, horse12AdvancesSources };
                            ref UnityEngine.AudioSource theAudioSource = ref horseAdvanceSources[arrayPos][horseHasAdvanced];

                            theAudioSource.Play();
                            horseHasAdvanced++;
                            audioLength = theAudioSource.clip.length;
                        }
                        // Roll the dice on the next trip through the loop:
                        timeToNextUpdate = timeElapsed + updateOnTime + audioLength;
                        gameState = GameState.TimeToRoll;
                    }
                }
            }
        }
        else if (victoryBGMLoop)
        {
            // Loop the victory BGM at a custom loop point:
            if (!victoryBGMAudioSource.isPlaying)
            {
                victoryBGMAudioSource.time = 5.332f;
                victoryBGMAudioSource.Play();
            }
        }
    }
    void endgame_fast()
    {
       
            sceneHandler.EndGame();
            Invoke("winwait", 2f);
            roundcounter.text = PlayerPrefs.GetInt("Rounds").ToString();
            SetLeaderBoard();
        
    }
    public void winwait()
    {
        winpanel.SetActive(true);
        raceBGMAudioSource.Stop();
        victoryBGMAudioSource.Play();
        victoryBGMLoop = true;
        //if (SceneManager.GetActiveScene().name == "Multiplayer ")
        //{
        //    PhotonNetwork.LeaveRoom();
        //}
    }
  
    public override void OnLeftRoom()
    {
   
        if (PlayerPrefs.GetString("private_room_stargame") == "true" && leaverrom1 == true)
        {
            leaverrom1 = false;
            //PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + PlayerPrefs.GetInt("eventFee"));
          //  print("lefttttttttttttttttttttttttttttttttttt " + PlayerPrefs.GetInt("Coins"));
           // DataCollector.instance.setCoins();
           // DataCollector.instance.SetValues();
        }
        SceneManager.LoadScene("Main Menu Scene");
        base.OnLeftRoom();
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log("Joined again");
        StartCoroutine(ShowPlayerJoinNotification( newPlayer.NickName + " has joined the room"));

        base.OnPlayerEnteredRoom(newPlayer);
    }
    IEnumerator ShowPlayerJoinNotification(string _playerName)
    {
        _playerJoinedNotification.text = _playerName;
        _playerJoinedNotification.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        _playerJoinedNotification.gameObject.SetActive(false);
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
       
        base.OnRoomListUpdate(roomList);
    }

    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        if(PhotonNetwork.IsMasterClient)
        {
            StartCoroutine(StartCooldown(cooldowns));

        }
        base.OnMasterClientSwitched(newMasterClient);
    }
    public void win_buttons(string button_names)
    {
        switch (button_names)
        {

            case "leaveRound":
                {
                    if (SceneManager.GetActiveScene().name == "Multiplayer")
                    {
                        loading_bg.SetActive(true);
                        PhotonNetwork.LeaveRoom();
                        PlayerPrefs.SetString("photonconnected", "true");
                        // SceneManager.LoadScene("Main Menu Scene");
                        StartCoroutine("loading_menu");
                    }
                    else
                    {
                        loading_bg.SetActive(true);

                        // SceneManager.LoadScene("Main Menu Scene");
                        StartCoroutine("loading_menu");
                    }
                 
                }
                break;
            case "nextRound":
                {
                    SceneManager.LoadScene("SinglePlayer");
                    PlayerPrefs.SetInt("Rounds", (PlayerPrefs.GetInt("Rounds")) + 1);
                }
                break;
        }
    }
    IEnumerator loading_menu()
    {
        for(int aa = 0; aa < 15; aa++)
        {
            yield return new WaitForSeconds(0);
        }
        SceneManager.LoadScene("Main Menu Scene");
    }
    public GameObject newround_button;
    public Text roundcounter;
    public GameObject winpanel;
    public bool multiplayer;
    public bool winneragain;
    public bool isWalking;







    IEnumerator StartCooldown(int val)
    {
        int countdown = val;
        while (countdown != 0)
        {
            countdown--;
            GetComponent<PhotonView>().RPC("GetCountDown", RpcTarget.All, (countdown));

            yield return new WaitForSeconds(1);
        }



    }

    [PunRPC]
    public void GetHorseColor(Dictionary<string, int> playercolor)
    {
        foreach (KeyValuePair<string, int> author in playercolor)
        {
            horsecolors.Add(author.Key, author.Value);
        }
    }

    [PunRPC]
    public void GetjockeyColor(Dictionary<string, int> jockeyesscolor)
    {
        foreach (KeyValuePair<string, int> author in jockeyesscolor)
        {
            jockeycolors.Add(author.Key, author.Value);
        }
    }
    [PunRPC]
    public void GetCountDown(int count)
    {
        cooldowns = count;
        if (count > 10)
            countDown.text = "Room Close in :" + count;
        else if (count <= 10 && count > 0)
        {
            if (!RoomClose)
            {
                Dictionary<string, int> playerhorsecolor = new Dictionary<string, int>();
                playerhorsecolor.Add(PhotonNetwork.LocalPlayer.NickName, PlayerPrefs.GetInt("Selectedhorse"));
                GetComponent<PhotonView>().RPC("GetHorseColor", RpcTarget.All, (playerhorsecolor));
                Dictionary<string, int> playerjockeyecolor = new Dictionary<string, int>();
                playerjockeyecolor.Add(PhotonNetwork.LocalPlayer.NickName, PlayerPrefs.GetInt("Selectedjockey"));
                GetComponent<PhotonView>().RPC("GetjockeyColor", RpcTarget.All, (playerjockeyecolor));
                if (PhotonNetwork.IsMasterClient)
                {
                    PhotonNetwork.CurrentRoom.IsOpen = false;
                    PhotonNetwork.CurrentRoom.IsVisible = false; 
                }
                for (int i = 0; i < PlayerList.instance.names_text.Count; i++)
                {
                        int l = Random.Range(0, rannames.Count);
                    if (PlayerList.instance.names_text[i].text == "Waiting ..")
                    {
                        PlayerList.instance.names_text[i].text = rannames[l];
                        randnamehorse.Add(rannames[l]);
                        rannames.RemoveAt(l);
                    }                    
                }
                RoomClose = true;
            }
            countDown.text = "Room Starts in:" + count;
        }
        else
        {
            waitingPanel.SetActive(true);
            multi_waitingpanel.SetActive(false);
            if (PhotonNetwork.IsMasterClient)
            {
                List<int> numbergenerate = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
                Dictionary<string, int> horsenumber1 = new Dictionary<string, int>();
                foreach (KeyValuePair<int, Player> playerinfo in PhotonNetwork.CurrentRoom.Players)
                {
                    int k = Random.Range(0, numbergenerate.Count);
                    horsenumber1.Add(playerinfo.Value.NickName, numbergenerate[k]);
                    numbergenerate.RemoveAt(k);
                }
                GetComponent<PhotonView>().RPC("Getnumber", RpcTarget.All, (horsenumber1));
            }
        }
    }
    public List<string> randnamehorse;
    public void onleaveroom()
    {
        if (SceneManager.GetActiveScene().name == "Multiplayer")
        {
           
            if (PlayerPrefs.GetString("private_room_stargame") == "true" && leaverrom == true && PlayerPrefs.GetString("private_room_member") == "false")
            {
                ///print("CoinsCoinsCoinsCoinsCoinsCoinsCoins1 " + PlayerPrefs.GetInt("Coins"));

                leaverrom = false;
                PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + PlayerPrefs.GetInt("eventFee"));
                //print("CoinsCoinsCoinsCoinsCoinsCoinsCoins2 " + PlayerPrefs.GetInt("Coins"));
                DataCollector.instance.setCoins();
                DataCollector.instance.SetValues();
            }
           
            PlayerPrefs.SetString("photonconnected", "true");
            PhotonNetwork.LeaveRoom();
        }
        else
        {
            SceneManager.LoadScene("Main Menu Scene");
        }
    }
    
    public void OnClickStartGame()
    {
        waiting_panel.SetActive(true);
        if (PlayerPrefs.GetString("private_room_stargame")=="true")
        {
           
            DataCollector.instance.start_btn_check_closed_fn(PlayerPrefs.GetString("eventID"));
            DataCollector.instance.event_runningz_fn(PlayerPrefs.GetString("eventID"));
            DataCollector.instance.setCoins();
            DataCollector.instance.SetValues();

        }
        prize_money_TEXT.text = "".ToString();
        prize_money_TEXT1.text = "".ToString();
        prize_money_TEXT2.text = "".ToString();
        total_coins_TEXT.text = "".ToString();
     
        StartCoroutine(StartCooldown(2));
    }


    private void OnClickDeleteRoom()
    {
        
        if (PhotonNetwork.IsMasterClient)
        {
            
           
            if (SceneManager.GetActiveScene().name == "Multiplayer")
            {
                if (PlayerPrefs.GetString("private_room_stargame") == "true")
                {
                    DataCollector.instance.event_cancelled_fn(PlayerPrefs.GetString("eventID"));
                }

                if (PlayerPrefs.GetString("private_room_stargame") == "true" && leaverrom == true && PlayerPrefs.GetString("private_room_admin") == "false")
                {                   
                    leaverrom = false;
                    PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + PlayerPrefs.GetInt("eventFee"));
                    DataCollector.instance.setCoins();
                    DataCollector.instance.SetValues();                   
                }
            }
            // Notify other players that the host is deleting the room
            photonView.RPC("OnHostDeletedRoom", RpcTarget.Others);

            // Actually delete the room
            PhotonNetwork.CurrentRoom.IsOpen = false;
            PhotonNetwork.CurrentRoom.IsVisible = false;
            PhotonNetwork.LeaveRoom();
            PlayerPrefs.SetString("photonconnected", "true");
        }
    }

    [PunRPC]
    private void OnHostDeletedRoom()
    {
        // Called on all clients when the host deletes the room
        _warningRoomDeletedPopup.SetActive(true);
        // Implement your logic to handle the room deletion on the client side
    }


    public void players_detailcollector()
    {

        int k = 0;
        foreach (KeyValuePair<string, int> author in Playersdetails)
        {
            playdetail.Add(new players_details());
            playdetail[k].playername = author.Key;
            playdetail[k].horsenumber = author.Value;

            foreach (KeyValuePair<string, int> author1 in horsecolors)
            {
                if (author1.Key == author.Key)
                {

                    playdetail[k].horsecolor = author1.Value;

                }

            }
            foreach (KeyValuePair<string, int> author1 in jockeycolors)
            {
                if (author1.Key == author.Key)
                {

                    playdetail[k].jockeycolor = author1.Value;

                }

            }


            k++;



        }



        bool notexist = false;
        for (int i = 0; i < 11; i++)
        {
            notexist = false;
            for (int j = 0; j < playdetail.Count; j++)
            {
                if(i==playdetail[j].horsenumber)
                {
                    notexist = true;
                    break;
                }

            }
            if(!notexist)
            {
                playdetail.Add(new players_details());
                int randnam = Random.Range(0, randnamehorse.Count);
                playdetail[k].playername = randnamehorse[randnam];
                playdetail[k].horsenumber = i;
                playdetail[k].horsecolor = Random.Range(0, 9);
                    playdetail[k].jockeycolor = Random.Range(0, 9);
                randnamehorse.RemoveAt(randnam);
                k++;
            }

        }

    }
    public int OwnHorseNumber;
    [PunRPC]
    public void Getnumber(Dictionary<string, int> horsenumber1)
    {
        Playersdetails = horsenumber1;
        players_detailcollector();
        string playername;
        int playernumber = 0;
        foreach (KeyValuePair<string, int> author in horsenumber1)
        {

            playername = author.Key;
            // Debug.Log(playername);
            playernumber = author.Value;
            // Debug.Log(playernumber);
            if (author.Key == PhotonNetwork.LocalPlayer.NickName)
            {
                OwnHorseNumber = author.Value;
                Invoke("gamestart", 5f);  ///this is for multiplayers

                honumber.text = "Your Horse Number is " + (author.Value + 2);
                playershorse = author.Value + 2;
                _animateWheel.gameObject.SetActive(true);
                _animateWheel.WheelSpin(author.Value, honumber);
               
                for (int i = 0; i < 11; i++)
                {



                    if (i == author.Value)
                    {



                        //Debug.Log("animation run");
                        //newobjai.GetComponent<horsenumber>().chngecolor();
                    }
                    for (int l = 0; l < playdetail.Count; l++)
                    {
                        if (playdetail[l].horsenumber == i)
                        {
                            if (playdetail[l].horsenumber == OwnHorseNumber)
                            {
                                horseslist[i].GetComponent<horsenumber>().chngecolor(playdetail[l].horsecolor, playdetail[l].jockeycolor, true);
                             
                            }
                            else
                            {                             
                                horseslist[i].GetComponent<horsenumber>().chngecolor(playdetail[l].horsecolor, playdetail[l].jockeycolor);
                            
                            }
                        }
                    }
                }
            }
        }

    }
    public List<players_details> playdetail = new List<players_details>();
    public Dictionary<string, int> horsecolors = new Dictionary<string, int>();
    public Dictionary<string, int> jockeycolors = new Dictionary<string, int>();

    private DatabaseReference ScoreRef;


    

    public int leaderBoardTop1, leaderBoardTop2, leaderBoardTop3;

    public Dictionary<string, int> templ, templm, templw;
    public int maxTopScores = 3;

    public void SetLeaderBoard()
    {

        DataCollector.instance.setData(false);
    }

}
[System.Serializable]
public class players_details
{
    public int horsenumber;
    public int jockeycolor;
    public int horsecolor;
    public string playername;

}