using UIWindows;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chairs.Visiters
{
    public class VisiterDialogueUIView : UIWindowView
    {
        private readonly VisiterDialogueUIController _controller;
        
        private int _currentTagPosition;
        private string _phrase;

        private Label _phraseLabel;
        
        public VisiterDialogueUIView(VisiterDialogueUIController controller, string visiterName, TransformFollowable followingTransform) :
            base(controller, visiterName, new FollowPositionSetter(followingTransform))
        {
            _controller = controller;
        }

        public override void InitContent()
        {
            var template = Resources.Load<VisualTreeAsset>("Templates/VisiterDialogueTemplate");
            var instance = template.Instantiate();
            _phraseLabel = instance.Q<Label>("phrase");
            Content.Add(instance);
            Content.RegisterCallback<PointerDownEvent>(e =>
            {
                if (e.button == 0)
                    _controller.TryToMove();
            });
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