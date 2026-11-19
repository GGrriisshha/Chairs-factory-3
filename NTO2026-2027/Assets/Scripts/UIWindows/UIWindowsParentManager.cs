using UnityEngine;
using UnityEngine.UIElements;

namespace UIWindows
{
    public class UIWindowsParentManager : MonoBehaviour
    {
        [SerializeField] private UIDocument document;

        private void Awake()
        {
            document.rootVisualElement.Add(UIWindowsParentController.Create());
        }

        private void Update() => UIWindowsParentController.Update();
    }
}