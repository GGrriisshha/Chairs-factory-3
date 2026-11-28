using System;
using Endings;
using UIWindows;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chairs.MovingTool
{
    public class MovingToolsManager : MonoBehaviour
    {
        [SerializeField] private Camera camera;
        [SerializeField] private LayerMask raycastLayerMask;
        [SerializeField] private float planeHeight;

        private bool _pointerOnWindow;
        
        private bool _moving;
        private MovingTool _currentTool;
        private Vector3 _planeLocalHitPoint;

        private MovingTool _outlined;

        private void Awake()
        {
            UIWindowView.OnPointerEntered += _ => _pointerOnWindow = true;
            UIWindowView.OnPointerExited += _ => _pointerOnWindow = false;
        }

        private void Update()
        {
            if (EndingsManager.GameEnded)
                return;
            UpdateOutline();
            UpdateNoTool();
            UpdateCurrentTool();
        }

        private void UpdateCurrentTool()
        {
            if (!_moving || _pointerOnWindow)
                return;

            if (Mouse.current.leftButton.isPressed)
            {
                var hitWithPlane = HitWithPlane();
                if (hitWithPlane != Vector3.up * 1000)
                {
                    var positionToSet = hitWithPlane + _planeLocalHitPoint;

                    var localPositionToSet = positionToSet - _currentTool.Target.position;
                    if (localPositionToSet.magnitude > _currentTool.MaxVelocity)
                        localPositionToSet = localPositionToSet.normalized * _currentTool.MaxVelocity;
                    positionToSet = localPositionToSet + _currentTool.Target.position;

                    var localCenterPosition = positionToSet - _currentTool.Center.position;
                    if (localCenterPosition.magnitude > _currentTool.MaxDistance)
                        positionToSet = _currentTool.Center.position +
                                                       localCenterPosition.normalized * _currentTool.MaxDistance;

                    _currentTool.Target.up = -(_currentTool.RotationTarget.position - positionToSet).normalized;
                    
                    var delta = positionToSet - _currentTool.Target.position;
                    _currentTool.Target.position = positionToSet;
                    
                    _currentTool.Change(delta.magnitude);
                }
            }

            if (!Mouse.current.leftButton.wasReleasedThisFrame) return;
            
            _moving = false;
            _currentTool.Outline.enabled = false;
            if (_currentTool.MovingSource != null)
                _currentTool.MovingSource.Stop();
            _currentTool = null;
        }

        private void UpdateNoTool()
        {
            if (_moving || _pointerOnWindow || !Mouse.current.leftButton.wasPressedThisFrame || !RaycastMovingTool(out var tool))
                return;

            _moving = true;
            _currentTool = tool;
            _currentTool.Outline.enabled = true;
            _outlined = null;

            var hitWithPlane = HitWithPlane();
            if (hitWithPlane == Vector3.up * 1000)
                throw new Exception();
            _planeLocalHitPoint = _currentTool.Target.position - hitWithPlane;
            
            if (_currentTool.MovingSource != null)
                _currentTool.MovingSource.Play();
        }

        private void UpdateOutline()
        {
            if (_moving || _pointerOnWindow)
                return;

            RaycastMovingTool(out var tool);
            if (tool == _outlined)
                return;
            
            if (_outlined != null)
                _outlined.Outline.enabled = false;

            if (tool != null)
                tool.Outline.enabled = true;
            
            _outlined = tool;
        }

        private bool RaycastMovingTool(out MovingTool tool)
        {
            var ray = GetRay();
            tool = null;
            return Physics.Raycast(ray, out var hit, float.MaxValue, raycastLayerMask) &&
                   hit.transform.TryGetComponent(out tool);
        }

        private Vector3 HitWithPlane()
        {
            var plane = new Plane(Vector3.up, planeHeight);
            var ray = GetRay();
            return plane.Raycast(ray, out var hit) ? ray.GetPoint(hit) : Vector3.up * 1000;
        }
        
        private Ray GetRay() => camera.ScreenPointToRay(Mouse.current.position.ReadValue());
    }
}