using System;
using UnityEngine;

namespace Endings
{
    [CreateAssetMenu(fileName = "New Ending", menuName = "Chairs/Ending", order = 0)]
    public class EndingConfig : ScriptableObject
    {
        [Serializable]
        public class EndingGradeConfig
        {
            [Header("Conditions"), SerializeField, Min(0)] private float minTime;
            [SerializeField, Min(0)] private float maxTime;

            [Header("Display"), SerializeField] private string gradeDisplayTitle;
            [SerializeField, Multiline] private string description;

            public float MinTime => minTime;
            public float MaxTime => maxTime;

            public string GradeDisplayTitle => gradeDisplayTitle;
            public string Description => description;
        }
        
        [Header("Conditions"), SerializeField, Min(0)] private int minCoins;
        [SerializeField, Min(0)] private int maxCoins;
        [SerializeField] private int minReputation;
        [SerializeField] private int maxReputation;

        [Header("Grades"), SerializeField] private EndingGradeConfig[] grades;

        [Header("Display"), SerializeField] private Sprite backgroundSprite;
        [SerializeField] private string title;

        public int MinCoins => minCoins;
        public int MaxCoins => maxCoins;

        public int MinReputation => minReputation;
        public int MaxReputation => maxReputation;

        public EndingGradeConfig[] Grades => grades;

        public Sprite BackgroundSprite => backgroundSprite;
        public string Title => title;
    }
}