namespace UIWindows
{
    public class TestWindowController : UIWindowController
    {
        private readonly TransformFollowable _target;
        
        public TestWindowController(int n, TransformFollowable target) : base($"Test {n}")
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