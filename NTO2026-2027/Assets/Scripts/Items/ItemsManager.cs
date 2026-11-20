using System.Linq;
using Items.ScriptableObjects;
using UnityEngine;

namespace Chairs.Items
{
    public sealed class ItemsManager : MonoBehaviour
    {
        private static ItemsManager _instance;
        
        [SerializeField] private ItemConfig[] itemConfigs;
        
        private Item[] _items;

        private void Awake()
        {
            _instance = this;
            
            _items = new Item[itemConfigs.Length];
            for (var i = 0; i < itemConfigs.Length; i++)
                _items[i] = itemConfigs[i].GetItem();
        }

        public static Item GetItem(string id) => _instance._items.First(i => i.Id == id);
    }
}