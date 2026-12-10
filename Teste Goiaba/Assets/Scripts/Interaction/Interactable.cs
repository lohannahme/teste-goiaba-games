using UnityEngine;

public abstract  class Interactable : MonoBehaviour
{
    protected abstract string interactionText { get; }

    public abstract void Interact();

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerInteractions>(out PlayerInteractions playerInteractions))
        {
            UIManager.Instance.interactUI.ShowInteractUI(interactionText);
            playerInteractions.CurrentInteractableInRange = this;
        }
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<PlayerInteractions>(out PlayerInteractions playerInteractions))
        {
            UIManager.Instance.interactUI.HideInteractUI();
            playerInteractions.CurrentInteractableInRange = null;
        }
    }

}
