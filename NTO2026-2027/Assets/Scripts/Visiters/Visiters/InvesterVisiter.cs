using Chairs.Dialogues;
using UIWindows;

namespace Chairs.Visiters
{
    public class InvesterVisiter : Visiter
    {
        private readonly int _coinsPerReputation;

        public InvesterVisiter(string name, Dialogue startDialogue, Dialogue endDialogue, int coinsPerReputation) : base(name, startDialogue, endDialogue)
        {
            _coinsPerReputation = coinsPerReputation;
        }

        public override void LogicStateBegan(TransformFollowable uiTransformFollowable)
        {
            VisitersManager.Coins += _coinsPerReputation * VisitersManager.Reputation;
        }

        public override bool CanBeginEndState() => true;
        public override void LogicStateEnded(){}
    }
}