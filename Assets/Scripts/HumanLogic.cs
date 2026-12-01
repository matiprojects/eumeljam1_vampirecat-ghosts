using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class HumanLogic : MonoBehaviour, IInteractable
{
    public event Action OnHumanAwakening;
    public event Action OnHumanSleeping;
    public SplineContainer _toiletSpline; 
    public SplineContainer _computerSpline; 
    
    public int _humanHealth = 500;
    public bool isBeingGhosted = false;
    public bool isAwake = false;
    public bool isMoving = false;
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

    public void Dying()
    {
        if (isBeingGhosted)
        {
            Debug.Log("Burst TO DEATH");
            GameManager.Instance._gameOverMethod = GameOverMethods.ByGhost; 
        }
        else
        {
            Debug.Log("BLOOOD");
            GameManager.Instance._gameOverMethod = GameOverMethods.ByCat; 
        }
        
        GameManager.Instance.ChangeGameState(GameState.GameOver);
    }

    public void MadAtCat()
    {
        GameManager.Instance._gameOverMethod = GameOverMethods.ByDestroy; 
        GameManager.Instance.ChangeGameState(GameState.GameOver);
    }

    public void ChangeHealthValue(int value)
    {
        _humanHealth += value;
        if (_humanHealth <= 0)
        {
            _humanHealth = 0; 
            Dying();
        }
    }

    public void IsAwakening()
    {
        if (!isAwake)
        {
            _canBeInteractedWith = false; 
            isAwake = true;
            _animator.SetBool("awake", true); 
            OnHumanAwakening?.Invoke();
        }
    }

    public void IsSleeping()
    {
        _animator.SetBool("awake", false); 
        OnHumanSleeping?.Invoke();
    }

    private void Update()
    {
        if (isAwake && !isMoving)
        { 
            StartCoroutine(MoveToNextSplineKnot());
        }
    }

    private IEnumerator MoveToNextSplineKnot()
    {
        isMoving = true; 
        int currentKnot = 0;
        if (_toiletSpline.Spline[0].Position.x > transform.position.x)
            _spriteRenderer.flipX = true;
        else
            _spriteRenderer.flipX = false;
        
        while (currentKnot <= _toiletSpline.Spline.Count - 1)
        {
            transform.position = Vector3.MoveTowards(transform.position, _toiletSpline.Spline[currentKnot].Position, GlobalVariableSettings.Instance.humanMoveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, _toiletSpline.Spline[currentKnot].Position) < 0.1f)
            {
                transform.position = _toiletSpline.Spline[currentKnot].Position;
                currentKnot++; 
                if (_toiletSpline.Spline[0].Position.x > transform.position.x)
                    _spriteRenderer.flipX = true;
                else
                    _spriteRenderer.flipX = false;
            }
            yield return null; 
        }

        isMoving = false; 
    }
    
    public void Interact(PlayerController playerController)
    {
        if (!isBeingGhosted && !isAwake)
        {
            _canBeInteractedWith = false;
            StartCoroutine(DrinkBlood(playerController));
        }
    }
    
    public IEnumerator DrinkBlood(PlayerController playerController)
    {
        PlayerNeeds playerNeeds = playerController._playerNeeds; 
        
        StartCoroutine(playerController.MoveToPosition(ResetPosition, InteractionPosition, InteractionDuration, PlayerController.AnimationBool.drinking)); 
 
        ChangeHealthValue(playerNeeds.EatingDamage);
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
}
