using UnityEngine;

namespace Chairs.Items
{
    public class Item
    {
        public readonly string Id;
        public readonly string Name;
        public readonly string Description;
        public readonly Sprite Icon;
        public readonly ItemRepresentation RepresentationPrefab;

        public readonly int MaxStack;

        public Item(string id, string name, string description, Sprite icon, int maxStack, ItemRepresentation representationPrefab)
        {
            Id = id;
            Name = name;
            Description = description;
            Icon = icon;
            MaxStack = maxStack;
            RepresentationPrefab = representationPrefab;
        }
    }
}