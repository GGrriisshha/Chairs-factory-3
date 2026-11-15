using UnityEngine;

namespace Chairs.Interactives
{
    public interface ILineTooltipTarget
    {
        public Vector3 Position { get; }
        public bool ShowTooltip { get; }
        public bool OnScreen { get; }
    }
}