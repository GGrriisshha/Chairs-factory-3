using UnityEngine;

namespace UIWindows
{
    public interface IFollowable
    {
        public Vector3 CurrentPosition { get; }
        public bool Show { get; }
    }
}