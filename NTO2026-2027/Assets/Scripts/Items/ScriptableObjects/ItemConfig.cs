using Chairs.Items;
using UnityEngine;

namespace Items.ScriptableObjects
{
    [CreateAssetMenu(fileName = "New Item", menuName = "Chairs/Item", order = 0)]
    public class ItemConfig : ScriptableObject
    {
        [SerializeField] private string itemId;
        [SerializeField] private string itemName;
        [SerializeField] private string itemDescription;
        [SerializeField] private Sprite itemIcon;
        [SerializeField] private uint maxStack;
        
        public Item GetItem() =>
            new(
                itemId,
                itemName,
                itemDescription,
                itemIcon,
                maxStack);
    }
}