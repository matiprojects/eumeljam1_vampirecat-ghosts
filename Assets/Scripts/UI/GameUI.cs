using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    public static GameUI Instance;
    public bool isOpen; 
    [SerializeField] private GameObject mainMenuElements;
    [SerializeField] private GameObject gameOverElements;
    [SerializeField] private TMP_Text gameOverStatistics;
    [SerializeField] private Slider daySlider;
    [SerializeField] private TMP_Text dayCounter;
    
    [NonSerialized] public string individualGameOverText; 
    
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
        gameOverElements.gameObject.SetActive(gameOver); 
        
        gameOverStatistics.text = 
            $"{individualGameOverText} \n\n" +
            $"{GameManager.Instance.strokeByGhost}  Geister haben dich gestreichelt.\n" +
            $"Du hast {GameManager.Instance.survivedNightCount} Nächte überlebt \n" +
           // $"Du hast {GameManager.Instance.destroyedStuff} Sachen zerstört \n" +
            $"Du hattest {GameManager.Instance.zoomieCount} Zoomies";
    }

    public void RestartGame()
    {
        GameManager.Instance.ChangeGameState(GameState.Starting);
        Instance.SetGameOverScreen(false);
    }

    public void ChangeDayTimeSliderValue(float valueChange)
    {
        daySlider.value = valueChange;
    }

    public void UpdateDayCounter()
    {
        dayCounter.text = GameManager.Instance.survivedNightCount.ToString();
    }
}
