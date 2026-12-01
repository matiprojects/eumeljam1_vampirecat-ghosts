using System;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    public static GameUI Instance;
    public bool isOpen; 
    [SerializeField] private GameObject mainMenuElements;
    [SerializeField] private GameObject gameOverElements;
    
    private void Awake()
    {
        if (!Instance)
            Instance = this;
        else
            Destroy(this);
        
        ResumeGame();
    }
    
    public void PauseGame()
    {
        mainMenuElements.SetActive(true);
        isOpen = true;
    }

    public void ResumeGame()
    {
        mainMenuElements.SetActive(false);
        isOpen = false;
    }

    public void SetGameOverScreen(bool gameOver)
    {
        gameOverElements.SetActive(gameOver); 
    }

    public void RestartGame()
    {
        GameManager.Instance.ChangeGameState(GameState.Starting);
        Instance.SetGameOverScreen(false);
    }
}
