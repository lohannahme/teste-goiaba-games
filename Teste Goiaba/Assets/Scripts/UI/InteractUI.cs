using UnityEngine;
using DG.Tweening;
using TMPro;

public class InteractUI : MonoBehaviour
{
    [SerializeField] private RectTransform _interactRectTransform;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TMP_Text _interactText;

    [SerializeField] private float _yUpPosition;
    [SerializeField] private float _timeToShow;

    private float _initialYPosition;

    void Start()
    {
        GetYInitialPosition();
    }

    public void ShowInteractUI(string textToShow)
    {
        _interactText.text = textToShow;
        _interactRectTransform.DOAnchorPosY(_yUpPosition, _timeToShow).SetEase(Ease.OutSine);
        _canvasGroup.DOFade(1,_timeToShow);

    }

    public void HideInteractUI()
    {
        _interactRectTransform.DOAnchorPosY(_initialYPosition, _timeToShow).SetEase(Ease.OutSine);
        _canvasGroup.DOFade(0, _timeToShow);
    }

    private void GetYInitialPosition()
    {
        _initialYPosition = _interactRectTransform.position.y;
    }
}
