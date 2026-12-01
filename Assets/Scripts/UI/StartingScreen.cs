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
}
