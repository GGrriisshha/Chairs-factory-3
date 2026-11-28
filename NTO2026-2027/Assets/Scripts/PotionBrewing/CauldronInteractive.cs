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
        [Header("General"), SerializeField] private CauldronConfig config;
        [SerializeField] private MovingTool.MovingTool movingTool;
        //[SerializeField] private CameraFocusTarget focusTarget;

        [Header("Audio"), SerializeField] private AudioSource ambient;
        [SerializeField] private AudioSource newItem;
        [SerializeField, Range(0, 2)] private float newItemPitchRandom;
        [SerializeField] private AudioSource failed;
        [SerializeField, Range(0, 2)] private float failedPitchRandom;
        [SerializeField] private AudioSource successful;
        [SerializeField, Range(0, 2)] private float successfulPitchRandom;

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
                    ambient.Play();
                    EdgeCameraLookManager.CanMove = false;
                }
                else if (PlayerInventoryController.AddItemsToExcess((PotionInside, 1)).Length == 0)
                {
                    PotionInside = null;
                }
                return;
            }

            if (PlayerInventoryController.PlayerSlot.Item != null && PlayerInventoryController.PlayerSlot.Item.IsPotionIngredient)
            {
                var toAdd = mouseId == 0 ? PlayerInventoryController.PlayerSlot.Amount : 1;
                CauldronUIController.AddItems(PlayerInventoryController.PlayerSlot.Item, toAdd);
                PlayerInventoryController.PlayerSlot.SetItem(PlayerInventoryController.PlayerSlot.Item, PlayerInventoryController.PlayerSlot.Amount - toAdd);
                
                newItem.pitch = Random.Range(1 - newItemPitchRandom, 1 + newItemPitchRandom);
                newItem.Play();
                
                return;
            }

            if (PlayerInventoryController.PlayerSlot.Item == null)
            {
                PotionInside = CauldronUIController.ConfirmFinish();
                ambient.Stop();
                EdgeCameraLookManager.CanMove = true;
                if (PotionInside == null)
                {
                    failed.pitch = Random.Range(1 - failedPitchRandom, 1 + failedPitchRandom);
                    failed.Play();
                }
                else
                {
                    successful.pitch = Random.Range(1 - successfulPitchRandom, 1 + successfulPitchRandom);
                    successful.Play();
                }

                return;
            }
        }
    }
}