using System;
using UnityEngine;

namespace Chairs.Items
{
    [Serializable]
    public class PotionPath
    {
        [Header("Info"), SerializeField] private Vector2[] points;
        [SerializeField, Min(0)] private float speed = 1;

        #if UNITY_EDITOR
        [Header("Drawing"), SerializeField, Min(0)] private float size = .01f;
        
        public void DrawGizmos(Vector3 root)
        {
            var pixelSize = size * 100;
            
            Gizmos.color = Color.yellow;
            var right = Vector3.right * pixelSize;
            var forward = Vector3.forward * pixelSize;
            Gizmos.DrawLine(root + Vector3.zero, root + forward);
            Gizmos.DrawLine(root + forward, root + forward + right);
            Gizmos.DrawLine(root + forward + right, root + right);
            Gizmos.DrawLine(root + right, root + Vector3.zero);
            
            Gizmos.color = Color.white;
            foreach (var point in points)
            {
                Gizmos.DrawWireSphere(root + GetCorrectPointWorldPosition(point), .1f);
            }
            Gizmos.color = Color.green;
            for (var i = 0; i < points.Length - 1; i++)
            {
                Gizmos.DrawLine(root + GetCorrectPointWorldPosition(points[i]), root + GetCorrectPointWorldPosition(points[i + 1]));
            }
        }

        private Vector3 GetCorrectPointWorldPosition(Vector2 point) => new Vector3(point.x, 0, point.y) * size;
        
        public void SetPoints(Vector2[] newPoints) => points = newPoints;

#endif

        public Vector2[] Points => points;
        public float Speed => speed;
    }
}