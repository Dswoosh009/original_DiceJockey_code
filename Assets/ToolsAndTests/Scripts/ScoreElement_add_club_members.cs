using System.Collections;
using UnityEngine;
using TMPro;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.UI;
using System.Text;
public class ScoreElement_add_club_members : MonoBehaviour
{
    public TMP_Text serialz_numTextZZ;
    public TMP_Text usernameText;
    public TMP_Text killsText;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void NewScoreElement(int serialz_numText, string _username, string playerkeyz)
    {
        serialz_numTextZZ.text = serialz_numText + ".".ToString();
        usernameText.text = _username.ToString();
        PlayerPrefs.SetString("playerkeynew", playerkeyz);
    }
    public void admin_membership_transfer()
    {
        GameObject.Find("Club_Database").gameObject.GetComponent<club_database>().convert_member_into_admin(PlayerPrefs.GetString("playerkeynew"));
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}