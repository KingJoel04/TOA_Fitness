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
    // Registration page: a new user creates an account.
    // The details are saved in Users.csv in the order: Email, Username, Password.
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();

            // Hide the password characters by default
            txtPassword.UseSystemPasswordChar = true;
            txtCPassword.UseSystemPasswordChar = true;

            // Size of the show/hide (eye) icons
            iconButton1.IconSize = 16;
            iconButton2.IconSize = 16;
        }

        private void Registration_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        // Runs when the user clicks the Create Account button
        private void btnAccount_Click(object sender, EventArgs e)
        {
            // Check 1: every field must be filled in
            if (txtEmail.Text == "" || txtUsername.Text == "" ||
                txtPassword.Text == "" || txtCPassword.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
            }
            // Check 2: the email must look valid (contains @ and a dot)
            else if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");
            }
            // Check 3: both passwords must match
            else if (txtPassword.Text != txtCPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
            }
            else
            {
                // Path to Users.csv in the application's running folder (bin\Debug).
                // The Login form reads user details from this same file.
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Users.csv");

                if (!File.Exists(filePath))
                {
                    // The file doesn't exist yet, so create it with a header line
                    File.WriteAllText(filePath, "Email,Username,Password" + Environment.NewLine);
                }
                else
                {
                    // If the last line doesn't end with a new line, add one so the
                    // new user starts on its own line (and isn't joined to the header)
                    string existing = File.ReadAllText(filePath);
                    if (existing.Length > 0 && !existing.EndsWith("\n"))
                    {
                        File.AppendAllText(filePath, Environment.NewLine);
                    }
                }

                // Add the new user's details on a new line, keeping all existing users.
                // Order: Email, Username, Password.
                File.AppendAllText(filePath,
                    txtEmail.Text + "," +
                    txtUsername.Text + "," +
                    txtPassword.Text + Environment.NewLine);

                // Show success message
                MessageBox.Show("Account created successfully!");

                // Open the Login form
                Login login = new Login();
                login.Show();

                // Hide the Registration form
                this.Hide();
            }
        }

        // Show/hide the password when the eye icon is clicked
        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (txtPassword.UseSystemPasswordChar == true)
            {
                txtPassword.UseSystemPasswordChar = false;                      // show the password
                iconButton1.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;                       // hide the password
                iconButton1.IconChar = FontAwesome.Sharp.IconChar.Eye;
            }
        }

        // Show/hide the confirm password when its eye icon is clicked
        private void iconButton2_Click(object sender, EventArgs e)
        {
            if (txtCPassword.UseSystemPasswordChar == true)
            {
                txtCPassword.UseSystemPasswordChar = false;                     // show the password
                iconButton2.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;
            }
            else
            {
                txtCPassword.UseSystemPasswordChar = true;                      // hide the password
                iconButton2.IconChar = FontAwesome.Sharp.IconChar.Eye;
            }
        }
    }
}