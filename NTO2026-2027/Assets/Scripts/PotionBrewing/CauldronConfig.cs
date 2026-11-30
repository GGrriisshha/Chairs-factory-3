using System.Linq;
using Chairs.Items;
using Items.ScriptableObjects;
using UnityEngine;
using UnityEngine.UIElements;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Chairs.PotionBrewing
{
    [CreateAssetMenu(fileName = "New Cauldron Config", menuName = "Chairs/Mechanics/Cauldron", order = 0)]
    public class CauldronConfig : ScriptableObject
    {
        [Header("Map"), SerializeField] private AreaBounds[] areas;
        [SerializeField, Min(0)] private Vector2 size;

        [Header("Potions"), SerializeField] private ItemConfig[] potions;

        [Header("UI"), SerializeField] private VisualTreeAsset mainUITemplate;
        [SerializeField] private VisualTreeAsset areaTemplate;
        [SerializeField] private VisualTreeAsset potionTemplate;
        [SerializeField] private Sprite backgroundSprite;

        public AreaBounds[] Areas => areas;
        public Vector2 Size => size;
        public Item[] Potions => potions.Select(p => p.GetItem()).Where(p => p.IsPotion).ToArray();
        public VisualTreeAsset MainUITemplate => mainUITemplate;
        public VisualTreeAsset AreaTemplate => areaTemplate;
        public VisualTreeAsset PotionTemplate => potionTemplate;
        public Sprite BackgroundSprite => backgroundSprite;

#if UNITY_EDITOR
        public void SetSize(Vector2 newSize) => size = newSize;
        public void SetAreas(AreaBounds[] newAreas) => areas = newAreas;
        public void SetPotions((Vector2, float)[] info)
        {
            for (var i = 0; i < potions.Length; i++)
            {
                potions[i].SetPotionData(info[i].Item1, info[i].Item2);
            }
        }

        public void SetPotionsDirty()
        {
            foreach (var potionConfig in potions)
            {
                EditorUtility.SetDirty(potionConfig);
            }
        }
#endif
    }
}