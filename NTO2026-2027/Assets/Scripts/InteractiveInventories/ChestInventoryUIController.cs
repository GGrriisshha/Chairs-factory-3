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
        private InventoryUIView _view;
        
        public ChestInventoryUIController(int index, InventoryConfig config, InventoryModel model, TransformFollowable followable) : base($"chest-{index}")
        {
            _config = config;
            _model = model;
            _followable = followable;
        }

        protected override UIWindowView CreateView()
        {
            _view = new InventoryUIView(this, _config, new FollowPositionSetter(_followable), _model.Slots,
                new Translate(new Length(-50, LengthUnit.Percent), new Length(-50, LengthUnit.Percent)));
            _view.InitContent();
            return _view;
        }
    }
}