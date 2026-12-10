using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class color_changer : MonoBehaviour
{
    //public Renderer engineBodyRenderer;
    public float speed;
    public Color startColor, endColor;
   
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(ChangeEngineColour());
    }
    private IEnumerator ChangeEngineColour()
    {
        float tick = 0f;
        while (this.GetComponent<Image>().color != endColor)
        {
            tick += Time.deltaTime * speed;
            this.GetComponent<Image>().color = Color.Lerp(startColor, endColor, Mathf.PingPong(Time.time, 1));
            yield return null;
        }
    }
}
