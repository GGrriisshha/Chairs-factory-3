using UnityEngine;

namespace Chairs.Interactives
{
    public class DebugInteractive : Interactive
    {
        protected override void OnInteract()
        {
            Debug.Log($"Interacted {name}");
        }
    }
}