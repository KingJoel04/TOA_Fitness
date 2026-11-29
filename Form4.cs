using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TOA_Fitness
{
    // Membership page.
    // Shows the Silver, Gold and Platinum plans with their prices and features.
    // The back arrow button in the top right returns to the Dashboard.
    public partial class Membership : Form
    {
        public Membership()
        {
            InitializeComponent();
        }

        // Back arrow button: return to the Dashboard and hide this page
        private void iconButton1_Click(object sender, EventArgs e)
        {
            Dashboard DSB = new Dashboard();
            DSB.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        // Runs when the Membership page opens (nothing extra to set up yet)
        private void Membership_Load(object sender, EventArgs e)
        {

        }
    }
}