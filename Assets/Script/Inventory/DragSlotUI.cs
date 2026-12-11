using UnityEngine;
using UnityEngine.UI;

public class DragSlotUI : MonoBehaviour
{
    public static DragSlotUI Instance;

    public Image dragIcon;
    [HideInInspector] public int draggingSlotIndex = -1;

    private void Awake()
    {
        Instance = this;
        dragIcon.raycastTarget = false; // 마우스 레이캐스트가 아래 슬롯을 감지할 수 있도록 반드시 비활성화
        Hide();
    }

    public void Show(Sprite icon, int slotIndex)
    {
        draggingSlotIndex = slotIndex;
        dragIcon.sprite = icon;
        dragIcon.enabled = true;
    }

    public void UpdatePosition(Vector2 position)
    {
        transform.position = position;
    }

    public void Hide()
    {
        draggingSlotIndex = -1;
        dragIcon.enabled = false;
    }
}