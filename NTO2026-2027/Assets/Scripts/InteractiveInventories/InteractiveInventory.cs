using System.Linq;
using Chairs.Interactives;
using Chairs.Inventory;
using Chairs.Items;
using UnityEngine;

namespace Chairs.InteractiveInventories
{
    public class InteractiveInventory : Interactive
    {
        [SerializeField] private InventoryConfig config;

        private InventoryModel _model;

        public (Item, int)[] Content =>
            _model.Slots.Where(s => s.Item != null).Select(s => (s.Item, s.Amount)).ToArray();
        
        private void Awake()
        {
            _model = new InventoryModel(config);
        }

        private void OnEnable() => OnWasPressed += Interacted;
        private void OnDisable() => OnWasPressed -= Interacted;

        private void Interacted(int buttonId, RaycastHit hit)
        {
            if (PlayerInventoryController.PlayerSlot.Item != null)
                AddToInventory(buttonId);
            else
                TakeFromInventory(buttonId);
        }

        private void AddToInventory(int buttonId)
        {
            var toAdd = buttonId == 1 ? 1 : PlayerInventoryController.PlayerSlot.Amount;
            
            var excess = _model.AddToExcess((PlayerInventoryController.PlayerSlot.Item, toAdd));

            var newAmount = PlayerInventoryController.PlayerSlot.Amount - toAdd +
                            (excess.Length == 0 ? 0 : excess[0].Item2);
            
            PlayerInventoryController.PlayerSlot.SetItem(PlayerInventoryController.PlayerSlot.Item, newAmount);
        }

        private void TakeFromInventory(int buttonId)
        {
            if (buttonId != 0)
                return;

            var excess = PlayerInventoryController.AddItemsToExcess(Content);

            for (var i = 0; i < _model.Slots.Length; i++)
            {
                if (i < excess.Length)
                    _model.Slots[i].SetItem(excess[i].Item1, excess[i].Item2);
                else
                    _model.Slots[i].SetItem(null, 0);
            }
        }
    }
}