using UnityEngine;

namespace Chairs.Visiters
{
    [CreateAssetMenu(fileName = "New Dialogue Visiter Config", menuName = "Chairs/Mechanics/Visiters/Dialogue Visiter")]
    public class DialogueVisiterConfig : VisiterConfig
    {
        public override Visiter GetVisiter() => 
            new DialogueVisiter(visiterName, GetRandomStartDialogue(), GetRandomEndDialogue());
    }
}