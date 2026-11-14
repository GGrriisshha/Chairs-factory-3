namespace Inventory
{
    public class InventoryModel
    {
        public readonly Slot[] Slots;
        
        public InventoryModel(int inventorySize, InventoryConfig.RuntimeStartItemConfig[] startItems)
        {
            Slots = new Slot[inventorySize];
            for (var i = 0; i < inventorySize; i++)
                Slots[i] = new Slot();

            foreach (var startItemConfig in startItems)
                Slots[startItemConfig.SlotIndex].SetItem(startItemConfig.Item, startItemConfig.Amount);
        }
    }
}