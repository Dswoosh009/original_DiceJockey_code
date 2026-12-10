using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class LoadingBar : MonoBehaviour
{
  
    public void LoadLevel(string sceneIndex)
    {
        StartCoroutine(LoadAsynchronously(sceneIndex));
    }

    IEnumerator LoadAsynchronously(string sceneIndex)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        operation.allowSceneActivation = false;

        while (!operation.isDone && this.GetComponent<Image>().fillAmount < 1)
        {
              float progress = Mathf.Clamp01(operation.progress / 0.90f);
            this.GetComponent<Image>().fillAmount = progress;
            yield return null;
           // this.GetComponent<Image>().fillAmount += 0.2f * Time.deltaTime;
        }
        operation.allowSceneActivation = true;

    }
    // Start is called before the first frame update
    
       
        
    
}
