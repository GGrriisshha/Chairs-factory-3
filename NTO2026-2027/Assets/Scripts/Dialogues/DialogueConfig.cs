using System;
using System.Linq;
using UnityEngine;

namespace Chairs.Dialogues
{
    [CreateAssetMenu(fileName = "New Dialogue", menuName = "Chairs/Mechanics/Dialogue", order = 0)]
    public class DialogueConfig : ScriptableObject
    {
        [Serializable]
        protected class DialoguePhrase
        {
            [SerializeField] private string phraseTitle;
            [SerializeField] private string phraseText;
            [SerializeField, Min(0)] private float characterDuration;

            public string PhraseTitle => phraseTitle;
            public string PhraseText => phraseText;
            public float CharacterDuration => characterDuration;
        }
        
        [SerializeField] private DialoguePhrase[] phrases;
        
        public Dialogue GetDialogue() =>
            new (phrases.Select(p => (p.PhraseTitle, p.PhraseText, p.CharacterDuration)).ToArray());
    }
}