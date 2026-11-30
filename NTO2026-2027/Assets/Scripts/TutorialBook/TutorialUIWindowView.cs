using UIWindows;
using UnityEngine;
using UnityEngine.UIElements;

namespace TutorialBook
{
    public class TutorialUIWindowView : UIWindowView
    {
        private readonly string _text;

        public TutorialUIWindowView(UIWindowController controller, string title, string text,
            TransformFollowable followable) 
            : base(controller, title, new FollowPositionSetter(followable))
        {
            _text = text;
        }


        public override void InitContent()
        {
            TitleLabel.style.color = Color.black;
            WindowParent.style.backgroundImage = new StyleBackground(Resources.Load<Sprite>("Textures/Paper"));
            var template = Resources.Load<VisualTreeAsset>("Templates/TutorialUITemplate");
            var instance = template.Instantiate();
            Content.Add(instance);
            
            instance.Q<Label>("content").text = _text;
        }
    }
}