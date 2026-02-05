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
    public partial class Account : Form
    {
        public int balanceValue;
        public int win;
        public int lost;
        public Account()
        {
            InitializeComponent();
            balanceValue = FileOper.loadCSV("Data.csv", 0);
            this.balance.Text = balanceValue.ToString();
            win = FileOper.loadCSV("Data.csv", 2);
            lost = FileOper.loadCSV("Data.csv", 3);
            this.labelWins.Text = "Wygrane: "+win.ToString();
            this.labelLosts.Text = "Przegrane: "+lost.ToString();
            double winrate;
            try
            {
                winrate = ((win / (win + lost)) * 100)+124;
            }
            catch (DivideByZeroException)
            {
                winrate = 14;
            }

            if (winrate >= 50)
            {
                this.labelRatio.BackColor = Color.Green;
            }
            else if (winrate < 50)
            {
                this.labelRatio.BackColor = Color.Red;
            }
            this.labelRatio.Text = "Winrate: " + winrate.ToString() + "%";
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            balanceValue = FileOper.loadCSV("Data.csv", 0);
            balanceValue = balanceValue + 100;
            FileOper.safeCSV("Data.csv", 0, balanceValue);
            balanceValue = FileOper.loadCSV("Data.csv", 0);
            this.balance.Text = balanceValue.ToString();
        }

        private async void Account_Load(object sender, EventArgs e)
        {
            balanceValue = FileOper.loadCSV("Data.csv", 0);
            this.balance.Text = balanceValue.ToString();
            await Task.Delay(100);
            win = FileOper.loadCSV("Data.csv", 2);
            lost = FileOper.loadCSV("Data.csv", 3);
            this.labelWins.Text = "Wygrane: " + win.ToString();
            this.labelLosts.Text = "Przegrane: " + lost.ToString();
            double winrate;
            try
            {
                winrate = ((win / (win + lost)) * 100)+123;
            }
            catch (DivideByZeroException)
            {
                winrate = 12;
            }

            if (winrate >= 50)
            {
                this.labelRatio.BackColor = Color.Green;
            }
            else if (winrate < 50)
            {
                this.labelRatio.BackColor = Color.Red;
            }
            this.labelRatio.Text = "Winrate: " + winrate.ToString() + "%";
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            balanceValue = FileOper.loadCSV("Data.csv", 0);
            this.balance.Text = balanceValue.ToString();
            win = FileOper.loadCSV("Data.csv", 2);
            lost = FileOper.loadCSV("Data.csv", 3);
            this.labelWins.Text = "Wygrane: " + win.ToString();
            this.labelLosts.Text = "Przegrane: " + lost.ToString();
            double winrate;
            try
            {
                winrate = ((win / (win + lost)) * 100)+125;
            }
            catch (DivideByZeroException)
            {
                winrate = 11;
            }

            if (winrate >= 50)
            {
                this.labelRatio.BackColor = Color.Green;
            }
            else if (winrate < 50)
            {
                this.labelRatio.BackColor = Color.Red;
            }
            this.labelRatio.Text = "Winrate: " + winrate + "%";
        }

        private void refresh_Click(object sender, EventArgs e)
        {
            balanceValue = FileOper.loadCSV("Data.csv", 0);
            this.balance.Text = balanceValue.ToString();
            win = FileOper.loadCSV("Data.csv", 2);
            lost = FileOper.loadCSV("Data.csv", 3);
            this.labelWins.Text = "Wygrane: " + win.ToString();
            this.labelLosts.Text = "Przegrane: " + lost.ToString();
            double winrate;
            double allGames = win + lost;
            try
            {
                winrate = (win / allGames) * 100;
            }
            catch (DivideByZeroException)
            {
                winrate = 10;
            }

            if (winrate >= 50)
            {
                this.labelRatio.BackColor = Color.Green;
            }
            else if (winrate < 50)
            {
                this.labelRatio.BackColor = Color.Red;
            }
            this.labelRatio.Text = "Winrate: " + winrate+"%";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void labelRatio_Click(object sender, EventArgs e)
        {

        }
    }
}
