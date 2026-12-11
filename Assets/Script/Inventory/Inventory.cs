using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Header("인벤토리 설정")]
    public int maxSlots = 20;
    public List<InventorySlot> slots = new List<InventorySlot>();

    // 인벤토리 내용이 변경될 때 UI를 업데이트하기 위한 이벤트
    public event Action OnInventoryChanged;

    private void Awake()
    {
        // 초기 빈 슬롯 생성
        for (int i = 0; i < maxSlots; i++)
        {
            slots.Add(new InventorySlot(null, 0));
        }
    }

    // 아이템 추가 (성공 시 true, 인벤토리가 꽉 찼으면 false 반환)
    public bool AddItem(ItemData itemToAdd, int amount = 1)
    {
        // 1. 중첩 가능한 아이템이라면 기존 슬롯에 먼저 채우기
        if (itemToAdd.isStackable)
        {
            foreach (InventorySlot slot in slots)
            {
                if (slot.item == itemToAdd && slot.amount < itemToAdd.maxStack)
                {
                    int spaceLeft = itemToAdd.maxStack - slot.amount;
                    int amountToPut = Mathf.Min(spaceLeft, amount);

                    slot.AddAmount(amountToPut);
                    amount -= amountToPut;

                    if (amount <= 0)
                    {
                        OnInventoryChanged?.Invoke();
                        return true;
                    }
                }
            }
        }

        // 2. 남은 수량을 빈 슬롯에 채우기
        foreach (InventorySlot slot in slots)
        {
            if (slot.item == null)
            {
                int amountToPut = itemToAdd.isStackable ? Mathf.Min(itemToAdd.maxStack, amount) : 1;
                slot.item = itemToAdd;
                slot.amount = amountToPut;
                amount -= amountToPut;

                if (amount <= 0)
                {
                    OnInventoryChanged?.Invoke();
                    return true;
                }
            }
        }

        // 인벤토리 공간 부족으로 일부 또는 전체를 넣지 못한 경우
        OnInventoryChanged?.Invoke();
        Debug.Log("인벤토리 공간이 부족합니다.");
        return false;
    }

    // 아이템 제거
    public bool RemoveItem(ItemData itemToRemove, int amount = 1)
    {
        for (int i = slots.Count - 1; i >= 0; i--)
        {
            if (slots[i].item == itemToRemove)
            {
                if (slots[i].amount >= amount)
                {
                    slots[i].RemoveAmount(amount);
                    if (slots[i].amount <= 0)
                    {
                        slots[i].Clear();
                    }
                    OnInventoryChanged?.Invoke();
                    return true;
                }
                else
                {
                    amount -= slots[i].amount;
                    slots[i].Clear();
                }
            }
        }

        OnInventoryChanged?.Invoke();
        return false;
    }

    // Inventory.cs 내부에 아래 메서드 추가

    public void SwapOrMergeSlots(int indexA, int indexB)
    {
        // 같은 슬롯이거나 유효하지 않은 인덱스면 무시
        if (indexA == indexB || indexA < 0 || indexB < 0 || indexA >= slots.Count || indexB >= slots.Count)
            return;

        InventorySlot slotA = slots[indexA]; // 드래그 시작한 슬롯
        InventorySlot slotB = slots[indexB]; // 드롭된 대상 슬롯

        if (slotA.item == null) return;

        // 1. 같은 아이템이고 중첩 가능한 경우 -> 합치기 (Merge)
        if (slotB.item == slotA.item && slotA.item.isStackable)
        {
            int spaceLeft = slotB.item.maxStack - slotB.amount;
            if (spaceLeft > 0)
            {
                int amountToMove = Mathf.Min(spaceLeft, slotA.amount);
                slotB.AddAmount(amountToMove);
                slotA.RemoveAmount(amountToMove);

                if (slotA.amount <= 0)
                {
                    slotA.Clear();
                }

                OnInventoryChanged?.Invoke();
                return;
            }
        }
        
    // 2. 다른 아이템이거나, 대상 슬롯이 비어있거나, 이미 최대 중첩인 경우 -> 위치 교환 (Swap)
    ItemData tempItem = slotA.item;
        int tempAmount = slotA.amount;

        slotA.item = slotB.item;
        slotA.amount = slotB.amount;

        slotB.item = tempItem;
        slotB.amount = tempAmount;

        OnInventoryChanged?.Invoke();
    }
    public void RemoveItemAt(int slotIndex, int amount = 1)
    {
        if (slotIndex < 0 || slotIndex >= slots.Count) return;

        InventorySlot slot = slots[slotIndex];
        if (slot.item == null) return;

        slot.RemoveAmount(amount);
        if (slot.amount <= 0)
        {
            slot.Clear();
        }

        OnInventoryChanged?.Invoke();
    }
}