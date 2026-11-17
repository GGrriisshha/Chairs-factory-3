namespace Chairs.PotionBrewing
{
    public class CauldronController
    {
        private static CauldronController _instance;
        private readonly CauldronView _view;
        
        public CauldronController(CauldronView view)
        {
            _instance = this;
            _view = view;
        }
    }
}