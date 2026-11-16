using System;
using System.Collections.Generic;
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
    }
}