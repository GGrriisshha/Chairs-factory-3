using UnityEngine;

namespace Chairs.Interactives
{
    public class DebugInteractive : Interactive
    {
        [Header("Debug"), SerializeField] private string log;
        
        private void OnEnable() => OnInteracted += Log;
        private void OnDisable() => OnInteracted -= Log;
        
        private void Log(int buttonId) => Debug.Log($"Message: {log}, Button: {buttonId}");
    }
}