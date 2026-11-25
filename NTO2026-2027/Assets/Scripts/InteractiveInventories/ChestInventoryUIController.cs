using Chairs.Inventory;
using UIWindows;
using UnityEngine.UIElements;

namespace InteractiveInventories
{
    public class ChestInventoryUIController : UIWindowController
    {
        private readonly InventoryConfig _config;
        private readonly InventoryModel _model;
        private readonly TransformFollowable _followable;
        
        public ChestInventoryUIController(int index, InventoryConfig config, InventoryModel model, TransformFollowable followable) : base($"chest-{index}")
        {
            _config = config;
            _model = model;
            _followable = followable;
        }

        protected override UIWindowView CreateView()
        {
            var view = new InventoryUIView(this, _config, new FollowPositionSetter(_followable), _model.Slots,
                new Translate(new Length(-50, LengthUnit.Percent), new Length(-50, LengthUnit.Percent)));
            view.InitContent();
            return view;
        }
    }
}