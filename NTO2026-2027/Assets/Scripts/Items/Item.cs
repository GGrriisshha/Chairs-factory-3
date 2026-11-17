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

        public float Sucess;

        public Item(string id, string name, string description, int maxStack, Sprite icon, ItemRepresentation representationPrefab, bool isPotionIngredient, PotionPath potionPath, bool isPotion, Vector2 brewingCenter, float brewingSuccessRadius)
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
        }
    }
}