using UnityEngine;
using UnityEngine.UIElements;

namespace UIWindows
{
    public class TestWindowView : UIWindowView
    {
        public TestWindowView(UIWindowController controller, string title, Transform target) :
            base(controller, title, new TransformFollowPositionSetter(target))
        {
        }

        public override void InitContent()
        {
            Content.Add(new Label("Testeeeeeeeeeeeeeeeeeee"){style = { color = Color.black } });
        }
    }
}