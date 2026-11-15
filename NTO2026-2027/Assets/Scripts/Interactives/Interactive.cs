using System;
using UnityEngine;

namespace Chairs.Interactives
{
    public abstract class Interactive : MonoBehaviour, IInteractive
    {
        [SerializeField] private bool canBeInteracted = true;
        [SerializeField] private Collider collider;

        public bool CanBeInteracted
        {
            get => canBeInteracted;
            protected set
            {
                canBeInteracted = value;
                ActivityUpdated?.Invoke(this);
            }
        }
        public Collider Collider => collider;

        public bool OnScreen { get; private set; }

        public event Action<IInteractive> Interact;
        public event Action<IInteractive> ActivityUpdated;

        private void OnEnable() => Interact += InteractFiller;
        private void OnDisable() => Interact -= InteractFiller;

        private void InteractFiller(IInteractive _) => OnInteract();
        
        protected abstract void OnInteract();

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