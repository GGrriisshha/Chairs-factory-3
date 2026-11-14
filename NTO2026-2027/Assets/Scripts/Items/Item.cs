using UnityEngine;

namespace Chairs.Items
{
    public class Item
    {
        public readonly string Id;
        public readonly string Name;
        public readonly string Description;
        public readonly Sprite Icon;

        public readonly uint MaxStack;

        public Item(string id, string name, string description, Sprite icon, uint maxStack)
        {
            Id = id;
            Name = name;
            Description = description;
            Icon = icon;
            MaxStack = maxStack;
        }
    }
}