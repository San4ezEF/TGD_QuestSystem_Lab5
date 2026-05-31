using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    public ItemData item;
    [Min(0)] public int amount;

    public InventorySlot(ItemData item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }
}

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<InventorySlot> slots = new List<InventorySlot>();

    public IReadOnlyList<InventorySlot> Slots => slots;

    public void AddItem(ItemData item, int amount)
    {
        AddItem(item, amount, true);
    }

    public void AddItem(ItemData item, int amount, bool notifyQuestSystem)
    {
        if (item == null || amount <= 0)
        {
            Debug.LogWarning("Inventory.AddItem was called with empty item or non-positive amount.", this);
            return;
        }

        InventorySlot slot = slots.Find(existingSlot => existingSlot.item == item);
        if (slot == null)
        {
            slots.Add(new InventorySlot(item, amount));
        }
        else
        {
            slot.amount += amount;
        }

        if (notifyQuestSystem)
        {
            GameEvents.RaiseItemCollected(item, amount);
        }
    }

    public bool TryRemoveItem(ItemData item, int amount)
    {
        if (item == null || amount <= 0)
        {
            return false;
        }

        InventorySlot slot = slots.Find(existingSlot => existingSlot.item == item);
        if (slot == null || slot.amount < amount)
        {
            return false;
        }

        slot.amount -= amount;
        if (slot.amount == 0)
        {
            slots.Remove(slot);
        }

        return true;
    }

    public int GetAmount(ItemData item)
    {
        InventorySlot slot = slots.Find(existingSlot => existingSlot.item == item);
        return slot == null ? 0 : slot.amount;
    }
}
