using System;
using UnityEngine;

namespace Chairs.PotionBrewing
{
    [Serializable]
    public class AreaBounds
    {
        [SerializeField] private Vector2 min;
        [SerializeField] private Vector2 max;

        public Vector2 Min => min;
        public Vector2 Max => max;
        public Vector2 Center => min + (max - min) / 2f;
        
        public AreaBounds() : this(Vector2.zero, Vector2.zero) { }

        public AreaBounds(Vector2 min, Vector2 max)
        {
            this.min = min;
            this.max = max;
        }
        
        public bool IsInside(Vector2 point) =>
            point.x >= min.x && point.x <= max.x && 
            point.y >= min.y && point.y <= max.y;
    }
}