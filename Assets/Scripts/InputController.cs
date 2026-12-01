using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InputController : MonoBehaviour
{
    private PlayerInput _playerInput;
    public Vector2 _movementInputVector {get; private set;}
    public InputAction _interactAction;
    public InputAction _zoomieAction;
    public InputAction _openMenuAction;
    public bool _interact; 
    public bool _menuOpen; 
    public bool _zoomieActive; 
    
    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>(); 
        _interactAction = _playerInput.actions["Interact"];
        _openMenuAction = _playerInput.actions["Menu"];
        _zoomieAction = _playerInput.actions["Ability"];
    }

    private void OnMove(InputValue inputValue)
    {
        _movementInputVector = inputValue.Get<Vector2>(); 
    }

    private void Update()
    {
        _interact = _interactAction.WasPressedThisFrame();
        _menuOpen = _openMenuAction.WasPressedThisFrame();
        _zoomieActive = _zoomieAction.WasPressedThisFrame();
    }
}
