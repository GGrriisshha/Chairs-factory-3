namespace Chairs.Visiters
{
    public abstract class Visiter
    {
        public readonly string Name;
        public readonly Dialogue StartDialogue;
        public readonly Dialogue EndDialogue;

        protected Visiter(string name, Dialogue startDialogue, Dialogue endDialogue)
        {
            Name = name;
            StartDialogue = startDialogue;
            EndDialogue = endDialogue;
        }

        public virtual void EnteredState(VisiterState state){}
        
        public abstract void LogicStateBegan();
        public abstract bool CanBeginEndState();
        public abstract void LogicStateEnded();
    }
}