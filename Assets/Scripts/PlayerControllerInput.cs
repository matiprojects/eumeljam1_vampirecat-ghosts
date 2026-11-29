using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerControllerInput : MonoBehaviour
{
    private PlayerInput _playerInput;
    public Vector2 _movementInputVector {get; private set;}
    public InputAction _interactAction;
    public bool _interact; 
    
    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>(); 
        _interactAction = _playerInput.actions["Interact"]; 
    }

    private void OnMove(InputValue inputValue)
    {
        _movementInputVector = inputValue.Get<Vector2>(); 
    }

    private void Update()
    {
        _interact = _interactAction.IsPressed(); 
    }
}
