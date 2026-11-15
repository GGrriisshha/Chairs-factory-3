using UnityEngine;

namespace UIWindows
{
    public class TransformFollowable : MonoBehaviour, IFollowable
    {
        [SerializeField] private Transform positionTransform;
        
        public Vector3 CurrentPosition => positionTransform.position;
        public bool Show { get; private set; }

        private void OnBecameInvisible() => Show = false;
        private void OnBecameVisible() => Show = true;
    }
}