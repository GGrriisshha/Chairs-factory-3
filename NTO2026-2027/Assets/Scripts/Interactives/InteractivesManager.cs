using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Chairs.Interactives
{
    public class InteractivesManager : MonoBehaviour
    {
        private static InteractivesManager _instance;
        
        [Header("Links"), SerializeField] private UIDocument document;
        [SerializeField] private Camera camera;

        [Header("Interaction"), SerializeField] private LayerMask interactionLayer;
        [SerializeField, Min(0.01f)] private float maxInteractionRayLength;
        
        [Header("Line Tooltip"), SerializeField] private VisualTreeAsset lineTooltipTemplate;
        [SerializeField, Min(1)] private float lineTooltipMaxLength;
        
        private List<Interactive> _interactives;
        private List<Interactive> _activeInteractives;

        private Interactive _pointerOnInteractive;

        private VisualElement _tooltipParent;
        private VisualElement _tooltipContent;

        private void Awake()
        {
            _instance = this;
            SetInteractivesList();
            SetTooltipParent();
        }

        private void SetTooltipParent()
        {
            _tooltipParent = new VisualElement
            {
                name = "tooltip-parent",
                style =
                {
                    position = Position.Absolute
                }
            };
            document.rootVisualElement.Add(_tooltipParent);

            _tooltipContent = new VisualElement
            {
                name = "tooltip-content"
            };
            _tooltipParent.Add(_tooltipContent);
            
            UpdateTooltipParentPosition();
            UpdateLineTooltips();
        }
        
        public static void SetInteractivesList()
        {
            if (_instance._interactives is { Count: > 0 })
            {
                foreach (var interactive in _instance._interactives)
                {
                    interactive.ActivityUpdated -= _instance.ActivityUpdated;
                }
            }
            _instance._interactives = FindObjectsByType<Interactive>().ToList();
            foreach (var interactive in _instance._interactives)
            {
                interactive.ActivityUpdated += _instance.ActivityUpdated;
            }
            _instance.SetActiveInteractives();
        }

        private void SetActiveInteractives()
        {
            _activeInteractives = _interactives.Where(i => i.CanBeInteracted && i.OnScreen).ToList();
        }

        private void ActivityUpdated(IInteractive interactive)
        {
            if (interactive.OnScreen && interactive.CanBeInteracted)
                _activeInteractives.Add((Interactive)interactive);
            else
                _activeInteractives.Remove((Interactive)interactive);
        }
        
        private void Update()
        {
            UpdateTooltipParentPosition();
            UpdateLineTooltips();
            UpdateOutline();
            UpdateInteraction();
        }

        private void UpdateTooltipParentPosition()
        {
            _tooltipParent.style.translate = GetMouseScreenPosition();
        }
        
        private void UpdateLineTooltips()
        {
            _tooltipContent.Clear();
            _activeInteractives.ForEach(UpdateLineTooltip);
        }

        private void UpdateLineTooltip(Interactive interactive)
        {
            var (angle, length) = GetTooltipAngleAndLength(interactive);
            
            var templateContainer = lineTooltipTemplate.Instantiate();
            _tooltipContent.Add(templateContainer);
            
            var tooltip = templateContainer.Q("tooltip");
            tooltip.style.width = length;
            tooltip.style.maxWidth = length;
            tooltip.style.minWidth = length;
            tooltip.style.rotate = new StyleRotate(Quaternion.Euler(0, 0, angle));
        }

        private (float, float) GetTooltipAngleAndLength(Interactive interactive)
        {
            var interactiveScreenPosition = GetObjectScreenPosition(interactive.Transform.position);
            
            var mousePosition = GetMouseScreenPosition();
            
            var distance = Mathf.Min(lineTooltipMaxLength, Vector2.Distance(interactiveScreenPosition, mousePosition));
            if (Mathf.Approximately(interactiveScreenPosition.x, mousePosition.x))
                return (distance, interactiveScreenPosition.y > mousePosition.y ? -90 : 90);
            
            var tan = (interactiveScreenPosition.y - mousePosition.y) / (interactiveScreenPosition.x - mousePosition.x);
            var angle = Mathf.Atan(tan) * Mathf.Rad2Deg;

            if (mousePosition.x > interactiveScreenPosition.x)
                angle += 180;

            return (angle, distance);
        }

        private Vector2 GetMouseScreenPosition()
        {
            var mousePosition = Mouse.current.position.ReadValue();
            return new Vector2(mousePosition.x, Screen.height - mousePosition.y);
        }

        private Vector2 GetObjectScreenPosition(Vector3 position)
        {
            var screenPosition = camera.WorldToScreenPoint(position);
            return new Vector2(screenPosition.x, Screen.height - screenPosition.y);
        }

        private void UpdateOutline()
        {
            if (RaycastInteractive(out var interactive))
            {
                if (interactive == _pointerOnInteractive) return;
                _pointerOnInteractive?.PointerExited();
                interactive.PointerEntered();
                _pointerOnInteractive = interactive;
            }
            else
            {
                _pointerOnInteractive?.PointerExited();
                _pointerOnInteractive = null;
            }
        }
        
        private void UpdateInteraction()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
                TryToInteract();
        }

        private void TryToInteract()
        {
            if (RaycastInteractive(out var interactive))
                interactive.Interact();
        }

        private bool RaycastInteractive(out Interactive interactive)
        {
            var ray = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out var hit, maxInteractionRayLength, interactionLayer) &&
                hit.transform.TryGetComponent<Interactive>(out var i) &&
                i.CanBeInteracted)
            {
                interactive = i;
                return true;
            }

            interactive = null;
            return false;
        }
    }
}