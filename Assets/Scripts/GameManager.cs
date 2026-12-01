using System;
using UnityEngine;

public enum GameState
{
    Starting, 
    Daypause, 
    AttackGameplay,
    GameOver,    
    Paused
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameState _gameState;
    private GameState _lastGameState;

    [SerializeField] private float gameNightTimer;
    [SerializeField] private float nightDuration = 0;
    private int survivedNightCount = 0;
    
    private void Awake()
    {
        if(!Instance)
            Instance = this; 
        else
            Destroy(this);

        _lastGameState = GameState.Starting; 
        ChangeGameState(GameState.Starting);
    }

    public void SetPauseMenu(bool pause)
    {
        if (pause)
        {
            ChangeGameState(GameState.Paused);
            Time.timeScale = 0; 
            GameUI.Instance.PauseGame();
        }
        else
        {
            ChangeGameState(_lastGameState);
            Time.timeScale = 1; 
            GameUI.Instance.ResumeGame();
        }
    }

    public void ChangeGameState(GameState newGameState)
    {
        _lastGameState = _gameState; 
        _gameState = newGameState;

        switch (_gameState)
        {
            case GameState.Starting:
                Time.timeScale = 1;
                survivedNightCount = 0;
                break; 
            case GameState.GameOver:
                GameUI.Instance.SetGameOverScreen(true);
                Time.timeScale = 0;
                break;
            case GameState.Daypause:
                survivedNightCount++;
                break; 
        }
    }

    private void Update()
    {
       
    }

    private void StartingPhase()
    {
        
    }
}
