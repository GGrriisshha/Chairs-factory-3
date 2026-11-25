using Chairs.Interactives;
using Chairs.Inventory;
using UIWindows;
using UnityEngine;

namespace InteractiveInventories
{
    public class TrashBinInteractive : Interactive
    {
        [Header("Trash Bin"), SerializeField] private InventoryConfig config;
        [SerializeField] private TransformFollowable uiFollowable;

        private bool _opened;
        private TrashBinUIController _controller;

        private void Start()
        {
            _controller = new TrashBinUIController(config, uiFollowable, new InventoryModel(config));
        }

        private void OnEnable() => OnWasPressed += Interact;
        private void OnDisable() => OnWasPressed -= Interact;

        private void Interact(int buttonId, RaycastHit hit)
        {
            if (buttonId != 0)
                return;

            if (_opened)
                UIWindowsParentController.CloseWindow("trash-bin");
            else
                UIWindowsParentController.OpenWindow(_controller);
            
            _opened = !_opened;
        }
    }
}