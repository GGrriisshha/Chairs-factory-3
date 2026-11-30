using UIWindows;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chairs.Dialogues
{
    public class DialogueUIView : UIWindowView
    {
        private readonly DialogueUIController _controller;
        private readonly string _defaultTitle;

        private int _currentTagPosition;
        private string _phrase;

        private Label _phraseLabel;
        
        public DialogueUIView(DialogueUIController controller, string defaultTitle, IWindowPositionSetter setter) :
            base(controller, defaultTitle, setter)
        {
            _controller = controller;
            _defaultTitle = defaultTitle;
        }

        public override void InitContent()
        {
            var template = Resources.Load<VisualTreeAsset>("Templates/VisiterDialogueTemplate");
            var instance = template.Instantiate();
            _phraseLabel = instance.Q<Label>("phrase");
            Content.Add(instance);
            WindowParent.RegisterCallback<PointerDownEvent>(e =>
            {
                if (e.button == 0)
                    _controller.TryToMove();
            });
        }

        public void SetTitle(string title)
        {
            Title = string.IsNullOrWhiteSpace(title) ? _defaultTitle : title;
        }

        public void SetPhrase(string phrase)
        {
            _currentTagPosition = 0;
            _phrase = phrase;
            UpdateText();
        }

        public void UpdateText()
        {
            var textBeforeTag = _phrase.Substring(0, _currentTagPosition);
            var textAfterTag = GetTextAfterTag();
            
            _phraseLabel.text = $"{textBeforeTag}<alpha=#00>{textAfterTag}";
        }

        public bool MoveTag()
        {
            if (_currentTagPosition == _phrase.Length) return true;
            _currentTagPosition++;
            UpdateText();
            return false;
        }
        
        private string GetTextAfterTag() =>
            _phrase.Substring(_currentTagPosition, _phrase.Length - _currentTagPosition);
    }
}