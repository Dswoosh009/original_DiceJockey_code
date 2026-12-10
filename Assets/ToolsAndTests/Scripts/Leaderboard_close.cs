using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Leaderboard_close : MonoBehaviour
{
    public GameObject club_lb;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void close_club_lb()
    {
        club_lb.SetActive(false);
    }
    public void open_club_lb()
    {
        club_lb.SetActive(true);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
