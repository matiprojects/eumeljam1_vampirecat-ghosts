using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Splines;

public class HumanLogic : MonoBehaviour, IInteractable
{
    public event Action OnHumanToiletWalk;
    public event Action OnHumanIsAwakening;
    public event Action OnHumanSleeping;
    
    public SplineContainer _toiletSpline; 
    public SplineContainer _computerSpline; 
    
    public bool isBeingGhosted = false;
    public bool isAwake = true;
    public bool isMoving = false;
    private bool _canStartDay = true; 
    public bool _isAtComputer = true;
    [SerializeField] private Transform _bedPosition;
    
    private bool _canBeInteractedWith = true;
    private Animator _animator; 
    SpriteRenderer _spriteRenderer;

    private int wakingUpCounter = 2;
    private int disturbedCounter = 0; 
    
    public Vector3 InteractionPosition { get { return GetComponent<InteractableObject>().InteractionPosition; } }
    public Vector3 ResetPosition { get { return GetComponent<InteractableObject>().ResetPosition; } }
    public int Priority { get { return GetComponent<InteractableObject>().Priority; } }
    public float InteractionDuration { get { return GetComponent<InteractableObject>().InteractionDuration; } }
    public bool CanBeInteractedWith { get { return _canBeInteractedWith; } }

    private void Awake()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _animator = GetComponent<Animator>(); 
        
