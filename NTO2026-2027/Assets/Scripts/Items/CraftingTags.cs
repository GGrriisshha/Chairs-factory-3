using System;
using System.Linq;
using UnityEngine;

namespace Chairs.Items
{
    [Serializable]
    public class CraftingTags
    {
        [SerializeField] private string[] tags;
        
        public bool HasTag(string tag) => tags.Contains(tag);
    }
}