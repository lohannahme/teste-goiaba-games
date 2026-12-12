using NUnit.Framework.Interfaces;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private DialogueUI _dialogueUI;
    //[SerializeField] private QuestManager _questManager;

    private DialogueData _currentDialogue;
    //private QuestData _questAfterDialogue;

    private int _currentLineIndex;

    public bool IsDialogueActive { get; private set; }

    //public void StartDialogue(DialogueData dialogue,QuestData quest = null)
    public void StartDialogue(DialogueData dialogue)
    {
        if (IsDialogueActive || dialogue == null)
            return;

        if (dialogue.DialogueLines.Count == 0)
            return;

        _currentDialogue = dialogue;
        //questAfterDialogue = quest;
        _currentLineIndex = 0;

        IsDialogueActive = true;

        _dialogueUI.ShowDialogue(dialogue.NPCName);

        UpdateCurrentLine();
    }

    public void NextLine()
    {
        if (!IsDialogueActive)
            return;

        _currentLineIndex++;

        if (_currentLineIndex >= _currentDialogue.DialogueLines.Count)
        {
            EndDialogue();
            return;
        }

        UpdateCurrentLine();
    }

    private void UpdateCurrentLine()
    {
        string text = _currentDialogue.DialogueLines[_currentLineIndex].text;

        _dialogueUI.UpdateDialogue(text);
    }

    private void EndDialogue()
    {
        _dialogueUI.HideDialogue();

        IsDialogueActive = false;

        //if (questAfterDialogue != null)
        //    questManager.StartQuest(questAfterDialogue);

        _currentDialogue = null;
        //questAfterDialogue = null;
    }
}
