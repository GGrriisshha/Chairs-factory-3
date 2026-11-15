using System;
using UnityEngine;

namespace Chairs.Interactives
{
    public interface IInteractive
    {
        public bool CanBeInteracted { get; }
        public bool OnScreen { get; }
        public Collider Collider { get; }

        public event Action<IInteractive> Interact;
        public event Action<IInteractive> ActivityUpdated;
    }
}