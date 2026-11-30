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
    public partial class Login : Form


    {

        private bool isPasswordVisible = false;
        public Login()
        {
            InitializeComponent();
            
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;

            this.ActiveControl = textBoxUsers;

            // Keep password hidden by default when the form opens
            textBoxPassword.UseSystemPasswordChar = false;
            textBoxPassword.PasswordChar = '●';

            // Show the slashed-out eye icon because the password is currently hidden
            iconButtonHidePassword.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;

           

        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string UsersName = textBoxUsers.Text.Trim();
                string Password = textBoxPassword.Text.Trim();

                //string Filepath = "C:\\AIC\\Programing-2\\Users.CSV";
                // Get the path to Users.csv in the application's
                // running folder (bin\Debug).
                // This is the same file used by the Registration form.
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Users.csv");

                if (!File.Exists(filePath))
                {
                    MessageBox.Show("FilePath doesn't exist!!");
                    return;
                }


                String[] lines = File.ReadAllLines(filePath);

                bool Login = false;
                string loggedInEmail = "";
                string loggedInUsername = "";

                for (int i = 0; i < lines.Length; i++)

                {
                    string[] parts = lines[i].Split(',');
                    if (parts[0] == "Email")
                    {
                        continue;
                    }

                    if (parts.Length >= 3 &&
                        parts[1] == UsersName &&
                         parts[2] == Password)
                    {
                        Login = true;

                        loggedInEmail = parts[0];
                        loggedInUsername = parts[1];
                        CurrentUser.Membership = parts.Length >= 4
                        ? parts[3] : "No Membership";

                        CurrentUser.Status = parts.Length >= 5
                            ? parts[4] : "Inactive";

                        break;
                    }
                }

                if (Login)
                {
                    CurrentUser.Username = loggedInUsername;
                    CurrentUser.Email = loggedInEmail;
                    textBoxUsers.Clear();
                    textBoxPassword.Clear();
                    MessageBox.Show("Login Successful.Wellcome to TOA FITNESS");

                    Dashboard DSB = new Dashboard();
                    DSB.Show();
                    this.Hide();


                }
                else
                {
                    textBoxUsers.Clear();
                    textBoxPassword.Clear();
                    MessageBox.Show("Invelid User Name or Passowrd!!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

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

        private void buttonRegistration_Click(object sender, EventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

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