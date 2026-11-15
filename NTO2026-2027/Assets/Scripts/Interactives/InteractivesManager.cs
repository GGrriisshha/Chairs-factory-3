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
        
        private List<Interactive> _interactives;
        private List<Interactive> _activeInteractives;

        private Interactive _pointerOnInteractive;

        private void Awake()
        {
            _instance = this;
            SetInteractivesList();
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
            UpdateOutline();
            UpdateInteraction();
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