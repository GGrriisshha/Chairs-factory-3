using System;
using UIWindows;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chairs.Inventory
{
    public class SlotTooltipWindowView : UIWindowView
    {
        private ISlot _slot;
        public ISlot Slot
        {
            get => _slot;
            set
            {
                _slot = value;
                Redraw();
            }
        }

        private Label _descriptionLabel;
        private Image _iconImage;
        
        public SlotTooltipWindowView(UIWindowController controller) :
            base(controller, "", new ConstantValuePositionSetter(20, 20), Vector2.zero){}

        public override void InitContent()
        {
            var template = Resources.Load<VisualTreeAsset>("Templates/SlotTooltipTemplate");
            var root = template.Instantiate();

            Content.Add(root);
            
            _descriptionLabel = root.Q<Label>("item-description");
            _iconImage = root.Q<Image>("item-icon");
        }

        private void Redraw()
        {
            if (_slot?.Item == null)
                throw new Exception();
            
            Title = $"{_slot.Item.Name}({_slot.Amount})";
            _descriptionLabel.text = _slot.Item.Description;
            _iconImage.sprite = _slot.Item.Icon;
            
            RedrawPotionIngredient();
            RedrawPotion();
        }

        private void RedrawPotionIngredient()
        {
            if (!_slot.Item.IsPotionIngredient)
                return;
            _descriptionLabel.text += "\n<color=yellow>Ингредиент для зелий.</color>";
        }
        
        private void RedrawPotion()
        {
            if (!_slot.Item.IsPotion)
                return;
            _descriptionLabel.text += $"\n<color=yellow>Зелье (Качество: {_slot.Item.PotionQuality}%).</color>";
        }
    }
}