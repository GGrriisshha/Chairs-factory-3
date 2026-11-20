using UnityEngine;
using UnityEngine.InputSystem;

namespace UIWindows
{
    public class MousePositionSetter : IWindowPositionSetter
    {
        public Vector2 Position
        {
            get
            {
                var mousePosition = Mouse.current.position.ReadValue();
                return new Vector2(mousePosition.x, Screen.height - mousePosition.y);
            }
        }
        public bool Show => true;
    }
}