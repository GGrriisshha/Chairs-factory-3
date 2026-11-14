using UIWindows;

namespace Inventory
{
    public class InventoryController : UIWindowController
    {
        private readonly InventoryConfig _config;
        
        public InventoryController(InventoryConfig config) : base("Inventory")
        {
            _config = config;
        }

        protected override UIWindowView CreateView()
        {
            throw new System.NotImplementedException();
        }
    }
}