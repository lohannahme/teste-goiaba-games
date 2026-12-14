using UnityEngine;

[CreateAssetMenu(fileName = "Quest", menuName = "Game/Quests")]
public class QuestData : ScriptableObject
{
    public string QuestID;

    public ItemData RequiredItem;
}
