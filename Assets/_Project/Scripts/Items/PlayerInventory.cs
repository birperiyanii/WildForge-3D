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

        public bool Has(string itemId,int quantity) => quantity >= 0 && Count(itemId) >= quantity;

        public bool CanAdd(string itemId,int quantity)
        {
            if(string.IsNullOrWhiteSpace(itemId)||quantity<0)return false;
            var maxStack=LegacyItemCatalog.GetStackSize(itemId);
            var free=0;
            foreach(var stack in slots)
                if(stack!=null&&stack.itemId==itemId)free+=Mathf.Max(0,Mathf.Max(1,maxStack)-stack.quantity);
            free+=Mathf.Max(0,capacity-slots.Count)*maxStack;
            return free>=quantity;
        }

        public bool Remove(string itemId,int quantity)
        {
            if(string.IsNullOrWhiteSpace(itemId)||quantity<0||Count(itemId)<quantity)return false;
            var remaining=quantity;
            for(var i=slots.Count-1;i>=0&&remaining>0;i--)
            {
                var stack=slots[i];
                if(stack==null||stack.itemId!=itemId)continue;
                var removed=Mathf.Min(remaining,stack.quantity);
                stack.quantity-=removed;
                remaining-=removed;
                if(stack.quantity<=0)slots.RemoveAt(i);
            }
            return remaining==0;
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