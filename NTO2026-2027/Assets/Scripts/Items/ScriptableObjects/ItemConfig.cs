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
        
        [Header("Potion"), SerializeField] private bool isPotion;
        [SerializeField] private Vector2 brewingCenter;
        [SerializeField, Min(1)] private float brewingSuccessRadius = 1;

        [Header("Crafting"), SerializeField] private CraftingTags tags;
        [SerializeField] private bool isTimeCraftingStationSpeedChanger;
        [SerializeField, Min(0)] private float timeCraftingStationSpeedModifier;
        
        [Header("Pot"), SerializeField] private Transform potItemRepresentation;
        
        public Item GetItem() =>
            new(
                itemId,
                itemName,
                itemDescription,
                maxStack,
                itemIcon,
                representationPrefab,
                isPotionIngredient,
                path,
                isPotion,
                brewingCenter,
                brewingSuccessRadius,
                tags,
                potItemRepresentation,
                timeCraftingStationSpeedModifier,
                isTimeCraftingStationSpeedChanger);

        #if UNITY_EDITOR
        public bool IsPotionIngredient => isPotionIngredient;
        public PotionPath Path => path;
        public void SetPotionData(Vector2 center, float radius)
        {
            brewingCenter = center;
            brewingSuccessRadius = radius;
        }
        #endif
    }
}