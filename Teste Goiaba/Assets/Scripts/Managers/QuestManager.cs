using UnityEngine;

public class QuestManager : MonoBehaviour
{
    [SerializeField] private PlayerInventory _playerInventory;

    private QuestData _currentQuest;

    public QuestStatus CurrentStatus { get; private set; }
    public void StartQuest(QuestData quest)
    {
        if (CurrentStatus != QuestStatus.NotStarted)
            return;

        _currentQuest = quest;
        CurrentStatus = QuestStatus.InProgress;
    }
    public bool TryCompleteQuest()
    {
        if (CurrentStatus != QuestStatus.InProgress)
        {
            return false;
        }


        if(_playerInventory.CurrentSelectedItem != _currentQuest.RequiredItem)
        {
            return false;
        }

        _playerInventory.RemoveItem(_currentQuest.RequiredItem);

        CurrentStatus = QuestStatus.Completed;

        Debug.Log("Quest concluída!");

        return true;
    }

}

public enum QuestStatus
{
    NotStarted,
    InProgress,
    Completed
}

