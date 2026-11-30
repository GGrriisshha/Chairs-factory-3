using Chairs.Interactives;
using UIWindows;
using UnityEngine;

namespace TutorialBook
{
    public class TutorialBookInteractive : Interactive
    {
        [SerializeField] private string title;
        [SerializeField, Multiline] private string text;
        [SerializeField] private int index;
        [SerializeField] private TransformFollowable followable;

        private TutorialUIWindowController _controller;
        private bool _opened;

        private void Awake()
        {
            _controller = new TutorialUIWindowController(index, title, text, followable);
        }

        private void OnEnable() => OnWasPressed += Interact;
        private void OnDisable() => OnWasPressed -= Interact;

        private void Interact(int buttonId, RaycastHit hit)
        {
            if (buttonId != 0)
                return;

            if (_opened)
                UIWindowsParentController.CloseWindow($"tutorial-{index}");
            else
                UIWindowsParentController.OpenWindow(_controller);

            _opened = !_opened;
        }
    }
}