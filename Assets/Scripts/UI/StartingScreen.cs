using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartingScreen : MonoBehaviour
{
    [SerializeField] private Image catReference;  
    [SerializeField] private Sprite catNormal; 
    [SerializeField] private Sprite catMouthOpen;
    
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip click; 
    private bool currentAnimationRunning = false; 
    
    public void ChangeToGameplayScene()
    {
        SceneManager.LoadScene("GameScene");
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
