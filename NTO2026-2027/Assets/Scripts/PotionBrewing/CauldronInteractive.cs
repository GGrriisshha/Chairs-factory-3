using CameraControl;
using Chairs.Interactives;
using Chairs.Inventory;
using Chairs.Items;
using UIWindows;
using UnityEngine;

namespace Chairs.PotionBrewing
{
    public class CauldronInteractive : Interactive
    {
        [SerializeField] private CauldronConfig config;
        [SerializeField] private MovingTool.MovingTool movingTool;
        [SerializeField] private CameraFocusTarget focusTarget;

        public Item PotionInside;
        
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
                if (PotionInside == null)
                {
                    UIWindowsParentController.OpenWindow(new CauldronUIController(config, movingTool));
                }
                else if (PlayerInventoryController.AddItemsToExcess((PotionInside, 1)).Length == 0)
                {
                    PotionInside = null;
                    focusTarget.enabled = true;
                }
                return;
            }

            if (PlayerInventoryController.PlayerSlot.Item != null && PlayerInventoryController.PlayerSlot.Item.IsPotionIngredient)
            {
                var toAdd = mouseId == 0 ? PlayerInventoryController.PlayerSlot.Amount : 1;
                CauldronUIController.AddItems(PlayerInventoryController.PlayerSlot.Item, toAdd);
                PlayerInventoryController.PlayerSlot.SetItem(PlayerInventoryController.PlayerSlot.Item, PlayerInventoryController.PlayerSlot.Amount - toAdd);
                return;
            }

            if (PlayerInventoryController.PlayerSlot.Item == null)
            {
                PotionInside = CauldronUIController.ConfirmFinish();
                focusTarget.enabled = PotionInside == null;
                return;
            }
        }
    }
}