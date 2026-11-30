using System.Collections.Generic;
using System.Linq;
using Endings;
using UIWindows;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Chairs.Interactives
{
    public class TooltipManager : MonoBehaviour
    {
        private static TooltipManager _instance;

        private static bool _showLineTooltips = true;

        public static bool ShowLineTooltips
        {
            get => _showLineTooltips;
            set
            {
                _showLineTooltips = value;
                _instance._tooltipParent.style.display = _showLineTooltips ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
        
        [SerializeField] private UIDocument document;
        [SerializeField] private Camera camera;
        [SerializeField] private VisualTreeAsset lineTooltipTemplate;
        [SerializeField, Min(1)] private float lineTooltipMaxLength = 1;
        
        private VisualElement _tooltipParent;
        private VisualElement _tooltipContent;
        
        private LineTooltipTarget[] _tooltipTargets;
        
        private List<(LineTooltipTarget, VisualElement, VisualElement)> _activeTooltips = new List<(LineTooltipTarget, VisualElement, VisualElement)>();

        private void Awake()
        {
            _showLineTooltips = true;
            _instance = this;
            SetTooltipTargets();
            SetTooltipParent();

            UIWindowView.OnPointerEntered += _ => ShowLineTooltips = false;
            UIWindowView.OnPointerExited += _ => ShowLineTooltips = true;
        }
        
        private void SetTooltipTargets() => _tooltipTargets = FindObjectsByType<LineTooltipTarget>();
        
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

        private void Update()
        {
            if (!_showLineTooltips || EndingsManager.GameEnded)
                return;
            
            UpdateTooltipParentPosition();
            UpdateLineTooltips();
        }

        private void UpdateTooltipParentPosition()
        {
            _tooltipParent.style.translate = GetMouseScreenPosition();
        }
        
        private void UpdateLineTooltips()
        {
            var tooltipsToShow = _tooltipTargets.Where(t => t.ShowTooltip && TargetOnScreen(t)).ToList();

            var tooltipsToRemove =
                _activeTooltips.Where(t => !tooltipsToShow.Contains(t.Item1)).ToList();
            while (tooltipsToRemove.Count > 0)
            {
                var tooltip = tooltipsToRemove.First();
                _tooltipContent.Remove(tooltip.Item2);
                _activeTooltips.Remove(tooltip);
                tooltipsToRemove.RemoveAt(0);
            }

            var tooltipsToAdd =
                tooltipsToShow.Where(t => !_activeTooltips.Exists(c => c.Item1 == t));
            foreach (var tooltip in tooltipsToAdd)
            {
                var templateContainer = lineTooltipTemplate.Instantiate();
                var tooltipElement = templateContainer.Q("tooltip");
                _tooltipContent.Add(templateContainer);
                _activeTooltips.Add((tooltip, templateContainer, tooltipElement));
            }

            foreach (var activeTooltip in _activeTooltips)
            {
                var (angle, length) = GetTooltipAngleAndLength(activeTooltip.Item1);
            
                activeTooltip.Item3.style.width = length;
                activeTooltip.Item3.style.maxWidth = length;
                activeTooltip.Item3.style.minWidth = length;
                activeTooltip.Item3.style.rotate = new StyleRotate(Quaternion.Euler(0, 0, angle));
            }
        }

        private bool TargetOnScreen(LineTooltipTarget target)
        {
            var position = target.Position;
            var direction = (position - camera.transform.position).normalized;
            var angle = Vector3.Angle(direction, camera.transform.forward);
            return angle <= camera.fieldOfView;
        }

        private (float, float) GetTooltipAngleAndLength(LineTooltipTarget target)
        {
            var targetScreenPosition = GetObjectScreenPosition(target.Position);
            
            var mousePosition = GetMouseScreenPosition();
            
            var distance = Mathf.Min(lineTooltipMaxLength, Vector2.Distance(targetScreenPosition, mousePosition));
            if (Mathf.Approximately(targetScreenPosition.x, mousePosition.x))
                return (distance, targetScreenPosition.y > mousePosition.y ? -90 : 90);
            
            var tan = (targetScreenPosition.y - mousePosition.y) / (targetScreenPosition.x - mousePosition.x);
            var angle = Mathf.Atan(tan) * Mathf.Rad2Deg;

            if (mousePosition.x > targetScreenPosition.x)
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
    }
}