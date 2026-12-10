using System.Collections;
using UnityEngine;
using TMPro;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.UI;
using System.Text;


public class ScoreElement_EVENTS : MonoBehaviour
{
    // Start is called before the first frame update
    public TMP_Text sn_Text;
    public TMP_Text events_Text;
    public TMP_Text date_Text;
    public TMP_Text time_text;
    public GameObject deletbtn,editbtn;
    public int sn_Texts, totalevents,numberz;
    public string events_Texts, date_Texts, time_texts;
    
    public void NewScoreEvents(int sn_Textt, string events_Textt, string date_Textt, string time_textt, int totaleventss,int numberzz)
    {
        sn_Text.text = sn_Textt + ".".ToString();
        events_Text.text = events_Textt.ToString();
        date_Text.text = date_Textt.ToString();
        time_text.text = time_textt.ToString();
        numberz = numberzz;
        totalevents = totaleventss;
        sn_Texts = sn_Textt;
        events_Texts = events_Textt;
        date_Texts = date_Textt;
        time_texts = time_textt;
    }
    public void deletbtnfn()
    {
        deletbtn.SetActive(true);
        editbtn.SetActive(true);
    }
    public void delete_one_event_fn()
    {        
        GameObject.Find("Club_Database").gameObject.GetComponent<club_database>().delete_one_event(sn_Texts, events_Texts, date_Texts, time_texts, totalevents, numberz);       
    }
    public void edit_one_event_fn()
    {

        GameObject.Find("Club_Database").gameObject.GetComponent<club_database>().edit_panel_open(sn_Texts, events_Texts, date_Texts, time_texts, totalevents, numberz);
    }

}