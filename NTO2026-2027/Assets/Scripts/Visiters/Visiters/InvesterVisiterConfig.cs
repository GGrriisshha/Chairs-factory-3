using UnityEngine;

namespace Chairs.Visiters
{
    [CreateAssetMenu(fileName = "New Invester Config", menuName = "Chairs/Mechanics/Visiters/Invester")]
    public class InvesterVisiterConfig : VisiterConfig
    {
        [Header("Invester"), SerializeField] private int coinsPerReputation;

        public override Visiter GetVisiter() => new InvesterVisiter(visiterName, GetRandomStartDialogue(),
            GetRandomEndDialogue(), coinsPerReputation);
    }
}