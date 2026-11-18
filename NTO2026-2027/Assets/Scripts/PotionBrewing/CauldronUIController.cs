using UIWindows;

namespace Chairs.PotionBrewing
{
    public class CauldronUIController : UIWindowController
    {
        private readonly CauldronConfig _config;
        
        public CauldronUIController(CauldronConfig config) : base("cauldron-ui")
        {
            _config = config;
        }

        protected override UIWindowView CreateView()
        {
            var view = new CauldronUIView(this, _config);
            view.InitContent();
            return view;
        }
    }
}