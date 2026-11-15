using System;
using System.Linq;
using Chairs.Items;
using Items.ScriptableObjects;
using UnityEngine;

namespace Chairs.Inventory
{
    [CreateAssetMenu(fileName = "New Inventory Config", menuName = "Chairs/Inventory/Inventory Config", order = 0)]
    public class InventoryConfig : ScriptableObject
    {
        [Serializable]
        private class InspectorItemConfig
        {
            [SerializeField] private ItemConfig item;
            [SerializeField, Min(1)] private int amount;
            [SerializeField, Min(0)] private int slotIndex;

            public ItemConfig Item => item;
            public int Amount => amount;
            public int SlotIndex => slotIndex;
        }

        public class RuntimeStartItemConfig
        {
            public readonly Item Item;
            public readonly int Amount;
            public readonly int SlotIndex;

            public RuntimeStartItemConfig(Item item, int amount, int slotIndex)
            {
                Item = item;
                Amount = amount;
                SlotIndex = slotIndex;
            }
        }

        [Header("Data"), SerializeField, Min(1)] private int amountOfSlots = 1;
        [SerializeField] private InspectorItemConfig[] items;
        
        [Header("UI"), SerializeField] private string uiName = "Inventory";
        
        public int AmountOfSlots => amountOfSlots;
        public RuntimeStartItemConfig[] Items => 
            items.Select(c => new RuntimeStartItemConfig(c.Item.GetItem(), c.Amount, c.SlotIndex)).ToArray();
        
        public string UIName => uiName;
    }
}