using UnityEngine;
using UnityEngine.UIElements;

namespace UIWindows
{
    public class Test : MonoBehaviour
    {
        [SerializeField] private UIDocument document;

        private void Start()
        {
            document.rootVisualElement.Add(UIWindowsParentController.Create());
            UIWindowsParentController.OpenWindow(new TestWindowController(1));
        }

        private void Update() => UIWindowsParentController.Update();
    }
}