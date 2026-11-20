using UnityEngine.UIElements;

namespace UIWindows
{
    [UxmlElement]
    public partial class UIWindowsParentView : VisualElement
    {
        public UIWindowsParentView()
        {
            this.StretchToParentSize();
        }

        public void AddView(UIWindowView view)
        {
            view.ParentView = this;
            Add(view);
        }

        public void RemoveView(UIWindowView view)
        {
            Remove(view);
            view.ParentView = null;
        }

        public void FocusOn(UIWindowView view)
        {
            Remove(view);
            Add(view);
        }
    }
}