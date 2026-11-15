using System;
using UnityEngine;

namespace Chairs.Interactives
{
    public abstract class Interactive : MonoBehaviour, IInteractive
    {
        [SerializeField] private bool canBeInteracted = true;
        [SerializeField] private Transform rootTransform;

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

        public bool OnScreen { get; private set; }

        public event Action OnInteracted;
        public event Action<IInteractive> ActivityUpdated;

        public void Interact()
        {
            OnInteracted?.Invoke();
        }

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