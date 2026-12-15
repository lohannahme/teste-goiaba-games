using UnityEngine;
using System;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _speed;

    private CharacterController _characterController;
    private PlayerInputHandling _playerInputHandling;

    private bool _canMove = true;

    public static Action<Vector2> OnMovePlayer;

    void Awake()
    {
        GetComponents();
    }

    private void OnEnable()
    {
        SubscribeEvents();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void GetComponents()
    {
        _characterController = GetComponent<CharacterController>();
        _playerInputHandling = GetComponent<PlayerInputHandling>();
    }

    private void SubscribeEvents()
    {
        _playerInputHandling.PlayerMove += MovePlayer;
    }

    private void UnsubscribeEvents()
    {
        _playerInputHandling.PlayerMove -= MovePlayer;
    }

    private void MovePlayer(Vector2 direction)
    {
        if (_canMove)
        {
            Vector3 move = new Vector3(direction.x, 0, direction.y);
            _characterController.Move(move * Time.deltaTime * _speed);
            OnMovePlayer?.Invoke(new Vector2(direction.x, direction.y));
        }
    }
}
