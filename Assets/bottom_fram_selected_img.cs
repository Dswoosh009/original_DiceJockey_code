using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bottom_fram_selected_img : MonoBehaviour
{
    public GameObject[] bottom_imgs, bottom_imgs1, bottom_imgs2, line_imgz, line_imgz1, line_imgz2;
    public GameObject main, profile, leaderboard, store_avatars,achievemen_panel;
    // Start is called before the first frame update
    void Start()
    {
        if (main.gameObject.activeSelf)
        {
            bottom_imgs_fn(0);
           
        }
        else if (profile.gameObject.activeSelf)
        {
            if (leaderboard.gameObject.activeSelf)
            {
                bottom_imgs_fn(4);
            }
            else if (store_avatars.gameObject.activeSelf)
            {
                bottom_imgs_fn(1);
            }
        }
        else if (achievemen_panel.gameObject.activeSelf)
        {
            bottom_imgs_fn(3);
        }

    }
    public void bottom_imgs_fn(int aa)
    {
        for(int i = 0; i <= 5; i++)
        {
            bottom_imgs[i].SetActive(false);
            bottom_imgs1[i].SetActive(false);
            bottom_imgs2[i].SetActive(false);
            if (i <= 4)
            {
                line_imgz[i].SetActive(true);
                line_imgz1[i].SetActive(true);
                line_imgz2[i].SetActive(true);
            }  
        }
        bottom_imgs[aa].SetActive(true);
        bottom_imgs1[aa].SetActive(true);
        bottom_imgs2[aa].SetActive(true);
        if (aa == 0)
        {
            line_imgz[aa].SetActive(false);
            line_imgz1[aa].SetActive(false);
            line_imgz2[aa].SetActive(false);
        }
        else if (aa == 1)
        {
            line_imgz[0].SetActive(false);
            line_imgz[1].SetActive(false);

            line_imgz1[0].SetActive(false);
            line_imgz1[1].SetActive(false);

            line_imgz2[0].SetActive(false);
            line_imgz2[1].SetActive(false);
        }
        else if (aa == 2)
        {
            line_imgz[1].SetActive(false);
            line_imgz[2].SetActive(false);

            line_imgz1[1].SetActive(false);
            line_imgz1[2].SetActive(false);

            line_imgz2[1].SetActive(false);
            line_imgz2[2].SetActive(false);
        }
        else if (aa == 3)
        {
            line_imgz[2].SetActive(false);
            line_imgz[3].SetActive(false);

            line_imgz1[2].SetActive(false);
            line_imgz1[3].SetActive(false);

            line_imgz2[2].SetActive(false);
            line_imgz2[3].SetActive(false);
        }
        else if (aa == 4)
        {
            line_imgz[3].SetActive(false);
            line_imgz[4].SetActive(false);

            line_imgz1[3].SetActive(false);
            line_imgz1[4].SetActive(false);

            line_imgz2[3].SetActive(false);
            line_imgz2[4].SetActive(false);
        }
        else if (aa ==5)
        {           
            line_imgz[4].SetActive(false);
            line_imgz1[4].SetActive(false);
            line_imgz2[4].SetActive(false);
   
        }
    }
   
    // Update is called once per frame
    void Update()
    {
        
    }
}
