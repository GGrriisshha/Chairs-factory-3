using Endings;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CameraControl
{
    public class CameraFocusManager : MonoBehaviour
    {
        private static CameraFocusManager _instance;
        
        [SerializeField] private Camera targetCamera;
        [SerializeField] private EdgeCameraLookManager edgeLookManager;
        [SerializeField, Min(0.1f)] private float moveSpeed = 3f;
        [SerializeField] private LayerMask interactableMask = ~0;
        [SerializeField] private float maxRayDistance = 1000f;

        private CameraFocusController _controller;
        private CameraFocusTarget _focusedTarget;
        private Vector3 _homePosition;
        private Quaternion _homeRotation;
        private bool _hasHome;

        private void Awake()
        {
            _instance = this;
            
            if (targetCamera == null)
                targetCamera = GetComponent<Camera>();
            if (targetCamera == null)
                targetCamera = Camera.main;

            if (edgeLookManager == null)
                edgeLookManager = GetComponent<EdgeCameraLookManager>();

            _controller = new CameraFocusController(moveSpeed);
        }

        private void Update()
        {
            if (EndingsManager.GameEnded)
                return;
            HandleInput();
            UpdateMovement();
        }

        private void HandleInput()
        {
            if (WasClickPressed())
                TryFocus();
        }

        private void TryFocus()
        {
            if (targetCamera == null || !TryGetMousePosition(out var mousePosition))
                return;

            var ray = targetCamera.ScreenPointToRay(mousePosition);
            if (!Physics.Raycast(ray, out var hit, maxRayDistance, interactableMask))
                return;

            var target = hit.collider.GetComponentInParent<CameraFocusTarget>();
            if (target == null || target.CameraPoint == null || !target.enabled)
                return;

            if (target == _focusedTarget)
            {
                TryReturn();
                return;
            }

            if (!_hasHome)
            {
                _homePosition = targetCamera.transform.position;
                _homeRotation = targetCamera.transform.rotation;
                _hasHome = true;
            }

            _focusedTarget = target;
            _controller.Focus(targetCamera.transform.position, targetCamera.transform.rotation, target.CameraPoint);
            SetEdgeLookEnabled(false);
        }

        public static void TryReturn()
        {
            if (!_instance._hasHome)
                return;

            _instance._focusedTarget = null;
            _instance._controller.Return(_instance.targetCamera.transform.position, _instance.targetCamera.transform.rotation, _instance._homePosition, _instance._homeRotation);
        }

        private void UpdateMovement()
        {
            if (_controller.Update(Time.deltaTime, out var position, out var rotation))
                targetCamera.transform.SetPositionAndRotation(position, rotation);

            if (_hasHome && !_controller.IsMoving && !_controller.IsFocused)
            {
                _hasHome = false;
                SetEdgeLookEnabled(true);
            }
        }

        private void SetEdgeLookEnabled(bool enabled)
        {
            if (edgeLookManager != null)
                edgeLookManager.enabled = enabled;
        }

        private static bool WasClickPressed()
        {
            if (Mouse.current != null)
                return Mouse.current.leftButton.wasPressedThisFrame;

            return Input.GetMouseButtonDown(0);
        }

        private static bool TryGetMousePosition(out Vector2 position)
        {
            if (Mouse.current != null)
            {
                position = Mouse.current.position.ReadValue();
                return true;
            }

            position = Input.mousePosition;
            return true;
        }
    }
}
