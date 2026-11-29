using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TOA_Fitness
{
    // Profile page.
    // Shows the logged-in member's details (name, username, email, membership and status)
    // loaded from Users.csv. The member can edit their username and email and save the changes.
    public partial class Profile : Form
    {
        // The username of the member whose profile is shown
        private string currentUsername = "";

        // Opens the page without a user (the fields stay empty)
        public Profile()
        {
            InitializeComponent();

        }

        // Opens the page for a specific user and fills in their details
        public Profile(string username)
        {
            InitializeComponent();

            currentUsername = username;   // remember who we are showing

            LoadProfile();                // fill the text boxes from Users.csv
        }



        // ---------- Sidebar ----------
        // Each button opens its page and hides the Profile page.

        // Dashboard button: open the Dashboard
        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            d.Show();
            this.Hide();
        }

        // Store button: open the Store
        private void btnStore_Click(object sender, EventArgs e)
        {
            Store s = new Store();
            s.Show();
            this.Hide();
        }

        // Membership button: open the Membership page
        private void btnMembership_Click(object sender, EventArgs e)
        {
            Membership m = new Membership();
            m.Show();
            this.Hide();
        }

        // Personal Trainer button: open the Personal Trainer page
        private void btnTrainer_Click(object sender, EventArgs e)
        {
            PersonalTriner p = new PersonalTriner();
            p.Show();
            this.Hide();
        }

        // Runs when the page opens (nothing extra to set up yet)
        private void Form8_Load(object sender, EventArgs e)
        {
        }

        // ---------- Loading the profile ----------

        // Finds the current user in Users.csv and shows their details in the text boxes.
        // Each line of Users.csv is: Email, Username, Password
        private void LoadProfile()
        {
            string filePath = Path.Combine(
        Application.StartupPath, "Users.csv");

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                // Start at line 1 to skip the header line
                for (int i = 1; i < lines.Length; i++)
                {
                    string[] parts = lines[i].Split(',');

                    // Only use lines that have all three parts
                    if (parts.Length >= 3)
                    {
                        // parts[1] is the username: is this the user we are looking for?
                        if (parts[1] == currentUsername)
                        {
                            textBox1.Text = parts[1];   // name shown at the top (the username)
                            textBox2.Text = parts[1];   // Username
                            textBox3.Text = parts[0];   // Email

                            // Membership details are not stored yet
                            textBox4.Text = "Not available";   // Membership
                            textBox5.Text = "Not available";   // Status

                            break;   // found the user, so stop searching
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Users.csv file not found!");
            }


        }


        // ---------- Editing the profile ----------

        // Edit Profile button. It works in two steps:
        //   1st click: unlock the username and email boxes so they can be changed
        //   2nd click ("Save Changes"): save the new details into Users.csv
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "✏️ Edit Profile")
            {
                // Step 1: allow editing and change the button to "Save Changes"
                textBox2.ReadOnly = false;
                textBox3.ReadOnly = false;

                btnEdit.Text = "Save Changes";
            }
            else
            {
                // Step 2: save the changes
                string filePath = Path.Combine(
                    Application.StartupPath, "Users.csv");

                string[] lines = File.ReadAllLines(filePath);

                // Find this user's line and replace it with the new email and username
                // (the password, parts[2], stays the same)
                for (int i = 1; i < lines.Length; i++)
                {
                    string[] parts = lines[i].Split(',');

                    if (parts.Length >= 3 && parts[1] == currentUsername)
                    {
                        lines[i] = textBox3.Text + "," +   // new email
                                   textBox2.Text + "," +   // new username
                                   parts[2];               // same password

                        break;
                    }
                }

                // Write all the lines back to the file
                File.WriteAllLines(filePath, lines);

                // Remember and show the new username
                currentUsername = textBox2.Text;
                textBox1.Text = currentUsername;

                // Lock the boxes again and change the button back
                textBox2.ReadOnly = true;
                textBox3.ReadOnly = true;

                btnEdit.Text = "✏️ Edit Profile";

                MessageBox.Show("Profile updated successfully!");
            }
        }

        // Renew Membership button: open the Membership page
        private void btnRenewMembership_Click(object sender, EventArgs e)
        {
            Membership m = new Membership();
            m.Show();
            this.Hide();
        }
    }
}