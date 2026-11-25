using Chairs.Interactives;
using Chairs.Inventory;
using UIWindows;
using UnityEngine;

namespace InteractiveInventories
{
    public class ChestInventoryInteractive : Interactive
    {
        [Header("Chest"), SerializeField] private int index;
        [SerializeField] private TransformFollowable uiFollowable;
        [SerializeField] private InventoryConfig config;

        private ChestInventoryUIController _controller;
        private bool _showing;

        private void Start()
        {
            _controller = new ChestInventoryUIController(index, config, new InventoryModel(config), uiFollowable);
        }

        private void OnEnable() => OnWasPressed += Interact;
        private void OnDisable() => OnWasPressed -= Interact;

        private void Interact(int buttonId, RaycastHit hit)
        {
            if (buttonId != 0)
                return;
            
            if (_showing)
                UIWindowsParentController.CloseWindow($"chest-{index}");
            else
                UIWindowsParentController.OpenWindow(_controller);
            
            _showing = !_showing;
        }
    }
}