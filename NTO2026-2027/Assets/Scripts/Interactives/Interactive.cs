using System;
using UnityEngine;

namespace Chairs.Interactives
{
    public abstract class Interactive : MonoBehaviour, IInteractive
    {
        [SerializeField] private bool canBeInteracted = true;
        [SerializeField] private Transform rootTransform;
        [SerializeField] private Outline outline;

        public bool CanBeInteracted
        {
            get => canBeInteracted;
            protected set
            {
                canBeInteracted = value;
                ActivityUpdated?.Invoke(this);
            }
        }
        public Transform Transform => rootTransform;
        public Outline Outline => outline;

        public bool OnScreen { get; private set; }

        public event Action<int, RaycastHit> OnWasPressed;
        public event Action<int, RaycastHit> OnPressing;
        public event Action<int, RaycastHit> OnFinishedPressing;
        public event Action<IInteractive> ActivityUpdated;

        public void PointerEntered() => Outline.enabled = true;
        public void PointerExited() => Outline.enabled = false;
        
        public void InteractWasPressed(int buttonId, RaycastHit hit) => OnWasPressed?.Invoke(buttonId, hit);
        public void InteractPressing(int buttonId, RaycastHit hit) => OnPressing?.Invoke(buttonId, hit);
        public void InteractFinishedPressing(int buttonId, RaycastHit hit) => OnFinishedPressing?.Invoke(buttonId, hit);

        private void OnBecameVisible() => SetOnScreen(true);
        private void OnBecameInvisible() => SetOnScreen(false);

        private void SetOnScreen(bool onScreen)
        {
            OnScreen = onScreen;
            ActivityUpdated?.Invoke(this);
        }

        private void OnValidate() => ActivityUpdated?.Invoke(this);
    }
}