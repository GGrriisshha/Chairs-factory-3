using UnityEngine;

namespace Chairs.Inventory
{
    [CreateAssetMenu(fileName = "New Player Inventory", menuName = "Chairs/Inventory/Player Inventory", order = 0)]
    public class PlayerInventoryConfig : InventoryConfig
    {
        [Header("Player"), SerializeField] private LayerMask playerItemPlaneLayerMask;
        [SerializeField] private float defaultPlayerItemHeight;

        public LayerMask PlayerItemPlaneLayerMask => playerItemPlaneLayerMask;
        public float DefaultPlayerItemHeight => defaultPlayerItemHeight;
    }
}