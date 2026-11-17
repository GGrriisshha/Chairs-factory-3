using System;
using UnityEngine;

namespace Chairs.Interactives
{
    public interface IInteractive
    {
        public bool CanBeInteracted { get; }
        public bool OnScreen { get; }
        public Transform Transform { get; }
        public Outline Outline { get; }

        public event Action<int> OnInteracted;
        public event Action<IInteractive> ActivityUpdated;

        public void PointerEntered();
        public void PointerExited();
    }
}