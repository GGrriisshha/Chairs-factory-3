using System;
using System.Linq;
using Chairs.Dialogues;
using Items.ScriptableObjects;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Chairs.Visiters
{
    [CreateAssetMenu(fileName = "New Buyer", menuName = "Chairs/Mechanics/Visiters/Buyer")]
    public class BuyerVisiterConfig : VisiterConfig
    {
        [Serializable]
        public class BuyerVisiterPurchaseSetting
        {
            [Header("Chance"), SerializeField, Min(1)] private int chancePart = 1;
            
            [Header("General"), SerializeField] private ItemConfig potion;
            [SerializeField, Range(1, 100)] private int minQuality = 50;
            [SerializeField, Range(1, 100)] private int maxQuality = 80;
            [SerializeField, Min(60)] private int maxTime = 60;

            [Header("Price"), SerializeField, Min(1)] private int coinsPerMinQuality = 1;
            [SerializeField, Min(1)] private int coinsPerQualityExcess = 2;

            [Header("Reputation"), SerializeField] private int reputationOnSuccessPerMinQuality;
            [SerializeField] private int reputationOnSuccessPerQualityExcess;
            [SerializeField] private int reputationOnFailurePerMinQuality;

            public int ChancePart => chancePart;
            public ItemConfig Potion => potion;
            public int MinQuality => minQuality;
            public int MaxQuality => maxQuality;
            public int MaxTime => maxTime;
            public int CoinsPerMinQuality => coinsPerMinQuality;
            public int CoinsPerQualityExcess => coinsPerQualityExcess;
            public int ReputationOnSuccessPerMinQuality => reputationOnSuccessPerMinQuality;
            public int ReputationOnSuccessPerQualityExcess => reputationOnSuccessPerQualityExcess;
            public int ReputationOnFailurePerMinQuality => reputationOnFailurePerMinQuality;
        }

        [Header("Buyer"), SerializeField] private BuyerVisiterPurchaseSetting[] purchases;

        [Header("End Dialogues"), SerializeField] private DialogueConfig[] dialoguesOnSuccess;
        [SerializeField] private DialogueConfig[] dialoguesOnFailure;

        public override Visiter GetVisiter() =>
            new BuyerVisiter(
                visiterName,
                GetRandomStartDialogue(),
                GetRandomDialogue(dialoguesOnSuccess),
                GetRandomDialogue(dialoguesOnFailure),
                GetRandomPurchase());

        private BuyerVisiterPurchaseSetting GetRandomPurchase()
        {
            var parts = purchases.Sum(p => p.ChancePart);
            var random = Random.Range(0, parts + 1);
            var start = 0;
            foreach (var purchase in purchases)
            {
                if (start + purchase.ChancePart >= random)
                    return purchase;
                start += purchase.ChancePart;
            }

            return purchases[0];
        }
    }
}