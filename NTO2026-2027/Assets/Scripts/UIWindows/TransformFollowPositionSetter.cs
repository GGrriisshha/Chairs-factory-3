using UnityEngine;

namespace UIWindows
{
    public class TransformFollowPositionSetter : IWindowPositionSetter
    {
        private readonly Transform _transform;
        private readonly Camera _camera;

        public Vector2 Position
        {
            get
            {
                var screenPosition = _camera.WorldToScreenPoint(_transform.position);
                return new Vector2(screenPosition.x, Screen.height - screenPosition.y);
            }
        }

        public TransformFollowPositionSetter(Transform transform)
        {
            _transform = transform;
            _camera = Camera.main;
        }
    }
}