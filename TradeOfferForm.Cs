using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace catan
{
    internal class TradeOfferForm : Form
    {
        private Player offeringPlayer;

        private ComboBox PlayerList = new ComboBox();

        private Dictionary<string, NumericUpDown> OfferedInputs
            = new Dictionary<string, NumericUpDown>();

        private Dictionary<string, NumericUpDown> RequestedInputs
            = new Dictionary<string, NumericUpDown>();

        public TradeOffer? Offer { get; private set; }

        public TradeOfferForm(Player currentPlayer, List<Player> players)
        {
            offeringPlayer = currentPlayer;

            this.Text = "Propose Trade";
            this.Size = new Size(560, 440);
            this.StartPosition = FormStartPosition.CenterParent;
        }
    }
}
