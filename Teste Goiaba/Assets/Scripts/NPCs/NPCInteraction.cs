using NUnit.Framework.Interfaces;
using System;
using UnityEngine;

public class NPCInteraction : Interactable
{
    [Header("Managers")]
    [SerializeField] private DialogueManager _dialogueManager;
    [SerializeField] private QuestManager _questManager;

    [Header("Quest")]
    [SerializeField] private QuestData _questData;

    [Header("Dialogues")]
    [SerializeField] private DialogueData _initialDialogue;
    [SerializeField] private DialogueData _inProgressDialogue;
    [SerializeField] private DialogueData _completedDialogue;


    protected override string interactionText =>  "Interact";

    public event Action<bool> PlayerEnterInteractionRadius;

    public override void Interact()
    {
        PlayerEnterInteractionRadius?.Invoke(false);
        UIManager.Instance.interactUI.HideInteractUI();
        switch (_questManager.CurrentStatus)
        {
            case QuestStatus.NotStarted:
                _dialogueManager.StartDialogue(_initialDialogue);
                _questManager.StartQuest(_questData);
                break;

            case QuestStatus.InProgress:

                if (_questManager.TryCompleteQuest())
                {
                    _dialogueManager.StartDialogue(_completedDialogue);
                }
                else
                {
                    _dialogueManager.StartDialogue(_inProgressDialogue);
                }

                break;

            case QuestStatus.Completed:
                _dialogueManager.StartDialogue(_completedDialogue);
                break;
        }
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
