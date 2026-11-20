using System;
using System.Collections.Generic;
using System.Linq;
using Chairs.Items;
using UnityEngine;

namespace Chairs.Inventory
{
    public class InventoryModel
    {
        public readonly Slot[] Slots;
        
        public InventoryModel(InventoryConfig config)
        {
            Slots = new Slot[config.AmountOfSlots];
            for (var i = 0; i < config.AmountOfSlots; i++)
                Slots[i] = new Slot();

            foreach (var startItemConfig in config.Items)
            {
                Slots[startItemConfig.SlotIndex].SetItem(startItemConfig.Item, startItemConfig.Amount);
            }
        }

        public (Item, int)[] AddToExcess(params (Item, int)[] items)
        {
            var excess = new List<(Item, int)>();
            
            foreach (var (item, amount) in items)
            {
                if (item == null || amount <= 0)
                    throw new Exception();

                var remainingAmount = amount;

                foreach (var slot in Slots)
                {
                    if (slot.Item == null || slot.Item.Id != item.Id)
                        continue;

                    var toAdd = Mathf.Min(remainingAmount, slot.GetMaxStackSize(item.MaxStack) - slot.Amount);
                    remainingAmount -= toAdd;
                    slot.SetItem(item, slot.Amount + toAdd);

                    if (remainingAmount == 0)
                        break;
                }

                if (remainingAmount == 0)
                    continue;

                foreach (var slot in Slots)
                {
                    if (slot.Item != null)
                        continue;

                    var toAdd = Mathf.Min(remainingAmount, slot.GetMaxStackSize(item.MaxStack));
                    remainingAmount -= toAdd;
                    slot.SetItem(item, toAdd);

                    if (remainingAmount == 0)
                        break;
                }
                
                if (remainingAmount > 0)
                    excess.Add((item, remainingAmount));
            }

            return excess.ToArray();
        }

        public (Item, int)[] RemoveItems(params (Item, int)[] items)
        {
            var notRemoved = new List<(Item, int)>();
            
            foreach (var (item, amount) in items)
            {
                if (item == null || amount <= 0)
                    throw new Exception();

                var remainingAmount = amount;

                foreach (var slot in Slots)
                {
                    if (slot.Item == null || slot.Item.Id != item.Id)
                        continue;

                    var toRemove = Mathf.Min(remainingAmount, slot.Amount);
                    remainingAmount -= toRemove;
                    slot.SetItem(item, slot.Amount - toRemove);

                    if (remainingAmount == 0)
                        break;
                }
                
                if (remainingAmount > 0)
                    notRemoved.Add((item, remainingAmount));
            }

            return notRemoved.ToArray();
        }

        public bool ContainsItem(Item item, int amount)
        {
            return item == null ? throw new Exception() : ExistsItem(amount, i => i != null && i.Id == item.Id);
        }

        public bool ExistsItem(int amount, Predicate<Item> predicate)
        {
            if (amount <= 0)
                throw new Exception();
            
            var remainingAmount = amount;
            foreach (var slot in Slots)
            {
                if (!predicate(slot.Item))
                    continue;
                remainingAmount -= slot.Amount;
                if (remainingAmount <= 0)
                    return true;
            }

            return false;
        }

        public Item GetFirst(Predicate<Item> predicate)
        {
            return (from slot in Slots where predicate(slot.Item) select slot.Item).FirstOrDefault();
        }

        public bool HasSpaceForItems((Item, int)[] items)
        {
            foreach (var (item, amount) in items)
            {
                if (item == null || amount <= 0)
                    throw new Exception();

                var remainingAmount = amount;

                foreach (var slot in Slots)
                {
                    if (slot.Item == null || slot.Item.Id != item.Id)
                        continue;

                    var toAdd = Mathf.Min(remainingAmount, slot.GetMaxStackSize(item.MaxStack) - slot.Amount);
                    remainingAmount -= toAdd;

                    if (remainingAmount == 0)
                        break;
                }

                if (remainingAmount == 0)
                    continue;

                foreach (var slot in Slots)
                {
                    if (slot.Item != null)
                        continue;

                    var toAdd = Mathf.Min(remainingAmount, slot.GetMaxStackSize(item.MaxStack));
                    remainingAmount -= toAdd;

                    if (remainingAmount == 0)
                        break;
                }

                if (remainingAmount > 0)
                    return false;
            }

            return true;
        }
    }
}