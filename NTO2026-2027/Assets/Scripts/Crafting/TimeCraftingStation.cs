using Chairs.Items;
using UnityEngine;

namespace Chairs.Crafting
{
    public class TimeCraftingStation : CraftingStation
    {
        [Header("Time Crafting Station"), SerializeField, Min(0)] private float timeModifier = 1;

        public float TimeModifier
        {
            get => timeModifier;
            set => timeModifier = Mathf.Max(0, value);
        }

        private void Update()
        {
            if (WorkingRecipes.Count == 0)
                return;
            
            foreach (var recipe in WorkingRecipes)
            {
                recipe.AddTimer(Time.deltaTime * TimeModifier);
            }
            TimerUpdated();
        }
        
        protected virtual void TimerUpdated(){}

        protected override void ItemsAdded(Item item, int amount)
        {
            if (!item.IsTimeCraftingStationSpeedChanger || !item.Tags.HasTag(ignoreMaxAmountTag))
                return;
            
            TimeModifier *= Mathf.Pow(item.TimeCraftingStationSpeedModifier, amount);
            var index = ItemsWithoutRecipes.FindIndex(t => t.Item1.Id == item.Id);
            ItemsWithoutRecipes.RemoveAt(index);
        }

        protected override void RecipeTaken(RecipeOnWork recipe)
        {
            TimeModifier = 1;
        }
    }
}