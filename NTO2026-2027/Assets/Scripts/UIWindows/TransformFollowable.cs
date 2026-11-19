using System;
using UnityEngine;

namespace UIWindows
{
    public class TransformFollowable : MonoBehaviour, IFollowable
    {
        [SerializeField] private Transform positionTransform;

        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
        }

        private void Update()
        {
            var angle = GetAngle();
            Show = angle <= 90;
        }

        public Vector3 CurrentPosition => positionTransform.position;
        public bool Show { get; private set; }

        private float GetAngle()
        {
            var direction = (positionTransform.position - _camera.transform.position).normalized;
            var cameraForward = _camera.transform.forward;
            return Vector3.Angle(direction, cameraForward);
        }
    }
}