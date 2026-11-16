using System;
using UIWindows;
using UnityEngine;

namespace Chairs.Inventory
{
    public class SlotTooltipWindowController : UIWindowController
    {
        private static SlotTooltipWindowView _view;
        
        public SlotTooltipWindowController() : base("slot-tooltip"){}

        protected override UIWindowView CreateView()
        {
            var view = new SlotTooltipWindowView(this);
            view.InitContent();
            return view;
        }

        public override void Closed() => _view = null;
        public override void Opened() => _view = (SlotTooltipWindowView)View;

        public static void Show(ISlot slot)
        {
            if (GetShowingSlot() == slot)
                return;
            
            if (slot?.Item == null)
            {
                if (_view != null)
                    UIWindowsParentController.CloseWindow("slot-tooltip");
                return;
            }

            if (_view == null)
                UIWindowsParentController.OpenWindow(new SlotTooltipWindowController());

            if (_view == null)
                throw new Exception();
            
            _view.Slot = slot;
        }

        public static ISlot GetShowingSlot() => _view?.Slot;
    }
}