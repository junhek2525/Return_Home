using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class InventorySlotUI : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI 연결")]
    public Image iconImage;
    public TextMeshProUGUI amountText;

    private Inventory inventory;
    private int slotIndex;
    private InventorySlot currentSlot;

    [Header("새 아이템 강조 효과")]
    public Image highlightBorder; // 슬롯 테두리용 Image (없으면 생략 가능)
    private ItemData previousItem;

    public void Setup(Inventory inv, int index)
    {
        inventory = inv;
        slotIndex = index;
    }

    public void UpdateUI(InventorySlot slot)
    {
        currentSlot = slot;

        if (slot.item != null)
        {
            // 이전에 비어있었거나 다른 아이템이 들어왔을 때 강조 효과 켜기
            if (previousItem != slot.item && highlightBorder != null)
            {
                highlightBorder.enabled = true;
            }

            iconImage.sprite = slot.item.icon;
            iconImage.enabled = true;
            amountText.text = slot.amount > 1 ? slot.amount.ToString() : "";
        }
        else
        {
            if (highlightBorder != null) highlightBorder.enabled = false;
            iconImage.sprite = null;
            iconImage.enabled = false;
            amountText.text = "";
        }

        previousItem = slot.item;
    }

    // --- 마우스 호버(툴팁) 이벤트 ---

    // 슬롯 클릭 시 상세 정보 창 표시
    public void OnPointerClick(PointerEventData eventData)
    {
        // 드래그 중이 아닐 때 좌클릭한 경우만 처리
        if (eventData.dragging) return;

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (currentSlot != null && currentSlot.item != null)
            {
                ItemDetailPanelUI.Instance?.ShowItemDetail(slotIndex);
            }
            else
            {
                // 빈 슬롯을 클릭하면 상세 창 내용 숨기기
                ItemDetailPanelUI.Instance?.ClearDetail();
            }
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        // 드래그 중이 아니고, 슬롯에 아이템이 있을 때만 툴팁 표시
        if (DragSlotUI.Instance != null && DragSlotUI.Instance.draggingSlotIndex != -1)
            return;

        if (currentSlot != null && currentSlot.item != null)
        {
            ItemTooltipUI.Instance.Show(currentSlot.item);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ItemTooltipUI.Instance.Hide();
    }

    // --- 드래그 앤 드롭 이벤트 ---

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (currentSlot == null || currentSlot.item == null) return;

        // 드래그를 시작하면 툴팁 숨기기
        ItemTooltipUI.Instance.Hide();

        DragSlotUI.Instance.Show(currentSlot.item.icon, slotIndex);
        DragSlotUI.Instance.UpdatePosition(eventData.position);
        iconImage.color = new Color(1f, 1f, 1f, 0.4f);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (DragSlotUI.Instance.draggingSlotIndex == -1) return;
        DragSlotUI.Instance.UpdatePosition(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        DragSlotUI.Instance.Hide();
        iconImage.color = Color.white;
    }

    public void OnDrop(PointerEventData eventData)
    {
        int fromIndex = DragSlotUI.Instance.draggingSlotIndex;
        if (fromIndex != -1 && fromIndex != slotIndex)
        {
            inventory.SwapOrMergeSlots(fromIndex, slotIndex);

            // 드롭 완료 후 현재 마우스가 올라가 있는 슬롯의 아이템 툴팁 즉시 표시
            if (currentSlot != null && currentSlot.item != null)
            {
                ItemTooltipUI.Instance.Show(currentSlot.item);
            }
        }
    }

   
}