using UnityEngine;
using UnityEngine.UIElements;

namespace UIWindows
{
    public class TestWindowView : UIWindowView
    {
        public TestWindowView(UIWindowController controller, string title, TransformFollowable target) :
            base(controller, title, new FollowPositionSetter(target))
        {
        }

        public override void InitContent()
        {
            Content.Add(new Label("Testeeeeeeeeeeeeeeeeeee"){style = { color = Color.black } });
        }
    }
}