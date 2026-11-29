using System;

using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayerControllerInput _input;
    private PlayerNeeds _playerNeeds; 
    
    [SerializeField] private float movementSpeed; 
    [SerializeField] private float _maxMoveSpeed = 100;
    [SerializeField] private float rotationSpeed;
    
    private Rigidbody _rigidbody;
    private Vector2 velocity;
    private SpriteRenderer _spriteRenderer; 
    private Animator _animator;

    private bool stopMovement = false; 
    private float moveStopTimer = 0; 
    private float moveStopCooldown = 3;
    
    private void Awake()
    {
        _playerNeeds = GetComponent<PlayerNeeds>(); 
        _animator = GetComponent<Animator>();
        _input = GetComponent<PlayerControllerInput>(); 
        _rigidbody =  GetComponent<Rigidbody>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>(); 
    }


    private void FixedUpdate()
    {
        if (stopMovement)
        {
            _rigidbody.linearVelocity = Vector3.zero; 
            // Play Animation
            moveStopTimer += Time.deltaTime;
            if (moveStopTimer >= moveStopCooldown)
            {
                stopMovement = false;
                moveStopTimer = 0; 
            }
            return; 
        }
        
        Vector3 move = new Vector3(_input._movementInputVector.x, 0, _input._movementInputVector.y) * movementSpeed;
        _rigidbody.linearVelocity = Vector3.ClampMagnitude(move, _maxMoveSpeed);

        _animator.SetFloat("moveSpeed", move.magnitude);
        
        if (_rigidbody.linearVelocity.x > 0)
            _spriteRenderer.flipX = true;
        else if (_rigidbody.linearVelocity.x < 0)
            _spriteRenderer.flipX = false;
        
        if (_input._interact)
        {
            stopMovement = true; 
            if (_playerNeeds.reachingEnemy)
            {
                StartCoroutine(_playerNeeds.StrokeByEnemy());
                ReachingReset();
            }
            else if (_playerNeeds.reachingHuman)
            {
                StartCoroutine(_playerNeeds.DrinkBlood());
                ReachingReset();
            }
            else if (_playerNeeds.reachingToilet)
            {
                if (_playerNeeds.BladderValue > 0)
                {
                    StartCoroutine(_playerNeeds.GoingOnToilet());
                    ReachingReset();
                }
                else
                    stopMovement = false;
            }
            else
            {
                stopMovement = false; 
            }
        }
    }

    private void ReachingReset()
    {
        _playerNeeds.reachingEnemy = false; 
        _playerNeeds.reachingHuman = false; 
        _playerNeeds.reachingToilet = false;
    }

    public void StopMovement(bool stop)
    {
        stopMovement = stop; 
    }
}
