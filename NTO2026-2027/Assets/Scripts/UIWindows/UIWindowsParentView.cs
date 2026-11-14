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
            Add(view);
        }

        public void RemoveView(UIWindowView view)
        {
            Remove(view);
        }
    }
}