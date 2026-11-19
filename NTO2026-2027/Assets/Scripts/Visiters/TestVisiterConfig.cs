using UnityEngine;

namespace Chairs.Visiters
{
    [CreateAssetMenu(fileName = "New Test Visiter Config", menuName = "Chairs/Mechanics/Visiters/Test Visiter")]
    public class TestVisiterConfig : VisiterConfig
    {
        public override Visiter GetVisiter() => 
            new TestVisiter(visiterName, GetRandomStartDialogue(), GetRandomEndDialogue());
    }
}