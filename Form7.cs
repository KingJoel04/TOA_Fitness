using System;
using System.IO;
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
    // Payment page.
    // The member fills in the card details and presses Confirm.
    // Any details are accepted, but every box must be filled in.
    // On success the user's membership is saved as "Active" in Users.csv.
    public partial class Payment : Form
    {
        // The membership being paid for (set by the Membership page before this page opens)
        public string MembershipType { get; set; }

        public Payment()
        {
            InitializeComponent();

            // Open in the middle of the screen at normal size
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
        }

        private void Payment_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            Dashboard DSB = new Dashboard();
            DSB.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            Membership mem = new Membership();
            mem.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {

            Membership mem = new Membership();
            mem.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Store str = new Store();
            str.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Membership mem = new Membership();
            mem.Show();
            this.Hide();
        }

        // Returns true if any text box on the form (including ones inside panels) is blank.
        // Spaces only also counts as blank.
        private bool HasEmptyField(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox && string.IsNullOrWhiteSpace(c.Text))
                    return true;

                // Also check inside panels and other containers
                if (c.HasChildren && HasEmptyField(c))
                    return true;
            }
            return false;
        }

        // Confirm button: checks the fields, then saves the membership as Active in Users.csv
        private void button6_Click(object sender, EventArgs e)
        {
            // If any field is blank, show a message and stop (the payment is not confirmed)
            if (HasEmptyField(this))
            {
                MessageBox.Show("Please fill in all the fields before confirming.",
                                "Missing Details",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Users.csv");

                string[] lines = File.ReadAllLines(filePath);

                bool userFound = false;

                // Find the logged-in user's line and add the membership and "Active" status to it
                // New line format: Email, Username, Password, Membership, Status
                for (int i = 0; i < lines.Length; i++)
                {
                    string[] parts = lines[i].Split(',');

                    if (parts.Length >= 3 &&
                        parts[1] == CurrentUser.Username)
                    {
                        lines[i] = parts[0] + "," +
                                   parts[1] + "," +
                                   parts[2] + "," +
                                   MembershipType + "," +
                                   "Active";

                        userFound = true;
                        break;
                    }
                }

                if (userFound)
                {
                    // Save the updated lines and remember the membership while the app is running
                    File.WriteAllLines(filePath, lines);

                    CurrentUser.Membership = MembershipType;
                    CurrentUser.Status = "Active";

                    MessageBox.Show("Payment Successful! Your membership is now active.");
                }
                else
                {
                    MessageBox.Show("User record not found.");
                }
            }
            catch (Exception ex)
            {
                // Show the error message instead of crashing
                MessageBox.Show(ex.Message);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            Profile pro = new Profile();
            pro.Show();
            this.Hide();
        }

        private void Payment_Load_1(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        // ---------- Sidebar ----------
        // Each button opens its page and hides the Payment page.

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Profile p = new Profile();
            p.Show();
            this.Hide();
        }

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            Dashboard DSB = new Dashboard();
            DSB.Show();
            this.Hide();
        }

        private void btnStore_Click(object sender, EventArgs e)
        {
            Store s = new Store();
            s.Show();
            this.Hide();
        }

        private void btnMembership_Click(object sender, EventArgs e)
        {
            Membership m = new Membership();
            m.Show();
            this.Hide();
        }

        private void btnTrainer_Click(object sender, EventArgs e)
        {
            PersonalTriner p = new PersonalTriner();
            p.Show();
            this.Hide();
        }

        private void buttonPersonalTraining_Click(object sender, EventArgs e)
        {
            Profile p = new Profile();
            p.Show();
            this.Hide();
        }
    }
}