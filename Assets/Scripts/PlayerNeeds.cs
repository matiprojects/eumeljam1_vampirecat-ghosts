using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

public class PlayerNeeds : MonoBehaviour
{
    public int SatietyValue = 100; 
    public int BladderValue = 0;
    
    public int EatingDamage = 50; 
    public int BladderDamage = 50;
    
    [SerializeField] private Slider _satietySlider; 
    [SerializeField] private Slider _bladderSlider;

    private EnemyBehavior _touchingEnemyBehavior;
    
    private int _maxSliderValue = 100;
    
    [SerializeField] private int _standardLoosingValue = 2;
    [SerializeField] private float _loosingSatietyTime = 1f;
    [SerializeField] private float _gainingBladderTime = 1f;
    private float _timer_satiety = 0; 
    private float _timer_bladder = 0;
    private bool changingValue; 
    

    private void Start()
    {
        _satietySlider.value = _maxSliderValue; 
        _bladderSlider.value = 0; 
    }

    private void Update()
    {
        /*
        _timer_satiety += Time.deltaTime;
        if (_timer_satiety > _loosingSatietyTime)
        {
            ChangeSatietyValue(-_standardLoosingValue);
            _timer_satiety = 0; 
        }*/
        
        _timer_bladder += Time.deltaTime;
        if (_timer_bladder > _gainingBladderTime)
        {
            ChangeBladderValue(_standardLoosingValue);
            _timer_bladder = 0; 
        }
    }
    
    public void ChangeSatietyValue(int valueChange)
    {
        SatietyValue += valueChange;
        SatietyValue = Mathf.Clamp(SatietyValue, 0, _maxSliderValue); 
        Debug.Log("SatietyValue is " + SatietyValue +" by Change of " +valueChange);
        _satietySlider.value = SatietyValue;
    }
   
    public void ChangeBladderValue(int valueChange)
    {
        BladderValue += valueChange;
        if (BladderValue > _maxSliderValue)
            BladderValue = _maxSliderValue; 
        _bladderSlider.value = BladderValue;
    }
}
