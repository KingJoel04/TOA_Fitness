using System;
using System.Windows.Forms;
using System.Drawing;

namespace TOA_Fitness
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnMembership_Click(object sender, EventArgs e)
        {
            Membership membership = new Membership();
            membership.Show();
            this.Hide();
        }

        private void btnTrainer_Click(object sender, EventArgs e)
        {
            PersonalTriner trainer = new PersonalTriner();
            trainer.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
        }

        private void btnStore_Click(object sender, EventArgs e)
        {
            Store store = new Store();
            store.Show();
            this.Hide();
        }

      

        private void btnProfile_Click_1(object sender, EventArgs e)
        {
            Profile p = new Profile();
            p.Show();
            this.Hide();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            PersonalTriner trainer = new PersonalTriner();
            trainer.Show();
            this.Hide();
        }

        private void btnStore_Click_1(object sender, EventArgs e)
        {
            Store s = new Store();
            s.Show();
            this.Hide();
        }
    }
}