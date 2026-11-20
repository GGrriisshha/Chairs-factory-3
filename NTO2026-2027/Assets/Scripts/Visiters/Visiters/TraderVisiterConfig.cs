using System;
using System.Collections.Generic;
using System.Linq;
using Chairs.Dialogues;
using Items.ScriptableObjects;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Chairs.Visiters
{
    [CreateAssetMenu(fileName = "New Trader Config", menuName = "Chairs/Mechanics/Visiters/Trader")]
    public class TraderVisiterConfig : VisiterConfig
    {
        [Serializable]
        public class TraderVisiterTradeSetting
        {
            [Header("General"), SerializeField, Min(1)]
            private int chancePart = 1;

            [SerializeField] private ItemConfig item;

            [Header("Amount"), SerializeField, Min(1)]
            private int minAmount = 1;

            [SerializeField, Min(1)] private int maxAmount = 1;

            [Header("Price"), SerializeField, Min(1)]
            private int minPrice = 1;

            [SerializeField, Min(1)] private int maxPrice = 1;

            public int ChancePart => chancePart;
            public ItemConfig Item => item;

            public int MinAmount => minAmount;
            public int MaxAmount => maxAmount;

            public int MinPrice => minPrice;
            public int MaxPrice => maxPrice;
        }

        [Header("Trader"), SerializeField] private TraderVisiterTradeSetting[] trades;
        [SerializeField, Min(1)] private int minTradesAmount = 1;
        [SerializeField, Min(1)] private int maxTradesAmount = 1;
        [SerializeField] private DialogueConfig[] tradeSuccessfulDialogues;
        [SerializeField] private DialogueConfig[] tradeFailedDialogues;

        public override Visiter GetVisiter() =>
            new TraderVisiter(
                visiterName,
                GetRandomStartDialogue(),
                GetRandomDialogue(tradeSuccessfulDialogues),
                GetRandomDialogue(tradeFailedDialogues),
                GetRandomTrades()
            );

        private TraderVisiterTradeSetting[] GetRandomTrades()
        {
            var tradesAmount = Random.Range(minTradesAmount, maxTradesAmount + 1);
            var res = new TraderVisiterTradeSetting[tradesAmount];
            var remainingTradeConfigs = new List<TraderVisiterTradeSetting>(trades);
            for (var i = 0; i < tradesAmount; i++)
            {
                var chosenTrade = GetRandomTrade(remainingTradeConfigs);
                res[i] = chosenTrade;
                remainingTradeConfigs.Remove(chosenTrade);
            }

            return res;
        }

        private TraderVisiterTradeSetting GetRandomTrade(List<TraderVisiterTradeSetting> possibleTrades)
        {
            var parts = possibleTrades.Sum(t => t.ChancePart);
            var random = Random.Range(0, parts + 1);
            var sum = 0;
            foreach (var trade in possibleTrades)
            {
                if (trade.ChancePart + sum >= random)
                    return trade;
                sum += trade.ChancePart;
            }

            return possibleTrades[0];
        }
    }
}