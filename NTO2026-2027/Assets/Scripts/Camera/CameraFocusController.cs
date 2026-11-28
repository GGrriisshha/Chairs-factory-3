using UnityEngine;

namespace CameraControl
{
    public class CameraFocusController
    {
        private readonly float _moveSpeed;

        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private Vector3 _targetPosition;
        private Quaternion _targetRotation;
        private float _progress;

        public bool IsMoving { get; private set; }
        public bool IsFocused { get; private set; }
        
        public CameraFocusController(float moveSpeed)
        {
            _moveSpeed = Mathf.Max(0.01f, moveSpeed);
        }

        public void Focus(Vector3 currentPosition, Quaternion currentRotation, Transform target)
        {
            if (target == null)
                return;

            BeginMove(currentPosition, currentRotation, target.position, target.rotation);
            IsFocused = true;
        }

        public void Return(Vector3 currentPosition, Quaternion currentRotation, Vector3 homePosition, Quaternion homeRotation)
        {
            BeginMove(currentPosition, currentRotation, homePosition, homeRotation);
            IsFocused = false;
        }

        public bool Update(float deltaTime, out Vector3 position, out Quaternion rotation)
        {
            if (!IsMoving)
            {
                position = default;
                rotation = default;
                return false;
            }

            _progress = Mathf.MoveTowards(_progress, 1f, _moveSpeed * deltaTime);
            var t = Mathf.SmoothStep(0f, 1f, _progress);

            position = Vector3.Lerp(_startPosition, _targetPosition, t);
            rotation = Quaternion.Slerp(_startRotation, _targetRotation, t);

            if (_progress >= 1f)
                IsMoving = false;

            return true;
        }

        private void BeginMove(Vector3 fromPosition, Quaternion fromRotation, Vector3 toPosition, Quaternion toRotation)
        {
            _startPosition = fromPosition;
            _startRotation = fromRotation;
            _targetPosition = toPosition;
            _targetRotation = toRotation;
            _progress = 0f;
            IsMoving = true;
        }
    }
}
