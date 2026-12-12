using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueData", menuName = "Game/Dialogue")]
public class DialogueData : ScriptableObject
{
    public string NPCName;

    public List<DialogueLine> DialogueLines;
}
