using System;
using Items.ScriptableObjects;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Chairs.Items
{
    public class PotionPathEditor : MonoBehaviour
    {
        #if UNITY_EDITOR

        [SerializeField] private ItemConfig item;
        [SerializeField, Min(0)] private float size = .01f;
        [SerializeField] private bool drawGizmos = true;

        private Transform _parent;
        
        private void OnValidate()
        {
            if (item == null || !item.IsPotionIngredient)
                Debug.LogError("Item is null");
        }
        
        public void ScanFromConfig()
        {
            Clear();
            _parent = new GameObject("Parent").transform;
            _parent.parent = transform;
            _parent.localPosition = Vector3.zero;

            for (var i = 0; i < item.Path.Points.Length; i++)
            {
                var point = item.Path.Points[i];
                var sizedPoint = point * size;
                var instance = new GameObject($"Point {i}").transform;
                instance.parent = _parent;
                instance.localPosition = new Vector3(sizedPoint.x, 0, sizedPoint.y);
            }
        }
        
        public void Apply()
        {
            if (_parent == null)
                throw new Exception();

            var points = new Vector2[_parent.childCount];
            for (var i = 0; i < _parent.childCount; i++)
            {
                var point = _parent.GetChild(i).position / size;
                points[i] = new Vector2(point.x, point.z);
            }
            item.Path.SetPoints(points);
            
            EditorUtility.SetDirty(item);
        }
        
        public void Clear()
        {
            if (_parent != null)
                DestroyImmediate(_parent.gameObject);
        }

        private void OnDrawGizmos()
        {
            if (!drawGizmos || _parent == null)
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
            
            if (_parent.childCount == 0)
                return;

            Gizmos.color = Color.white;
            for (var i = 0; i < _parent.childCount; i++)
            {
                Gizmos.DrawWireSphere(_parent.GetChild(i).position, 0.1f);
            }

            Gizmos.color = Color.green;
            for (var i = 0; i < _parent.childCount - 1; i++)
            {
                Gizmos.DrawLine(_parent.GetChild(i).position, _parent.GetChild(i + 1).position);
            }
        }

#endif
    }
    
    #if UNITY_EDITOR
    [CustomEditor(typeof(PotionPathEditor))]
    public class PotionPathEditorEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            var targetEditor = (PotionPathEditor)target;
            
            base.OnInspectorGUI();
            
            if (GUILayout.Button("Scan"))
                targetEditor.ScanFromConfig();
            if (GUILayout.Button("Apply"))
                targetEditor.Apply();
            if (GUILayout.Button("Clear"))
                targetEditor.Clear();
        }
    } 
    #endif
}