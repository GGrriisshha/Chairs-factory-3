using UnityEngine;
using UnityEngine.UIElements;

namespace UIWindows
{
    public class UIWindowDragManipulator : Manipulator
    {
        private readonly UIWindowView _view;

        private bool _moving;

        public UIWindowDragManipulator(UIWindowView view)
        {
            _view = view;
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerDownEvent>(PointerDownEvent);
            target.RegisterCallback<PointerMoveEvent>(PointerMoveEvent);
            target.RegisterCallback<PointerLeaveEvent>(PointerLeaveEvent);
            target.RegisterCallback<PointerUpEvent>(PointerUpEvent);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(PointerDownEvent);
            target.UnregisterCallback<PointerMoveEvent>(PointerMoveEvent);
            target.UnregisterCallback<PointerLeaveEvent>(PointerLeaveEvent);
            target.UnregisterCallback<PointerUpEvent>(PointerUpEvent);
        }

        private void PointerDownEvent(PointerDownEvent evt)
        {
            if (_moving || _view == null || evt.button != 0)
                return;
            
            //Debug.Log(nameof(PointerDownEvent));
            
            _moving = true;
        }
        
        private void PointerMoveEvent(PointerMoveEvent evt)
        {
            if (!_moving || _view == null)
                return;
            
            _view.Position += new Vector2(evt.deltaPosition.x, evt.deltaPosition.y);
        }
        
        private void PointerLeaveEvent(PointerLeaveEvent evt)
        {
            if (!_moving || _view == null)
                return;

            _moving = false;
        }
        
        private void PointerUpEvent(PointerUpEvent evt)
        {
            if (!_moving || _view == null || evt.button != 0)
                return;
            
            _moving = false;
        }
    }
}