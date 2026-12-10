using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public GameObject Main_screen;
    //Screen object variables
    public GameObject loginUI;
    public GameObject logoutUI;
    public GameObject registerUI;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != null)
        {
            Debug.Log("Instance already exists, destroying object!");
            Destroy(this);
        }       
    }

    //Functions to change the login screen UI
    public void LoginScreen() //Back button
    {
        profile.SetActive(false);
        Main_screen.SetActive(false);     
        loginUI.SetActive(true);
        registerUI.SetActive(false);
        logoutUI.SetActive(false);
    }
    public void RegisterScreen() // Regester button
    {
        //PlayerPrefs.DeleteAll();
        Main_screen.SetActive(false);       
        loginUI.SetActive(false);
        registerUI.SetActive(true);        
    }
    public GameObject profile;
    public void MainScreen() // Regester button
    {
        Main_screen.SetActive(true);    
        loginUI.SetActive(false);
        registerUI.SetActive(false);
        logoutUI.SetActive(false);
        profile.SetActive(false);
    }
}