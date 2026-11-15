using System;

namespace Chairs.Interactives
{
    public interface IInteractive
    {
        public bool CanBeInteracted { get; }
        public bool OnScreen { get; }
        public event Action Interact;
    }
}