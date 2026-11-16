using UnityEngine.UIElements;

namespace Chairs.Inventory
{
    public class SlotManipulator : Manipulator
    {
        private readonly ISlot _slot;
        public SlotManipulator(ISlot slot)
        {
            _slot = slot;
        }
        
        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerEnterEvent>(PointerEnterEvent);
            target.RegisterCallback<PointerLeaveEvent>(PointerLeaveEvent);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerEnterEvent>(PointerEnterEvent);
            target.UnregisterCallback<PointerLeaveEvent>(PointerLeaveEvent);
        }

        private void PointerEnterEvent(PointerEnterEvent evt)
        {
            SlotTooltipWindowController.Show(_slot);
        }
        
        private void PointerLeaveEvent(PointerLeaveEvent evt)
        {
            SlotTooltipWindowController.Show(null);
        }
    }
}