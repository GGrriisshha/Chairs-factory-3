using System;
using System.Linq;
using Chairs.Items;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chairs.Inventory
{
    public class PlayerSlotTooltipManager : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private VisualTreeAsset template;
        [SerializeField] private Camera camera;

        private ItemRepresentation _representation;
        private VisualElement _parent;
        
        private void OnEnable() => PlayerInventoryController.OnPlayerSlotRepresentationChanged += PlayerSlotRepresentationChanged;
        private void OnDisable() =>  PlayerInventoryController.OnPlayerSlotRepresentationChanged -= PlayerSlotRepresentationChanged;

        private void PlayerSlotRepresentationChanged(ItemRepresentation representation)
        {
            _representation = representation;
            RefreshTooltip();
        }

        private void RefreshTooltip()
        {
            if (_parent != null)
            {
                document.rootVisualElement.Remove(_parent);
                _parent = null;
            }

            if (PlayerInventoryController.PlayerSlot.Item == null)
                return;

            _parent = template.Instantiate();
            _parent.style.position = Position.Absolute;
            document.rootVisualElement.Add(_parent);

            _parent.Q<Label>("slot-amount").text = PlayerInventoryController.PlayerSlot.Amount.ToString();
        }

        private void Update()
        {
            if (PlayerInventoryController.PlayerSlot.Item == null)
                return;
            
            var bounds = _representation.Renderer.bounds;
            var points = new Vector3[]
            {
                new (bounds.min.x, bounds.min.y, bounds.min.z),
                new (bounds.min.x, bounds.min.y, bounds.max.z),
                new (bounds.min.x, bounds.max.y, bounds.min.z),
                new (bounds.min.x, bounds.max.y, bounds.max.z),
                new (bounds.max.x, bounds.min.y, bounds.min.z),
                new (bounds.max.x, bounds.min.y, bounds.max.z),
                new (bounds.max.x, bounds.max.y, bounds.min.z),
                new (bounds.max.x, bounds.max.y, bounds.max.z),
            };

            var maxPoint = new Vector2(-1, -1); 
            maxPoint = points.Aggregate(maxPoint, (current, point) => GetMaxScreenPoint(point, current));

            maxPoint = new Vector2(maxPoint.x, Screen.height - maxPoint.y);

            _parent.style.translate = maxPoint;
        }

        private Vector2 GetMaxScreenPoint(Vector3 worldPoint, Vector2 previousScreenPoint)
        {
            var screenPoint = camera.WorldToScreenPoint(worldPoint);
            return new Vector2(Mathf.Max(screenPoint.x, previousScreenPoint.x), Mathf.Max(screenPoint.y, previousScreenPoint.y));
        }
    }
}