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
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
            txtCPassword.UseSystemPasswordChar = true;
            iconButton1.IconSize = 16;
            iconButton2.IconSize = 16;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;

        }

        private void Registration_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
           
            if (txtEmail.Text == "" || txtUsername.Text == "" ||
                txtPassword.Text == "" || txtCPassword.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
            }
            else if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");
            }
            else if (txtPassword.Text != txtCPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
            }
            else
            { // Write the user's email, username and password into the CSV file
                /*StreamWriter sw = new StreamWriter("Users.csv", true);

                sw.WriteLine(txtEmail.Text + "," +
                             txtUsername.Text + "," +
                             txtPassword.Text);

                sw.Close();*/
                // Get the path to Users.csv in the application's running folder (bin\Debug).
                // The same file path should be used in the Login form to read user details.
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Users.csv");

                // Append the new user's details to Users.csv without deleting existing records.
                // The data is stored in the order: Email, Username, Password.
                // The using statement automatically closes the file after writing.
                string existingData = "";

                if (File.Exists(filePath))
                {
                    existingData = File.ReadAllText(filePath);
                }

                using (StreamWriter sw = new StreamWriter(filePath, true))
                {
                    if (existingData.Length == 0)
                    {
                        sw.WriteLine("Email,Username,Password");
                    }
                    else if (!existingData.EndsWith(Environment.NewLine))
                    {
                        sw.WriteLine();
                    }

                    sw.WriteLine(txtEmail.Text + "," +
                                 txtUsername.Text + "," +
                                 txtPassword.Text);
                }
               
                MessageBox.Show("Account created successfully!");

                // Open Login form
                Login login = new Login();
                login.Show();

                // Hide Registration form
                this.Hide();

            }
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (txtPassword.UseSystemPasswordChar == true)
            {
                txtPassword.UseSystemPasswordChar = false;
                iconButton1.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                iconButton1.IconChar = FontAwesome.Sharp.IconChar.Eye;
            }
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            if (txtCPassword.UseSystemPasswordChar == true)
            {
                txtCPassword.UseSystemPasswordChar = false;
                iconButton2.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;
            }
            else
            {
                txtCPassword.UseSystemPasswordChar = true;
                iconButton2.IconChar = FontAwesome.Sharp.IconChar.Eye;
            }
        }

        private void Registration_Load_1(object sender, EventArgs e)
        {

        }
    }
    
}