        _canBeInteractedWith = GetComponent<InteractableObject>().CanBeInteractedWith(true); 
    }

    private void OnEnable()
    {
        GameManager.Instance.OnEndNight += StartANewDay; 
    }
    
    private void OnDisable()
    {
        GameManager.Instance.OnEndNight -= StartANewDay; 
    }


    public void StartANewDay()
    {
        _canBeInteractedWith = GetComponent<InteractableObject>().CanBeInteractedWith(false); 
        isAwake = true;
        _animator.SetBool("isSleeping", false); 
        
        StopAllCoroutines();
        OnHumanIsAwakening?.Invoke();
        isMoving = false;
        disturbedCounter = 0;
        ChangeHealthValue(GlobalVariableSettings.Instance.humanMaxHealth);
        _isAtComputer = true;
        StartCoroutine(MoveAlongSplineRoutine(_computerSpline.Spline, false, true, true));
    }

   
    public void IsGoingToToilet()
    {
        if (!isAwake)
        {
            _canBeInteractedWith = GetComponent<InteractableObject>().CanBeInteractedWith(false); 
            isAwake = true;
            _animator.SetBool("isSleeping", false); 
            OnHumanToiletWalk?.Invoke();
        }
    }

    private IEnumerator GoToSleepRoutine()
    {
        yield return StartCoroutine(MoveAlongSplineRoutine(_computerSpline.Spline, false, false, false));
        
        _isAtComputer = false;
        GameManager.Instance.ChangeGameState(GameState.AttackGameplay);
        isAwake = false; 
        IsSleeping();
    }
    
    public void IsSleeping()
    {
        _animator.SetBool("isSleeping", true);
        StartCoroutine(MoveToPosition(_bedPosition.position));
        OnHumanSleeping?.Invoke();
    }

    private IEnumerator MoveToPosition(Vector3 targetPosition)
    {
        float elapsedTime = 0;
        float duration = 1f; 
        _animator.SetBool("isWalking", true);
        
        while (elapsedTime <= duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration; 
            
            transform.position = Vector3.Lerp(transform.position, targetPosition, t);
            yield return null; 
           
        }
        _animator.SetBool("isWalking", false);
    }


    
    private IEnumerator MoveAlongSplineRoutine(Spline spline, bool backAndForth, bool reverse, bool fromNearest)
    {
        _animator.SetBool("isWalking", true);
        isMoving = true;
        int currentKnot = 0;
        int stepDirection = 1;

        int maxCount = spline.Count;
        
        if (reverse)
        {
            stepDirection = -1;
            currentKnot = maxCount - 1; 
        }

        if (fromNearest)
            currentKnot = GetNearestKnot(spline); 
        
        yield return StartCoroutine(MoveTowardsKnot(currentKnot, stepDirection, maxCount, spline));
        
        if (backAndForth)
        {
            _animator.SetBool("isWalking", false);
            _spriteRenderer.flipX = false; 
            AudioManager.Instance.PlaySFX(AudioManager.Instance.pupsi);
            yield return new WaitForSeconds(3f); 
            _animator.SetBool("isWalking", true);
            yield return StartCoroutine(MoveTowardsKnot(maxCount - 1, -stepDirection, maxCount, spline));
        }
        
        _canBeInteractedWith = GetComponent<InteractableObject>().CanBeInteractedWith(true);
        isMoving = false;
        _animator.SetBool("isWalking", false);
 
    }
    
    private IEnumerator MoveTowardsKnot(int currentKnot, int stepDirection, int maxCount, Spline spline)
    {
        while (currentKnot < maxCount && currentKnot >= 0)
        {
            GameUI.Instance.SetDebugText("currentKnot: " + currentKnot);
            
            int nextKnot = Mathf.Clamp(currentKnot, 0, maxCount - 1); 
            if (spline[nextKnot].Position.x > transform.position.x)
                _spriteRenderer.flipX = true;
            else
                _spriteRenderer.flipX = false;
            
            transform.position = Vector3.MoveTowards(transform.position, spline[currentKnot].Position, GlobalVariableSettings.Instance.humanMoveSpeed * Time.deltaTime);
            
            if (Vector3.Distance(transform.position, spline[currentKnot].Position) < 0.1f)
            {
                transform.position = spline[currentKnot].Position;
                currentKnot += stepDirection;
                
            }

            yield return null;
        }
    }

    
    public void Interact(PlayerController playerController)
    {
        if (!isBeingGhosted && !isAwake)
        {
            _canBeInteractedWith = GetComponent<InteractableObject>().CanBeInteractedWith(false);
            StartCoroutine(DrinkBlood(playerController));
        }

        if (_isAtComputer && !isMoving)
        {
            _canBeInteractedWith = GetComponent<InteractableObject>().CanBeInteractedWith(false);
            StartCoroutine(GoToSleepRoutine()); 
        }
    }
    

    private int GetNearestKnot(Spline spline)
    {
        int nearest = 0;
        float bestDistance = 0;
        for (int i = 0; i < spline.Count; i++)
        {
            float dist = Vector3.Distance(transform.position, spline[i].Position);
            if (dist < bestDistance)
            {
                bestDistance = dist;
                nearest = i; 
            }
        }

        return nearest; 
    }
    
    private IEnumerator ToiletRoutine()
    {
        yield return StartCoroutine(MoveAlongSplineRoutine(_toiletSpline.Spline, true, false, false));
        disturbedCounter = 0;
        isAwake = false;
        IsSleeping();
    }
    
    public IEnumerator DrinkBlood(PlayerController playerController)
    {
        PlayerNeeds playerNeeds = playerController._playerNeeds; 
        if (playerNeeds.BladderValue >= playerNeeds._maxSliderValue)
        {
            playerNeeds.SetPeeNeedState();
        }
        else
        {
            StartCoroutine(playerController.MoveToPosition(ResetPosition, InteractionPosition, InteractionDuration, PlayerController.AnimationBool.drinking)); 
     
            playerNeeds.ChangeSatietyValue(playerNeeds.EatingDamage);
            playerNeeds.ChangeBladderValue(playerNeeds.BladderDamage);
            yield return new WaitForSeconds(InteractionDuration);
            ChangeHealthValue(-playerNeeds.EatingDamage);
            _canBeInteractedWith = true;

            disturbedCounter++;
            if (disturbedCounter >= wakingUpCounter)
            {
                IsGoingToToilet();
                StartCoroutine(ToiletRoutine()); 
            }
        }
        yield return null; 
    }

   
    public void ChangeHealthValue(int value)
    {
        if (value < 0)
        {
            Debug.Log("GOT DAMAGE");
            AudioManager.Instance.PlaySFX(AudioManager.Instance.ghost);
            CameraEffectManager.Instance.ShakeCamera(GetComponent<CinemachineImpulseSource>());
            VignetteDamageEffect.Instance.ChangeVignetteIntensityByHumanHealth();
        }
        GlobalVariableSettings.Instance.humanHealth += value;
        if (GlobalVariableSettings.Instance.humanHealth <= 0)
        {
            GlobalVariableSettings.Instance.humanHealth = 0; 
            Dying();
        }
    }

    
    public void BeingGhosted(bool active)
    {
        isBeingGhosted = active;
        _canBeInteractedWith =  GetComponent<InteractableObject>().CanBeInteractedWith(!active);
    }
    
    // Game Over
    public void Dying()
    {
        if (isBeingGhosted)
        {
            Debug.Log("Burst TO DEATH");
            GameManager.Instance._gameOverMethod = GameOverMethods.ByGhost; 
            GameUI.Instance.individualGameOverText = "Dein Mensch wurde von Geistern maltretiert."; 
        }
        else
        {
            Debug.Log("BLOOOD");
            GameManager.Instance._gameOverMethod = GameOverMethods.ByCat; 
            GameUI.Instance.individualGameOverText = "Dein Mensch starb an deiner Gier. Böse Katze! "; 
        }
        
        GameManager.Instance.ChangeGameState(GameState.GameOver);
    }

    public void MadAtCat()
    {
        GameManager.Instance._gameOverMethod = GameOverMethods.ByDestroy; 
        GameManager.Instance.ChangeGameState(GameState.GameOver);
        GameUI.Instance.individualGameOverText = "Böse, böse Katze!"; 
    }

    public void PlaySound()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.footSteps);
    }
}
