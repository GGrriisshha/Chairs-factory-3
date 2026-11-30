using System;
using System.Linq;
using Chairs.Visiters;
using UnityEngine;
using UnityEngine.UIElements;

namespace Endings
{
    public class EndingsManager : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private EndingConfig[] endings;
        
        public static bool GameEnded { get; private set; }

        private float _time;
        
        private void Update()
        {
            if (GameEnded)
                return;
            _time += Time.unscaledDeltaTime;
        }

        private void OnEnable()
        {
            GameEnded = false;
            VisitersManager.GameEnded = false;
            VisitersManager.CoinsChanged += OnCoinsChanged;
            VisitersManager.ReputationChanged += OnReputationChanged;
        }

        private void OnDisable()
        {
            VisitersManager.CoinsChanged -= OnCoinsChanged;
            VisitersManager.ReputationChanged -= OnReputationChanged;
        }

        private void OnCoinsChanged(int newValue, int delta) => UpdateEnding();
        private void OnReputationChanged(int newValue, int delta) => UpdateEnding();

        private void UpdateEnding()
        {
            var ending = FindEnding();
            if (ending == null)
                return;

            var grade = GetGrade(ending);
            
            document.gameObject.SetActive(true);
            
            LoadTemplate(ending, grade);

            GameEnded = true;
            VisitersManager.GameEnded = true;
        }

        private EndingConfig FindEnding() => endings.FirstOrDefault(config => 
                config.MinCoins <= VisitersManager.Coins && 
                config.MaxCoins >= VisitersManager.Coins && 
                config.MinReputation <= VisitersManager.Reputation && 
                config.MaxReputation >= VisitersManager.Reputation);

        private EndingConfig.EndingGradeConfig GetGrade(EndingConfig config)
        {
            var gradeWithMaxTime = config.Grades[0];
            var gradeWithMinTime = config.Grades[0];
            
            foreach (var grade in config.Grades)
            {
                if (grade.MinTime <= _time && grade.MaxTime >= _time) 
                    return grade;

                if (gradeWithMaxTime.MaxTime < grade.MaxTime)
                    gradeWithMaxTime = grade;
                if (gradeWithMinTime.MinTime > grade.MinTime)
                    gradeWithMinTime = grade;
            }

            return _time < gradeWithMinTime.MinTime ? gradeWithMinTime : gradeWithMaxTime;
        }

        private void LoadTemplate(EndingConfig ending, EndingConfig.EndingGradeConfig grade)
        {
            document.rootVisualElement.Q<Label>("title").text = "Игра окончена! " + ending.Title;
            document.rootVisualElement.Q<Image>("ending-background").sprite = ending.BackgroundSprite;
            document.rootVisualElement.Q<Label>("grade-title").text = $"Оценка: {grade.GradeDisplayTitle}";
            document.rootVisualElement.Q<Label>("time").text = GetTimeText();
            document.rootVisualElement.Q<Label>("description").text = grade.Description;
            document.rootVisualElement.Q<Button>("quit").clicked += Application.Quit;
        }

        private string GetTimeText()
        {
            var minutes = Mathf.FloorToInt(_time / 60f);
            var seconds = Mathf.FloorToInt(_time % 60f);
            return $"Время прохождения: {minutes}м {seconds}с";
        }
    }
}