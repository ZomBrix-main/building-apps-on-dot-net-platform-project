using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projekt.Forms
{
    public partial class Coinflip : Form
    {
        public Coinflip()
        {
            InitializeComponent();
        }

        private void buttonFlip_Click(object sender, EventArgs e)
        {
            Random r = new Random();
            int result = r.Next(1,3);
            int balanceValue;
            int betValue;
            int lose;
            int win;
            balanceValue = FileOper.loadCSV("Data.csv", 0);
            win = FileOper.loadCSV("Data.csv", 2);
            lose = FileOper.loadCSV("Data.csv", 3);
            betValue = Convert.ToInt32(this.bet.Text);
            if (betValue > balanceValue)
            {
                betValue = balanceValue;
            }
            balanceValue = balanceValue - betValue;
            FileOper.safeCSV("Data.csv", 0, balanceValue);

            if (this.awers.Checked && result == 1)
            {
                betValue = betValue * 2;
                win = win + 1;
            } else
            if (this.rewers.Checked && result == 2)
            {
                betValue = betValue * 2;
                win = win + 1;
            }
            else
            {
                betValue = 0;
                lose = lose + 1;
            }
            if (result == 1)
            {
                this.label2.Text = "Wynik rzutu: Reszka";
            } else
            if (result == 2)
            {
                this.label2.Text = "Wynik rzutu: Orzeł";
            }
            balanceValue = FileOper.loadCSV("Data.csv", 0);
            balanceValue = balanceValue + betValue;
            FileOper.safeCSV("Data.csv", 0, balanceValue);
            FileOper.safeCSV("Data.csv", 2, win);
            FileOper.safeCSV("Data.csv", 3, lose);
        }
    }
}
