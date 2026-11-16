using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chairs.Inventory
{
    public class SlotView : VisualElement
    {
        private readonly ISlot _slot;

        private Image _itemIcon;
        private Label _itemAmount;
        
        public SlotView(ISlot slot)
        {
            _slot = slot;
            LoadTemplate();
            
            _slot.Changed += Redraw;
            Redraw();
        }

        private void LoadTemplate()
        {
            var slotTemplate = Resources.Load<VisualTreeAsset>("Templates/SlotTemplate");
            var slotInstance = slotTemplate.CloneTree();
            Add(slotInstance);

            _itemIcon = slotInstance.Q<Image>("slot-icon");
            _itemAmount = slotInstance.Q<Label>("slot-amount");
            
            this.AddManipulator(new SlotManipulator(_slot, this));
        }

        public void Redraw()
        {
            _itemIcon.sprite = _slot.Item?.Icon;
            _itemAmount.text = _slot.Item == null ? "" : _slot.Amount.ToString();
        }

        public void Clicked(int button)
        {
            _slot.Interact(button, PlayerInventoryController.PlayerSlot);
        }
    }
}