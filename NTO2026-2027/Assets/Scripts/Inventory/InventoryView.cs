using UIWindows;
using UnityEngine;

namespace Inventory
{
    public class InventoryView : UIWindowView
    {
        private readonly InventoryConfig _config;
        
        public InventoryView(UIWindowController controller, InventoryConfig config) :
            base(controller, "Inventory", new Vector2(500, 500), new Vector2(150, 150))
        {
            _config = config;
        }

        public override void InitContent()
        {
            _config.InventoryContentTemplateAsset.CloneTree(Content);
        }
    }
}