using UnityEngine;
using UnityEngine.UIElements;

namespace UIWindows
{
    public class Test : MonoBehaviour
    {
        [SerializeField] private UIDocument document;
        [SerializeField] private TransformFollowable target;

        private void Awake()
        {
            document.rootVisualElement.Add(UIWindowsParentController.Create());
            UIWindowsParentController.OpenWindow(new TestWindowController(1, target));
        }

        private void Update() => UIWindowsParentController.Update();
    }
}