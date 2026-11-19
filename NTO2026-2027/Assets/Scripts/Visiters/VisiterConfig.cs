using UnityEngine;

namespace Chairs.Visiters
{
    public abstract class VisiterConfig : ScriptableObject
    {
        [Header("Generation"), SerializeField, Min(1)] private int spawnPart = 1;
        
        [Header("General"), SerializeField] protected string visiterName;
        [SerializeField] private Transform visiterPrefab;

        [Header("Dialogues"), SerializeField] private DialogueConfig[] startDialogues;
        [SerializeField] private DialogueConfig[] endDialogues;
        
        public abstract Visiter GetVisiter();

        public int SpawnPart => spawnPart;
        public Transform VisiterPrefab => visiterPrefab;

        protected Dialogue GetRandomStartDialogue() => GetRandomDialogue(startDialogues);
        protected Dialogue GetRandomEndDialogue() => GetRandomDialogue(endDialogues);
        
        private Dialogue GetRandomDialogue(DialogueConfig[] configs) =>
            configs[Random.Range(0, configs.Length)].Dialogue;
    }
}