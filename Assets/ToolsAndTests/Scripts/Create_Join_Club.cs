using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Create_Join_Club : MonoBehaviour
{
    public GameObject creat_join_club, create_club, join_club;
    // Start is called before the first frame update
    void Start()
    {
        creat_join_club.SetActive(false);
        create_club.SetActive(false);
        join_club.SetActive(false);
    }
    public void creat_join_club_fun()
    {
        creat_join_club.SetActive(true);       
    }
    public void creat_join_club_fun_mainpanel_closed()
    {
        creat_join_club.SetActive(false);
    }
    public void create_club_fun()
    {        
        create_club.SetActive(true);
        join_club.SetActive(false);
    }
    public void join_club_fun()
    {
        join_club.SetActive(true);
        create_club.SetActive(false);
    }
    public void creat_join_club_fun_closed()
    {
        creat_join_club.SetActive(false);
    }
    public void create_club_fun_closed()
    {
        create_club.SetActive(false);
    }
    public void join_club_fun_closed()
    {
        join_club.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
