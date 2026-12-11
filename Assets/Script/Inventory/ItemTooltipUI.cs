using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemTooltipUI : MonoBehaviour
{
    public static ItemTooltipUI Instance;

    [Header("UI 연결")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI descriptionText;
    public Image itemIconImage; // 선택 사항 (아이콘도 같이 보여줄 경우)

    [Header("위치 오프셋")]
    public Vector2 offset = new Vector2(15f, -15f);

    private RectTransform rectTransform;

    private void Awake()
    {
        Instance = this;
        rectTransform = tooltipPanel.GetComponent<RectTransform>();

        // 툴팁이 마우스 레이캐스트를 가로채서 깜빡이는 현상(Flickering) 방지
        CanvasGroup canvasGroup = tooltipPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = tooltipPanel.AddComponent<CanvasGroup>();
        canvasGroup.blocksRaycasts = false;

        Hide();
    }

    private void Update()
    {
        if (tooltipPanel.activeSelf)
        {
            UpdatePosition();
        }
    }

    public void Show(ItemData item)
    {
        if (item == null) return;

        itemNameText.text = item.itemName;
        descriptionText.text = item.description;

        if (itemIconImage != null)
        {
            itemIconImage.sprite = item.icon;
            itemIconImage.enabled = item.icon != null;
        }

        tooltipPanel.SetActive(true);
        UpdatePosition();
    }

    public void Hide()
    {
        tooltipPanel.SetActive(false);
    }

    private void UpdatePosition()
    {
        Vector2 mousePos = Input.mousePosition;

        // 화면 경계(우측/하단)를 벗어나면 피벗을 반전시켜 화면 안쪽으로 표시
        float pivotX = (mousePos.x + rectTransform.rect.width + Mathf.Abs(offset.x) > Screen.width) ? 1f : 0f;
        float pivotY = (mousePos.y - rectTransform.rect.height - Mathf.Abs(offset.y) < 0f) ? 0f : 1f;

        rectTransform.pivot = new Vector2(pivotX, pivotY);

        Vector2 finalOffset = new Vector2(
            pivotX == 0f ? offset.x : -offset.x,
            pivotY == 1f ? offset.y : -offset.y
        );

        tooltipPanel.transform.position = mousePos + finalOffset;
    }
}