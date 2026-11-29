using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNeeds : MonoBehaviour
{
    public int SatietyValue = 100; 
    public int BladderValue = 0;
    public bool reachingHuman = false; 
    public bool reachingToilet = false; 
    public bool reachingEnemy = false; 
    
    [SerializeField] private Slider SatietySlider; 
    [SerializeField] private Slider BladderSlider;
    [SerializeField] private HumanLogic _humanLogic;
    [SerializeField] private int eatingDamage = 50; 
    [SerializeField] private int bladderValue = 50;

    [SerializeField] private Transform peeingPosition; 
    [SerializeField] private Transform resetPeeingPosition; 
    
    private Animator _animator; 
    private EnemyBehavior _touchingEnemyBehavior;
    private PlayerController _playerController; 
    
    private int maxSliderValue = 100;
    private float lerpMoveDuration = 0.2f; 
    
    private float timer_satiety = 0; 
    private float timer_bladder = 0; 
    private float loosingSatietyTime = 3f;
    private float loosingBladderTime = 10f;

    private bool justDrank = false; 
    private float drinkingTimer = 0;
    private float drinkingCooldown = 3f; 
    
    private int standardLoosingValue = 2;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _playerController = GetComponent<PlayerController>();
    }

    private void Start()
    {
        SatietySlider.value = maxSliderValue; 
        BladderSlider.value = 0; 
    }

    private void Update()
    {
        timer_satiety += Time.deltaTime;
        if (timer_satiety > loosingSatietyTime)
        {
            ChangeSatietyValue(-standardLoosingValue);
            timer_satiety = 0; 
        }
        
        timer_bladder += Time.deltaTime;
        if (timer_bladder > loosingBladderTime)
        {
            ChangeBladderValue(standardLoosingValue);
            timer_bladder = 0; 
        }

        if (justDrank)
        {
            drinkingTimer += Time.deltaTime;
            if (drinkingTimer > drinkingCooldown)
            {
                drinkingTimer = 0;
                justDrank = false; 
            }
        }
    }

    public IEnumerator DrinkBlood()
    {
        if (!justDrank)
        {
            justDrank = true;
            float timer = 0;
            float duration = lerpMoveDuration; 
            while (timer < duration)
            {
                timer += Time.deltaTime; 
                transform.position = Vector3.Lerp(transform.position, _humanLogic._bloodSuckPosition.position, timer);
                yield return null; 
            }
            transform.position = _humanLogic._bloodSuckPosition.position; 
            _animator.SetBool("drinking", true);
            _humanLogic.ChangeHealthValue(-eatingDamage);
            ChangeSatietyValue(eatingDamage);
            ChangeBladderValue(bladderValue);
            yield return new WaitForSeconds(drinkingCooldown);

            timer = 0; 
            while (timer < duration)
            {
                timer += Time.deltaTime; 
                transform.position = Vector3.Lerp(transform.position, _humanLogic._resetPosition.position, timer);
                yield return null; 
            }

            transform.position = _humanLogic._resetPosition.position; 
            _animator.SetBool("drinking", false);
        }
        yield return null; 
    }
    
    

    public IEnumerator GoingOnToilet()
    {
        float timer = 0;
        float duration = lerpMoveDuration; 
        while (timer < duration)
        {
            timer += Time.deltaTime; 
            transform.position = Vector3.Lerp(transform.position, peeingPosition.position, timer);
            yield return null; 
        }

        transform.position = peeingPosition.position; 
        _animator.SetBool("peeing", true);
        ChangeBladderValue(-1000);
        yield return new WaitForSeconds(drinkingCooldown);

        timer = 0; 
        
        while (timer < duration)
        {
            timer += Time.deltaTime; 
            transform.position = Vector3.Lerp(transform.position, resetPeeingPosition.position, timer);
            yield return null; 
        }

        transform.position = resetPeeingPosition.position; 
        _animator.SetBool("peeing", false);
    }
    
    public IEnumerator StrokeByEnemy()
    { 
        _playerController.StopMovement(true);
        _touchingEnemyBehavior._animator.SetBool("stroking", true);
        _touchingEnemyBehavior.isStroking = true; 
        
        yield return new WaitForSeconds(1f);
        
        if(_touchingEnemyBehavior)
            Destroy(_touchingEnemyBehavior.gameObject);
        _playerController.StopMovement(false);
    }
    
    public void ChangeSatietyValue(int valueChange)
    {
        SatietyValue += valueChange;
        if (SatietyValue > maxSliderValue)
            SatietyValue = maxSliderValue; 
        SatietySlider.value = SatietyValue;
    }
    
    public void ChangeBladderValue(int valueChange)
    {
        BladderValue += valueChange;
        if (BladderValue < 0)
            BladderValue = 0; 
        BladderSlider.value = BladderValue;
    }


    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Enemy") && !_touchingEnemyBehavior)
        {
            Debug.Log("Enemy HIT: " + _touchingEnemyBehavior);
            _touchingEnemyBehavior = other.GetComponent<EnemyBehavior>();
            reachingEnemy = true; 
            reachingHuman = false; 
            reachingToilet = false; 
        }
        else if (other.CompareTag("Human"))
        {
            reachingEnemy = false; 
            reachingHuman = true; 
            reachingToilet = false; 
        }
        else if (other.CompareTag("Toilet"))
        {
            reachingEnemy = false; 
            reachingHuman = false; 
            reachingToilet = true; 
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Human"))
        {
            reachingHuman = false;
        }
        if (other.CompareTag("Toilet"))
        {
            reachingToilet = false; 
        }
        if (other.CompareTag("Enemy"))
        {
            reachingEnemy = false;
            _touchingEnemyBehavior = null; 
        }
    }
}
