using UnityEngine;

public class PlayerInteractions : MonoBehaviour
{
    private PlayerInputHandling _playerInputHandling;
    private Interactable _currentInteractableInRange;

    public Interactable CurrentInteractableInRange { get => _currentInteractableInRange; set => _currentInteractableInRange = value; }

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
        _playerInputHandling = GetComponent<PlayerInputHandling>();
    }

    private void Interact()
    {
        _currentInteractableInRange.Interact();
    }

    private void SubscribeEvents()
    {
        _playerInputHandling.PlayerInteract += Interact;
    }

    private void UnsubscribeEvents()
    {
        _playerInputHandling.PlayerInteract -= Interact;
    }

}
