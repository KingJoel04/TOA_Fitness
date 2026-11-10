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
            try { string UsersName = textBoxUsers.Text.Trim();
                string Password = textBoxPassword.Text.Trim();

                string Filepath = "C:\\AIC\\Programing-2\\Users.CSV";

                if (!File.Exists(Filepath))

                {
                    MessageBox.Show("FilePath doesn't exist!!");

                    return;

                }


                String[] lines = File.ReadAllLines(Filepath);

                bool Login = false;

                for (int i = 1; i < lines.Length; i++)

                {
                    string[] parts = lines[i].Split(',');

                    if (parts[1] == UsersName && parts[2] == Password)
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
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
            }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBoxUsers_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
