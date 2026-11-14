namespace UIWindows
{
    public abstract class UIWindowController
    {
        public UIWindowsParentController Controller;
        public readonly string Id;
        
        protected UIWindowView View { get; private set; }

        public bool Active
        {
            get => View.Active;
            set => View.Active = value;
        }

        protected UIWindowController(string id)
        {
            Id = id;
        }

        public virtual void Update(){}

        public UIWindowView GetView()
        {
            View ??= CreateView();
            return View;
        }

        protected abstract UIWindowView CreateView();
        
        public virtual void Opened(){}
        public virtual void Closed(){}
    }
}