using System;
using UIWindows;
using UnityEngine;

namespace Chairs.Dialogues
{
    public class DialogueUIController : UIWindowController
    {
        public static bool IsOpened { get; private set; }

        private readonly string _windowId;
        private readonly string _defaultTitle;
        private readonly IWindowPositionSetter _positionSetter;
        private readonly Dialogue _dialogue;
        private readonly Action _dialogueEnded;

        private DialogueUIView _view;
        private float _timeSinceStart;
        private bool _canBeMoved;

        public DialogueUIController(string windowId, string defaultTitle, IWindowPositionSetter positionSetter, Dialogue dialogue, Action dialogueEnded) : base(windowId)
        {
            _windowId = windowId;
            _defaultTitle = defaultTitle;
            _positionSetter = positionSetter;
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
            _view = new DialogueUIView(this, _defaultTitle, _positionSetter);
            _view.InitContent();
            _view.SetTitle(_dialogue.GetCurrentTitle());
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
                UIWindowsParentController.CloseWindow(_windowId);
                return;
            }
            
            _view.SetTitle(_dialogue.GetCurrentTitle());
            _view.SetPhrase(_dialogue.GetCurrentPhrase());
            _timeSinceStart = 0;
            _canBeMoved = false;
        }
    }
}