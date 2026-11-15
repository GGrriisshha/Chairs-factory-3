using UIWindows;

namespace Chairs.Inventory
{
    public class PlayerInventoryController : UIWindowController
    {
        private readonly InventoryConfig _config;
        
        public PlayerInventoryController(InventoryConfig config) : base("Inventory")
        {
            _config = config;
        }

        protected override UIWindowView CreateView()
        {
            var view = new InventoryUIView(this, _config, new ConstantValuePositionSetter(960, 960));
            view.InitContent();
            return view;
        }
    }
}