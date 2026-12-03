using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class PlayerController : MonoBehaviour
{
    public PlayerNeeds _playerNeeds; 
    public Animator _animator;
    
    private InputController _input;
    public bool zoomieActivated = false;
    private float zoomieDurationTimer = 0;
    private float zoomieCooldownTimer = 0;
    private float currentMovementSpeed;
    private float lastEnemyDyingDuration = 0; 
    
    public enum AnimationBool
    {
        peeing, 
        drinking,
        beingStroked
    }
    
    private List<IInteractable> overlappingObjects = new List<IInteractable>(); 
    private Rigidbody _rigidbody;
    private Vector2 _velocity;
    private SpriteRenderer _spriteRenderer; 

    private bool _stopMovement = false;

    
    private void Awake()
    {
        _playerNeeds = GetComponent<PlayerNeeds>(); 
        _animator = GetComponent<Animator>();
        _input = GetComponent<InputController>(); 
        _rigidbody =  GetComponent<Rigidbody>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        currentMovementSpeed = GlobalVariableSettings.Instance.playerMovementSpeed; 
    }
    
    private void FixedUpdate()
    {
        if (_stopMovement)
        {
            return; 
        }
        
        Vector3 move = new Vector3(_input._movementInputVector.x, 0, _input._movementInputVector.y) * currentMovementSpeed;
        _rigidbody.linearVelocity = Vector3.ClampMagnitude(move, GlobalVariableSettings.Instance.playerMaxMovementSpeed);

        _animator.SetFloat("moveSpeed", move.magnitude);
        
        if (_rigidbody.linearVelocity.x > 0)
            _spriteRenderer.flipX = true;
        else if (_rigidbody.linearVelocity.x < 0)
            _spriteRenderer.flipX = false;
    }

    
    private void Update()
    {
        if (_input._menuOpen)
        {
            if(!GameUI.Instance.isOpen)
                GameManager.Instance.SetPauseMenu(true);
            else 
                GameManager.Instance.SetPauseMenu(false);
        }
     
        // Deletes all destroyed GameObject
        for(int i = overlappingObjects.Count - 1; i >= 0; i--)
        {
            if (overlappingObjects[i] as Object == null)
            {
                Debug.Log("Removed " + overlappingObjects[i]);
                overlappingObjects.RemoveAt(i); 
            }
        }
        
        //Debug.Log("Count of overlapping Interactables: " + overlappingObjects.Count);
        if (_input._interact)
        {
            IInteractable target = null; 
            
            foreach (IInteractable overlapping in overlappingObjects)
            {
                target = overlapping;
                if (overlapping.Priority == 0)
                    break; 
            }
            Debug.Log("Target: " + target);
            if (target != null && target.CanBeInteractedWith)
            {
                Debug.Log(target.CanBeInteractedWith); 
                
                if(target is Component comp && comp.TryGetComponent(out HighlightOutlines highlight))
                    highlight.DectivateHighlight();
                target.Interact(this);
            }
        }

        if (_input._zoomieActive) 
        {
            if (_playerNeeds.BladderValue < _playerNeeds._maxSliderValue)
            {
                if (zoomieCooldownTimer >= GlobalVariableSettings.Instance.playerZoomieCooldown &&
                    _playerNeeds.SatietyValue >= _playerNeeds.EatingDamage)
                {
                    zoomieActivated = true;            
                    _playerNeeds.ChangeSatietyValue(-_playerNeeds.EatingDamage);
                    StartCoroutine(GameUI.Instance.ShowingDayCycleTextRoutine("ZOOMIE", true, true));
                    zoomieCooldownTimer = 0; 
                    currentMovementSpeed = GlobalVariableSettings.Instance.playerMaxMovementSpeed;
                    lastEnemyDyingDuration = GlobalVariableSettings.Instance.enemyDyingDuration; 
                    GlobalVariableSettings.Instance.enemyDyingDuration = GlobalVariableSettings.Instance.enemyQuicklyStrokingDuration; 
                    GameManager.Instance.zoomieCount++;
                }
            }
        }
        
        if (zoomieActivated)
        {
            zoomieDurationTimer += Time.deltaTime;
            if (zoomieDurationTimer >= GlobalVariableSettings.Instance.playerZoomieDuration)
            {
                currentMovementSpeed = GlobalVariableSettings.Instance.playerMovementSpeed;
                if(lastEnemyDyingDuration != 0)
                    GlobalVariableSettings.Instance.enemyDyingDuration = lastEnemyDyingDuration; 
                zoomieDurationTimer = 0;
                zoomieActivated = false;
            }
        }
        else 
            zoomieCooldownTimer += Time.deltaTime;
    }

    private void ResetMovement()
    {
        _rigidbody.linearVelocity = Vector3.zero; 
        _animator.SetFloat("moveSpeed", 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!overlappingObjects.Contains(other.GetComponent<IInteractable>()))
        {
            overlappingObjects.Add(other.GetComponent<IInteractable>()); 
            other.GetComponent<HighlightOutlines>()?.ActivateHighlight();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        overlappingObjects.Remove(other.GetComponent<IInteractable>()); 
        other.GetComponent<HighlightOutlines>()?.DectivateHighlight();
    }

    public IEnumerator MoveToPosition(Vector3 resetPosition, Vector3 moveToPosition, float duration, AnimationBool animationBool)
    {
        _stopMovement = true;
        ResetMovement(); 
        _animator.SetBool(GetAnimationBool(animationBool), true);
        float transitionTimer = 0;

        while (transitionTimer < GlobalVariableSettings.Instance.animationTransitionDuration)
        {
            float t = transitionTimer / GlobalVariableSettings.Instance.animationTransitionDuration; 
            transitionTimer += Time.deltaTime; 
            transform.position = Vector3.Lerp(transform.position, moveToPosition, t);
            yield return null; 
        }

        transform.position = moveToPosition; 

        yield return new WaitForSeconds(duration); 

        _animator.SetBool(GetAnimationBool(animationBool), false);
 
        transitionTimer = 0;
        while (transitionTimer < GlobalVariableSettings.Instance.animationTransitionDuration)
        {
            float t = transitionTimer / GlobalVariableSettings.Instance.animationTransitionDuration; 
            transitionTimer += Time.deltaTime; 
            transform.position = Vector3.Lerp(transform.position, resetPosition, t);
            yield return null; 
        }
        transform.position = resetPosition;
        _stopMovement = false;
    }
    
    public Coroutine PlayInteraction(Vector3 resetPosition, Vector3 moveToPosition, float duration, AnimationBool animationBool)
    {
        return StartCoroutine(MoveToPosition(resetPosition, moveToPosition, duration, animationBool));
    }

    public string GetAnimationBool(AnimationBool animationBool)
    {
        string animationBoolString = "";
        switch (animationBool)
        {
            case AnimationBool.drinking:
                animationBoolString = "drinking";
                break; 
            case AnimationBool.beingStroked: 
                animationBoolString = "beingStroked";
                break; 
            case AnimationBool.peeing: 
                animationBoolString = "peeing";
                break; 
        }
        //Debug.Log("animationBoolString: " + animationBoolString);
        return animationBoolString; 
    }

}
