using System.Collections;
using UnityEngine;
using TMPro;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.UI;
using System.Text;

public class button_controlz : MonoBehaviour
{
    public GameObject  decline_failed,statuscheck;
    public TMP_Text statusText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void checkadminn()
    {
       
        decline_failed.SetActive(false);
    }
    public void MEMBER_BTN()
    {        
       // decline_failed.SetActive(true);
        statuscheck.SetActive(true);
        statusText.text = "MEMBER".ToString();
    }
    public void ADMIN_BTN()
    {
       // decline_failed.SetActive(false);
        statuscheck.SetActive(true);
        statusText.text = "ADMIN".ToString();
    }
}