using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Flags : MonoBehaviour
{
    [System.Serializable]
    public struct flags {
        public string Countryname;
        public Sprite flagImage;
    }

    public flags[] CountryNameFlag;
    public Dropdown selectCountryD;

    string selectedCountry = "";
    public GameObject flagImg;
    public TMP_InputField nameupdate, nameupdate_on_panel;
    public bool onetime = false;
    public bool onetime_more = false;

    int ind = -1;
    public GameObject name_changed_panel;
    // Start is called before the first frame update
    void Start()
    {
        onetime_more = false;
        onetime = false;
        addList();
        UpdateList();
    }
    public void open_name_panel()
    {
        name_changed_panel.SetActive(true);
    }
    public void closed_name_panel()
    {
        if (nameupdate_on_panel.text != "")
        {
            PlayerPrefs.SetString("Username", nameupdate_on_panel.text);
        }
        nameupdate.text = PlayerPrefs.GetString("Username");
        name_changed_panel.SetActive(false);
        Invoke("name_updatedd", 5);
    }
    void name_updatedd(){
        DataCollector.instance.SetValues_for_user_name();        
    }
    void bydeff()
    {
        nameupdate.text = PlayerPrefs.GetString("Username");      
        selectedCountry = CountryNameFlag[PlayerPrefs.GetInt("Flag")].Countryname;
        flagImg.GetComponent<Image>().sprite = CountryNameFlag[PlayerPrefs.GetInt("Flag")].flagImage;
        PlayerPrefs.SetString("countryname", selectedCountry);
        DataCollector.instance.SetValues_for_user_name();
      
    }
    void bydeff_again()
    {
        nameupdate.text = PlayerPrefs.GetString("Username");
        selectedCountry = CountryNameFlag[PlayerPrefs.GetInt("Flag")].Countryname;
        flagImg.GetComponent<Image>().sprite = CountryNameFlag[PlayerPrefs.GetInt("Flag")].flagImage;
        PlayerPrefs.SetString("countryname", selectedCountry);
       // DataCollector.instance.SetValues_for_user_name(); 
      
    }
  
    void addList()
    {

      //  List<string> coutriesName = new List<string>();
       // List<Sprite> avatarSprite = new List<Sprite>();
        List<Dropdown.OptionData> flag_Sprite = new List<Dropdown.OptionData>();
        for(int i=0;i< CountryNameFlag.Length;i++)
        {
          //  coutriesName.Add(CountryNameFlag[i].Countryname);
           // flagsSprite.Add(CountryNameFlag[i].flagImage);
            flag_Sprite.Add(new Dropdown.OptionData() { text = CountryNameFlag[i].Countryname, 
                image = CountryNameFlag[i].flagImage });

         //   if (i < UserAvatars.Length)
         //       avatarSprite.Add(UserAvatars[i]);
        }
       // selectCountryD.AddOptions(coutriesName);
        selectCountryD.AddOptions(flag_Sprite);
       // selectAvatarD.AddOptions(avatarSprite);
    }

    public void SetSelectedCountry()
    {
        ind = selectCountryD.value;
        PlayerPrefs.SetInt("Flag", ind);
        selectedCountry = CountryNameFlag[ind].Countryname;
        flagImg.GetComponent<Image>().sprite = CountryNameFlag[ind].flagImage;
        PlayerPrefs.SetString("countryname", selectedCountry);
        DataCollector.instance.SetValues_for_user_name();
       // username_changed = false;
    }

    public string GetUserCountryName()
    {
        return selectedCountry;
    }

    public string GetCountryName(int sind)
    {
        return CountryNameFlag[sind].Countryname;
    }
    public Sprite GetFlag(int sind)
    {
        return CountryNameFlag[sind].flagImage;
    }
    public int GetCountryInd()
    {
        return ind;
    }
    // Update is called once per frame

    [SerializeField]
    public Sprite[] UserAvatars;

    [SerializeField]
    Sprite[] UserAvatarsMale;

    // public Dropdown selectAvatarD;

    string selectedAvatar = "";
    public GameObject AvatarImg;
    int indA = 0;

    [SerializeField]
    Transform ContentT;

    [SerializeField]
    Transform ContentTM;

    [SerializeField]
    GameObject AvatarPrefab;

    [SerializeField]
    GameObject avatarBox;

    int imgMCount = -1;
    int maxcountav = 0;
    
    void UpdateList()
    {
        maxcountav = UserAvatars.Length + UserAvatarsMale.Length;

        for (int j=0;j< maxcountav/3; j++)
        {

            GameObject entry;
            
                entry = Instantiate(AvatarPrefab);
            if(j<UserAvatars.Length/3)
            entry.transform.SetParent(ContentT.transform);
            else
                entry.transform.SetParent(ContentTM.transform);
            entry.transform.localScale = Vector3.one;
           // entry.GetComponent<AvatarEntry>().SetAvatarEntery(j);
            for (int i = 0; i < entry.transform.childCount; i++)
            {
                imgMCount++;
                if (imgMCount < UserAvatars.Length)
                    entry.transform.GetChild(i).transform.gameObject.GetComponent<Image>().sprite = UserAvatars[imgMCount];
                else
                    entry.transform.GetChild(i).transform.gameObject.GetComponent<Image>().sprite = UserAvatarsMale[imgMCount- UserAvatars.Length];


            }
        }

    }

    public void SetSelectedMaleAvatar(int avatarInd,GameObject buttonN)
    {
      //  for(int i=0;i< UserAvatars.Length + UserAvatarsMale.Length; i++)
     //   {
          //  if (i== avatarInd)
        //    {
                for(int j=1;j<=3;j++)
                {
                    if ("" + j == buttonN.name)
                    {
                        indA = ((avatarInd * 3) + j)-1;
                        if(indA < UserAvatars.Length)
                        AvatarImg.GetComponent<Image>().sprite = UserAvatars[indA];
                        else
                    AvatarImg.GetComponent<Image>().sprite = UserAvatarsMale[indA-UserAvatars.Length];
                avatarBox.SetActive(false);
                break;
                    }
                }
        //    }
     //   }
    }
    public void SetSelectedAvatar()
    {
     //   indA = selectAvatarD.value;
     //   AvatarImg.GetComponent<Image>().sprite = UserAvatars[indA];

    }
    public Sprite GetAvatar(int sind)
    {
        if (sind < UserAvatars.Length)
            return UserAvatars[sind];
        else
            return UserAvatarsMale[sind- UserAvatars.Length];
    }
    public int GetAvatarInd()
    {
        return indA;
    }
    void Update()
    {
        //print(" nameupdate  " + nameupdate.text);
        //print(" Username  " + PlayerPrefs.GetString("Username"));
      if(PlayerPrefs.GetString("Username")!= nameupdate.text)
        {
            nameupdate.text = PlayerPrefs.GetString("Username");
        }
        if (PlayerPrefs.GetInt("check_changed_firbase") == 1 && onetime_more == false)
        {
            onetime_more = true;
            nameupdate.text = PlayerPrefs.GetString("Username");
            Invoke("closed_name_panel", 1);           
        }
        if (PlayerPrefs.GetInt("check_changed_firbase") == 1 && PlayerPrefs.GetInt("login")==1 && onetime == false)
        {
           
            onetime = true;
            if (!PlayerPrefs.HasKey("Flag"))
            {
                PlayerPrefs.SetInt("Flag", 14);
                Invoke("bydeff", 3);
            }
            else
            {
                if (PlayerPrefs.GetString("countrychange_check")== "yes")
                {
                    PlayerPrefs.SetInt("Flag", PlayerPrefs.GetInt("Flag_CHECK"));
                    //PlayerPrefs.SetString("countryname_CHANGED", selectedCountry);
                    PlayerPrefs.SetString("countrychange_check", "no");
                }
                else
                {
                    
                }
                Invoke("bydeff_again", 1);
            }
        }
    }
}