using System;
using System.Linq;
using Chairs.Interactives;
using Chairs.Inventory;
using Items.ScriptableObjects;
using UnityEngine;

namespace Chairs.HighLevelInteractives
{
    public class AddToInventoryInteractive : Interactive
    {
        [Serializable]
        private class Setting
        {
            [SerializeField] private ItemConfig config;
            [SerializeField] private int amount;

            public ItemConfig Config => config;
            public int Amount => amount;
        }

        [SerializeField] private Setting[] toAdd;

        private void OnEnable() => OnWasPressed += Add;
        private void OnDisable() => OnWasPressed -= Add;

        private void Add(int buttonId, RaycastHit hit)
        {
            if (buttonId != 0)
                return;
            
            var itemsToAdd = toAdd
                .Where(c => c.Config)
                .Select(c => (c.Config.GetItem(), Mathf.Max(1, c.Amount)))
                .ToArray();

            var excess = PlayerInventoryController.AddItemsToExcess(itemsToAdd);
            if (excess.Length > 0)
                Debug.Log($"Excess: {string.Join(", ", excess.Select(p => $"{p.Item1.Id} ({p.Item2})"))}");
        }
    }
}