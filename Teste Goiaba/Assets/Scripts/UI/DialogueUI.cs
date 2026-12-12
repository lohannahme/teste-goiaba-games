using DG.Tweening;
using TMPro;
using UnityEngine;
using static UnityEditor.Rendering.MaterialUpgrader;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private GameObject _dialoguePanel;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _dialogueText;

    private float _initialYPanelPosition;

    private void Start()
    {
        GetYInitialPosition();
    }

    public void ShowDialogue(string npcName)
    {
        _dialoguePanel.SetActive(true);

        _nameText.text = npcName;
    }

    public void UpdateDialogue(string text)
    {
        _dialogueText.text = text;
    }

    public void HideDialogue()
    {
        _dialoguePanel.SetActive(false);
    }

    private void GetYInitialPosition()
    {
        _initialYPanelPosition = _dialoguePanel.GetComponent<RectTransform>().position.y;
    }
}
