using System;
using System.Windows.Forms;

namespace TOA_Fitness
{
    // Dashboard (home) page.
    // Shows the logo, images and the sidebar. Each sidebar button opens another page.
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        // Runs when the Dashboard opens (nothing extra to set up yet)
        private void Dashboard_Load(object sender, EventArgs e)
        {
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // ---------- Sidebar ----------
        // Each button opens its page and hides the Dashboard.

        // Membership button: open the Membership page
        private void btnMembership_Click(object sender, EventArgs e)
        {
            Membership membership = new Membership();
            membership.Show();
            this.Hide();
        }

        // Personal Trainer button: open the Personal Trainer page
        private void btnTrainer_Click(object sender, EventArgs e)
        {
            PersonalTriner trainer = new PersonalTriner();
            trainer.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        // Dashboard button: we are already on the Dashboard, so nothing to do
        private void btnDashboard_Click(object sender, EventArgs e)
        {
        }

        // Store button: open the Store page
        private void btnStore_Click_1(object sender, EventArgs e)
        {
            Store store = new Store();
            store.Show();
            this.Hide();
        }

        // Profile button: open the Profile page
        private void btnProfile_Click_1(object sender, EventArgs e)
        {
            Profile profile = new Profile();
            profile.Show();
            this.Hide();
        }
    }
}