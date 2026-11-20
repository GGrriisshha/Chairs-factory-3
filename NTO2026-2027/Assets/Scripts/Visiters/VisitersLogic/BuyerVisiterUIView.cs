using Chairs.Inventory;
using UIWindows;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chairs.Visiters.VisitersLogic
{
    public class BuyerVisiterUIView : UIWindowView
    {
        private readonly BuyerVisiterUIController _controller;
        
        private Label _timerLabel;

        public BuyerVisiterUIView(BuyerVisiterUIController controller, TransformFollowable followable) :
            base(controller, "Покупка", new FollowPositionSetter(followable))
        {
            _controller = controller;
        }

        public override void InitContent()
        {
            var template = Resources.Load<VisualTreeAsset>("Templates/BuyerVisiterTemplate");
            var instance = template.Instantiate();
            Content.Add(instance);

            _timerLabel = instance.Q<Label>("remaining-time");
            instance.Q<Image>("purchase-item-icon").sprite = _controller.GetPurchaseIcon();
            instance.Q<Label>("purchase-item-name").text = _controller.GetPurchaseName();
            instance.Q<Label>("purchase-quality").text = $"Минимальное качество: {_controller.GetMinQuality()}%";
            instance.Q<Label>("coin-reward").text =
                $"Монеты в награду: {_controller.GetBaseCoinReward()} + {_controller.GetCoinRewardPerExcess()} за доп. % качества.";
            instance.Q<Button>("refuse").clicked += () => TryConfirmSell(false);
            instance.Q<Button>("sell").clicked += () => TryConfirmSell(true);
        }

        private void TryConfirmSell(bool confirmed)
        {
            var success = false;
            var qualityExcess = 0;
            if (confirmed)
            {
                var potion = PlayerInventoryController.GetFirst(i =>
                    i != null && i.Id == _controller.GetPurchaseId() && i.PotionQuality >= _controller.GetMinQuality());
                if (potion != null)
                {
                    PlayerInventoryController.RemoveItems((potion, 1));
                    success = true;
                    qualityExcess = potion.PotionQuality - _controller.GetMinQuality();
                }
            }
            _controller.Confirm(success, qualityExcess);
            UIWindowsParentController.CloseWindow("buyer-visiter");
        }

        public void RedrawTimer(int remainingTime)
        {
            _timerLabel.text = $"Осталось {remainingTime} сек.";
        }
    }
}