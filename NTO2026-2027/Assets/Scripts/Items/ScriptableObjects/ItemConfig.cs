using Chairs.Items;
using UnityEngine;

namespace Items.ScriptableObjects
{
    [CreateAssetMenu(fileName = "New Item", menuName = "Chairs/Inventory/Item", order = 0)]
    public class ItemConfig : ScriptableObject
    {
        [Header("General"), SerializeField] private string itemId;
        [SerializeField] private string itemName;
        [SerializeField, Multiline] private string itemDescription;
        [SerializeField, Min(1)] private int maxStack = 1;
        
        [Header("Representation"), SerializeField] private Sprite itemIcon;
        [SerializeField] private ItemRepresentation representationPrefab;

        [Header("Potion Ingredient"), SerializeField] private bool isPotionIngredient;
        [SerializeField] private PotionPath path;
        
        public Item GetItem() =>
            new(
                itemId,
                itemName,
                itemDescription,
                itemIcon,
                maxStack,
                representationPrefab);

        public bool IsPotionIngredient => isPotionIngredient;
        public PotionPath Path => path;
    }
}