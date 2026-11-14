using UnityEngine;
using UnityEngine.UIElements;

namespace UIWindows
{
    public class TestWindowView : UIWindowView
    {
        public TestWindowView(UIWindowController controller, string title, Vector2Int size, Vector2Int position) : base(controller, title, size, position)
        {
        }

        public override void InitContent()
        {
            Content.Add(new Label("Test"){style = { color = Color.black } });
        }
    }
}