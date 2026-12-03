using System;
using System.Collections;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour, IInteractable
{
    public GameObject MoveToObject;
    [SerializeField] private float _minMoveSpeed = 3; 
    
    [NonSerialized] public Animator _animator;
    [NonSerialized] public bool _isStroking = false;
    
    private float _moveSpeedReductor = 0.1f;
    private int _currentAttackDamage; 
    private float _currentMoveSpeed;

    private float _baseSpeed; 
    
    private HumanLogic _humanLogic; 
    private SpriteRenderer _spriteRenderer;
    
    private Vector3 _enemyOffsetStroking = new Vector3(5, 0, 0); 
    private bool _targetReached = false;
    private bool _canBeInteractedWith = true;
    private EnemySpawner _enemySpawner;
    
    public Vector3 InteractionPosition { get { return GetComponent<InteractableObject>().InteractionPosition; } }
    public Vector3 ResetPosition { get { return GetComponent<InteractableObject>().ResetPosition; } }
    public int Priority { get { return GetComponent<InteractableObject>().Priority; } }
    public float InteractionDuration { get { return GetComponent<InteractableObject>().InteractionDuration; } }

    public bool CanBeInteractedWith { get { return _canBeInteractedWith; }
    } 
    
    // Initiates by Spawn from EnemySpawner
    public void InitEnemy(EnemySpawner enemySpawner, GameObject humanReference, float speed, int damage, float moveSpeedReductor)
    {
        _enemySpawner = enemySpawner;
        MoveToObject = humanReference; 
        _humanLogic = humanReference.GetComponent<HumanLogic>();
        _baseSpeed = speed;
        _currentMoveSpeed = _baseSpeed;
        _currentAttackDamage = damage;
        _moveSpeedReductor = moveSpeedReductor;
        _canBeInteractedWith = GetComponent<InteractableObject>().CanBeInteractedWith(true);
        _humanLogic.OnHumanToiletWalk += ReactToToiletWalkHuman;
    }

    private void OnDisable()
    {
        _humanLogic.OnHumanToiletWalk -= ReactToToiletWalkHuman;
    }

    private void Awake()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (_targetReached || _isStroking)
            return;

        if(_currentMoveSpeed > _minMoveSpeed)
            _currentMoveSpeed -= _moveSpeedReductor * Time.deltaTime; 
        
        if(GameManager.Instance._gameState == GameState.Daypause)
            _animator.SetTrigger("dying");
        
        Vector3 targetLocation = new Vector3(MoveToObject.transform.position.x, transform.position.y,
            MoveToObject.transform.position.z);
        if (Vector3.Distance(transform.position, targetLocation) >= 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(MoveToObject.transform.position.x, transform.position.y, MoveToObject.transform.position.z), _currentMoveSpeed * Time.deltaTime);
        }
        else
        {
            TargetReached();
        }

        if (!_isStroking)
        {
            if (transform.position.x < MoveToObject.transform.position.x)
                _spriteRenderer.flipX = false;
            else
                _spriteRenderer.flipX = true; 
        }
    }

    private void ChangeAlpha(float alpha)
    {
        Color color = _spriteRenderer.color;
        color.a = alpha;
        _spriteRenderer.color = color; 

    }
    
    public void GetInvisible()
    {
        _currentMoveSpeed = GlobalVariableSettings.Instance.enemyReducedSpeed;
        if (_spriteRenderer != null)
            ChangeAlpha(0.3f); 
    }
    
    public void GetVisible()
    {
        _currentMoveSpeed = _baseSpeed; 
        if(_spriteRenderer != null)
            ChangeAlpha(1); 
    }

    private void TargetReached()
    {
        _canBeInteractedWith = GetComponent<InteractableObject>().CanBeInteractedWith(false); 
        _targetReached = true; 
        StartCoroutine(AttackRoutine()); 
    }

    private IEnumerator AttackRoutine()
    {
        GetComponent<SphereCollider>().enabled = false; 
        _animator.SetBool("reachedHuman", true);
        _humanLogic.BeingGhosted(true); 
        yield return new WaitForSeconds(GlobalVariableSettings.Instance.enemyAttackDuration); 
        _humanLogic.ChangeHealthValue(-_currentAttackDamage);
        _humanLogic.BeingGhosted(false); 
        _animator.SetTrigger("dying");
    }

    
    public void Interact(PlayerController playerController)
    {
        if (!_targetReached && !_isStroking && _canBeInteractedWith)
        {
            _canBeInteractedWith = GetComponent<InteractableObject>().CanBeInteractedWith(false);
            StartCoroutine(StrokingCat(playerController));
        }
    }

    private void ReactToToiletWalkHuman()
    {
        if (!_targetReached)
        {
            GetInvisible();
        }
    }
    
    public void IsDisappearing()
    {
        _animator.SetTrigger("disappearing");
    }

    public IEnumerator StrokingCat(PlayerController playerController)
    {
        _isStroking = true;
        GameManager.Instance.strokeByGhost++;
        _animator.SetBool("stroking", true);

        Vector3 targetLocation = new Vector3(playerController.transform.position.x, transform.position.y, playerController.transform.position.z) - _enemyOffsetStroking;
        if (playerController.transform.position.x - transform.position.x < 0)
            _spriteRenderer.flipX = false;
        else
            _spriteRenderer.flipX = true; 
        
        float transitionTimer = 0;
        Vector3 startPosition = transform.position; 
        while (transitionTimer < GlobalVariableSettings.Instance.animationTransitionDuration)
        {
            transitionTimer += Time.deltaTime; 
            float t = transitionTimer / GlobalVariableSettings.Instance.animationTransitionDuration; 
            transform.position = Vector3.Lerp(startPosition, targetLocation, t);
            yield return null; 
        }
        transform.position = targetLocation; 
        
        float currentStrokingDuration = 0;
        if (playerController.zoomieActivated == true)
            currentStrokingDuration = GlobalVariableSettings.Instance.enemyQuicklyStrokingDuration;
        else
            currentStrokingDuration = GlobalVariableSettings.Instance.enemyStrokingDuration; 
        
        yield return playerController.PlayInteraction(playerController.transform.position, playerController.transform.position, currentStrokingDuration, PlayerController.AnimationBool.beingStroked);
        
        // Play Animation
        _animator.SetTrigger("dying");
    }

    public void Destroying()
    {
        if(this != null)
            Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (_targetReached && _humanLogic != null)
            _humanLogic.BeingGhosted(false); 
        
        if(_enemySpawner != null)
            _enemySpawner.RemoveFromList(this); 
    }
}
