using System;
using Chairs.Items;
using UnityEngine;

namespace Chairs.Inventory
{
    public class Slot : ISlot
    {
        private Item _item;
        private int _amount;

        public Item Item
        {
            get
            {
                RefreshInfo();
                return _item;
            }
        }

        public int Amount => _amount;
        
        public void RefreshInfo()
        {
            if (_amount >= 0 && (_item == null || _amount != 0)) return;
            
            _amount = Mathf.Max(0, _amount);
            if (_amount == 0)
                _item = null;
            Changed?.Invoke();
        }

        public void SetItem(Item item, int amount = 1)
        {
            _item = item;
            _amount = Mathf.Clamp(amount, 0, item?.MaxStack ?? 0);
            RefreshInfo();
            Changed?.Invoke();
        }

        public void SwapItems(ISlot slot)
        {
            var tempCount = Amount;
            var tempItem = Item;
            SetItem(slot.Item, slot.Amount);
            slot.SetItem(tempItem, tempCount);
        }

        public event Action Changed;
    }
}