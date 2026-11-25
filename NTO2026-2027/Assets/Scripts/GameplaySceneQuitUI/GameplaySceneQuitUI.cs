using UnityEngine;
using UnityEngine.UIElements;

namespace GameplaySceneQuitUI
{
    public class GameplaySceneQuitUI : MonoBehaviour
    {
        [SerializeField] private UIDocument document;

        private void Start()
        {
            document.rootVisualElement.Add(new Button(Application.Quit)
            {
                name = "quit",
                text = "Выйти",
                style =
                {
                    position = Position.Absolute,
                    width = 100,
                    height = 30,
                    translate = new Vector2(Screen.width - 120, Screen.height - 50)
                }
            });
        }
    }
}