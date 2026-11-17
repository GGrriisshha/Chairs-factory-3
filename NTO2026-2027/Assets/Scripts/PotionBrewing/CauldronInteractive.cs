using Chairs.Interactives;

namespace Chairs.PotionBrewing
{
    public class CauldronInteractive : Interactive
    {
        private void OnEnable() => OnInteracted -= Interacted;
        private void OnDisable() => OnInteracted += Interacted;

        private void Interacted(int mouseId)
        {
            
        }
    }
}