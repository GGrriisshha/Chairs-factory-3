using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace UIWindows
{
    public abstract class UIWindowView : VisualElement
    {
        public UIWindowsParentView ParentView;

        public static event Action<UIWindowView> OnPointerEntered;
        public static event Action<UIWindowView> OnPointerExited;
        
        protected UIWindowController Controller { get; private set; }

        private VisualElement _header;
        protected Label TitleLabel { get; private set; }
        protected VisualElement Content { get; private set; }
        protected VisualElement WindowParent { get; private set; }
        
        private string _title;

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                _header.style.display = string.IsNullOrEmpty(value) ?  DisplayStyle.None : DisplayStyle.Flex;
                TitleLabel.text = _title;
            }
        }

        private readonly IWindowPositionSetter _windowPositionSetter;

        protected UIWindowView(UIWindowController controller, IWindowPositionSetter positionSetter) :
            this(controller, "", positionSetter){}
        
        protected UIWindowView(UIWindowController controller, string title, IWindowPositionSetter positionSetter) :
            this(controller, title, positionSetter, new Translate(
                new Length(-50, LengthUnit.Percent), 
                new Length(-50, LengthUnit.Percent))){}
        
        protected UIWindowView(UIWindowController controller, string title, IWindowPositionSetter positionSetter, Translate offset)
        {
            ApplyTemplate();
            
            WindowParent.style.translate = offset;
            
            _windowPositionSetter = positionSetter;
            style.position = Position.Absolute;
            Controller = controller;
            Title = title;
        }

        private void ApplyTemplate()
        {
            var template = Resources.Load<VisualTreeAsset>("Templates/UIWindowTemplate");
            template.CloneTree(this);

            _header = this.Q("window-header");
            TitleLabel = this.Q<Label>("window-title");
            Content = this.Q("window-content");
            WindowParent = this.Q("window-parent");
            
            WindowParent.RegisterCallback<PointerEnterEvent>(_ => OnPointerEntered?.Invoke(this));
            WindowParent.RegisterCallback<PointerLeaveEvent>(_ => OnPointerExited?.Invoke(this));
        }

        public void UpdatePosition()
        {
            var position = _windowPositionSetter.Position;
            var show = _windowPositionSetter.Show;
            style.translate = new StyleTranslate(new Translate(position.x, position.y));
            style.visibility = show ? Visibility.Visible : Visibility.Hidden;
        }

        public abstract void InitContent();
    }
}