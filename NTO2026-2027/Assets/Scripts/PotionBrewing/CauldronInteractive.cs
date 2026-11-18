using Chairs.Interactives;
using UIWindows;
using UnityEngine;

namespace Chairs.PotionBrewing
{
    public class CauldronInteractive : Interactive
    {
        [SerializeField] private CauldronConfig config;
        
        private void OnEnable() => OnInteracted += Interacted;
        private void OnDisable() => OnInteracted -= Interacted;

        private void Interacted(int mouseId)
        {
            UIWindowsParentController.OpenWindow(new CauldronUIController(config));
        }
    }
}