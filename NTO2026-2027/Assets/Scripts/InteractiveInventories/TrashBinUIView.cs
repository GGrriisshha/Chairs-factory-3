using Chairs.Inventory;
using UIWindows;
using UnityEngine.UIElements;

namespace InteractiveInventories
{
    public class TrashBinUIView : InventoryUIView
    {
        private readonly Slot[] _slots;

        public TrashBinUIView(UIWindowController controller, InventoryConfig config, IWindowPositionSetter positionSetter, Slot[] slots, Translate translate) : base(controller, config, positionSetter, slots, translate)
        {
            _slots = slots;
        }

        protected override void AfterSlotsCreated()
        {
            var clearButton = new Button(ClearItems)
            {
                name = "clear-button",
                text = "Выбросить"
            };
            Content.Add(clearButton);
        }

        private void ClearItems()
        {
            foreach (var slot in _slots)
            {
                slot.SetItem(null, 0);
            }
        }
    }
}