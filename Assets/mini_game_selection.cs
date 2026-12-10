using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mini_game_selection : MonoBehaviour
{
    public GameObject g1, g2, g3, g4;
    public GameObject wheel_spin, dice_roll;
    // Start is called before the first frame update
    void Awake()
    {
        // PlayerPrefs.SetInt("which_mini_game_play", Random.Range(1, 3));
        PlayerPrefs.SetInt("which_mini_game_play", 0);
        wheel_spin.SetActive(false);
        dice_roll.SetActive(false);
        g1.GetComponent<Camera>().enabled = true;
        g2.GetComponent<Camera>().enabled = true;
        g2.transform.GetChild(0).gameObject.SetActive(true);
        g3.GetComponent<Canvas>().enabled = true;
        g4.SetActive(true);
    }
    public void skip()
    {
        g1.GetComponent<Camera>().enabled = true;
        g2.GetComponent<Camera>().enabled = true;
        g2.transform.GetChild(0).gameObject.SetActive(true);
        g3.GetComponent<Canvas>().enabled = true;
        g4.SetActive(true);
    }
    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetInt("which_mini_game_play") == 1 )//wheel spin
        {
            wheel_spin.SetActive(true);
            dice_roll.SetActive(false);
            g1.GetComponent<Camera>().enabled = false;
            g2.GetComponent<Camera>().enabled = false;
            g2.transform.GetChild(0).gameObject.SetActive(false);
            g3.GetComponent<Canvas>().enabled = false;
            g4.SetActive(false);
            PlayerPrefs.SetInt("which_mini_game_play", 0);
            // formula_1.text = "(2x" + PlayerPrefs.GetInt("wheel_pos") + ")x" + PlayerPrefs.GetFloat("factor_coins") + " = " + 2 * PlayerPrefs.GetInt("wheel_pos") * PlayerPrefs.GetFloat("factor_coins") + "".ToString();
            // PlayerPrefs.SetString("wheel_rotate", "no");
        }
        else if (PlayerPrefs.GetInt("which_mini_game_play") == 2)//dice roll
        {
            wheel_spin.SetActive(false);
            dice_roll.SetActive(true);
            g1.GetComponent<Camera>().enabled = true;
            g2.GetComponent<Camera>().enabled = true;
            g2.transform.GetChild(0).gameObject.SetActive(true);
            g3.GetComponent<Canvas>().enabled = true;
            g4.SetActive(true);
            PlayerPrefs.SetInt("which_mini_game_play", 0);
            // formula_1.text = "(2x" + PlayerPrefs.GetInt("wheel_pos") + ")x" + PlayerPrefs.GetFloat("factor_coins") + " = " + 2 * PlayerPrefs.GetInt("wheel_pos") * PlayerPrefs.GetFloat("factor_coins") + "".ToString();
            // PlayerPrefs.SetString("wheel_rotate", "no");
        }  
    }
}
