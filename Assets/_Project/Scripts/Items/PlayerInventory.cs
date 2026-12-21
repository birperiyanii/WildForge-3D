using System;
using System.Collections.Generic;
using UnityEngine;

namespace WildForge.Items
{
    [Serializable]
    public sealed class ItemStack
    {
        public string itemId;
        public int quantity;
        public int maxStack = 99;
        public ItemStack() { }
        public ItemStack(string id, int count, int limit = 99) { itemId = id; quantity = count; maxStack = Mathf.Max(1, limit); }
    }

    [Serializable]
    public sealed class InventorySnapshot
    {
        public int slotCapacity = 24;
        public List<ItemStack> slots = new();
    }

    public sealed class PlayerInventory : MonoBehaviour
    {
        [Min(1)] public int capacity = 24;
        public List<ItemStack> slots = new();

        public int Count(string itemId)
        {
            var total = 0;
            foreach (var stack in slots)
                if (stack != null && stack.itemId == itemId) total += stack.quantity;
            return total;
        }

        public int Add(string itemId, int quantity, int maxStack = 0)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0) return 0;
            if (maxStack <= 0) maxStack = LegacyItemCatalog.GetStackSize(itemId);
            var remaining = quantity;
            foreach (var stack in slots)
            {
                if (stack == null || stack.itemId != itemId) continue;
                stack.maxStack = Mathf.Max(1, maxStack);
                if (stack.quantity >= stack.maxStack) continue;
                var moved = Mathf.Min(remaining, stack.maxStack - stack.quantity);
                stack.quantity += moved;
                remaining -= moved;
                if (remaining == 0) break;
            }
            while (remaining > 0 && slots.Count < capacity)
            {
                var moved = Mathf.Min(remaining, Mathf.Max(1, maxStack));
                slots.Add(new ItemStack(itemId, moved, maxStack));
                remaining -= moved;
            }
            return quantity - remaining;
        }

        public InventorySnapshot Capture()
        {
            var snapshot = new InventorySnapshot { slotCapacity = capacity };
            foreach (var stack in slots)
                if (stack != null) snapshot.slots.Add(new ItemStack(stack.itemId, stack.quantity, stack.maxStack));
            return snapshot;
        }

        public void Restore(InventorySnapshot snapshot)
        {
            if (snapshot == null) return;
            capacity = Mathf.Max(1, snapshot.slotCapacity);
            slots = snapshot.slots ?? new List<ItemStack>();
            if (slots.Count > capacity) slots.RemoveRange(capacity, slots.Count - capacity);
        }
    }
}