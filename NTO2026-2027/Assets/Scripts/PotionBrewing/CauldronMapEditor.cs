using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Chairs.PotionBrewing
{
    public class CauldronMapEditor : MonoBehaviour
    {
        #if UNITY_EDITOR
        [SerializeField] private CauldronConfig config;
        [SerializeField, Min(0)] private float size = .1f;
        [SerializeField, Min(0)] private float pointerSize = 20;
        [SerializeField] private bool drawGizmos = true;

        private Transform _parent;
        private Transform _mapBoundsParent;
        private BoundsInfo _mapBounds;
        private readonly List<BoundsInfo> _areas = new List<BoundsInfo>();

        private class BoundsInfo
        {
            public readonly Transform Corner1;
            public readonly Transform Corner2;

            public static BoundsInfo CreateForParent(Transform parent)
            {
                var corner1 = new GameObject("Corner1").transform;
                var corner2 = new GameObject("Corner2").transform;
                corner1.parent = parent;
                corner2.parent = parent;
                corner1.localPosition = Vector3.zero;
                corner2.localPosition = Vector3.zero;
                return new BoundsInfo(corner1, corner2);
            }
            
            public BoundsInfo(Transform corner1, Transform corner2)
            {
                Corner1 = corner1;
                Corner2 = corner2;
            }

            public Vector3 GetMinPos() =>
                new Vector3(
                    Mathf.Min(Corner1.position.x, Corner2.position.x),
                    Mathf.Min(Corner1.position.y, Corner2.position.y),
                    Mathf.Min(Corner1.position.z, Corner2.position.z));
            
            public Vector3 GetMaxPos() =>
                new Vector3(
                    Mathf.Max(Corner1.position.x, Corner2.position.x),
                    Mathf.Max(Corner1.position.y, Corner2.position.y),
                    Mathf.Max(Corner1.position.z, Corner2.position.z));

            public Vector2 GetMinPos2D() =>
                new Vector2(
                    Mathf.Min(Corner1.position.x, Corner2.position.x),
                    Mathf.Min(Corner1.position.z, Corner2.position.z));
            
            public Vector2 GetMaxPos2D() =>
                new Vector2(
                    Mathf.Max(Corner1.position.x, Corner2.position.x),
                    Mathf.Max(Corner1.position.z, Corner2.position.z));

            public AreaBounds GetBounds(float size) => new AreaBounds(GetMinPos2D() / size, GetMaxPos2D() / size);

            public void DrawGizmos(Color color)
            {
                var minPos = GetMinPos2D();
                var maxPos = GetMaxPos2D();

                var minPos3D = new Vector3(minPos.x, 0, minPos.y);
                var maxPos3D = new Vector3(maxPos.x, 0, maxPos.y);

                Gizmos.color = color;
                Gizmos.DrawLine(minPos3D, new Vector3(minPos.x, 0, maxPos.y));
                Gizmos.DrawLine(new Vector3(minPos.x, 0, maxPos.y), maxPos3D);
                Gizmos.DrawLine(maxPos3D, new Vector3(maxPos.x, 0, minPos.y));
                Gizmos.DrawLine(new Vector3(maxPos.x, 0, minPos.y), minPos3D);
            }
        }

        public void Clear()
        {
            DestroyParent();
            
            _areas.Clear();

            _parent = new GameObject("Parent").transform;
            _parent.parent = transform;
            _parent.localPosition = Vector3.zero;
            
            _mapBoundsParent = new GameObject("Map Bounds").transform;
            _mapBoundsParent.parent = _parent;
            _mapBoundsParent.localPosition = Vector3.zero;
            
            _mapBounds = BoundsInfo.CreateForParent(_mapBoundsParent);
        }

        private void DestroyParent()
        {
            _parent = null;
            if (transform.childCount == 0)
                return;
            DestroyImmediate(transform.GetChild(0).gameObject);
        }

        public void Apply()
        {
            if (config == null || _parent == null)
                return;
            
            config.SetSize((_mapBounds.GetMaxPos2D() - _mapBounds.GetMinPos2D()) / size);
            config.SetAreas(_areas.Select(b => b.GetBounds(size)).ToArray());
            
            EditorUtility.SetDirty(config);
        }

        public void Scan()
        {
            if (config == null)
                return;
            
            Clear();

            _mapBounds.Corner2.position = new Vector3(config.Size.x, 0, config.Size.y) * size;

            for (var i = 0; i < config.Areas.Length; i++)
            {
                var area = config.Areas[i];
                var parent = new GameObject($"Area {i}").transform;
                parent.parent = _parent;
                parent.localPosition = new Vector3(area.Center.x, 0, area.Center.y);

                var bound = BoundsInfo.CreateForParent(parent);
                bound.Corner1.position =  _parent.position + new Vector3(area.Min.x * size, 0, area.Min.y * size);
                bound.Corner2.position =  _parent.position + new Vector3(area.Max.x * size, 0, area.Max.y * size);
                
                _areas.Add(bound);
            }
        }

        public void UpdateAreas()
        {
            _areas.Clear();
            
            for (var i = 0; i < _parent.childCount; i++)
            {
                var child = _parent.GetChild(i);
                if (child == _mapBoundsParent)
                    continue;
                
                _areas.Add(new BoundsInfo(child.GetChild(0), child.GetChild(1)));
            }
        }
        
        private void OnDrawGizmos()
        {
            if (!drawGizmos || config == null || _parent == null || _mapBounds == null)
                return;
            
            var root = _parent.position;
            var pixelSize = size * 100;
            
            Gizmos.color = Color.yellow;
            var right = Vector3.right * pixelSize;
            var forward = Vector3.forward * pixelSize;
            Gizmos.DrawLine(root + Vector3.zero, root + forward);
            Gizmos.DrawLine(root + forward, root + forward + right);
            Gizmos.DrawLine(root + forward + right, root + right);
            Gizmos.DrawLine(root + right, root + Vector3.zero);

            Gizmos.color = Color.white;
            var center = _mapBounds.GetMinPos2D() + (_mapBounds.GetMaxPos2D() - _mapBounds.GetMinPos2D()) * .5f;
            Gizmos.DrawWireSphere(new Vector3(center.x, 0, center.y), pointerSize * size * .5f);
            
            _mapBounds.DrawGizmos(Color.green);
            foreach (var area in _areas)
            {
                area.DrawGizmos(Color.red);
            }
        }
#endif
    }
    
    #if UNITY_EDITOR
    [CustomEditor(typeof(CauldronMapEditor))]
    public class CauldronMapEditorEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            
            var targetEditor = (CauldronMapEditor)target;
            
            if (GUILayout.Button("Update"))
                targetEditor.UpdateAreas();
            if (GUILayout.Button("Clear"))
                targetEditor.Clear();
            if (GUILayout.Button("Scan"))
                targetEditor.Scan();
            if (GUILayout.Button("Apply"))
                targetEditor.Apply();
        }
    }
    #endif
}