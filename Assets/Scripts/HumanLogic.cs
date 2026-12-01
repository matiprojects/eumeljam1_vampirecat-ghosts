using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;

public class HumanLogic : MonoBehaviour, IInteractable
{
    public event Action OnHumanAwakening;
    public event Action OnHumanSleeping;
    public SplineContainer _toiletSpline; 
    public SplineContainer _computerSpline; 
    
    public bool isBeingGhosted = false;
    public bool isAwake = true;
    public bool isMoving = false;
    public bool reachedDestination = false; 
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
    }

    private void OnEnable()
    {
        GameManager.Instance.OnEndNight += StartANewDay; 
    }
    
    private void OnDisable()
    {
        GameManager.Instance.OnEndNight -= StartANewDay; 
    }

    public void ChangeHealthValue(int value)
    {
        GlobalVariableSettings.Instance.humanHealth += value;
        if (GlobalVariableSettings.Instance.humanHealth <= 0)
        {
            GlobalVariableSettings.Instance.humanHealth = 0; 
            Dying();
        }
    }

    public void IsAwakening()
    {
        if (!isAwake)
        {
            _canBeInteractedWith = false; 
            isAwake = true;
            _animator.SetBool("isSleeping", false); 
            OnHumanAwakening?.Invoke();
        }
    }

    public void IsSleeping()
    {
        _animator.SetBool("isSleeping", true);
        StartCoroutine(MoveToPosition(_bedPosition.position));
        OnHumanSleeping?.Invoke();
    }

    
    public void StartANewDay()
    {
        IsAwakening();
        MoveToNextSplineKnot(_computerSpline.Spline, false, false);
    }
    
    private void Update()
    {
        // Of reached destination when being at pc, start the AttackGameplay
        if (reachedDestination)
        {
            reachedDestination = false; 
            if (isAwake)
            {
                if(_isAtComputer)
                {
                    _isAtComputer = false;
                    GameManager.Instance.ChangeGameState(GameState.AttackGameplay);
                }
                
                isAwake = false; 
                IsSleeping();
            }
            else
            {
                _isAtComputer = true;
            }
        }

        if (isAwake && !isMoving && !_isAtComputer)
        {
            StartCoroutine(MoveToNextSplineKnot(_toiletSpline.Spline, true, false));
        }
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
    
    private IEnumerator MoveToNextSplineKnot(Spline spline, bool backAndForth, bool reverse)
    {
        _animator.SetBool("isWalking", true);
        Spline currentSpline = spline; 
        
        if (reverse)
            currentSpline.Reverse(); 
        
        isMoving = true; 
        int currentKnot = 0;
        if (currentSpline[0].Position.x > transform.position.x)
            _spriteRenderer.flipX = true;
        else
            _spriteRenderer.flipX = false;
        
        while (currentKnot < currentSpline.Count)
        {
            transform.position = Vector3.MoveTowards(transform.position, currentSpline[currentKnot].Position, GlobalVariableSettings.Instance.humanMoveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, currentSpline[currentKnot].Position) < 0.1f)
            {
                transform.position = currentSpline[currentKnot].Position;
                
                currentKnot++;
                if (currentKnot < currentSpline.Count)
                {
                    if (currentSpline[currentKnot].Position.x > transform.position.x)
                        _spriteRenderer.flipX = true;
                    else
                        _spriteRenderer.flipX = false;
                }
            }
                
            yield return null; 
        }
        
        if (backAndForth)
        {
            _animator.SetBool("isWalking", false);
            _spriteRenderer.flipX = false; // Hardcoded
            // Sound Toilettenspülung 
            yield return new WaitForSeconds(3f); 
            _animator.SetBool("isWalking", true);
            
            currentKnot = currentSpline.Count - 1; 
            while (currentKnot >= 0)
            {
                transform.position = Vector3.MoveTowards(transform.position, currentSpline[currentKnot].Position, GlobalVariableSettings.Instance.humanMoveSpeed * Time.deltaTime);
                if (Vector3.Distance(transform.position, spline[currentKnot].Position) < 0.1f)
                {
                    transform.position = currentSpline[currentKnot].Position;
                    
                    currentKnot--;
                    Debug.Log("CurrenKnot: " + currentKnot);
                    if (currentKnot >= 0)
                    {
                        if (currentSpline[currentKnot].Position.x > transform.position.x)
                            _spriteRenderer.flipX = true;
                        else
                            _spriteRenderer.flipX = false;
                    }
                }
                yield return null; 
            }
        }

        _canBeInteractedWith = true;
        reachedDestination = true; 
        isMoving = false;
        _animator.SetBool("isWalking", false);
    }

    
    public void Interact(PlayerController playerController)
    {
        if (!isBeingGhosted && !isAwake)
        {
            _canBeInteractedWith = false;
            StartCoroutine(DrinkBlood(playerController));
        }

        if (_isAtComputer && !isMoving)
        {
            _canBeInteractedWith = false; 
            StartCoroutine(MoveToNextSplineKnot(_computerSpline.Spline, false, true));
        }
    }
    
    public IEnumerator DrinkBlood(PlayerController playerController)
    {
        PlayerNeeds playerNeeds = playerController._playerNeeds; 
        
        StartCoroutine(playerController.MoveToPosition(ResetPosition, InteractionPosition, InteractionDuration, PlayerController.AnimationBool.drinking)); 
 
        ChangeHealthValue(-playerNeeds.EatingDamage);
        playerNeeds.ChangeSatietyValue(playerNeeds.EatingDamage);
        playerNeeds.ChangeBladderValue(playerNeeds.BladderDamage);
        yield return new WaitForSeconds(InteractionDuration);
        _canBeInteractedWith = true;

        disturbedCounter++; 
        if(disturbedCounter >= wakingUpCounter)
            IsAwakening(); 
        yield return null; 
    }

    public void BeingGhosted(bool active)
    {
        isBeingGhosted = active;
        _canBeInteractedWith = !active;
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
}
