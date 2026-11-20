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

        public event Action<int, RaycastHit> OnWasPressed;
        public event Action<int, RaycastHit> OnPressing;
        public event Action<int, RaycastHit> OnFinishedPressing;
        public event Action<IInteractive> ActivityUpdated;

        public void PointerEntered();
        public void PointerExited();
    }
}