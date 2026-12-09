using UnityEngine;
using DG.Tweening;
public class InteractUI : MonoBehaviour
{
    [SerializeField] private RectTransform _interactRectTransform;
    [SerializeField] private CanvasGroup _canvasGroup;

    [SerializeField] private float _yUpPosition;
    [SerializeField] private float _timeToShow;

    private float _initialYPosition;

    void Start()
    {
        GetYInitialPosition();
    }

    public void ShowInteractUI()
    {
        _interactRectTransform.DOMoveY(_yUpPosition, _timeToShow).SetEase(Ease.OutSine);
        _canvasGroup.DOFade(1,_timeToShow);
    }

    public void HideInteractUI()
    {
        _interactRectTransform.DOMoveY(_initialYPosition, _timeToShow).SetEase(Ease.OutSine);
        _canvasGroup.DOFade(0, _timeToShow);
    }

    private void GetYInitialPosition()
    {
        _initialYPosition = _interactRectTransform.position.y;
    }
}
