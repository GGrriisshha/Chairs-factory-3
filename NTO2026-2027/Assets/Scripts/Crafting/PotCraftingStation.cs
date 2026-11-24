using UnityEngine;

namespace Chairs.Crafting
{
    public class PotCraftingStation : TimeCraftingStation
    {
        [Header("Pot"), SerializeField, Min(0)] private float scaleModifier = 1;
        [SerializeField] private Transform representationParent;

        private Transform _representation;
        private float _duration;
        private float _timer;

        protected override void RecipeAdded(RecipeOnWork recipe)
        {
            var result = recipe.GetRecipe().GetResult()[0].Item1;
            _representation = Instantiate(result.PotItemRepresentation, representationParent).transform;
            representationParent.localScale = Vector3.zero;
            _duration = recipe.GetCraftingTime();
            _timer = 0;
        }

        protected override void TimerUpdated()
        {
            _timer += Time.deltaTime * TimeModifier;
            var scale = Mathf.Min(1, _timer / _duration) * scaleModifier;
            representationParent.localScale = Vector3.one * scale;
        }

        protected override void RecipeTaken(RecipeOnWork recipe)
        {
            base.RecipeTaken(recipe);
            Destroy(_representation.gameObject);
        }
    }
}