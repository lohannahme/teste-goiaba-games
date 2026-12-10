using System;
using UnityEngine;

public class NPCInteraction : Interactable
{
    protected override string interactionText =>  "Interagir";

    public event Action<bool> PlayerEnterInteractionRadius;

    public override void Interact()
    {
        Debug.Log("npc");
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        if (other.GetComponent<PlayerInteractions>())
        {
            PlayerEnterInteractionRadius?.Invoke(true);
        }
    }

    protected override void OnTriggerExit(Collider other)
    {
        base.OnTriggerExit(other);
        if (other.GetComponent<PlayerInteractions>())
        {
            PlayerEnterInteractionRadius?.Invoke(false);
        }
    }
}
