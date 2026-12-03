using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNeeds : MonoBehaviour
{
    public GameObject IconNeeds;
    [SerializeField] private SpriteRenderer _iconSprite;
    [SerializeField] private Sprite _peeSprite;
    [SerializeField] private Sprite _thirstySprite;
    [SerializeField] private Sprite _zoomieSprite;
    
    public int SatietyValue = 0; 
    public int BladderValue = 0;
    
    public int _maxSliderValue = 100;
    public int EatingDamage = 50; 
    public int BladderDamage = 50;

    private EnemyBehavior _touchingEnemyBehavior;
    private bool setZoomieStateOnce = false; 
    
    [SerializeField] private int _standardLoosingValue = 2;
    [SerializeField] private float _loosingSatietyTime = 1f;
    [SerializeField] private float _gainingBladderTime = 1f;
    private float _timer_satiety = 0; 
    private float _timer_bladder = 0;
    private bool changingValue; 
    
    enum NeedState
    {
        thirsty, 
        zoomie, 
        pee
    }

    private NeedState _currentNeedState; 

    private void Start()
    {
        IconNeeds.SetActive(false);
    }
    
    public void ChangeSatietyValue(int valueChange)
    {
        SatietyValue += valueChange;
        SatietyValue = Mathf.Clamp(SatietyValue, 0, _maxSliderValue); 

        if (SatietyValue >= 50 && !setZoomieStateOnce)
        {
            setZoomieStateOnce = true; 
            SetZoomieState();
        }
        else if (SatietyValue < 50 && setZoomieStateOnce || SatietyValue <= 0)
        {
            setZoomieStateOnce = false; 
            _currentNeedState = NeedState.thirsty;
            StartCoroutine(StateIconAnimation());
        }
    }

    public void SetZoomieState()
    {
        _currentNeedState = NeedState.zoomie; 
    }
    public void SetPeeNeedState()
    {
        _currentNeedState = NeedState.pee;
        StartCoroutine(StateIconAnimation());
    }

    private IEnumerator StateIconAnimation()
    {
        switch (_currentNeedState)
        {
            case NeedState.thirsty:
                _iconSprite.sprite = _thirstySprite; 
                break;
            case NeedState.zoomie:
                _iconSprite.sprite = _zoomieSprite; 
                break; 
            case NeedState.pee:
                _iconSprite.sprite = _peeSprite; 
                break; 
        }
        IconNeeds.SetActive(true);
        yield return new WaitForSeconds(2f); 
        IconNeeds.SetActive(false);
    }

  
    public void ChangeBladderValue(int valueChange)
    {
        BladderValue += valueChange;
        if (BladderValue >= _maxSliderValue)
            BladderValue = _maxSliderValue;
        
    }
}
