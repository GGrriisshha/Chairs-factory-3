using Endings;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace CameraControl
{
    public class EdgeCameraLookManager : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float edgeSize = 50f;
        [SerializeField, Min(0f)] private float minRotationSpeed = 20f;

        [SerializeField, Min(0f)]
        [FormerlySerializedAs("rotationSpeed")]
        private float maxRotationSpeed = 180f;

        [SerializeField, Min(0.01f)] private float rotationSmoothing = 8f;

        private EdgeCameraLookController _controller;

        public static bool CanMove = true;

        private void Awake()
        {
            CanMove = true;
            
            _controller = new EdgeCameraLookController(
                edgeSize, minRotationSpeed, maxRotationSpeed, rotationSmoothing);
        }

        private void OnDisable()
        {
            _controller?.ResetSpeed();
        }

        private void Update()
        {
            if (EndingsManager.GameEnded || !CanMove)
                return;
            
            if (!TryGetMouseX(out var mouseX))
                return;

            var yawDelta = _controller.GetYawDelta(mouseX, Screen.width, Time.deltaTime);
            if (Mathf.Abs(yawDelta) <= Mathf.Epsilon)
                return;

            transform.Rotate(0f, yawDelta, 0f, Space.World);
        }

        private static bool TryGetMouseX(out float x)
        {
            if (Mouse.current != null)
            {
                x = Mouse.current.position.ReadValue().x;
                return true;
            }

            x = Input.mousePosition.x;
            return true;
        }
    }
}
