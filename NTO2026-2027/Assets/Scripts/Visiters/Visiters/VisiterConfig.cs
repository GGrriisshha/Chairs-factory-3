using Chairs.Dialogues;
using UnityEngine;

namespace Chairs.Visiters
{
    public abstract class VisiterConfig : ScriptableObject
    {
        [Header("Generation"), SerializeField, Min(1)] private int spawnPart = 1;
        [SerializeField] private int minReputationToSpawn;
        [SerializeField] private int maxReputationToSpawn;
        
        [Header("General"), SerializeField] protected string visiterName;
        [SerializeField] private Transform visiterPrefab;

        [Header("Dialogues"), SerializeField] private DialogueConfig[] startDialogues;
        [SerializeField] private DialogueConfig[] endDialogues;
        
        public abstract Visiter GetVisiter();

        public int SpawnPart => spawnPart;
        public Transform VisiterPrefab => visiterPrefab;
        public int MinReputationToSpawn => minReputationToSpawn;
        public int MaxReputationToSpawn => maxReputationToSpawn;

        protected Dialogue GetRandomStartDialogue() => GetRandomDialogue(startDialogues);
        protected Dialogue GetRandomEndDialogue() => GetRandomDialogue(endDialogues);
        
        protected Dialogue GetRandomDialogue(DialogueConfig[] configs) =>
            configs[Random.Range(0, configs.Length)].GetDialogue();
    }
}