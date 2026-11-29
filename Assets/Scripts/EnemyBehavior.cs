using System;
using System.Collections;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public GameObject moveToObject;
    [SerializeField] private float moveSpeed = 10;
    [SerializeField] private float minMoveSpeed = 3; 
    [SerializeField] private float moveSpeedReductor = 0.1f; 
    [SerializeField] private int attackDamage = 100; 
    
    [NonSerialized] public Animator _animator;
    [NonSerialized] public bool isStroking = false;
    private HumanLogic _humanLogic; 
    
    private SpriteRenderer _spriteRenderer;
    private bool targetReached = false; 
    
    
    private void Awake()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>(); 
        _animator = GetComponentInChildren<Animator>(); 
    }
    
    public void InitEnemy(GameObject humanReference)
    {
        moveToObject = humanReference; 
        _humanLogic = humanReference.GetComponent<HumanLogic>(); 
    }

    void Update()
    {
        if (targetReached || isStroking)
            return;

        if(moveSpeed > minMoveSpeed)
            moveSpeed -= moveSpeedReductor; 
        
        Vector3 targetLocation = new Vector3(moveToObject.transform.position.x, transform.position.y,
            moveToObject.transform.position.z);
        if (Vector3.Distance(transform.position, targetLocation) >= 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(moveToObject.transform.position.x, transform.position.y, moveToObject.transform.position.z), moveSpeed * Time.deltaTime);
        }
        else
        {
            targetReached = true; 
            TargetReached();
        }

        if (transform.position.x < moveToObject.transform.position.x)
            _spriteRenderer.flipX = false;
        else
            _spriteRenderer.flipX = true; 
    }
    

    private void TargetReached()
    {
        StartCoroutine(AttackRoutine()); 
    }

    private IEnumerator AttackRoutine()
    {
        GetComponent<SphereCollider>().enabled = false; 
        _animator.SetBool("reachedHuman", true);
        Attacking();
        yield return new WaitForSeconds(2f); 
        Destroy(gameObject); 
    }

    private void Attacking()
    {
        _humanLogic.ChangeHealthValue(-attackDamage);
    }

}
