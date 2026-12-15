using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class ButtonSelection : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [SerializeField] private GameObject _selectedImage;
    [SerializeField] private float _distanceSelected;
    [SerializeField] private float _speedSelect;

    private Tween _loopTween;
    private float _initialSelectedPosX;
    public void OnDeselect(BaseEventData eventData)
    {
        _loopTween?.Kill();

        _selectedImage.GetComponent<RectTransform>().anchoredPosition = new Vector2(_initialSelectedPosX, _selectedImage.GetComponent<RectTransform>().anchoredPosition.y);

        _selectedImage?.SetActive(false);
    }

    public void OnSelect(BaseEventData eventData)
    {

        _selectedImage?.SetActive(true);

        _loopTween?.Kill();

        _selectedImage.GetComponent<RectTransform>().anchoredPosition = new Vector2(_initialSelectedPosX, _selectedImage.GetComponent<RectTransform>().anchoredPosition.y);

        _loopTween = _selectedImage.GetComponent<RectTransform>().DOAnchorPosX(_initialSelectedPosX + _distanceSelected, _speedSelect).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    void Start()
    {
        GetXSelectedInitialPosition();
    }


    private void GetXSelectedInitialPosition()
    {
        _initialSelectedPosX = _selectedImage.GetComponent<RectTransform>().anchoredPosition.x;
    }
}
