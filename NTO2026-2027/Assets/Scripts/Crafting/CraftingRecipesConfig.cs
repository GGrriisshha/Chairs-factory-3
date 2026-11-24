using System.Collections.Generic;
using Chairs.Items;
using UnityEngine;

namespace Chairs.Crafting
{
    [CreateAssetMenu(fileName = "New Recipes", menuName = "Chairs/Mechanics/Crafting/Recipes", order = 0)]
    public class CraftingRecipesConfig : ScriptableObject
    {
        [SerializeField] private List<Recipe> recipes;

        public Recipe GetRecipeByItems(List<(Item, int)> ingredients, out List<(Item, int)> resultIngredients)
        {
            foreach (var recipe in recipes)
            {
                if (recipe.ItemsFit(ingredients, out resultIngredients))
                    return recipe;
            }

            resultIngredients = null;
            return null;
        }
    }
}