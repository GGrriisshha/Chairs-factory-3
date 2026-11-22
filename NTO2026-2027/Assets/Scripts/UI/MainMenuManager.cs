using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MainMenuManager : MonoBehaviour
    {
        [SerializeField] private Button startButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private string gameSceneName = "Game";

        private MainMenuController _controller;

        private void Awake()
        {
            _controller = new MainMenuController();

            if (startButton != null)
                startButton.onClick.AddListener(OnStartClicked);
            else
                Debug.LogWarning("MainMenuManager: startButton is not assigned.");

            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitClicked);
            else
                Debug.LogWarning("MainMenuManager: quitButton is not assigned.");
        }

        private void OnDestroy()
        {
            if (startButton != null)
                startButton.onClick.RemoveListener(OnStartClicked);

            if (quitButton != null)
                quitButton.onClick.RemoveListener(OnQuitClicked);
        }

        private void OnStartClicked()
        {
            _controller.StartGame(gameSceneName);
        }

        private void OnQuitClicked()
        {
            _controller.Quit();
        }
    }
}
