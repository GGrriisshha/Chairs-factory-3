using UnityEngine;

namespace Chairs.Items
{
    public class Item
    {
        public readonly string Id;
        public readonly string Name;
        public readonly string Description;
        public readonly int MaxStack;

        public readonly Sprite Icon;
        public readonly ItemRepresentation RepresentationPrefab;

        public readonly bool IsPotionIngredient;
        public readonly PotionPath PotionPath;

        public readonly bool IsPotion;
        public readonly Vector2 BrewingCenter;
        public readonly float BrewingSuccessRadius;

        public readonly CraftingTags Tags;
        public readonly bool IsTimeCraftingStationSpeedChanger;
        public readonly float TimeCraftingStationSpeedModifier;

        public readonly Transform PotItemRepresentation;

        private int _potionQuality = 100;

        public int PotionQuality
        {
            get => _potionQuality;
            set => _potionQuality = Mathf.Clamp(value, 1, 100);
        }

        public Item(string id, string name, string description, int maxStack, Sprite icon, ItemRepresentation representationPrefab, bool isPotionIngredient, PotionPath potionPath, bool isPotion, Vector2 brewingCenter, float brewingSuccessRadius, CraftingTags tags, Transform potItemRepresentation, float timeCraftingStationSpeedModifier, bool isTimeCraftingStationSpeedChanger)
        {
            Id = id;
            Name = name;
            Description = description;
            MaxStack = maxStack;
            Icon = icon;
            RepresentationPrefab = representationPrefab;
            IsPotionIngredient = isPotionIngredient;
            PotionPath = potionPath;
            IsPotion = isPotion;
            BrewingCenter = brewingCenter;
            BrewingSuccessRadius = brewingSuccessRadius;
            Tags = tags;
            PotItemRepresentation = potItemRepresentation;
            TimeCraftingStationSpeedModifier = timeCraftingStationSpeedModifier;
            IsTimeCraftingStationSpeedChanger = isTimeCraftingStationSpeedChanger;
        }

        public Item(Item item) :
            this(
                item.Id,
                item.Name,
                item.Description,
                item.MaxStack,
                item.Icon,
                item.RepresentationPrefab,
                item.IsPotionIngredient,
                item.PotionPath,
                item.IsPotion,
                item.BrewingCenter,
                item.BrewingSuccessRadius,
                item.Tags,
                item.PotItemRepresentation, 
                item.TimeCraftingStationSpeedModifier, 
                item.IsTimeCraftingStationSpeedChanger){}
    }
}