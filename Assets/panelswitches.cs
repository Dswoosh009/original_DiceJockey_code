using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class panelswitches : MonoBehaviour
{
    public GameObject main_panel, profile_panel, avatar_panel, user_profile_panel, leaderboard_panel, achievements_panel;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void main_btn()
    {
        main_panel.SetActive(true);
        if (profile_panel.activeInHierarchy == true)
        {
            profile_panel.SetActive(false);
        }
        if (achievements_panel.activeInHierarchy == true)
        {
            achievements_panel.SetActive(false);
        }
        leaderboard_panel.SetActive(false);
    }
    public void leaderboard()
    {
        if (achievements_panel.activeInHierarchy == true)
        {
            achievements_panel.SetActive(false);
        }
        profile_panel.SetActive(true);
        main_panel.SetActive(false);
        avatar_panel.SetActive(false);
        user_profile_panel.SetActive(true);
        leaderboard_panel.SetActive(false);
        PlayerPrefs.SetString("statsupdates", "yes");
    }
    public void store()
    {
        if (achievements_panel.activeInHierarchy == true)
        {
            achievements_panel.SetActive(false);
        }
        profile_panel.SetActive(true);
        main_panel.SetActive(false);
        avatar_panel.SetActive(true);
        user_profile_panel.SetActive(false);
        leaderboard_panel.SetActive(false);
    }
    public void achievement_fn()
    {
        if (achievements_panel.activeInHierarchy == false)
        {
            achievements_panel.SetActive(true);
        }
        profile_panel.SetActive(false);
        main_panel.SetActive(false);
        avatar_panel.SetActive(false);
        user_profile_panel.SetActive(false);
        leaderboard_panel.SetActive(false);
    }
    public void profile_leaderboard()
    {
        if (user_profile_panel.activeInHierarchy == true)
        {

            profile_panel.SetActive(true);
            avatar_panel.SetActive(true);
            main_panel.SetActive(false);
            user_profile_panel.SetActive(false);
            leaderboard_panel.SetActive(false);
            if (achievements_panel.activeInHierarchy == true)
            {
                achievements_panel.SetActive(false);
            }
        }
        else if (avatar_panel.activeInHierarchy == true)
        {

            profile_panel.SetActive(true);
            avatar_panel.SetActive(false);
            main_panel.SetActive(false);
            user_profile_panel.SetActive(true);
            leaderboard_panel.SetActive(false);
            PlayerPrefs.SetString("statsupdates", "yes");
            if (achievements_panel.activeInHierarchy == true)
            {
                achievements_panel.SetActive(false);
            }
        }
    }
    public void ldrboard()
    {
        Leaderboard_firebase.instance.check_now();
        profile_panel.SetActive(false);
        avatar_panel.SetActive(false);
        main_panel.SetActive(false);
        user_profile_panel.SetActive(false);
        leaderboard_panel.SetActive(false);
        if (achievements_panel.activeInHierarchy == true)
        {
            achievements_panel.SetActive(false);
        }
        leaderboard_panel.SetActive(true);
    }
    public void ldrboard_closed()
    {
        profile_panel.SetActive(true);
        avatar_panel.SetActive(false);
        main_panel.SetActive(false);
        user_profile_panel.SetActive(false);
        leaderboard_panel.SetActive(false);
        if (achievements_panel.activeInHierarchy == true)
        {
            achievements_panel.SetActive(false);
        }
        leaderboard_panel.SetActive(false);
    }
}
