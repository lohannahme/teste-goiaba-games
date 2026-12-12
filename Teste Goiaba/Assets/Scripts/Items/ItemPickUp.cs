using System;
using UnityEngine;

public class ItemPickUp : Interactable
{
    [SerializeField] private ItemData _itemData;

    private PlayerInventory _currentPlayerInventory;
    protected override string interactionText => "Collect";

    public event Action<bool> PlayerEnterCollectRange;

    public void Collect()
    {
        _currentPlayerInventory.CollectItem(_itemData);
        UIManager.Instance.interactUI.HideInteractUI();
        Destroy(gameObject);
    }

    public override void Interact()
    {
        Collect();
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        if (other.TryGetComponent<PlayerInventory>(out PlayerInventory inventoryHold))
        {
            PlayerEnterCollectRange?.Invoke(true);
            _currentPlayerInventory = inventoryHold;
        }
    }

    protected override void OnTriggerExit(Collider other)
    {
        base.OnTriggerExit(other);
        if (other.TryGetComponent<PlayerInventory>(out PlayerInventory inventoryHold))
        {
            PlayerEnterCollectRange?.Invoke(false);
            _currentPlayerInventory = null;
        }
    }
}
