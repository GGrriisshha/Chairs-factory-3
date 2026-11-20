using UIWindows;
using UnityEngine;

namespace Chairs.Inventory
{
    public class PlayerInventoryManager : MonoBehaviour
    {
        [SerializeField] private PlayerInventoryConfig config;

        private void Start()
        {
            UIWindowsParentController.OpenWindow(new PlayerInventoryController(config));
        }
    }
}