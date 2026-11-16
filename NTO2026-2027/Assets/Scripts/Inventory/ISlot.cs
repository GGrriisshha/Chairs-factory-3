using System;
using Chairs.Items;

namespace Chairs.Inventory
{
    public interface ISlot
    {
        public Item Item { get; }
        public int Amount { get; }

        public int GetMaxStackSize(int amount);
        
        public void RefreshInfo();

        public void SetItem(Item item, int amount = 1);
        public void SwapItems(ISlot slot);

        public void Interact(int mode, ISlot slot);

        public event Action Changed;
    }
}