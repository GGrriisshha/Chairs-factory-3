using UnityEngine;

namespace UIWindows
{
    public class TestWindowController : UIWindowController
    {
        public TestWindowController(int n) : base($"Test {n}")
        {
        }

        protected override UIWindowView CreateView()
        {
            var size = new Vector2Int(200, 200);
            var pos = Vector2Int.zero;
            var view = new TestWindowView(this, "Test", size, pos);
            view.InitContent();
            return view;
        }
    }
}