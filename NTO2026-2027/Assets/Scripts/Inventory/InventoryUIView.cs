using UIWindows;
using UnityEngine.UIElements;

namespace Chairs.Inventory
{
    public class InventoryUIView : UIWindowView
    {
        private readonly InventoryConfig _config;
        private readonly ISlot[] _slots;
        
        public InventoryUIView(UIWindowController controller, InventoryConfig config, IWindowPositionSetter positionSetter) :
            base(controller, config.UIName, positionSetter)
        {
            _config = config;
            
            _slots = new ISlot[config.AmountOfSlots];
            for (var i = 0; i < config.AmountOfSlots; i++)
                _slots[i] = new Slot();

            foreach (var startItemConfig in config.Items)
                _slots[startItemConfig.SlotIndex].SetItem(startItemConfig.Item, startItemConfig.Amount);
        }

        public override void InitContent()
        {
            CreateSlots();
        }

        private void CreateSlots()
        {
            var slotsParent = new VisualElement
            {
                name = "slots-parent",
                style =
                {
                    flexDirection = FlexDirection.Row,
                    justifyContent = Justify.SpaceBetween
                }
            };
            Content.Add(slotsParent);

            for (var i = 0; i < _config.AmountOfSlots; i++)
            {
                var slotInstance = new SlotView(_slots[i])
                {
                    name = $"slot-{i}"
                };
                slotsParent.Add(slotInstance);
            }
        }
    }
}