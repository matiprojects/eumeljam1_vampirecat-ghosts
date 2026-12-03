using System;
using System.Collections;
using System.Collections.Generic;
using EasyTextEffects;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    
    [SerializeField] private TMP_Text debugText;
    [SerializeField] private TextEffect _phasenInfoTextEffect;
    [NonSerialized] public string individualGameOverText; 
    
    private void Awake()
    {
        if (!Instance)
            Instance = this;
        else
            Destroy(gameObject);
        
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

    public IEnumerator ShowingDayCycleTextRoutine(string newText, bool day, bool zoomie)
    {
        AudioClip sound;
        if (day)
            sound = AudioManager.Instance.textBlendInNight;
        else
            sound = AudioManager.Instance.textBlendInDay;

        if (zoomie)
            _phasenInfoTextEffect.globalEffects[1].overrideTagEffects = false; 
        else
            _phasenInfoTextEffect.globalEffects[1].overrideTagEffects = true; 
            
        AudioManager.Instance.PlaySFX(sound);
        _phasenInfoTextEffect.GetComponent<TMP_Text>().text = newText; 
        _phasenInfoTextEffect.gameObject.SetActive(true);
        yield return new WaitForSeconds(3f); 
        _phasenInfoTextEffect.gameObject.SetActive(false);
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

    public void SetDebugText(string text)
    {
        debugText.text = text; 
    }
    
    public void RestartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void ChangeDayTimeSliderValue(float valueChange)
    {
        daySlider.value = valueChange;
    }

    public void UpdateDayCounter()
    {
        dayCounter.text = "Survived days: " + GameManager.Instance.survivedNightCount;
    }
}
