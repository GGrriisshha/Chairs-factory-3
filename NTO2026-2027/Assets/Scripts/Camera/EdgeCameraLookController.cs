namespace CameraControl
{
    public class EdgeCameraLookController
    {
        private readonly float _edgeSize;
        private readonly float _rotationSpeed;

        public EdgeCameraLookController(float edgeSize, float rotationSpeed)
        {
            _edgeSize = edgeSize;
            _rotationSpeed = rotationSpeed;
        }

        public float GetYawDelta(float mouseX, float screenWidth, float deltaTime)
        {
            if (mouseX <= _edgeSize)
                return -_rotationSpeed * deltaTime;

            if (mouseX >= screenWidth - _edgeSize)
                return _rotationSpeed * deltaTime;

            return 0f;
        }
    }
}
