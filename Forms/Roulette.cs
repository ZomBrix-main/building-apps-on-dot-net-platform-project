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
    public partial class Roulette : Form
    {
        public Roulette()
        {
            InitializeComponent();
            int rouletteNumber;
            rouletteNumber = FileOper.loadCSV("Data.csv", 1);
            this.lastResult.Text = "Ostatni wynik ruletki:"+rouletteNumber.ToString();
        }

        private async void buttonSpin_Click(object sender, EventArgs e)
        {
            int[] redNumbers = { 1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36 };
            int[] blackNumbers = { 2, 4, 6, 8, 10, 11, 13, 15, 17, 20, 22, 24, 26, 28, 29, 31, 33, 35 };

            Random r = new Random();
            int maxSpinCount = 10 + r.Next(0, 37);
            int balanceValue;
            int modifire;
            int rouletteNumber;
            int betValue;
            int lose;
            int win;
            int doublingTime = 100;
            balanceValue = FileOper.loadCSV("Data.csv", 0);
            rouletteNumber = FileOper.loadCSV("Data.csv", 1);
            win = FileOper.loadCSV("Data.csv", 2);
            lose = FileOper.loadCSV("Data.csv", 3);
            betValue = Convert.ToInt32(this.bet.Text);
            if (betValue > balanceValue)
            {
                betValue = balanceValue;
            }
            balanceValue = balanceValue - betValue;
            FileOper.safeCSV("Data.csv", 0, balanceValue);
            switch (this.rouletteField.Text)
            {
                case "red":
                    modifire = 0; break;
                case "black":
                    modifire = 1; break;
                case "green":
                    modifire = 2; break;
                default: modifire = 3; break;
            }
            for (int i = 0; i < maxSpinCount; i++)
            {
                this.rouletteDispaly.ForeColor = Color.Black;
                rouletteNumber = rouletteNumber + 1;
                if ( rouletteNumber == 37)
                {
                    rouletteNumber = 0;
                }
                if (rouletteNumber == 0)
                {
                    this.rouletteDispaly.BackColor = Color.Green;
                }
                else if (redNumbers.Contains(rouletteNumber))
                {
                    this.rouletteDispaly.BackColor = Color.Red;
                }
                else if (blackNumbers.Contains(rouletteNumber))
                {
                    this.rouletteDispaly.ForeColor = Color.White;
                    this.rouletteDispaly.BackColor = Color.Black;
                }
                this.rouletteDispaly.Text = rouletteNumber.ToString();
                await Task.Delay(doublingTime);
                doublingTime = doublingTime + 20;
            }
            if (rouletteNumber == 0 && modifire == 2)
            {
                betValue = betValue * 14;
                win = win + 1;
            }
            else if (redNumbers.Contains(rouletteNumber) && modifire == 0)
            {
                betValue = betValue * 2;
                win = win + 1;
            }
            else if (blackNumbers.Contains(rouletteNumber) && modifire == 1)
            {
                betValue = betValue * 2;
                win = win + 1;
            }
            else
            {
                betValue = 0;
                lose = lose + 1;
            }
            FileOper.safeCSV("Data.csv", 1, rouletteNumber);
            balanceValue = FileOper.loadCSV("Data.csv", 0);
            balanceValue = balanceValue + betValue;
            FileOper.safeCSV("Data.csv", 0, balanceValue);
            FileOper.safeCSV("Data.csv", 2, win);
            FileOper.safeCSV("Data.csv", 3, lose);

            this.lastResult.Text = "Ostatni wynik ruletki:" + rouletteNumber.ToString();
            this.labelResult.Text = "Wynik:" + rouletteNumber.ToString();
        }
    }
}
