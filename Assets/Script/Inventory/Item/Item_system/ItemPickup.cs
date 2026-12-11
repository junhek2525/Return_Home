using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public ItemData itemData;
    public int amount = 1;

    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.TryGetComponent<Inventory>(out Inventory inventory))
        {
            if (inventory.AddItem(itemData, amount))
            {
                Destroy(gameObject); // 인벤토리에 들어갔으면 필드 오브젝트 삭제
            }
        }
    }
}