using System;
using UnityEngine;

namespace Chairs.Crafting
{
    public class MovingToolCraftingStation : CraftingStation
    {
        [Header("Moving Tool"), SerializeField]
        private MovingTool.MovingTool movingTool;

        [SerializeField, Min(0)] private float speedModifier = 1;

        public float SpeedModifier
        {
            get => speedModifier;
            set => speedModifier = Mathf.Max(0, value);
        }

        private void Awake() => movingTool.OnChanged += MovingToolChanged;
        private void OnDestroy() => movingTool.OnChanged -= MovingToolChanged;

        private void MovingToolChanged(float delta)
        {
            if (RecipesNotDone.Count == 0)
                return;
            
            RecipesNotDone[0].AddTimer(delta * SpeedModifier);
        }
    }
}