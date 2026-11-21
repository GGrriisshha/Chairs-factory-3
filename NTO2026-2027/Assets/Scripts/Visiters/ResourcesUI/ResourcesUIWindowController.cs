using UIWindows;

namespace Chairs.Visiters.ResourcesUI
{
    public class ResourcesUIWindowController : UIWindowController
    {
        private readonly float _tooltipDuration;
        private ResourcesUIWindowView _view;

        public ResourcesUIWindowController(float tooltipDuration) : base("resources-window")
        {
            _tooltipDuration = tooltipDuration;
        }

        protected override UIWindowView CreateView()
        {
            _view = new ResourcesUIWindowView(this, _tooltipDuration);
            _view.InitContent();
            return _view;
        }

        protected override void UpdateLogic()
        {
            _view.UpdateTooltips();
        }
    }
}