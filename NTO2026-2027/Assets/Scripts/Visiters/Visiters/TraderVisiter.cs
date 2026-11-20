using System.Collections.Generic;
using Chairs.Dialogues;
using Chairs.Inventory;
using Chairs.Items;
using Chairs.Visiters.VisitersLogic;
using UIWindows;
using UnityEngine;

namespace Chairs.Visiters
{
    public class TraderVisiter : Visiter
    {
        private readonly Dialogue _tradeSuccessfulDialogue;
        private readonly Dialogue _tradeFailedDialogue;
        private readonly TraderVisiterConfig.TraderVisiterTradeSetting[] _trades;

        private bool _confirmed;

        public TraderVisiter(string name, Dialogue startDialogue, Dialogue tradeSuccessfulDialogue, Dialogue tradeFailedDialogue, TraderVisiterConfig.TraderVisiterTradeSetting[] trades) : 
            base(name, startDialogue, null)
        {
            _tradeSuccessfulDialogue = tradeSuccessfulDialogue;
            _tradeFailedDialogue = tradeFailedDialogue;
            _trades = trades;
        }

        public override void LogicStateBegan(TransformFollowable uiTransformFollowable)
        {
            UIWindowsParentController.OpenWindow(new TraderVisiterUIController(this, uiTransformFollowable));
        }

        public override bool CanBeginEndState() => _confirmed;

        public override void LogicStateEnded(){}

        public TraderVisiterConfig.TraderVisiterTradeSetting[] GetTrades() => _trades;

        public void ConfirmPurchase(int[] amounts, int sum)
        {
            var itemsToAdd = new List<(Item, int)>();
            for (var i = 0; i < _trades.Length; i++)
            {
                if (amounts[i] > 0)
                    itemsToAdd.Add((_trades[i].Item.GetItem(), amounts[i]));
            }
            
            var itemsToAddArray = itemsToAdd.ToArray();

            if (!PlayerInventoryController.HasSpaceForItems(itemsToAddArray))
            {
                Debug.LogError("Not enough space!");
                return;
            }
            
            PlayerInventoryController.AddItemsToExcess(itemsToAddArray);
            VisitersManager.Coins -= sum;
            EndDialogue = sum > 0 ? _tradeSuccessfulDialogue : _tradeFailedDialogue;
            UIWindowsParentController.CloseWindow("trader-visiter");
            
            _confirmed = true;
        }
    }
}