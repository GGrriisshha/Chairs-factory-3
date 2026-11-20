using UnityEngine;

namespace Chairs.Interactives
{
    public class DebugInteractive : Interactive
    {
        [Header("Debug"), SerializeField] private string log;
        
        private void OnEnable() => OnWasPressed += Log;
        private void OnDisable() => OnWasPressed -= Log;
        
        private void Log(int buttonId, RaycastHit hit) => Debug.Log($"Message: {log}, Button: {buttonId}");
    }
}