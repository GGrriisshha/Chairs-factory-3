using UnityEngine;

namespace UIWindows
{
    public interface IWindowPositionSetter
    {
        public Vector2 Position { get; }
        public bool Show { get; }
    }
}