using UnityEngine.UIElements;

namespace UIWindows
{
    public class UIWindowFocusManipulator : Manipulator
    {
        private readonly UIWindowView _view;

        public UIWindowFocusManipulator(UIWindowView view)
        {
            _view = view;
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerDownEvent>(PointerDownEvent);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(PointerDownEvent);
        }
        
        private void PointerDownEvent(PointerDownEvent evt)
        {
            if (evt.button == 0)
                _view.FocusOn();
        }
    }
}