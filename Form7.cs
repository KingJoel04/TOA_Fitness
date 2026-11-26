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
    public partial class Payment : Form
    {
        public Payment()
        {
            InitializeComponent();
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
            MessageBox.Show("Payment Successful! Thank you for your payment.");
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
    }
}
