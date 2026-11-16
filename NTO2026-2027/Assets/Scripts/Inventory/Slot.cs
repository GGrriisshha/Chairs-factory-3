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
        
        public void Interact(int mode, ISlot slot)
        {
            switch (mode)
            {
                case 0:
                    if (InteractSwap(slot)) break;
                    if (InteractPut(slot)) break;
                    break;
                case 1:
                    if (InteractAdd(slot)) break;
                    if (InteractTakeHalf(slot)) break;
                    break;
            }
        }
        
        private bool InteractSwap(ISlot slot)
        {
            if (Item == null && slot.Item == null)
                return false;

            if (Item != null && slot.Item != null &&
                Item.Id == slot.Item.Id)
                return false;
            
            SwapItems(slot);
            return true;
        }

        private bool InteractPut(ISlot slot)
        {
            if (slot.Item == null || Item == null)
                return false;

            if (slot.Item.Id != Item.Id)
                return false;
            
            var amountToPut = Mathf.Min(slot.Amount,
                Item.MaxStack - Amount);
            
            SetItem(Item, Amount + amountToPut);
            slot.SetItem(Item, slot.Amount - amountToPut);
            return true;
        }

        private bool InteractTakeHalf(ISlot slot)
        {
            if (Item == null || slot.Item != null)
                return false;
            
            var playerPart = Mathf.CeilToInt(Amount / 2f);
            var slotPart = Amount - playerPart;
            
            slot.SetItem(Item, playerPart);
            SetItem(Item, slotPart);
            return true;
        }

        private bool InteractAdd(ISlot slot)
        {
            if (slot.Item == null)
                return false;

            if (Item != null && Item.Id != slot.Item.Id)
                return false;
            
            if (Item != null && Amount == Item.MaxStack)
                return false;
            
            SetItem(slot.Item, Amount + 1);
            slot.SetItem(slot.Item, slot.Amount - 1);
            return true;
        }
    }
}