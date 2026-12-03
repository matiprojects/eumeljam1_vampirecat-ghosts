using System;
using System.Collections;
using EasyTextEffects;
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
    public Action OnEndNight; 
    public static GameManager Instance;
    public GameState _gameState;
    public GameOverMethods _gameOverMethod; 
    private GameState _lastGameState;
    
    [SerializeField] private float currentNightTime = 0;
    [SerializeField] private float nightDuration = 180;
    [SerializeField] private EnemySpawner _enemySpawner;

    public Color[] NightColors;
    public Color[] DayColors;
    public String[] colorShaderNames;
    
    public int outlineThickness = 20; 
    // Gameplay Variables 
    public int survivedNightCount = 0;
    public int strokeByGhost = 0;
    public int destroyedStuff = 0;
    public int zoomieCount = 0;

    
    private void Awake()
    {
        if(!Instance)
            Instance = this; 
        else
            Destroy(gameObject);
    }

    private void Start()
    {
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
                AudioManager.Instance.PlayMusic(AudioManager.Instance.ghostAttackBGMusic);
                StartCoroutine(StartingNightRoutine());
                break; 
            case GameState.GameOver:
                GameUI.Instance.SetGameOverScreen(true);
                AudioManager.Instance.PlaySFX(AudioManager.Instance.gameOver);
                Time.timeScale = 0;
                break;
            case GameState.Daypause:
                AudioManager.Instance.PlayMusic(AudioManager.Instance.dayBGMusic);
                AudioManager.Instance.PlaySFX(AudioManager.Instance.itsDay);
                StartCoroutine(GameUI.Instance.ShowingDayCycleTextRoutine("Good Morning!", true, false));
                StartingColorChange(DayColors);
                survivedNightCount++;
                ScalingStats();
                GameUI.Instance.UpdateDayCounter();
                GameUI.Instance.ChangeDayTimeSliderValue(0);
                OnEndNight.Invoke();
                break; 
        }
    }

    private void ScalingStats()
    {
        var globalVarSettings = GlobalVariableSettings.Instance;
        globalVarSettings.enemySpawnCooldown = Mathf.Max(globalVarSettings.enemySpawnCooldown - globalVarSettings.spawnCooldownStep, globalVarSettings.minSpawnCooldown); 
        globalVarSettings.enemySpeed = Mathf.Max(globalVarSettings.enemySpeed + globalVarSettings.enemySpeedStep, globalVarSettings.maxEnemySpeed); 
        nightDuration = Mathf.Min(nightDuration + globalVarSettings.nightDurationStep, globalVarSettings.maxNightDuration); 
    }

    private void Update()
    {
        if (_gameState == GameState.AttackGameplay)
        {
            currentNightTime += Time.deltaTime; 
            GameUI.Instance.ChangeDayTimeSliderValue((currentNightTime / nightDuration) * 100);
            if (currentNightTime >= nightDuration)
            {
                Debug.Log("Daypause");
                currentNightTime = 0; 
                _enemySpawner.StoppingSpawner();
                ChangeGameState(GameState.Daypause);
            }
        }
    }


    private IEnumerator StartingNightRoutine()
    {
        StartingColorChange(NightColors);
        _enemySpawner.StartingSpawner();
        yield return GameUI.Instance.ShowingDayCycleTextRoutine("GEISTERSTUNDE", false, false);
    }
    
    private void StartingColorChange(Color[] colors)
    {
        VignetteDamageEffect.Instance.DayTimeVignetteIntensity();
        for(int i = 0; i < colors.Length; i++)
            StartCoroutine(ColorChange(colorShaderNames[i], colors[i]));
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
    

}
