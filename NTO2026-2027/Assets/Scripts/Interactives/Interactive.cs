using System;
using UnityEngine;

namespace Chairs.Interactives
{
    public abstract class Interactive : MonoBehaviour, IInteractive
    {
        [SerializeField] protected bool canBeInteracted = true;
        public bool CanBeInteracted => canBeInteracted;

        private bool _onScreen;
        public bool OnScreen => _onScreen;

        public event Action Interact;

        private void OnEnable() => Interact += OnInteract;
        private void OnDisable() => Interact -= OnInteract;

        protected abstract void OnInteract();

        private void OnBecameInvisible() => _onScreen = false;
        private void OnBecameVisible() => _onScreen = true;
    }
}