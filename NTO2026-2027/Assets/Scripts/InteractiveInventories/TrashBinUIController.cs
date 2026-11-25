using Chairs.Inventory;
using UIWindows;
using UnityEngine.UIElements;

namespace InteractiveInventories
{
    public class TrashBinUIController : UIWindowController
    {
        private readonly InventoryConfig _config;
        private readonly TransformFollowable _followable;
        private readonly InventoryModel _model;

        public TrashBinUIController(InventoryConfig config, TransformFollowable followable, InventoryModel model) : base("trash-bin")
        {
            _config = config;
            _followable = followable;
            _model = model;
        }

        protected override UIWindowView CreateView()
        {
            var view = new TrashBinUIView(this, _config, new FollowPositionSetter(_followable), _model.Slots,
                new Translate(new Length(-50, LengthUnit.Percent), new Length(-50, LengthUnit.Percent)));
            view.InitContent();
            return view;
        }
    }
}