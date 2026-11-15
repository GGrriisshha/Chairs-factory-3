using UnityEngine;

namespace UIWindows
{
    public class TestWindowController : UIWindowController
    {
        private readonly Transform _target;
        
        public TestWindowController(int n, Transform target) : base($"Test {n}")
        {
            _target = target;
        }

        protected override UIWindowView CreateView()
        {
            var view = new TestWindowView(this, "Test", _target);
            view.InitContent();
            return view;
        }
    }
}