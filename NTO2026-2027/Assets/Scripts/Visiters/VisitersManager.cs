using System;
using System.Linq;
using UIWindows;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Chairs.Visiters
{
    public class VisitersManager : MonoBehaviour
    {
        [Header("Coming"), SerializeField] private Transform startPoint;
        [SerializeField] private Transform logicPoint;
        [SerializeField] private Transform goingAwayPoint;
        [SerializeField, Min(0)] private float positionThreshold;
        [SerializeField, Min(0)] private float movementSpeed;
        [SerializeField] private Transform visitersParent;

        [Header("Visiters"), SerializeField] private VisiterConfig[] configs;
        [SerializeField] private TransformFollowable visitersWindowsFollowable;

        private int _spawnParts;
        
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

        private void Start()
        {
            _spawnParts = configs.Sum(x => x.SpawnPart);
            ChooseNextVisiter();
        }

        private void OnDisable()
        {
            VisiterDialogueUIController.SetClosed();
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
            var random = Random.Range(0, _spawnParts + 1);
            var previousSum = 0;
            foreach (var config in configs)
            {
                if (random <= config.SpawnPart + previousSum)
                    return config;
                previousSum += config.SpawnPart;
            }

            return configs[0];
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
            if (!VisiterDialogueUIController.IsOpened)
            {
                UIWindowsParentController.OpenWindow(new VisiterDialogueUIController(CurrentVisiter.Name,
                    visitersWindowsFollowable, dialogue, () => CurrentVisiterState = endState));
            }
        }
        
        private void UpdateLogic()
        {
            CurrentVisiterState = VisiterState.EndDialogue;
        }
    }
}