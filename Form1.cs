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
                StreamWriter sw = new StreamWriter("Users.csv", true);

                sw.WriteLine(txtEmail.Text + "," +
                             txtUsername.Text + "," +
                             txtPassword.Text);

                sw.Close();

                // Show success message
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
    }
    
}
