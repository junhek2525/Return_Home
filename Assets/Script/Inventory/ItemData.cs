using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName;
    [TextArea] public string description;
    public Sprite icon;
    public bool isStackable = true; // 중첩 가능 여부 (포션 등)
    public int maxStack = 99;       // 최대 중첩 개수
}