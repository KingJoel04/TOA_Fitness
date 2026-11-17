using System;
using System.Windows.Forms;

namespace TOA_Fitness
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnMembership_Click(object sender, EventArgs e)
        {
            Membership membershipForm = new Membership();
            membershipForm.Show();

            //Hide the current form (Dashboard)
            this.Hide();
        }
    }
}