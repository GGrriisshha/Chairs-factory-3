using UnityEngine;
using UnityEngine.InputSystem;

namespace CameraControl
{
    public class EdgeCameraLookManager : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float edgeSize = 50f;
        [SerializeField, Min(0f)] private float rotationSpeed = 90f;

        private EdgeCameraLookController _controller;

        private void Awake()
        {
            _controller = new EdgeCameraLookController(edgeSize, rotationSpeed);
        }

        private void Update()
        {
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
