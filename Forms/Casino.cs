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
    public partial class Casino : Form
    {

        public Casino()
        {
            InitializeComponent();
        }
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            Form f = null;
            switch (e.ClickedItem.Text)
            {
                case "Konto":
                    f = new Account();
                    //f.BackColor = Color.Yellow;
                    break;
                case "Ruletka":
                    f = new Roulette();
                    //f.BackColor = Color.Red;
                    break;
                case "Rzut Monetą":
                    f = new Coinflip();
                    //f.BackColor = Color.Orange;
                    break;
            }
            f.MdiParent = this;
            f.Show();
        }
    }
}
