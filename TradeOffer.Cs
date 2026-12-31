using System.Collections.Generic;

namespace catan
{
    internal class TradeOffer
    {
        public Player OfferingPlayer { get; }
        public Player ReceivingPlayer { get; }

        public Dictionary<string, int> OfferedResources { get; }
            = new Dictionary<string, int>();

        public Dictionary<string, int> RequestedResources { get; }
            = new Dictionary<string, int>();

        public TradeOffer(Player offeringPlayer, Player receivingPlayer)
        {
            OfferingPlayer = offeringPlayer;
            ReceivingPlayer = receivingPlayer;
        }
    }
}
