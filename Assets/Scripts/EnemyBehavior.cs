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
    private int _attackDamage; 
    private float _moveSpeed;
    
    private HumanLogic _humanLogic; 
    private SpriteRenderer _spriteRenderer;
    
    private Vector3 _enemyOffsetStroking = new Vector3(5, 0, 0); 
    private bool _targetReached = false;
    private bool _canBeInteractedWith = true;
    
    public Vector3 InteractionPosition { get { return GetComponent<InteractableObject>().InteractionPosition; } }
    public Vector3 ResetPosition { get { return GetComponent<InteractableObject>().ResetPosition; } }
    public int Priority { get { return GetComponent<InteractableObject>().Priority; } }
    public float InteractionDuration { get { return GetComponent<InteractableObject>().InteractionDuration; } }

    public bool CanBeInteractedWith { get { return _canBeInteractedWith; } } 
    
    // Initiates by Spawn from EnemySpawner
    public void InitEnemy(GameObject humanReference, float speed, int damage, float moveSpeedReductor)
    {
        MoveToObject = humanReference; 
        _humanLogic = humanReference.GetComponent<HumanLogic>();
        _moveSpeed = speed;
        _attackDamage = damage;
        _moveSpeedReductor = moveSpeedReductor;
        _canBeInteractedWith = true; 
        _humanLogic.OnHumanAwakening += ReactToAwakeningHuman;
    }

    private void OnDisable()
    {
        _humanLogic.OnHumanAwakening -= ReactToAwakeningHuman;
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

        if(_moveSpeed > _minMoveSpeed)
            _moveSpeed -= _moveSpeedReductor; 
        
        Vector3 targetLocation = new Vector3(MoveToObject.transform.position.x, transform.position.y,
            MoveToObject.transform.position.z);
        if (Vector3.Distance(transform.position, targetLocation) >= 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(MoveToObject.transform.position.x, transform.position.y, MoveToObject.transform.position.z), _moveSpeed * Time.deltaTime);
        }
        else
        {
            TargetReached();
        }

        if (transform.position.x < MoveToObject.transform.position.x)
            _spriteRenderer.flipX = false;
        else
            _spriteRenderer.flipX = true; 
    }
    

    private void TargetReached()
    {
        _canBeInteractedWith = false; 
        _targetReached = true; 
        StartCoroutine(AttackRoutine()); 
    }

    private IEnumerator AttackRoutine()
    {
        GetComponent<SphereCollider>().enabled = false; 
        _animator.SetBool("reachedHuman", true);
        _humanLogic.BeingGhosted(true); 
        _humanLogic.ChangeHealthValue(-_attackDamage);
        yield return new WaitForSeconds(GlobalVariableSettings.Instance.enemyAttackDuration); 
        _humanLogic.BeingGhosted(false); 
        Destroy(gameObject); 
    }

    
    public void Interact(PlayerController playerController)
    {
        if (!_targetReached)
        {
            _canBeInteractedWith = false;
            StartCoroutine(StrokingCat(playerController));
        }
    }

    private void ReactToAwakeningHuman()
    {
        if (!_targetReached)
        {
            _canBeInteractedWith = false; 
            StartCoroutine(IsDisappearing()); 
        }
    }
    
    public IEnumerator IsDisappearing()
    {
        _animator.SetTrigger("disappearing");
        yield return new WaitForSeconds(GlobalVariableSettings.Instance.enemyDisappearingDuration);
        Destroy(gameObject);
    }

    public IEnumerator StrokingCat(PlayerController playerController)
    {
        _isStroking = true;
        GameManager.Instance.strokeByGhost++;
        _animator.SetBool("stroking", true);

        Vector3 targetLocation = new Vector3(playerController.transform.position.x, transform.position.y, playerController.transform.position.z) - _enemyOffsetStroking;
        if (playerController.transform.position.x - transform.position.x < 0)
            _spriteRenderer.flipX = false; 
        
        float transitionTimer = 0;
        while (transitionTimer < GlobalVariableSettings.Instance.animationTransitionDuration)
        {
            float t = transitionTimer / GlobalVariableSettings.Instance.animationTransitionDuration; 
            transitionTimer += Time.deltaTime; 
            transform.position = Vector3.Lerp(transform.position,  targetLocation, t);
            yield return null; 
        }
        
        StartCoroutine(playerController.MoveToPosition(playerController.transform.position, playerController.transform.position , InteractionDuration, PlayerController.AnimationBool.beingStroked));
        
        yield return new WaitForSeconds(InteractionDuration);

        // Play Animation
        _animator.SetTrigger("dying");
        yield return new WaitForSeconds(GlobalVariableSettings.Instance.enemyDyingDuration);
        Destroy(gameObject);
    }
}
