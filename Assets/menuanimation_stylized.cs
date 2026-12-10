using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class menuanimation_stylized : MonoBehaviour
{
    public Animator horse_stylized_animator, horse_stylized_animator_2;
    public Avatar horse_stylized_avatar, horse_stylized_avatar_2;

    public GameObject MyCharacter;
   // public RuntimeAnimatorController animatorBoy;

 


    public static menuanimation_stylized instance;
    private void Awake()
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
    }
    // Start is called before the first frame update
    void Start()
    {
       // Animator animator = MyCharacter.GetComponent<Animator>();
       // animator.runtimeAnimatorController = animatorBoy;
       // horse_stylized_animator.GetComponent<Animator>().avatar = horse_stylized_avatar_2;
        // horse_stylized_animator.GetComponent<Animator>().runtimeAnimatorController = horse_stylized_animator_2;
        // horse_stylized_animator.GetComponent<Animator>().avatar = horse_stylized_avatar_2;
        /*
        // Invoke("horise_right_active", 4);
        if (SceneManager.GetActiveScene().name == "Main Menu Scene")
        {
            horse_stylized_animator = this.GetComponent<Animator>();

            if (PlayerPrefs.GetInt("Selectedhorsedisplay") == 0 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 3 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 6 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 9 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 12)
            {
                horse_stylized_animator.SetInteger("horse", 0);
            }
            else if (PlayerPrefs.GetInt("Selectedhorsedisplay") == 1 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 4 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 7 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 10)
            {
                horse_stylized_animator.SetInteger("horse", 10);
            }
            else if (PlayerPrefs.GetInt("Selectedhorsedisplay") == 2 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 5 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 8 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 11)
            {
                horse_stylized_animator.SetInteger("horse", 20);
            }
        }
        */
    }
    public void selectedanim()
    {
        if (SceneManager.GetActiveScene().name == "Main Menu Scene")
        {

            if (PlayerPrefs.GetInt("Selectedhorsedisplay") == 0 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 3 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 6 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 9 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 12)
            {
                horse_stylized_animator.SetInteger("horse", 0);
            }
            else if (PlayerPrefs.GetInt("Selectedhorsedisplay") == 1 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 4 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 7 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 10)
            {
                horse_stylized_animator.SetInteger("horse", 10);
            }
            else if (PlayerPrefs.GetInt("Selectedhorsedisplay") == 2 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 5 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 8 || PlayerPrefs.GetInt("Selectedhorsedisplay") == 11)
            {
                horse_stylized_animator.SetInteger("horse", 20);
            }
        }
    } 
   
    void jump()
    {

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
