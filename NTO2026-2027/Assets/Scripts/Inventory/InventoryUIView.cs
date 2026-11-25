using UIWindows;
using UnityEngine.UIElements;

namespace Chairs.Inventory
{
    public class InventoryUIView : UIWindowView
    {
        private readonly InventoryConfig _config;
        private readonly Slot[] _slots;
        
        public InventoryUIView(UIWindowController controller, InventoryConfig config, IWindowPositionSetter positionSetter, Slot[] slots, Translate translate) :
            base(controller, config.UIName, positionSetter, translate)
        {
            _config = config;
            _slots = slots;
        }

        public override void InitContent()
        {
            CreateSlots();
            AfterSlotsCreated();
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
        
        protected virtual void AfterSlotsCreated(){}
    }
}