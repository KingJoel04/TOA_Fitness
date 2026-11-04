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

namespace TOA_Fitness
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string UsersName = textBoxUsers.Text;
            string Password = textBoxPassword.Text;

            string Filepath = "C:\\AIC\\Programing-2\\Users.CSV";

            String[] lines = File.ReadAllLines(Filepath);

            bool Login = false;

            for(int i = 1; i < lines.Length; i++)

            {
                string[] parts = lines[i].Split(',');

                if (parts[0] == UsersName && parts[1] == Password)
                {
                    Login = true;
                    break;
                }
            }

            if (Login)
            {
                textBoxUsers.Clear();
                textBoxPassword.Clear();
                MessageBox.Show("Login Successful.Wellcome to TOA FITNESS");
            }
            else
            {
                textBoxUsers.Clear();
                textBoxPassword.Clear();
                MessageBox.Show("Invelid User Name or Passowrd!!");
            }
        }
    }
}
