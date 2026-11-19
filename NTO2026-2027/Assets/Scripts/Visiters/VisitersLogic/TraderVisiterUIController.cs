using System.Linq;
using Chairs.Items;
using UIWindows;
using UnityEngine;

namespace Chairs.Visiters.VisitersLogic
{
    public class TraderVisiterUIController : UIWindowController
    {
        public class TradeInfo
        {
            public readonly Item Item;
            public readonly int Amount;
            public readonly int Price;
            
            public TradeInfo(Item item, int amount, int price)
            {
                Item = item;
                Amount = amount;
                Price = price;
            }
        }
        
        private readonly TraderVisiter _visiter;
        private readonly TransformFollowable _followable;
        private readonly TradeInfo[] _trades;
        
        private TraderVisiterUIView _view;

        public TraderVisiterUIController(TraderVisiter visiter, TransformFollowable followable) : base("trader-visiter")
        {
            _visiter = visiter;
            _followable = followable;
            _trades = GetTradeInfos();
        }

        protected override UIWindowView CreateView()
        {
            _view = new TraderVisiterUIView(this, _followable, _trades);
            _view.InitContent();
            return _view;
        }

        private TradeInfo[] GetTradeInfos() =>
            _visiter.GetTrades().Select(t =>
                new TradeInfo(
                    t.Item.GetItem(), 
                    Random.Range(t.MinAmount, t.MaxAmount + 1), 
                    Random.Range(t.MinPrice, t.MaxPrice + 1))).ToArray();

        public void ConfirmPurchase(int[] amounts, int sum)
        {
            _visiter.ConfirmPurchase(amounts, sum);
        }
    }
}