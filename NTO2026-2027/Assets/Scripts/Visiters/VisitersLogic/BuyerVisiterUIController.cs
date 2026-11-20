using UIWindows;
using UnityEngine;

namespace Chairs.Visiters.VisitersLogic
{
    public class BuyerVisiterUIController : UIWindowController
    {
        private static BuyerVisiterUIController _instance;
        
        private readonly BuyerVisiter _visiter;
        private readonly TransformFollowable _followable;

        private BuyerVisiterUIView _view;

        public BuyerVisiterUIController(BuyerVisiter visiter, TransformFollowable followable) : base("buyer-visiter")
        {
            _visiter = visiter;
            _followable = followable;
        }

        public override void Opened() => _instance = this;
        public override void Closed() => _instance = null;

        protected override UIWindowView CreateView()
        {
            _view = new BuyerVisiterUIView(this, _followable);
            _view.InitContent();
            return _view;
        }

        public void Confirm(bool success, int qualityExcess)
        {
            _visiter.ConfirmPurchase(success, qualityExcess);
        }

        public string GetPurchaseId() => _visiter.GetPurchaseId();
        public Sprite GetPurchaseIcon() => _visiter.GetPurchaseIcon();
        public string GetPurchaseName() => _visiter.GetPurchaseName();
        public int GetMinQuality() => _visiter.GetMinQuality();
        public int GetBaseCoinReward() => _visiter.GetBaseCoinReward();
        public int GetCoinRewardPerExcess() => _visiter.GetCoinRewardPerExcess();
        
        public static void RedrawTimer(int remaining) => _instance?._view.RedrawTimer(remaining);
    }
}