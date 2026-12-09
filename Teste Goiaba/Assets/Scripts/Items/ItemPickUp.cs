using System;
using UnityEngine;

public class ItemPickUp : MonoBehaviour
{
    [SerializeField] private ItemData itemData;
    public ItemData ItemData { get => itemData; set => itemData = value; }

    public event Action<bool> PlayerEnterCollectRange;


    public void Collect()
    {
        UIManager.Instance.interactUI.HideInteractUI();
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerInventory>(out PlayerInventory inventoryHold))
        {
            PlayerEnterCollectRange?.Invoke(true);
            inventoryHold.CurrentItemInRange = this;
            UIManager.Instance.interactUI.ShowInteractUI();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerInventory>(out PlayerInventory inventoryHold))
        {
            PlayerEnterCollectRange?.Invoke(false);
            inventoryHold.CurrentItemInRange = null;
            UIManager.Instance.interactUI.HideInteractUI();
        }
    }
}
