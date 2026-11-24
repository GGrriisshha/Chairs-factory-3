using System.Collections.Generic;
using System.Linq;
using Endings;
using UIWindows;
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
        
        private List<Interactive> _interactives;
        private List<Interactive> _activeInteractives;

        private Interactive _pointerOnInteractive;

        private bool _pointerOnWindow;

        private void Awake()
        {
            _instance = this;
            SetInteractivesList();
            
            UIWindowView.OnPointerEntered += _ => _pointerOnWindow = true;
            UIWindowView.OnPointerExited += _ => _pointerOnWindow = false;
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
            if (EndingsManager.GameEnded)
                return;
            UpdateOutline();
            UpdateInteraction();
        }

        private void UpdateOutline()
        {
            if (RaycastInteractive(out var interactive, out var hit))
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
            UpdateWasPressed();
            UpdatePressing();
            UpdateFinishedPressing();
        }

        private void UpdateWasPressed()
        {
            var mouseId = Mouse.current.leftButton.wasPressedThisFrame ? 0 :
                Mouse.current.rightButton.wasPressedThisFrame ? 1 : -1;

            if (mouseId == -1 || !RaycastInteractive(out var interactive, out var hit))
                return;
            
            interactive.InteractWasPressed(mouseId, hit);
        }

        private void UpdatePressing()
        {
            var mouseId = Mouse.current.leftButton.isPressed ? 0 :
                Mouse.current.rightButton.isPressed ? 1 : -1;

            if (mouseId == -1 || !RaycastInteractive(out var interactive, out var hit))
                return;
            
            interactive.InteractPressing(mouseId, hit);
        }
        
        private void UpdateFinishedPressing()
        {
            var mouseId = Mouse.current.leftButton.wasReleasedThisFrame ? 0 :
                Mouse.current.rightButton.wasReleasedThisFrame ? 1 : -1;

            if (mouseId == -1 || !RaycastInteractive(out var interactive, out var hit))
                return;
            
            interactive.InteractFinishedPressing(mouseId, hit);
        }
        
        private bool RaycastInteractive(out Interactive interactive, out RaycastHit raycastHit)
        {
            var ray = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (!_pointerOnWindow && Physics.Raycast(ray, out var hit, 1000, interactionLayer) &&
                hit.transform.TryGetComponent<Interactive>(out var i) &&
                i.CanBeInteracted)
            {
                interactive = i;
                raycastHit = hit;
                return true;
            }

            interactive = null;
            raycastHit = default;
            return false;
        }
    }
}