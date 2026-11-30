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
    public partial class Membership : Form
    {
        public Membership()
        {
            InitializeComponent();
           
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            Dashboard DSB = new Dashboard();
            DSB.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Membership_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Payment pay = new Payment();
            pay.MembershipType = "Platinum";
            pay.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Payment pay = new Payment();
            pay.MembershipType = "Silver";
            pay.Show();
            this.Hide(); 
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Payment pay = new Payment();
            pay.MembershipType = "Gold";
            pay.Show();
            this.Hide();
        }
    }
}
