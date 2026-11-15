namespace Chairs.Inventory
{
    public class InventoryModel
    {
        public readonly ISlot[] Slots;
        
        public InventoryModel(InventoryConfig config)
        {
            Slots = new ISlot[config.AmountOfSlots];
            for (var i = 0; i < config.AmountOfSlots; i++)
                Slots[i] = new Slot();

            foreach (var startItemConfig in config.Items)
                Slots[startItemConfig.SlotIndex].SetItem(startItemConfig.Item, startItemConfig.Amount);
        }
    }
}