using System;
using System.Collections.Generic;
using System.Linq;
using Chairs.Dialogues;
using Chairs.Visiters.ResourcesUI;
using UIWindows;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Chairs.Visiters
{
    public class VisitersManager : MonoBehaviour
    {
        private static VisitersManager _instance;
        
        [Header("Coming"), SerializeField] private Transform startPoint;
        [SerializeField] private Transform logicPoint;
        [SerializeField] private Transform goingAwayPoint;
        [SerializeField, Min(0)] private float positionThreshold;
        [SerializeField, Min(0)] private float movementSpeed;
        [SerializeField] private Transform visitersParent;

        [Header("Visiters"), SerializeField] private VisiterConfig[] configs;
        [SerializeField] private TransformFollowable visitersWindowsFollowable;

        [Header("Resources"), SerializeField, Min(0)] private int coins = 100;
        [SerializeField] private int reputation;
        [SerializeField, Min(0)] private float resourcesTooltipDuration = 3;
        [SerializeField] private AudioSource getCoinsSource;
        [SerializeField, Range(0, 2)] private float getCoinsPitchRandom;

        private bool _logicStateBegan;
        private VisiterConfig _currentVisiterConfig;
        public static Visiter CurrentVisiter { get; private set; }
        private static VisiterState _currentVisiterState;

        public static VisiterState CurrentVisiterState
        {
            get => _currentVisiterState;
            set
            {
                _currentVisiterState = value;
                CurrentVisiter?.EnteredState(value);
            }
        }

        public static int Coins
        {
            get => _instance.coins;
            set
            {
                var coinsToSet = Mathf.Max(0, value);
                var delta = coinsToSet - _instance.coins;
                _instance.coins = coinsToSet;

                if (delta != 0)
                {
                    _instance.getCoinsSource.pitch = Random.Range(1 - _instance.getCoinsPitchRandom, 1 + _instance.getCoinsPitchRandom);
                    _instance.getCoinsSource.Play();
                }
                
                CoinsChanged?.Invoke(coinsToSet, delta);
            }
        }

        public static int Reputation
        {
            get => _instance.reputation;
            set
            {
                var delta = value - _instance.reputation;
                _instance.reputation = value;
                ReputationChanged?.Invoke(value, delta);
            }
        }

        public static bool GameEnded;
        
        public static event Action<int, int> CoinsChanged;
        public static event Action<int, int> ReputationChanged;

        private void Start()
        {
            _instance = this;
            OpenResourcesWindow();
            ChooseNextVisiter();
        }

        private void OnDisable()
        {
            DialogueUIController.SetClosed();
            _instance = null;
        }

        private void OpenResourcesWindow()
        {
            UIWindowsParentController.OpenWindow(new ResourcesUIWindowController(resourcesTooltipDuration));
        }

        private void ChooseNextVisiter()
        {
            ClearPreviousVisiter();
            
            _currentVisiterConfig = GetRandomVisiterConfig();
            CurrentVisiter = _currentVisiterConfig.GetVisiter();
            CurrentVisiterState = VisiterState.Coming;

            Instantiate(_currentVisiterConfig.VisiterPrefab, visitersParent);
        }
        
        private VisiterConfig GetRandomVisiterConfig()
        {
            var possibleConfigs = GetPossibleVisiterConfigs();
            var parts = possibleConfigs.Sum(c => c.SpawnPart);
            var random = Random.Range(0, parts + 1);
            var previousSum = 0;
            foreach (var config in possibleConfigs)
            {
                if (random <= config.SpawnPart + previousSum)
                    return config;
                previousSum += config.SpawnPart;
            }

            return possibleConfigs[0];
        }

        private VisiterConfig[] GetPossibleVisiterConfigs()
        {
            var possibleConfigs = new List<VisiterConfig>();
            var minReputation = int.MaxValue;
            var maxReputation = int.MinValue;
            VisiterConfig minReputationConfig = null;
            VisiterConfig maxReputationConfig = null;
            
            foreach (var config in configs)
            {
                if (config.MinReputationToSpawn <= Reputation && config.MaxReputationToSpawn >= Reputation)
                    possibleConfigs.Add(config);
                else if (config.MinReputationToSpawn < minReputation)
                {
                    minReputation = config.MinReputationToSpawn;
                    minReputationConfig = config;
                }
                else if (config.MaxReputationToSpawn > maxReputation)
                {
                    maxReputation = config.MaxReputationToSpawn;
                    maxReputationConfig = config;
                }
            }

            if (possibleConfigs.Count > 0) return possibleConfigs.ToArray();
            return Reputation > maxReputation ? new [] { maxReputationConfig } : new [] { minReputationConfig };
        }

        private void ClearPreviousVisiter()
        {
            if (visitersParent.childCount > 1)
                Destroy(visitersParent.GetChild(1).gameObject);
            
            visitersParent.position = startPoint.position;
            _currentVisiterConfig = null;
            CurrentVisiter = null;
            CurrentVisiterState = VisiterState.None;
        }

        private void Update()
        {
            if (GameEnded)
                return;
            
            switch (CurrentVisiterState)
            {
                case VisiterState.None:
                    return;
                case VisiterState.Coming:
                    UpdateComing();
                    return;
                case VisiterState.StartDialogue:
                    UpdateStartDialogue();
                    return;
                case VisiterState.Logic:
                    UpdateLogic();
                    return;
                case VisiterState.EndDialogue:
                    UpdateEndDialogue();
                    return;
                case VisiterState.GoingAway:
                    UpdateGoingAway();
                    return;
                default:
                    throw new NotImplementedException();
            }
        }

        private void UpdateComing() => UpdateMoving(logicPoint.position, VisiterState.StartDialogue);

        private void UpdateGoingAway()
        {
            UpdateMoving(goingAwayPoint.position, VisiterState.None);
            if (CurrentVisiterState == VisiterState.None)
                ChooseNextVisiter();
        }
        
        private void UpdateMoving(Vector3 targetPosition, VisiterState endState)
        {
            visitersParent.position =
                Vector3.Lerp(visitersParent.position, targetPosition, movementSpeed * Time.deltaTime);
            if (!(Vector3.Distance(visitersParent.position, targetPosition) <= positionThreshold)) return;
            
            visitersParent.position = targetPosition;
            CurrentVisiterState = endState;
        }

        private void UpdateStartDialogue() => UpdateDialogue(CurrentVisiter.StartDialogue, VisiterState.Logic);
        private void UpdateEndDialogue() => UpdateDialogue(CurrentVisiter.EndDialogue, VisiterState.GoingAway);

        private void UpdateDialogue(Dialogue dialogue, VisiterState endState)
        {
            if (!DialogueUIController.IsOpened)
            {
                UIWindowsParentController.OpenWindow(new DialogueUIController("visiter-dialogue", CurrentVisiter.Name,
                    new FollowPositionSetter(visitersWindowsFollowable), dialogue, () => CurrentVisiterState = endState));
            }
        }

        private void UpdateLogic()
        {
            if (!_logicStateBegan)
            {
                CurrentVisiter.LogicStateBegan(visitersWindowsFollowable);
                _logicStateBegan = true;
            }

            if (CurrentVisiter.CanBeginEndState())
            {
                CurrentVisiter.LogicStateEnded();
                _logicStateBegan = false;
                CurrentVisiterState = VisiterState.EndDialogue;
            }
        }
    }
}