using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Flag_sign_in : MonoBehaviour
{
    [System.Serializable]
    public struct flags
    {
        public string Countryname;
        public Sprite flagImage;
    }

    public flags[] CountryNameFlag;
    public Dropdown selectCountryD;

    string selectedCountry = "";
    public GameObject flagImg;
    public bool onetime = false;
    int ind = -1;
    public bool username_changed = false;
    // Start is called before the first frame update
    void Start()
    {
        onetime = false;
        addList();
        UpdateList();
    }
    private void OnEnable()
    {
        if (!PlayerPrefs.HasKey("Flag"))
        {
            PlayerPrefs.SetInt("Flag", 14);
            PlayerPrefs.SetInt("Flag_CHECK", 14);
        }
        else
        {
            PlayerPrefs.SetInt("Flag_CHECK", PlayerPrefs.GetInt("Flag"));
        }
        selectedCountry = CountryNameFlag[PlayerPrefs.GetInt("Flag_CHECK")].Countryname;
        flagImg.GetComponent<Image>().sprite = CountryNameFlag[PlayerPrefs.GetInt("Flag_CHECK")].flagImage;       
    }
    void addList()
    {
        List<Dropdown.OptionData> flag_Sprite = new List<Dropdown.OptionData>();
        for (int i = 0; i < CountryNameFlag.Length; i++)
        {
            flag_Sprite.Add(new Dropdown.OptionData()
            {
                text = CountryNameFlag[i].Countryname,
                image = CountryNameFlag[i].flagImage
            });
        }        
        selectCountryD.AddOptions(flag_Sprite);
    }
    public void SetSelectedCountry()
    {
        ind = selectCountryD.value;
        PlayerPrefs.SetInt("Flag_CHECK", ind);
        selectedCountry = CountryNameFlag[ind].Countryname;
        flagImg.GetComponent<Image>().sprite = CountryNameFlag[ind].flagImage;
        PlayerPrefs.SetInt("Flag", PlayerPrefs.GetInt("Flag_CHECK"));
        PlayerPrefs.SetString("countrychange_check", "yes");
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

        for (int j = 0; j < maxcountav / 3; j++)
        {

            GameObject entry;

            entry = Instantiate(AvatarPrefab);
            if (j < UserAvatars.Length / 3)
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
                    entry.transform.GetChild(i).transform.gameObject.GetComponent<Image>().sprite = UserAvatarsMale[imgMCount - UserAvatars.Length];


            }
        }

    }

    public void SetSelectedMaleAvatar(int avatarInd, GameObject buttonN)
    {
        //  for(int i=0;i< UserAvatars.Length + UserAvatarsMale.Length; i++)
        //   {
        //  if (i== avatarInd)
        //    {
        for (int j = 1; j <= 3; j++)
        {
            if ("" + j == buttonN.name)
            {
                indA = ((avatarInd * 3) + j) - 1;
                if (indA < UserAvatars.Length)
                    AvatarImg.GetComponent<Image>().sprite = UserAvatars[indA];
                else
                    AvatarImg.GetComponent<Image>().sprite = UserAvatarsMale[indA - UserAvatars.Length];
                avatarBox.SetActive(false);
                break;
            }
        }
        //    }
        //   }
    }  
    public Sprite GetAvatar(int sind)
    {
        if (sind < UserAvatars.Length)
            return UserAvatars[sind];
        else
            return UserAvatarsMale[sind - UserAvatars.Length];
    }
    public int GetAvatarInd()
    {
        return indA;
    }
    void Update()
    {       
    }
}