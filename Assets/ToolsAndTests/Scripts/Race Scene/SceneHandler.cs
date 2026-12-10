
using System;
using System.Collections.Generic;

using Photon.Pun;
using TMPro;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


namespace RaceScene
   
    {
  
    public class SceneHandler : MonoBehaviour
        {
        public static SceneHandler Sch;
        public DiceAnimator DiceAnimator;
        public GameObject winpanel;
        public Text name;
        private System.Random random = new System.Random();
        public Texture[] jockeycolor;
        public string gameId;
        public Dictionary<object, object> gameRecord;
        public GameObject[] horsebody;
        //public Material[] horsecolors;
        public List<object> die_1;
        public List<object> die_2;
        public bool started;
        public int turnNumber;
        public Transform[] spawnpoints;
        public TextMeshPro horse_02, horse_03, horse_04, horse_05, horse_06, horse_07, horse_08, horse_09, horse_10, horse_11, horse_12;
        private List<TextMeshPro> leaderboard;
        public GameObject cam, cam1;

        public int Dice_1_rolledNum;
        public int Dice_2_rolledNum;

        public void OnEnable()
        {
            if(SceneHandler.Sch == null)
            {
                SceneHandler.Sch = this;
            }
        }
        // -- Awake
        //
        // Called when the script instance is being loaded.
        //
        // See also:
        // https://docs.unity3d.com/ScriptReference/MonoBehaviour.Awake.html

        void Awake()
            {
            //for (int i = 0; i < horsebody[0].transform.GetChild(0).GetChild(0).GetComponent<SkinnedMeshRenderer>().materials.Length; i++)
            //{

            //    //Debug.Log("hiyed");
            //    horsebody[0].transform.GetChild(0).GetChild(0).GetComponent<SkinnedMeshRenderer>().materials[i] = horsecolors[i];
            //}
   

            started = false;

            gameId = null;
            gameRecord = null;
            die_1 = null;
            die_2 = null;

            leaderboard = new List<TextMeshPro> { horse_02, horse_03, horse_04, horse_05, horse_06, horse_07, horse_08, horse_09, horse_10, horse_11, horse_12 };
            turnNumber = 0;
            }

        // -- EndGame
        //
        // Called from PlayButton3D.Update when the race is over.
        //
        //public void change_cam()
        //{
            
        //    if (PlayerPrefs.GetInt("Cam") == 1)
        //    {
        //        cam.SetActive(false);
        //        cam1.SetActive(true);
        //        PlayerPrefs.SetInt("Cam", 0);
        //    }
        //    else
        //    {
        //        cam1.SetActive(false);
        //        cam.SetActive(true);
        //        PlayerPrefs.SetInt("Cam", 1);
        //    }
        //}
        public void EndGame()
            {
            // If the game isn't running, something has gone very wrong ...
            
            if (!started)
                {
                Debug.Log("RaceScene.SceneHandler.EndGame: start == false? how did *that* happen?");
                return;
                }

            // The game is over ...

            started = false;

            // If we're running the game scene in isolation
            // (i.e., in Play mode in Unity), there's nothing
            // more to do here.

            if (gameId == null)
                {
                return;
                }

            // Otherwise, tell the back end that we've finished the game.

           
           

            }

        // -- GetDiceRoll
        //
        // Return a dice roll, i.e., a pair of integers 1..6
        //
        bool nowshow;
        int die1show;
        int die2show;
        [PunRPC]
        public void GetDieNum(Dictionary<int,int> dienums)
        {
            foreach (KeyValuePair<int, int> vals in dienums)
            {
                die1show = vals.Key;
                die2show = vals.Value;
                nowshow = true;
            }
        }
        public bool GetDiceRoll(out int d1, out int d2, bool isPaused)
            {
            // If we're running the game scene in isolation
            // (i.e., in Play mode in Unity), just generate some
            // random numbers & skip the cloud functions.
            
            if(isPaused)
            {
                d1 = 0;
                d2 = 0;
                return false;
            }
            if (gameId == null)
            {
                if (SceneManager.GetActiveScene().name == "SinglePlayer")
                {

                    d1 = UnityEngine.Random.Range(1, 7);
                    d2 = UnityEngine.Random.Range(1, 7);
                    return true;
                }
                else
                {
                    if(PhotonNetwork.IsMasterClient)
                    {
                        d1 = UnityEngine.Random.Range(1, 7);
                        d2 = UnityEngine.Random.Range(1, 7);
                        Dictionary<int, int> diesnum=new Dictionary<int, int>();
                        diesnum.Add(d1, d2);
                        int totalNumber = d1 + d2;
                        
                        print(totalNumber);
                        GetComponent<PhotonView>().RPC("GetDieNum", RpcTarget.All, (diesnum));

                    }

                    if(nowshow)
                    {
                        nowshow = false;
                        d1 = die1show;
                        d2 = die2show;
                        return true;

                    }
                    else
                    {
                        d1 = 0;
                        d2 = 0;
                        return false;

                    }


                }
            }

            // If we're off the end of the game (how did *that* happen?)
            // return an empty list.

            if (turnNumber >= die_1.Count)
                {
                d1 = 0;
                d2 = 0;
                return false;
                }

            // The game's not over, return the next diceroll ...

            d1 = Convert.ToInt32(die_1[turnNumber]);
            d2 = Convert.ToInt32(die_2[turnNumber]);
            turnNumber++;

            return true;
            }

   

        public void ResetGame()
            {
            // If the game is already running, something has gone very wrong ...

            if (started)
                {
                Debug.Log("RaceScene.SceneHandler.StartGame: start == true? how did *that* happen?");
                return;
                }

            // We're running the game scene in isolation
            // (i.e., in Play mode in Unity), so there's no game
            // record.

            gameId = null;
            gameRecord = null;
            die_1 = null;
            die_2 = null;

            turnNumber = 0;

            started = false;
            }

        // -- StartGame
        //
        // Called by PlayButton3D.OnButtonPress
        //
        public Material changeablecolor;
        public void StartGame()
        {
            
                // If the game is already running, something has gone very wrong ...
                Debug.Log("RaceScene.SceneHandler.StartGame: start == true? how did *that* happen?");

                if (started)
                {
                    Debug.Log("RaceScene.SceneHandler.StartGame: start == true? how did *that* happen?");
                    return;
                }

                // We're running the game scene in isolation
                // (i.e., in Play mode in Unity), there's no game
                // record.

                gameId = null;
                gameRecord = null;
                die_1 = null;
                die_2 = null;

                turnNumber = 0;

                started = true;
            
        }

       

       

        }
   

}
