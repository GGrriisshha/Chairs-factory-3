using UIWindows;
using UnityEngine;

namespace TutorialBook
{
    public class TutorialUIWindowController : UIWindowController
    {
        private readonly string _title;
        private readonly string _text;
        private readonly TransformFollowable _followable;

        public TutorialUIWindowController(int index, string title, string text, TransformFollowable followable) : base($"tutorial-{index}")
        {
            _title = title;
            _text = text;
            _followable = followable;
        }

        protected override UIWindowView CreateView()
        {
            var view = new TutorialUIWindowView(this, _title, _text, _followable);
            view.InitContent();
            return view;
        }
    }
}