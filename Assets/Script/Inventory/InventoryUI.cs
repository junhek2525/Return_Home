using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Header("데이터 및 프리팹 연결")]
    public Inventory targetInventory;
    public GameObject inventoryPanel;   // 껐다 켤 인벤토리 창 오브젝트
    public Transform slotsParent;       // Grid Layout Group이 붙은 SlotsGrid
    public InventorySlotUI slotPrefab;  // 슬롯 UI 프리팹

    [Header("단축키 설정")]
    public KeyCode toggleKey = KeyCode.I;

    private List<InventorySlotUI> slotUIs = new List<InventorySlotUI>();

    private void Start()
    {
        // 슬롯 UI 초기 생성
        for (int i = 0; i < targetInventory.maxSlots; i++)
        {
            InventorySlotUI ui = Instantiate(slotPrefab, slotsParent);
            ui.Setup(targetInventory, i);
            slotUIs.Add(ui);
        }

        // 인벤토리 데이터 변경 이벤트 구독
        targetInventory.OnInventoryChanged += RefreshUI;
        RefreshUI();

        // 시작 시 인벤토리 창 닫아두기
        inventoryPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        bool isActive = !inventoryPanel.activeSelf;
        inventoryPanel.SetActive(isActive);

        // 창을 닫을 때 열려있는 툴팁 및 드래그 아이콘 숨김 처리
        if (!isActive)
        {
            if (ItemTooltipUI.Instance != null)
                ItemTooltipUI.Instance.Hide();

            if (DragSlotUI.Instance != null)
                DragSlotUI.Instance.Hide();
        }
    }

    private void RefreshUI()
    {
        for (int i = 0; i < slotUIs.Count; i++)
        {
            slotUIs[i].UpdateUI(targetInventory.slots[i]);
        }
    }

    private void OnDestroy()
    {
        if (targetInventory != null)
            targetInventory.OnInventoryChanged -= RefreshUI;
    }
}