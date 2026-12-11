using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemDetailPanelUI : MonoBehaviour
{
    public static ItemDetailPanelUI Instance;

    [Header("인벤토리 연결")]
    public Inventory targetInventory;

    [Header("상세 정보 UI 연결")]
    public GameObject detailContent;       // 아이템이 선택되었을 때만 켤 내부 부모 오브젝트
    public Image itemIconImage;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI descriptionText;

    [Header("버튼 연결")]
    public Button useButton;
    public Button dropButton;

    private int selectedSlotIndex = -1;

    private void Awake()
    {
        Instance = this;

        // 버튼 클릭 이벤트 연결
        useButton.onClick.AddListener(OnClickUseButton);
        dropButton.onClick.AddListener(OnClickDropButton);

        ClearDetail();
    }

    private void Start()
    {
        // 인벤토리 내용(수량 감소, 이동 등)이 바뀌면 상세 창도 최신 상태로 갱신
        if (targetInventory != null)
            targetInventory.OnInventoryChanged += RefreshSelectedSlot;
    }

    private void OnDestroy()
    {
        if (targetInventory != null)
            targetInventory.OnInventoryChanged -= RefreshSelectedSlot;
    }

    // 슬롯을 클릭했을 때 호출
    public void ShowItemDetail(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= targetInventory.slots.Count) return;

        InventorySlot slot = targetInventory.slots[slotIndex];
        if (slot.item == null)
        {
            ClearDetail();
            return;
        }

        selectedSlotIndex = slotIndex;
        detailContent.SetActive(true);

        itemIconImage.sprite = slot.item.icon;
        itemNameText.text = $"{slot.item.itemName} (보유: {slot.amount}개)";
        descriptionText.text = slot.item.description;
    }

    // 선택 초기화 (빈 슬롯 클릭 시, 아이템이 모두 소진되었을 때, 창을 닫을 때)
    public void ClearDetail()
    {
        selectedSlotIndex = -1;
        detailContent.SetActive(false);
    }

    private void RefreshSelectedSlot()
    {
        if (selectedSlotIndex == -1) return;

        InventorySlot slot = targetInventory.slots[selectedSlotIndex];
        if (slot.item == null || slot.amount <= 0)
        {
            ClearDetail();
        }
        else
        {
            ShowItemDetail(selectedSlotIndex);
        }
    }

    // --- 버튼 동작 로직 ---

    private void OnClickUseButton()
    {
        if (selectedSlotIndex == -1) return;

        InventorySlot slot = targetInventory.slots[selectedSlotIndex];
        if (slot.item == null) return;

        // TODO: 추후 ItemData에 Use() 가상 메서드를 만들면 여기서 slot.item.Use() 호출
        Debug.Log($"[{slot.item.itemName}] 아이템을 사용했습니다!");

        // 해당 슬롯에서 1개 차감
        targetInventory.RemoveItemAt(selectedSlotIndex, 1);
    }

    private void OnClickDropButton()
    {
        if (selectedSlotIndex == -1) return;

        InventorySlot slot = targetInventory.slots[selectedSlotIndex];
        if (slot.item == null) return;

        Debug.Log($"[{slot.item.itemName}] 아이템을 버렸습니다.");

        // 해당 슬롯에서 1개 버리기 (전부 버리려면 slot.amount 전달)
        targetInventory.RemoveItemAt(selectedSlotIndex, 1);
    }
}