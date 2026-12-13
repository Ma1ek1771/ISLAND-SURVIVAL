
using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class InventorySlot
{
    public string itemId;
    public int amount;

    public bool IsEmpty => string.IsNullOrEmpty(itemId) || amount <= 0;
}

public class PlayerInventory : MonoBehaviour
{
    [Header("Inventory Settings")]
    public int slotCount = 30;
    public int maxStackSize = 100;

    public List<InventorySlot> slots = new List<InventorySlot>();

    public event Action OnInventoryChanged;

    private void Awake()
    {
        InitializeInventory();
    }

    private void InitializeInventory()
    {
        while (slots.Count < slotCount)
        {
            slots.Add(new InventorySlot());
        }

        if (slots.Count > slotCount)
        {
            slots.RemoveRange(slotCount, slots.Count - slotCount);
        }
    }

    public bool AddItem(string itemId, int amount)
    {
        if (string.IsNullOrWhiteSpace(itemId) || amount <= 0)
            return false;

        int remaining = amount;

        foreach (InventorySlot slot in slots)
        {
            if (slot.itemId == itemId && slot.amount < maxStackSize)
            {
                int space = maxStackSize - slot.amount;
                int added = Mathf.Min(space, remaining);

                slot.amount += added;
                remaining -= added;

                if (remaining <= 0)
                {
                    OnInventoryChanged?.Invoke();
                    return true;
                }
            }
        }

        foreach (InventorySlot slot in slots)
        {
            if (slot.IsEmpty)
            {
                int added = Mathf.Min(maxStackSize, remaining);

                slot.itemId = itemId;
                slot.amount = added;
                remaining -= added;

                if (remaining <= 0)
                {
                    OnInventoryChanged?.Invoke();
                    return true;
                }
            }
        }

        OnInventoryChanged?.Invoke();
        return false;
    }

    public bool RemoveItem(string itemId, int amount)
    {
        if (string.IsNullOrWhiteSpace(itemId) || amount <= 0)
            return false;

        int total = 0;

        foreach (InventorySlot slot in slots)
        {
            if (slot.itemId == itemId)
                total += slot.amount;
        }

        if (total < amount)
            return false;

        int remaining = amount;

        foreach (InventorySlot slot in slots)
        {
            if (slot.itemId != itemId)
                continue;

            int removed = Mathf.Min(slot.amount, remaining);

            slot.amount -= removed;
            remaining -= removed;

            if (slot.amount <= 0)
            {
                slot.itemId = "";
                slot.amount = 0;
            }

            if (remaining <= 0)
                break;
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    public int GetItemCount(string itemId)
    {
        int total = 0;

        foreach (InventorySlot slot in slots)
        {
            if (slot.itemId == itemId)
                total += slot.amount;
        }

        return total;
    }
}
