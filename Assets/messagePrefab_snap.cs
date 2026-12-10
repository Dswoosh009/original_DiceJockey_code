using System.Collections;
using UnityEngine;
using TMPro;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.UI;
using System.Text;

public class messagePrefab_snap : MonoBehaviour
{
    public TMP_Text senderNickname, textz;  
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void NewScoreElement(string senderNicknames, string textzz)
    {
        senderNickname.text = senderNicknames + ":".ToString();
        textz.text = textzz.ToString();
    }
        // Update is called once per frame
        void Update()
    {
        
    }
}
