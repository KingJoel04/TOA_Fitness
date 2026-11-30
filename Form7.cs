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
    public partial class Payment : Form
    {
        public string MembershipType { get; set; }
        public Payment()
        {
            InitializeComponent();
          
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
        }

        private void Payment_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            Dashboard DSB = new Dashboard();
            DSB.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            Membership mem = new Membership();
            mem.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            
            Membership mem = new Membership();
            mem.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Store str = new Store();
            str.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Membership mem = new Membership();
            mem.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Users.csv");

                string[] lines = File.ReadAllLines(filePath);

                bool userFound = false;

                for (int i = 0; i < lines.Length; i++)
                {
                    string[] parts = lines[i].Split(',');

                    if (parts.Length >= 3 &&
                        parts[1] == CurrentUser.Username)
                    {
                        lines[i] = parts[0] + "," +
                                   parts[1] + "," +
                                   parts[2] + "," +
                                   MembershipType + "," +
                                   "Active";

                        userFound = true;
                        break;
                    }
                }

                if (userFound)
                {
                    File.WriteAllLines(filePath, lines);

                    CurrentUser.Membership = MembershipType;
                    CurrentUser.Status = "Active";

                    MessageBox.Show("Payment Successful! Your membership is now active.");
                }
                else
                {
                    MessageBox.Show("User record not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Profile pro = new Profile();
            pro.Show();
            this.Hide();
        }

        private void Payment_Load_1(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Profile p = new Profile();
            p.Show();
            this.Hide();
        }

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            Dashboard DSB = new Dashboard();
            DSB.Show(); 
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

        private void buttonPersonalTraining_Click(object sender, EventArgs e)
        {
            Profile p = new Profile();
            p.Show();
            this.Hide();
        }
    }
}
