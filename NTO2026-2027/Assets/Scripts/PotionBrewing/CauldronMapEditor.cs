using System.Collections.Generic;
using System.Linq;
using Chairs.Items;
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
        [SerializeField, Min(3)] private int circlesResolution = 20;
        [SerializeField] private bool drawGizmos = true;

        private Transform _parent;
        private Transform _areasParent;
        private Transform _potionsParent;
        private Transform _mapBoundsParent;
        private BoundsInfo _mapBounds;
        private readonly List<BoundsInfo> _areas = new List<BoundsInfo>();
        private readonly List<PotionRadiusInfo> _potions = new List<PotionRadiusInfo>();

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

        private class PotionRadiusInfo
        {
            public readonly Transform Center;
            public readonly Transform RadiusSetter;

            public static PotionRadiusInfo CreateForParent(Transform parent, string centerName)
            {
                var center = new GameObject(centerName).transform;
                center.parent = parent;
                var radiusSetter = new GameObject("Radius Setter").transform;
                radiusSetter.parent = center;
                
                center.localPosition = Vector3.zero;
                radiusSetter.localPosition = Vector3.zero;

                return new PotionRadiusInfo(center, radiusSetter);
            }

            public PotionRadiusInfo(Transform center, Transform radiusSetter)
            {
                Center = center;
                RadiusSetter = radiusSetter;
            }

            public float GetRadius() => RadiusSetter.localPosition.magnitude;
            public Vector2 GetPosition() => new Vector2(Center.position.x, Center.position.z);
        }

        public void Clear()
        {
            DestroyParent();
            
            _areas.Clear();
            _potions.Clear();

            _parent = new GameObject("Parent").transform;
            _parent.parent = transform;
            _parent.localPosition = Vector3.zero;

            _areasParent = new GameObject("Areas").transform;
            _areasParent.parent = _parent;
            _areasParent.localPosition = Vector3.zero;
            
            _potionsParent = new GameObject("Potions").transform;
            _potionsParent.parent = _parent;
            _potionsParent.localPosition = Vector3.zero;
            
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
            config.SetPotions(_potions.Select(p => (p.GetPosition() / size, p.GetRadius() / size)).ToArray());
            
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
                parent.parent = _areasParent;
                parent.localPosition = new Vector3(area.Center.x, 0, area.Center.y) * size;

                var bound = BoundsInfo.CreateForParent(parent);
                bound.Corner1.position =  _areasParent.position + new Vector3(area.Min.x * size, 0, area.Min.y * size);
                bound.Corner2.position =  _areasParent.position + new Vector3(area.Max.x * size, 0, area.Max.y * size);
                
                _areas.Add(bound);
            }

            foreach (var potion in config.Potions)
            {
                var potionInfo = PotionRadiusInfo.CreateForParent(_potionsParent, potion.Id);
                potionInfo.Center.position = new Vector3(potion.BrewingCenter.x, 0, potion.BrewingCenter.y) * size;
                potionInfo.RadiusSetter.localPosition = Vector3.forward * (potion.BrewingSuccessRadius * size);
                
                _potions.Add(potionInfo);
            }
        }

        public void UpdateAreas()
        {
            _areas.Clear();
            _potions.Clear();
            
            for (var i = 0; i < _areasParent.childCount; i++)
            {
                var child = _areasParent.GetChild(i);
                _areas.Add(new BoundsInfo(child.GetChild(0), child.GetChild(1)));
            }

            for (var i = 0; i < _potionsParent.childCount; i++)
            {
                var child = _potionsParent.GetChild(i);
                _potions.Add(new PotionRadiusInfo(child.GetChild(0), child.GetChild(0).GetChild(0)));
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

            DrawCircle(_mapBounds.GetMinPos2D() + (_mapBounds.GetMaxPos2D() - _mapBounds.GetMinPos2D()) * .5f,
                pointerSize * .5f, Color.white);
            
            _mapBounds.DrawGizmos(Color.green);
            foreach (var area in _areas)
            {
                area.DrawGizmos(Color.red);
            }

            foreach (var potion in _potions)
            {
                DrawCircle(new Vector2(potion.Center.position.x, potion.Center.position.z), 5, Color.blue);
                DrawCircle(new Vector2(potion.Center.position.x, potion.Center.position.z), potion.GetRadius() / size, Color.lightBlue);
            }
        }

        private void DrawCircle(Vector2 center, float radius, Color color)
        {
            var deltaAngle = 360f / circlesResolution;

            Gizmos.color = color;
            for (var i = 0; i < circlesResolution - 1; i++)
            {
                var rotatedRadius1 = Quaternion.Euler(0, deltaAngle * i, 0) * Vector3.forward * radius * size;
                var rotatedRadius2 = Quaternion.Euler(0, deltaAngle * (i + 1), 0) * Vector3.forward * radius * size;
                var pos1 = center + new Vector2(rotatedRadius1.x, rotatedRadius1.z);
                var pos2 = center + new Vector2(rotatedRadius2.x, rotatedRadius2.z);
                Gizmos.DrawLine(new Vector3(pos1.x, 0, pos1.y), new Vector3(pos2.x, 0, pos2.y));
            }
            
            var rotatedRadiusEnd = Quaternion.Euler(0, deltaAngle * (circlesResolution - 1), 0) * Vector3.forward * radius * size;
            var rotatedRadiusBeginning = Vector3.forward * radius * size;
            var posEnd = center + new Vector2(rotatedRadiusEnd.x, rotatedRadiusEnd.z);
            var posBeginning = center + new Vector2(rotatedRadiusBeginning.x, rotatedRadiusBeginning.z);
            Gizmos.DrawLine(new Vector3(posEnd.x, 0, posEnd.y), new Vector3(posBeginning.x, 0, posBeginning.y));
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