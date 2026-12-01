using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartingScreen : MonoBehaviour
{
    [SerializeField] private Image catReference; 
    [SerializeField] private Sprite catNormal; 
    [SerializeField] private Sprite catMouthOpen;
    private bool currentAnimationRunning = false; 
    
    public void ChangeToGameplayScene()
    {
        SceneManager.LoadScene(1); 
    }
    
    public void QuitGame()
    {
        Application.Quit(); 
    }

    public void ChangeCatToNormal()
    {
        catReference.sprite = catNormal; 
    }
    
    public void ChangeCatToOpen()
    {
        catReference.sprite = catMouthOpen; 
    }

    public void ClickOnCat()
    {
        if (currentAnimationRunning)
            return; 
        StartCoroutine(Wiggle()); 
    }

    private IEnumerator Wiggle()
    {
        currentAnimationRunning = true; 
        float time = 0;
        float duration = 1f;
        float speed = 30f;
        float distance = 1.5f;
        Vector3 currentPosition = catReference.rectTransform.position; 
        Vector3 startPosition = catReference.rectTransform.position; 
        
        while (time <= duration)
        {
            float pos = Mathf.Lerp(Mathf.Sin(time * speed) * distance, 0, time / duration);
            catReference.rectTransform.position += new Vector3(pos, 0, 0); 
            
            time += Time.deltaTime; 
            yield return null; 
        }

        time = 0; 
        float t = 0;
        while (time <= duration)
        {
            t = time / duration; 
            catReference.rectTransform.position = Vector3.Lerp(catReference.rectTransform.position, startPosition, t); 
            time += Time.deltaTime; 
            yield return null; 
        }

        currentAnimationRunning = false; 
    }
}
