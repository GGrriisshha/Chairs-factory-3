using UnityEngine;

namespace Chairs.Interactives
{
    public class LineTooltipTarget : MonoBehaviour, ILineTooltipTarget
    {
        [SerializeField] private bool showTooltip = true;
        
        public Vector3 Position => transform.position;
        public bool ShowTooltip => showTooltip;
        public bool OnScreen { get; private set; }

        private void OnBecameVisible() =>  OnScreen = true;
        private void OnBecameInvisible() => OnScreen = false;
    }
}