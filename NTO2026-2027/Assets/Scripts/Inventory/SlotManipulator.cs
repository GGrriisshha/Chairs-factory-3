using UnityEngine.UIElements;

namespace Chairs.Inventory
{
    public class SlotManipulator : Manipulator
    {
        private readonly ISlot _slot;
        private readonly SlotView _view;

        public SlotManipulator(ISlot slot, SlotView view)
        {
            _slot = slot;
            _view = view;
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerEnterEvent>(PointerEnterEvent);
            target.RegisterCallback<PointerLeaveEvent>(PointerLeaveEvent);
            target.RegisterCallback<PointerDownEvent>(PointerDownEvent);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerEnterEvent>(PointerEnterEvent);
            target.UnregisterCallback<PointerLeaveEvent>(PointerLeaveEvent);
            target.UnregisterCallback<PointerDownEvent>(PointerDownEvent);
        }

        private void PointerEnterEvent(PointerEnterEvent evt)
        {
            SlotTooltipWindowController.Show(_slot);
        }
        
        private void PointerLeaveEvent(PointerLeaveEvent evt)
        {
            SlotTooltipWindowController.Show(null);
        }
        
        private void PointerDownEvent(PointerDownEvent evt)
        {
            _view.Clicked(evt.button);
        }
    }
}