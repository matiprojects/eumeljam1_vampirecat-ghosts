using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public enum GameState
{
    Starting, 
    Daypause, 
    AttackGameplay,
    GameOver,    
    Paused
}

public enum GameOverMethods
{
    ByGhost, 
    ByCat,
    ByDestroy
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameState _gameState;
    public GameOverMethods _gameOverMethod; 
    private GameState _lastGameState;
    
    [SerializeField] private float currentNightTime;
    [SerializeField] private float nightDuration = 0;
    [SerializeField] private EnemySpawner _enemySpawner;
    [SerializeField] private Animator _phasenInfoTextAnimator;

    public Color[] NightColors;
    public Color[] DayColors;
    public String[] colorShaderNames; 
    
    // Gameplay Variables 
    public int survivedNightCount = 0;
    public int caressedByGhost = 0;
    public int destroyedStuff = 0;
    public int zoomieCount = 0; 
    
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
                StartingColorChange(DayColors);
                Time.timeScale = 1;
                survivedNightCount = 0;
                break; 
            case GameState.AttackGameplay:
                StartCoroutine(StartingNightRoutine());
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
    private IEnumerator StartingNightRoutine()
    {
        Debug.Log("Starting NightRoutine");
        StartingColorChange(NightColors);
        _phasenInfoTextAnimator.Play("InfoTextBlendIn");
       
        yield return new WaitForSeconds(2f);
        
        _enemySpawner.StartingSpawner();
        
        yield return new WaitForSeconds(nightDuration);
        _enemySpawner.StoppingSpawner();
       
    }
    private void StartingColorChange(Color[] colors)
    {
        for(int i = 0; i < colors.Length; i++)
            StartCoroutine(ColorChange(colorShaderNames[i], colors[i]));
        
        ChangeGameState(GameState.AttackGameplay);
    }
    


    private IEnumerator ColorChange(string currentShaderVariable, Color targetColor)
    {
        float elapsedTime = 0;
        float duration = 1f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            Shader.SetGlobalColor(currentShaderVariable, Color.Lerp(Shader.GetGlobalColor(currentShaderVariable), targetColor, t)); 
            
            yield return null; 
        }
    }
    

    private void StartingPhase()
    {
        
    }
}
