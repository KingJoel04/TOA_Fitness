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
    public partial class Profile : Form
    {
        private string currentUsername = "";
        public Profile()
        {
            InitializeComponent();
           
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;

        }
        public Profile(string username)
        {
            InitializeComponent();

            currentUsername = username;

            LoadProfile();
        }

      
       

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            d.Show();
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

        private void Form8_Load(object sender, EventArgs e)
        {
            txtMembership.Text = CurrentUser.Membership;
            txtStatus.Text = CurrentUser.Status;

            txtMembership.ReadOnly = true;
            txtStatus.ReadOnly = true;
            txtName.Text = CurrentUser.Username;
            txtUserName.Text = CurrentUser.Username;
            txtEmail.Text = CurrentUser.Email;
        }
        private void LoadProfile()
        {
            string filePath = Path.Combine(
        Application.StartupPath, "Users.csv");

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                for (int i = 1; i < lines.Length; i++)
                {
                    string[] parts = lines[i].Split(',');

                    if (parts.Length >= 3)
                    {
                        if (parts[1] == currentUsername)
                        {
                            txtName.Text = parts[1];
                            txtUserName.Text = parts[1];
                            txtEmail.Text = parts[0];

                            txtMembership.Text = "Not available";
                            txtStatus.Text = "Not available";

                            break;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Users.csv file not found!");
            }
           

        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (btnEdit.Text == "✏️ Edit Profile")
            {
                txtUserName.ReadOnly = false;
                txtEmail.ReadOnly = false;

                btnEdit.Text = "Save Changes";
            }
            else
            {
                string filePath = Path.Combine(
                    Application.StartupPath, "Users.csv");

                string[] lines = File.ReadAllLines(filePath);

                for (int i = 1; i < lines.Length; i++)
                {
                    string[] parts = lines[i].Split(',');

                    if (parts.Length >= 3 && parts[1] == currentUsername)
                    {
                        lines[i] = txtEmail.Text + "," +
                                   txtUserName.Text + "," +
                                   parts[2];

                        break;
                    }
                }

                File.WriteAllLines(filePath, lines);

                currentUsername = txtUserName.Text;
                txtName.Text = currentUsername;

                txtUserName.ReadOnly = true;
                txtEmail.ReadOnly = true;

                btnEdit.Text = "✏️ Edit Profile";

                MessageBox.Show("Profile updated successfully!");
            }
        }

        private void btnRenewMembership_Click(object sender, EventArgs e)
        {
            Membership m = new Membership();
            m.Show();
            this.Hide();
        }
    }
}
