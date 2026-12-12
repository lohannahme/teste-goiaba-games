using NUnit.Framework.Interfaces;
using System;
using UnityEngine;

public class NPCInteraction : Interactable
{
    [Header("Dialogue")]
    [SerializeField] private DialogueManager _dialogueManager;
    [SerializeField] private DialogueData _dialogueData;

    //[Header("Quest")]
    //[SerializeField] private QuestData questData;

    protected override string interactionText =>  "Interact";

    public event Action<bool> PlayerEnterInteractionRadius;

    public override void Interact()
    {
        _dialogueManager.StartDialogue(_dialogueData);
        PlayerEnterInteractionRadius?.Invoke(false);
        UIManager.Instance.interactUI.HideInteractUI();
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
