using Chairs.Dialogues;
using UIWindows;

namespace Chairs.Visiters
{
    public class DialogueVisiter : Visiter
    {
        public DialogueVisiter(string name, Dialogue startDialogue, Dialogue endDialogue) : 
            base(name, startDialogue, endDialogue){}
        public override void LogicStateBegan(TransformFollowable followable){}
        public override bool CanBeginEndState() => true;
        public override void LogicStateEnded(){}
    }
}