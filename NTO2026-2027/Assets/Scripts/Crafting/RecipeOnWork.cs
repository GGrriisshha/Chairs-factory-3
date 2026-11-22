using System;
using System.Collections.Generic;
using System.Linq;
using Chairs.Items;
using UnityEngine;

namespace Chairs.Crafting
{
    public class RecipeOnWork
    {
        private readonly Recipe _recipe;
            
        private float _timer;
        private readonly float _craftingTime;
        
        private List<(Item, int)> _result = new List<(Item, int)>();

        public event Action OnDone;

        public RecipeOnWork(Recipe recipe)
        {
            _recipe = recipe;
            _craftingTime = recipe.GetCraftTime();
        }

        public bool IsDone() => _timer >= _craftingTime;
        public (Item, int)[] GetResult() => _result.ToArray();
        public Recipe GetRecipe() => _recipe;
        public float GetCraftingTime() => _craftingTime;

        public void SetResult(List<(Item, int)> result) => _result = result;

        public void AddTimer(float delta)
        {
            if (IsDone())
                return;

            _timer += delta;

            if (!IsDone()) return;
            
            _result = _recipe.GetResult().ToList();
            OnDone?.Invoke();
        }
    }
}