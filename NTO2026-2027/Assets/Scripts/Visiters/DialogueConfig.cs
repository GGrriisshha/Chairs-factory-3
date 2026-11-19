using System;
using System.Linq;
using UnityEngine;

namespace Chairs.Visiters
{
    [CreateAssetMenu(fileName = "New Dialogue", menuName = "Chairs/Mechanics/Visiters/Dialogue", order = 0)]
    public class DialogueConfig : ScriptableObject
    {
        [Serializable]
        protected class DialoguePhrase
        {
            [SerializeField] private string phraseText;
            [SerializeField, Min(0)] private float characterDuration;

            public string PhraseText => phraseText;
            public float CharacterDuration => characterDuration;
        }
        
        [SerializeField] private DialoguePhrase[] phrases;
        
        public Dialogue Dialogue =>
            new (phrases.Select(p => (p.PhraseText, p.CharacterDuration)).ToArray());
    }
}