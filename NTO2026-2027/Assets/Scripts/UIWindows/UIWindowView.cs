using UnityEngine;
using UnityEngine.UIElements;

namespace UIWindows
{
    public abstract class UIWindowView : VisualElement
    {
        protected UIWindowController Controller;
        
        private Label _titleLabel;
        protected VisualElement Content;
        
        private string _title;
        private Vector2 _size;
        private Vector2 _position;

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                _titleLabel.text = _title;
            }
        }

        public Vector2 Size
        {
            get => _size;
            set
            {
                _size =
                    new Vector2(
                        Mathf.Clamp(value.x, 1, Screen.width),
                        Mathf.Clamp(value.y, 1, Screen.height));
                style.width = _size.x;
                style.height = _size.y;
            }
        }

        public Vector2 Position
        {
            get => _position;
            set
            {
                _position = 
                    new Vector2(
                        Mathf.Clamp(value.x, 0, Screen.width - _size.x),
                        Mathf.Clamp(value.y, 0, Screen.height - _size.y));
                style.translate = new StyleTranslate(new Translate(_position.x, _position.y));
            }
        }
        
        public UIWindowView(UIWindowController controller, string title, Vector2Int size, Vector2Int position)
        {
            Controller = controller;
            style.position = UnityEngine.UIElements.Position.Absolute;
            
            ApplyTemplate();
            Title = title;
            Size = size;
            Position = position;
        }

        private void ApplyTemplate()
        {
            var template = Resources.Load<VisualTreeAsset>("Templates/UIWindowTemplate");
            template.CloneTree(this);

            _titleLabel = this.Q<Label>("window-title");
            var header = this.Q("window-header");
            var closeButton = this.Q<Button>("window-close-button");
            Content = this.Q("window-content");

            closeButton.clicked += () => UIWindowsParentController.CloseWindow(Controller.Id);
            header.AddManipulator(new UIWindowDragManipulator(this));
        }

        public abstract void InitContent();
    }
}