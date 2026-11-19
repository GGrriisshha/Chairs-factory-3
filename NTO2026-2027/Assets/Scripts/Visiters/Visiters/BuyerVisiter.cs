using Chairs.Visiters.VisitersLogic;
using UIWindows;
using UnityEngine;

namespace Chairs.Visiters
{
    public class BuyerVisiter : Visiter
    {
        private readonly Dialogue _dialogueOnSuccess;
        private readonly Dialogue _dialogueOnFailure;
        private readonly BuyerVisiterConfig.BuyerVisiterPurchaseSetting _purchase;
        private readonly int _purchaseMinQuality;
        private readonly int _baseCoinReward;
        private readonly int _baseReputationOnSuccess;
        private readonly int _baseReputationOnFailure;

        private float _timer;

        private bool _confirmed;

        public BuyerVisiter(string name, Dialogue startDialogue, Dialogue dialogueOnSuccess, Dialogue dialogueOnFailure, BuyerVisiterConfig.BuyerVisiterPurchaseSetting purchase) : 
            base(name, startDialogue, null)
        {
            _dialogueOnSuccess = dialogueOnSuccess;
            _dialogueOnFailure = dialogueOnFailure;
            _purchase = purchase;

            _purchaseMinQuality = Random.Range(_purchase.MinQuality, _purchase.MaxQuality + 1);
            _baseCoinReward = _purchase.CoinsPerMinQuality * _purchaseMinQuality;
            _baseReputationOnSuccess = _purchase.ReputationOnSuccessPerMinQuality * _purchaseMinQuality;
            _baseReputationOnFailure = _purchase.ReputationOnFailurePerMinQuality * _purchaseMinQuality;
        }

        public override void LogicStateBegan(TransformFollowable followable)
        {
            UIWindowsParentController.OpenWindow(new BuyerVisiterUIController(this, followable));
        }

        public override bool CanBeginEndState()
        {
            var remainingTime = _purchase.MaxTime - Mathf.FloorToInt(_timer);
            if (remainingTime == -1)
            {
                ConfirmPurchase(false, 0);
                return true;
            }
            BuyerVisiterUIController.RedrawTimer(remainingTime);
            _timer += Time.deltaTime;
            return _confirmed;
        }

        public override void LogicStateEnded(){}

        public void ConfirmPurchase(bool success, int qualityExcess)
        {
            if (success)
            {
                var coinReward = _baseCoinReward + _purchase.CoinsPerQualityExcess * qualityExcess;
                var reputationReward = _baseReputationOnSuccess + _purchase.ReputationOnSuccessPerQualityExcess * qualityExcess;
                VisitersManager.Coins += coinReward;
                VisitersManager.Reputation += reputationReward;
                EndDialogue = _dialogueOnSuccess;
                
                Debug.Log($"You sell {_purchase.Potion.GetItem().Name} for {coinReward} coins and {reputationReward} reputation.");
            }
            else
            {
                VisitersManager.Reputation += _baseReputationOnFailure;
                EndDialogue = _dialogueOnFailure;
                
                Debug.Log($"You failed to sell {_purchase.Potion.GetItem().Name} and lost {_baseReputationOnFailure} reputation.");
            }
            Debug.Log($"Current coins: {VisitersManager.Coins} | Current reputation: {VisitersManager.Reputation}");

            _confirmed = true;
        }

        public string GetPurchaseId() => _purchase.Potion.GetItem().Id;
        public Sprite GetPurchaseIcon() => _purchase.Potion.GetItem().Icon;
        public string GetPurchaseName() => _purchase.Potion.GetItem().Name;
        public int GetMinQuality() => _purchaseMinQuality;
        public int GetBaseCoinReward() => _baseCoinReward;
        public int GetCoinRewardPerExcess() => _purchase.CoinsPerQualityExcess;
    }
}