using Chairs.Interactives;
using Chairs.Inventory;
using UIWindows;
using UnityEngine;

namespace Chairs.PotionBrewing
{
    public class CauldronInteractive : Interactive
    {
        [SerializeField] private CauldronConfig config;
        
        private void OnEnable() => OnWasPressed += Interacted;
        private void OnDisable()
        {
            OnWasPressed -= Interacted;
            CauldronUIController.DeleteInstance();
        }

        private void Interacted(int mouseId, RaycastHit hit)
        {
            if (!CauldronUIController.IsOpen)
            {
                UIWindowsParentController.OpenWindow(new CauldronUIController(config));
                return;
            }

            if (PlayerInventoryController.PlayerSlot.Item != null && PlayerInventoryController.PlayerSlot.Item.IsPotionIngredient)
            {
                var toAdd = mouseId == 0 ? PlayerInventoryController.PlayerSlot.Amount : 1;
                CauldronUIController.AddItems(PlayerInventoryController.PlayerSlot.Item, toAdd);
                PlayerInventoryController.PlayerSlot.SetItem(PlayerInventoryController.PlayerSlot.Item, PlayerInventoryController.PlayerSlot.Amount - toAdd);
            }

            if (PlayerInventoryController.PlayerSlot.Item == null)
            {
                CauldronUIController.ConfirmFinish();
            }
        }
    }
}