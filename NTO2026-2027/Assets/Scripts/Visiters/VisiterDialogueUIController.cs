using System;
using UIWindows;
using UnityEngine;

namespace Chairs.Visiters
{
    public class VisiterDialogueUIController : UIWindowController
    {
        public static bool IsOpened { get; private set; }
        
        private readonly string _visiterName;
        private readonly TransformFollowable _followable;
        private readonly Dialogue _dialogue;
        private readonly Action _dialogueEnded;

        private VisiterDialogueUIView _view;
        private float _timeSinceStart;
        private bool _canBeMoved;

        public VisiterDialogueUIController(string visiterName, TransformFollowable followable, Dialogue dialogue, Action dialogueEnded) : base("visiter-dialogue")
        {
            _visiterName = visiterName;
            _followable = followable;
            _dialogue = dialogue;
            _dialogueEnded = dialogueEnded;
        }

        public override void Opened() => IsOpened = true;
        public override void Closed() => SetClosed();
        
        public static void SetClosed() => IsOpened = false;

        protected override void UpdateLogic()
        {
            if (_canBeMoved)
                return;
            
            var duration = _dialogue.GetCurrentPhraseCharDuration();
            if (_timeSinceStart >= duration)
            {
                _timeSinceStart -= duration;
                _canBeMoved = _view.MoveTag();
            }

            _timeSinceStart += Time.deltaTime;
        }

        protected override UIWindowView CreateView()
        {
            _view = new VisiterDialogueUIView(this, _visiterName, _followable);
            _view.InitContent();
            _view.SetPhrase(_dialogue.GetCurrentPhrase());
            return _view;
        }

        public void TryToMove()
        {
            if (!_canBeMoved)
                return;
            
            if (_dialogue.MoveToNextPhrase())
            {
                _dialogueEnded?.Invoke();
                UIWindowsParentController.CloseWindow("visiter-dialogue");
                return;
            }
            
            _view.SetPhrase(_dialogue.GetCurrentPhrase());
            _timeSinceStart = 0;
            _canBeMoved = false;
        }
    }
}