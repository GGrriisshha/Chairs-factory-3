using UnityEngine;

namespace UIWindows
{
    public class FollowPositionSetter : IWindowPositionSetter
    {
        private readonly IFollowable _followable;
        private readonly Camera _camera;

        public Vector2 Position
        {
            get
            {
                var screenPosition = _camera.WorldToScreenPoint(_followable.CurrentPosition);
                return new Vector2(screenPosition.x, Screen.height - screenPosition.y);
            }
        }

        public bool Show => _followable.Show;

        public FollowPositionSetter(IFollowable followable)
        {
            _followable = followable;
            _camera = Camera.main;
        }
    }
}