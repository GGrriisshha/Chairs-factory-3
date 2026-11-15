using UnityEngine;

namespace UIWindows
{
    public abstract class UIWindowController
    {
        public UIWindowsParentController Controller;
        public readonly string Id;
        
        protected UIWindowView View { get; private set; }

        protected UIWindowController(string id)
        {
            Id = id;
        }

        public void Update()
        {
            View.UpdatePosition();
            UpdateLogic();
        }
        
        protected virtual void UpdateLogic(){}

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