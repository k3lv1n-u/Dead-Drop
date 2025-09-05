using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventorySlotUI : MonoBehaviour
    //IPointerEnterHandler,
    //IPointerExitHandler,
    //IPointerClickHandler,
    //IBeginDragHandler,
    //IDragHandler,
    //IEndDragHandler
{
    [Header("UI References")]
    [SerializeField] private Image _itemIcon;
    [SerializeField] private Text _amountText;
    [SerializeField] private Image _background;
    [SerializeField] private Image _dragImage;
    [SerializeField] private Button _useButton;

    [Header("Colors")]
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private Color _highlightedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
    [SerializeField] private Color _emptyColor = new Color(0.5f, 0.5f, 0.5f, 0.2f);
    [SerializeField]
    private InventorySlot _slot;
    private int _slotIndex;
    private Transform _originalParent;

    public InventorySlot Slot => _slot;
    public int SlotIndex => _slotIndex;
    private bool _isUsableItem;
    public void Initialize(InventorySlot slot, int index)
    {
        _slot = slot;
        _slotIndex = index;
        UpdateUI(slot);

        // Set up drag image (should be a child GameObject)
        //_dragImage.gameObject.SetActive(false);
        //_dragImage.raycastTarget = false; // Important for drag detection
        _useButton.GetComponent<Button>().onClick.AddListener(OnUseClicked);
    }

    public void UpdateUI(InventorySlot slot)
    {
        if (_slot.Item != null)
        {
            _itemIcon.sprite = _slot.Item.icon;
            _itemIcon.color = Color.white;
            _amountText.text = _slot.Amount > 1 ? _slot.Amount.ToString() : "";

            // Show/hide use button based on item type
            _isUsableItem = _slot.Item.isUsable;
            
            _useButton.gameObject.SetActive(_isUsableItem);
        }
        else
        {
            ClearSlot();
        }
    }

    private void ClearSlot()
    {
        _itemIcon.sprite = null;
        _itemIcon.color = Color.clear;
        _amountText.text = "";
        //_background.color = _emptyColor;
    }
    public void OnUseClicked()
    {
        if (_slot.Item != null && _slot.Item.isUsable)
        {
            // Only assign if not already in action bar
            if (!UsableItemSystem.Instance.IsItemInActionBar(_slot.Item))
            {
                UsableItemSystem.Instance.OnUseItemFromInventory(_slot.Item, _slotIndex);
            }
            else
            {
                Debug.Log("Item is already in action bar!");
            }
        }
    }
    //#region Pointer Events
    //public void OnPointerEnter(PointerEventData eventData)
    //{
    //    if (_slot.Item != null)
    //    {
    //        _background.color = _highlightedColor;
    //        UIManager.Instance.ShowTooltip(
    //            transform.position,
    //            $"{_slot.Item.displayName}\n{_slot.Item.description}"
    //        );
    //    }
    //}

    //public void OnPointerExit(PointerEventData eventData)
    //{ 
    //    _background.color = _slot.Item != null ? _normalColor : _emptyColor;
    //    UIManager.Instance.HideTooltip();
    //}

    //public void OnPointerClick(PointerEventData eventData)
    //{
    //    if (_slot.Item == null) return;

    //    if (eventData.button == PointerEventData.InputButton.Right)
    //    {
    //        UIManager.Instance.ShowContextMenu(
    //            eventData.position,
    //            _slot.Item
    //        );
    //    }
    //}
    //#endregion

    //#region Drag & Drop
    //public void OnBeginDrag(PointerEventData eventData)
    //{
    //    if (_slot.Item == null) return;

    //    // Set up drag visual
    //    _dragImage.sprite = _slot.Item.icon;
    //    _dragImage.gameObject.SetActive(true);
    //    _dragImage.rectTransform.position = eventData.position;

    //    // Move to top of hierarchy while dragging
    //    _originalParent = transform.parent;
    //    transform.SetParent(UIManager.Instance.transform);

    //    // Hide original icon during drag
    //    _itemIcon.color = Color.clear;
    //    _amountText.text = "";
    //}

    //public void OnDrag(PointerEventData eventData)
    //{
    //    if (_slot.Item == null) return;
    //    _dragImage.rectTransform.position = eventData.position;
    //}

    //public void OnEndDrag(PointerEventData eventData)
    //{
    //    _dragImage.gameObject.SetActive(false);
    //    transform.SetParent(_originalParent);
    //    transform.SetSiblingIndex(_slotIndex); // Return to original position

    //    // Restore original icon
    //    if (_slot.Item != null)
    //    {
    //        _itemIcon.color = Color.white;
    //        _amountText.text = _slot.Amount > 1 ? _slot.Amount.ToString() : "";
    //    }

    //    // Check if dropped on another slot
    //    foreach (var hovered in eventData.hovered)
    //    {
    //        var otherSlotUI = hovered.GetComponent<InventorySlotUI>();
    //        if (otherSlotUI != null && otherSlotUI != this)
    //        {
    //            // Swap items between slots
    //            //InventoryManager.Instance.SwapSlots(_slotIndex, otherSlotUI.SlotIndex);
    //            return;
    //        }
    //    }

    //    // Check if dropped outside inventory to drop item
    //    if (!RectTransformUtility.RectangleContainsScreenPoint(
    //        GetComponentInParent<InventoryUI>().GetComponent<RectTransform>(),
    //        eventData.position))
    //    {
    //        // Confirm before dropping
    //        //UIManager.Instance.ShowDialog(
    //        //    $"Drop {_slot.Amount} {_slot.Item.displayName}(s)?",
    //        //    () => InventoryManager.Instance.DropItem(_slotIndex)
    //        //);
    //    }
    //}
    //#endregion
}