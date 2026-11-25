using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace MainMenu
{
    public class MenuUI : MonoBehaviour
    {
        [SerializeField] private UIDocument document;

        private void Awake()
        {
            document.rootVisualElement.Q<Button>("play").clicked += () => SceneManager.LoadScene(1);
            document.rootVisualElement.Q<Button>("quit").clicked += Application.Quit;
        }
    }
}