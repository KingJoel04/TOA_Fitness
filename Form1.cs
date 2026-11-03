using System;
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
            {
                MessageBox.Show("Registration successful!");
            }
        }
    }
    
}
