using System;
using System.Linq;
using Chairs.Items;
using Items.ScriptableObjects;
using UnityEngine;
using UnityEngine.UIElements;

namespace Inventory
{
    [CreateAssetMenu(fileName = "New Inventory Config", menuName = "Chairs/Inventory", order = 0)]
    public class InventoryConfig : ScriptableObject
    {
        [Serializable]
        private class StartItemConfig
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
        
        [Header("General"), SerializeField, Min(1)] private Vector2Int gridSize = Vector2Int.one;
        [SerializeField, Min(1)] private float slotSize;
        
        [Header("Start"), SerializeField] private StartItemConfig[] itemsOnStart;
        
        [Header("Assets"), SerializeField] private VisualTreeAsset slotAsset;
        [SerializeField] private VisualTreeAsset itemAsset;
        [SerializeField] private VisualTreeAsset inventoryContentTemplateAsset;

        public Vector2Int GridSize => gridSize;
        public float SlotSize => slotSize;

        public RuntimeStartItemConfig[] ItemsOnStart => 
            itemsOnStart.Select(c => new RuntimeStartItemConfig(c.Item.GetItem(), c.Amount, c.SlotIndex)).ToArray();

        public VisualTreeAsset SlotAsset => slotAsset;
        public VisualTreeAsset ItemAsset => itemAsset;
        public VisualTreeAsset InventoryContentTemplateAsset => inventoryContentTemplateAsset;
    }
}