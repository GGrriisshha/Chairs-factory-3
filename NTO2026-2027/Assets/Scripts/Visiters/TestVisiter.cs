using UnityEngine;

namespace Chairs.Visiters
{
    public class TestVisiter : Visiter
    {
        private readonly string _name;

        public TestVisiter(string name, Dialogue startDialogue, Dialogue endDialogue) : base(name, startDialogue, endDialogue)
        {
            _name = name;
        }

        public override void EnteredState(VisiterState state)
        {
            Debug.Log($"{_name} entered {state}");
        }

        public override void LogicStateBegan()
        {
            throw new System.NotImplementedException();
        }

        public override bool CanBeginEndState()
        {
            throw new System.NotImplementedException();
        }

        public override void LogicStateEnded()
        {
            throw new System.NotImplementedException();
        }
    }
}