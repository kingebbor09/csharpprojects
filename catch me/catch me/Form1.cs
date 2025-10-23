using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace catch_me
{
    
    public partial class Form1 : Form
    {
        int xBlue = 1;
        int xRed = 0;
        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(1000, 100);
            pnlContainer.Location = new Point(0,0);
            pnlContainer.Size = new Size(1000, 100);
            pnl2.Size = new Size(20, 20);
            pnl1.Size = new Size(20, 20);
            pnl2.Location = new Point(0,0);
            pnl1.Location = new Point(20,0);
            pnlContainer.BorderStyle = BorderStyle.FixedSingle;
            pnl2.BorderStyle = BorderStyle.FixedSingle;
            pnl1.BorderStyle = BorderStyle.FixedSingle;
            pnl2.BackColor = Color.Red; 
            pnl1.BackColor = Color.Blue;
            timer1.Enabled = true;
            timer1.Interval = 1000;
        }

        private void pnlContainer_Click(object sender, EventArgs e)
        {
            xBlue++;
            pnl1.Location = new Point(xBlue * 20, 0);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            xRed++;
            pnl2.Location = new Point(xRed * 20, 0);
            int newInterval = (int)(0.9 * (float)timer1.Interval);
            if (newInterval > 50)
            {
                timer1.Interval = newInterval;
            }
            


        }
    }
}
