using Chairs.Dialogues;
using UIWindows;

namespace Chairs.Visiters
{
    public abstract class Visiter
    {
        public readonly string Name;
        public Dialogue StartDialogue { get; protected set; }
        public Dialogue EndDialogue { get; protected set; }

        protected Visiter(string name, Dialogue startDialogue, Dialogue endDialogue)
        {
            Name = name;
            StartDialogue = startDialogue;
            EndDialogue = endDialogue;
        }

        public virtual void EnteredState(VisiterState state){}
        
        public abstract void LogicStateBegan(TransformFollowable uiTransformFollowable);
        public abstract bool CanBeginEndState();
        public abstract void LogicStateEnded();
    }
}