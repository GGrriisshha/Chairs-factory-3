using UnityEngine;

namespace CameraControl
{
    public class CameraFocusTarget : MonoBehaviour
    {
        [SerializeField] private Transform cameraPoint;

        public Transform CameraPoint => cameraPoint != null ? cameraPoint : transform;

        private void Reset()
        {
            var child = transform.Find("CameraPoint");
            if (child != null)
                cameraPoint = child;
        }
    }
}
