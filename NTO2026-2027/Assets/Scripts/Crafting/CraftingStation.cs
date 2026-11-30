using System.Collections.Generic;
using System.Linq;
using Chairs.Interactives;
using Chairs.Inventory;
using Chairs.Items;
using UnityEngine;

namespace Chairs.Crafting
{
    public abstract class CraftingStation : Interactive
    {
        [Header("General Crafting Station"), SerializeField] private CraftingRecipesConfig recipes;
        [SerializeField] private string tagAllowed;
        [SerializeField] protected string ignoreMaxAmountTag;
        [SerializeField, Min(1)] private int maxInputItems = 1;
        [SerializeField, Min(1)] private int maxRecipes = 1;
        
        [Header("Sounds"), SerializeField] private AudioSource doneSource;
        [SerializeField, Range(0, 2)] private float doneSourcePitchRandom;

        private int _inputItemsAmount;
        
        protected List<(Item, int)> ItemsWithoutRecipes = new List<(Item, int)>();
        protected readonly List<RecipeOnWork> WorkingRecipes = new List<RecipeOnWork>();
        protected readonly List<RecipeOnWork> RecipesNotDone =  new List<RecipeOnWork>();
        protected readonly List<RecipeOnWork> RecipesDone = new List<RecipeOnWork>();
        
        private void OnEnable() => OnWasPressed += Interact;
        private void OnDisable() => OnWasPressed -= Interact;

        private void Interact(int buttonId, RaycastHit hit)
        {
            if (PlayerInventoryController.PlayerSlot.Item != null)
                TryAddItems(buttonId);
            else
                TryGetResult();
        }

        private void TryAddItems(int buttonId)
        {
            if (!PlayerInventoryController.PlayerSlot.Item.Tags.HasTag(tagAllowed))
                return;
            
            AddItems(buttonId);
            ScanForRecipes();
        }

        private void AddItems(int buttonId)
        {
            var itemToSet = PlayerInventoryController.PlayerSlot.Item;
            var ignoreMaxAmount = itemToSet.Tags.HasTag(ignoreMaxAmountTag);
            
            if (maxInputItems == _inputItemsAmount && !ignoreMaxAmount)
                return;
            
            var amountToAdd = buttonId == 0 ? PlayerInventoryController.PlayerSlot.Amount : 1;
            amountToAdd = ignoreMaxAmount ? amountToAdd : Mathf.Min(amountToAdd, maxInputItems - _inputItemsAmount);
            
            var index = ItemsWithoutRecipes.FindIndex(t => t.Item1.Id == itemToSet.Id);
            if (index == -1)
            {
                ItemsWithoutRecipes.Add((itemToSet, 0));
                index = ItemsWithoutRecipes.Count - 1;
            }

            ItemsWithoutRecipes[index] = (itemToSet, ItemsWithoutRecipes[index].Item2 + amountToAdd);
            _inputItemsAmount += ignoreMaxAmount ? 0 : amountToAdd;
            PlayerInventoryController.PlayerSlot.SetItem(itemToSet, PlayerInventoryController.PlayerSlot.Amount - amountToAdd);
            
            ItemsAdded(itemToSet, amountToAdd);
        }

        private void ScanForRecipes()
        {
            var recipe = recipes.GetRecipeByItems(ItemsWithoutRecipes, out var newIngredients);
            while (recipe != null && WorkingRecipes.Count < maxRecipes)
            {
                var recipeOnWork = new RecipeOnWork(recipe);
                WorkingRecipes.Add(recipeOnWork);
                RecipesNotDone.Add(recipeOnWork);
                recipeOnWork.OnDone += () =>
                {
                    RecipesNotDone.Remove(recipeOnWork);
                    RecipesDone.Add(recipeOnWork);
                    RecipeDone(recipeOnWork);

                    doneSource.pitch = Random.Range(1 - doneSourcePitchRandom, 1 + doneSourcePitchRandom);
                    doneSource.Play();
                };
                RecipeAdded(recipeOnWork);
                
                ItemsWithoutRecipes = CleanupIngredients(newIngredients);
                recipe = recipes.GetRecipeByItems(ItemsWithoutRecipes, out newIngredients);
            }
        }

        private static List<(Item, int)> CleanupIngredients(List<(Item, int)> ingredients) =>
            ingredients.Where(i => i is { Item2: > 0, Item1: not null }).ToList();

        private void TryGetResult()
        {
            if (RecipesDone.Count == 0)
            {
                var excess = PlayerInventoryController.AddItemsToExcess(ItemsWithoutRecipes.ToArray());
                ItemsWithoutRecipes = excess.ToList();
            }
            else
            {
                var recipesToRemove = new List<RecipeOnWork>();
                foreach (var recipe in RecipesDone)
                {
                    var result = recipe.GetResult();
                    var excess = PlayerInventoryController.AddItemsToExcess(result);
                    if (excess.Length > 0)
                        recipe.SetResult(excess.ToList());
                    else
                    {
                        RecipeTaken(recipe);
                        recipesToRemove.Add(recipe);
                    }
                }

                foreach (var recipe in recipesToRemove)
                {
                    WorkingRecipes.Remove(recipe);
                    RecipesDone.Remove(recipe);
                    _inputItemsAmount -= recipe.GetRecipe().GetInputItemsAmount();
                }
                
                ScanForRecipes();
            }
        }
        
        protected virtual void RecipeAdded(RecipeOnWork recipe){}
        protected virtual void RecipeDone(RecipeOnWork recipe){}
        protected virtual void RecipeTaken(RecipeOnWork recipe){}
        protected virtual void ItemsAdded(Item item, int amount){}
    }
}