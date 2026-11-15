using UnityEngine;

namespace UIWindows
{
    public class ConstantValuePositionSetter : IWindowPositionSetter
    {
        public Vector2 Position { get; }
        
        public ConstantValuePositionSetter(Vector2 position)
        {
            Position = position;
        }

        public ConstantValuePositionSetter(float x, float y) : this(new Vector2(x, y)){}
    }
}