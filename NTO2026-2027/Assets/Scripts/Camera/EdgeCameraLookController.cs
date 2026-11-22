using UnityEngine;

namespace CameraControl
{
    public class EdgeCameraLookController
    {
        private readonly float _edgeSize;
        private readonly float _minSpeed;
        private readonly float _maxSpeed;
        private readonly float _smoothing;

        private float _currentSpeed;

        public float CurrentSpeed => _currentSpeed;

        public EdgeCameraLookController(float edgeSize, float minSpeed, float maxSpeed, float smoothing)
        {
            _edgeSize = Mathf.Max(1f, edgeSize);
            _minSpeed = Mathf.Max(0f, minSpeed);
            _maxSpeed = Mathf.Max(_minSpeed, maxSpeed);
            _smoothing = Mathf.Max(0.01f, smoothing);
        }

        public void ResetSpeed()
        {
            _currentSpeed = 0f;
        }

        public float GetYawDelta(float mouseX, float screenWidth, float deltaTime)
        {
            var targetSpeed = GetTargetYawSpeed(mouseX, screenWidth);

            var lerpFactor = 1f - Mathf.Exp(-_smoothing * deltaTime);
            _currentSpeed = Mathf.Lerp(_currentSpeed, targetSpeed, lerpFactor);

            if (Mathf.Abs(_currentSpeed) <= 0.01f)
            {
                _currentSpeed = 0f;
                return 0f;
            }

            return _currentSpeed * deltaTime;
        }

        private float GetTargetYawSpeed(float mouseX, float screenWidth)
        {
            if (mouseX <= _edgeSize)
            {
                var t = Mathf.Clamp01((_edgeSize - mouseX) / _edgeSize);
                return -Mathf.Lerp(_minSpeed, _maxSpeed, t);
            }

            if (mouseX >= screenWidth - _edgeSize)
            {
                var t = Mathf.Clamp01((mouseX - (screenWidth - _edgeSize)) / _edgeSize);
                return Mathf.Lerp(_minSpeed, _maxSpeed, t);
            }

            return 0f;
        }
    }
}
