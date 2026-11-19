using UIWindows;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chairs.Visiters.VisitersLogic
{
    public class TraderVisiterUIView : UIWindowView
    {
        private readonly TraderVisiterUIController _controller;
        
        private readonly TraderVisiterUIController.TradeInfo[] _tradeInfos;

        private Label _sumLabel;
        private Label[] _tradeAmountLabels;
        private int[] _tradeAmounts;

        public TraderVisiterUIView(TraderVisiterUIController controller, TransformFollowable followable, TraderVisiterUIController.TradeInfo[] tradeInfos) :
            base(controller, "Магазин", new FollowPositionSetter(followable))
        {
            _controller = controller;
            _tradeInfos = tradeInfos;
        }

        public override void InitContent()
        {
            var contentTemplate = Resources.Load<VisualTreeAsset>("Templates/TraderVisiterContentTemplate");
            var contentInstance = contentTemplate.Instantiate();
            Content.Add(contentInstance);

            var content = contentInstance.Q("content");
            
            _tradeAmountLabels = new Label[_tradeInfos.Length];
            _tradeAmounts = new int[_tradeInfos.Length];
            
            var tradeTemplate = Resources.Load<VisualTreeAsset>("Templates/TradeTemplate");
            for (var i = 0; i < _tradeInfos.Length; i++)
            {
                var tradeInstance = tradeTemplate.Instantiate();
                content.Add(tradeInstance);
                
                tradeInstance.Q<Label>("item-name").text = _tradeInfos[i].Item.Name;
                tradeInstance.Q<Image>("item-icon").sprite = _tradeInfos[i].Item.Icon;
                tradeInstance.Q<Label>("item-price").text = $"Цена: {_tradeInfos[i].Price} монет.";
                _tradeAmountLabels[i] = tradeInstance.Q<Label>("item-amount");
                _tradeAmountLabels[i].text = $"0/{_tradeInfos[i].Amount}";

                var i1 = i;
                tradeInstance.Q<Button>("increase-amount").clicked += () => AddToAmount(i1, 1);
                tradeInstance.Q<Button>("decrease-amount").clicked += () => AddToAmount(i1, -1);
            }

            contentInstance.Q<Button>("confirm").clicked += ConfirmPurchase;
            _sumLabel = contentInstance.Q<Label>("sum");
            
            RedrawSumLabel();
        }

        private void AddToAmount(int index, int amount)
        {
            _tradeAmounts[index] = Mathf.Clamp(_tradeAmounts[index] + amount, 0, _tradeInfos[index].Amount);
            _tradeAmountLabels[index].text = $"{_tradeAmounts[index]}/{_tradeInfos[index].Amount}";
            RedrawSumLabel();
        }

        private void RedrawSumLabel()
        {
            _sumLabel.text = $"Итоговая сумма: {CalculateSum()} монет.";
        }
        
        private void ConfirmPurchase()
        {
            var sum = CalculateSum();
            if (sum > VisitersManager.Coins)
                return;
            
            _controller.ConfirmPurchase(_tradeAmounts, sum);
        }

        private int CalculateSum()
        {
            var res = 0;
            for (var i = 0; i < _tradeInfos.Length; i++)
            {
                res += _tradeInfos[i].Price * _tradeAmounts[i];
            }

            return res;
        }
    }
}