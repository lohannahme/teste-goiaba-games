using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandling : MonoBehaviour
{
    private PlayerInput _playerInput;
    private InputAction _moveAction;
    private InputAction _interactAction;

    private bool _isMoving;

    public event Action<Vector2> PlayerMove;
    public event Action PlayerInteract;
    void Start()
    {
        GetComponents();
        AddButtonListeners();
    }

    // Update is called once per frame
    void Update()
    {
        VerifyMovement();
    }

    private void GetComponents()
    {
        _playerInput = GetComponent<PlayerInput>();
        _moveAction = _playerInput.actions.FindAction("Move");
        _interactAction = _playerInput.actions.FindAction("Interact");
    }

    private void AddButtonListeners()
    {
        _moveAction.performed += OnMovePerformed;
        _moveAction.canceled += OnMoveCanceled;
        _interactAction.performed += OnInteractPerformed;
    }

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        _isMoving = true;
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        PlayerMove?.Invoke(Vector2.zero);
        _isMoving = false;
    }

    private void OnInteractPerformed(InputAction.CallbackContext ctx)
    {
        PlayerInteract?.Invoke();
    }

    private void VerifyMovement()
    {
        if (_isMoving)
        {
            PlayerMove?.Invoke(_moveAction.ReadValue<Vector2>());
        }
    }

    private void OnDestroy()
    {
        _moveAction.performed -= OnMovePerformed;
        _moveAction.canceled -= OnMoveCanceled;
        _interactAction.performed -= OnInteractPerformed;
    }
}
