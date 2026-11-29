using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace TOA_Fitness
{
    // Login page: a registered user enters a username and password.
    // The details are checked against Users.csv, which the Registration form writes to.
    public partial class Login : Form


    {

        // Tracks whether the password is currently shown (true) or hidden (false)
        private bool isPasswordVisible = false;

        public Login()
        {
            InitializeComponent();

            // Put the cursor in the username box when the form opens
            this.ActiveControl = textBoxUsers;

            // Keep password hidden by default when the form opens
            textBoxPassword.UseSystemPasswordChar = false;
            textBoxPassword.PasswordChar = '●';

            // Show the slashed-out eye icon because the password is currently hidden
            iconButtonHidePassword.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;



        }

        // Runs when the user clicks the Login button
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            // try/catch shows an error message instead of crashing if something goes wrong
            // (for example, a badly formatted line in the file)
            try
            {
                // What the user typed (Trim removes spaces at the start and end)
                string UsersName = textBoxUsers.Text.Trim();
                string Password = textBoxPassword.Text.Trim();

                //string Filepath = "C:\\AIC\\Programing-2\\Users.CSV";
                // Get the path to Users.csv in the application's
                // running folder (bin\Debug).
                // This is the same file used by the Registration form.
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Users.csv");

                // Stop with a message if the user file is missing
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("FilePath doesn't exist!!");
                    return;
                }


                // Read every line of the file into an array (one line per user)
                String[] lines = File.ReadAllLines(filePath);

                // Becomes true if a matching username and password is found
                bool Login = false;

                // Go through each line and look for a match
                for (int i = 0; i < lines.Length; i++)

                {
                    // Split the line into its parts: Email, Username, Password
                    string[] parts = lines[i].Split(',');

                    // parts[1] is the username and parts[2] is the password
                    if (parts[1] == UsersName && parts[2] == Password)
                    {
                        Login = true;
                        break;   // found a match, so stop searching
                    }
                }

                if (Login)
                {
                    // Correct details: clear the boxes, welcome the user and open the Dashboard
                    textBoxUsers.Clear();
                    textBoxPassword.Clear();
                    MessageBox.Show("Login Successful.Wellcome to TOA FITNESS");

                    Dashboard DSB = new Dashboard();
                    DSB.Show();
                    this.Hide();   // hide the Login form


                }
                else
                {
                    // Wrong details: clear the boxes and stay on the Login page
                    textBoxUsers.Clear();
                    textBoxPassword.Clear();
                    MessageBox.Show("Invelid User Name or Passowrd!!");
                }
            }
            catch (Exception ex)
            {
                // Show the error message if anything above failed
                MessageBox.Show(ex.Message);
            }

        }

        // Show/hide the password when the eye icon is clicked.
        // (Note: the designer may use the _Click_1 version below instead of this one.)
        private void iconButtonHidePassword_Click(object sender, EventArgs e)
        {
            // Toggle the password visibility state
            isPasswordVisible = !isPasswordVisible;

            if (isPasswordVisible)
            {
                // Show plain text
                textBoxPassword.UseSystemPasswordChar = false;

                // Change icon to Eye Slash (to indicate clicking it will hide it again)
                iconButtonHidePassword.IconChar = IconChar.EyeSlash;
            }
            else
            {
                // Hide text (masked bullets)
                textBoxPassword.UseSystemPasswordChar = true;

                // Change icon back to standard Eye
                iconButtonHidePassword.IconChar = IconChar.Eye;
            }
        }

        // Runs when the user clicks the Registration button: opens the Registration page
        private void buttonRegistration_Click(object sender, EventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // Show/hide the password when the eye icon is clicked
        private void iconButtonHidePassword_Click_1(object sender, EventArgs e)
        {
            // Toggle the password visibility state
            isPasswordVisible = !isPasswordVisible;

            if (isPasswordVisible)
            {
                // Show plain text ( '\0' clears the password mask )
                textBoxPassword.PasswordChar = '\0';

                // Change icon to an open Eye (to indicate clicking it will hide the password again)
                iconButtonHidePassword.IconChar = FontAwesome.Sharp.IconChar.Eye;
            }
            else
            {
                // Hide text using your custom bullet character
                textBoxPassword.PasswordChar = '●';

                // Change icon back to Eye Slash (to indicate clicking it will reveal the password)
                iconButtonHidePassword.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }

}