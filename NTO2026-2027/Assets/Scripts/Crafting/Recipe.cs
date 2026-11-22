using System;
using System.Collections.Generic;
using System.Linq;
using Chairs.Items;
using Items.ScriptableObjects;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Chairs.Crafting
{
    public enum RecipeIngredientType
    {
        Item,
        Tag
    }
        
    [Serializable]
    public class RecipeIngredient
    {
        [SerializeField] private ItemConfig item;
        [SerializeField] private string tag;
        [SerializeField, Min(1)] private int amount = 1;
        [SerializeField] private RecipeIngredientType type;

        public bool ItemFit(Item ingredient) => type == RecipeIngredientType.Item
            ? ingredient.Id == item.GetItem().Id
            : ingredient.Tags.HasTag(tag);
        
        public int GetAmount() => amount;
    }

    [Serializable]
    public class RecipeResult
    {
        [Header("Item"), SerializeField] private ItemConfig item;
        
        [Header("Amount"), SerializeField, Min(0)] private int minAmount = 1;
        [SerializeField, Min(1)] private int maxAmount = 1;

        public (Item, int) GetResult() => (item.GetItem(), Random.Range(minAmount, maxAmount + 1));
    }
        
    [Serializable]
    public class Recipe
    {
        [Header("Ingredients"), SerializeField] private RecipeIngredient[] inputIngredients;
        [SerializeField] private RecipeResult[] result;
        
        [Header("Craft Time"), SerializeField, Min(0)] private float minCraftTime;
        [SerializeField, Min(0)] private float maxCraftTime;

        public bool ItemsFit(List<(Item, int)> ingredients, out List<(Item, int)> resultIngredients)
        {
            resultIngredients = new List<(Item, int)>(ingredients);
            foreach (var input in inputIngredients)
            {
                var index = ingredients.FindIndex(p => input.ItemFit(p.Item1) && p.Item2 >= input.GetAmount());
                if (index == -1)
                    return false;
                resultIngredients[index] = (resultIngredients[index].Item1, resultIngredients[index].Item2 - input.GetAmount());
            }
            return true;
        }

        public int GetInputItemsAmount() => inputIngredients.Sum(i => i.GetAmount());
        
        public float GetCraftTime() => Random.Range(minCraftTime, maxCraftTime);

        public (Item, int)[] GetResult() => result.Select(r => r.GetResult()).ToArray();
    }
}