using DG.Tweening;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image _itemIcon;
    [SerializeField] private RectTransform _slotRectTransform;

    private ItemData _currentItem = null;

    private float _initialYPosition;
    private float _yUpPosition = 55;
    private float _timeToSelect = .5f;
    private float _offset = 35.8f;

    public ItemData CurrentItem { get => _currentItem; set => _currentItem = value; }

    private void Start()
    {
        GetComponents();
    }

    public void Setup(ItemData item)
    {
        bool hasItem = item != null;

        _itemIcon.enabled = hasItem;

        if (hasItem)
        {
            _itemIcon.sprite = item.icon;
        }
        CurrentItem = item;
    }

    public bool IsEmpty()
    {
        return CurrentItem == null;
    }

    public void SelectInventorySlot()
    {
        _slotRectTransform.DOMoveY(_yUpPosition, _timeToSelect).SetEase(Ease.OutSine);
    }

    public void UnselectInventorySlot()
    {
        _slotRectTransform.DOMoveY(_initialYPosition, _timeToSelect).SetEase(Ease.OutSine);
    }

    private void GetComponents()
    {
        _slotRectTransform = GetComponent<RectTransform>();
        _initialYPosition = _slotRectTransform.position.y + _offset;
    }
}
