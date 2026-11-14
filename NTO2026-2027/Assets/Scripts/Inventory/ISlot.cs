using Chairs.Items;

namespace Inventory
{
    public interface ISlot
    {
        public Item Item { get; }
        public int Amount { get; }
        
        public void RefreshInfo();

        public void SetItem(Item item, int amount = 1);
        public void SwapItems(ISlot slot);
    }
}