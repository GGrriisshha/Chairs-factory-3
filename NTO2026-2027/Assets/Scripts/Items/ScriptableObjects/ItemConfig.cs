using Chairs.Items;
using UnityEngine;

namespace Items.ScriptableObjects
{
    [CreateAssetMenu(fileName = "New Item", menuName = "Chairs/Inventory/Item", order = 0)]
    public class ItemConfig : ScriptableObject
    {
        [SerializeField] private string itemId;
        [SerializeField] private string itemName;
        [SerializeField, Multiline] private string itemDescription;
        [SerializeField] private Sprite itemIcon;
        [SerializeField, Min(1)] private int maxStack = 1;
        
        public Item GetItem() =>
            new(
                itemId,
                itemName,
                itemDescription,
                itemIcon,
                maxStack);
    }
}