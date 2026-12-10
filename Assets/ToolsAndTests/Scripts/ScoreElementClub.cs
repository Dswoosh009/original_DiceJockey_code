using System.Collections;
using UnityEngine;
using TMPro;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.UI;
using System.Text;


public class ScoreElementClub : MonoBehaviour
{
    public TMP_Text serialz_numTextZZ;
    public TMP_Text usernameText;
    public TMP_Text killsText;
       
    public void NewScoreElement(int serialz_numText, string _username, string _kills)
    {
        serialz_numTextZZ.text = serialz_numText+".".ToString();
        usernameText.text = _username.ToString();
        killsText.text = _kills.ToString();
        //countryText.text = _country;
    }
    public void Accept_Fun()
    {

    }
    public void Reject_Fun()
    {
        GameObject.Find("Club_Database").gameObject.GetComponent<club_database>().deletevalue_reject();       
        Destroy(this.gameObject,1);
    }

   
}
