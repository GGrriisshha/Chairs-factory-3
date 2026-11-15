using UnityEngine;

namespace UIWindows
{
    public class ConstantValuePositionSetter : IWindowPositionSetter
    {
        public Vector2 Position { get; }

        public bool Show => Position.x >= 0 && Position.x <= Screen.width && Position.y >= 0 && Position.y <= Screen.height;

        public ConstantValuePositionSetter(Vector2 position)
        {
            Position = position;
        }

        public ConstantValuePositionSetter(float x, float y) : this(new Vector2(x, y)){}
    }
}