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
    // Payment page.
    // The member enters their card details and confirms the payment.
    // The other buttons are the sidebar and the Cancel/back buttons that open other pages.
    public partial class Payment : Form
    {
        public Payment()
        {
            InitializeComponent();
        }

        // Runs when the Payment page opens (nothing extra to set up yet)
        private void Payment_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        // button1: open the Dashboard
        private void button1_Click(object sender, EventArgs e)
        {

            Dashboard DSB = new Dashboard();
            DSB.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        // button2: open the Membership page
        private void button2_Click(object sender, EventArgs e)
        {

            Membership mem = new Membership();
            mem.Show();
            this.Hide();
        }

        // button7: open the Membership page
        private void button7_Click(object sender, EventArgs e)
        {

            Membership mem = new Membership();
            mem.Show();
            this.Hide();
        }

        // button8: open the Store page
        private void button8_Click(object sender, EventArgs e)
        {
            Store str = new Store();
            str.Show();
            this.Hide();
        }

        // button9: open the Membership page
        private void button9_Click(object sender, EventArgs e)
        {
            Membership mem = new Membership();
            mem.Show();
            this.Hide();
        }

        // button6: confirm the payment. Shows a success message.
        // (The card details are not checked or saved yet.)
        private void button6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Payment Successful! Thank you for your payment.");
        }

        // button11: open the Personal Trainer page
        private void button11_Click(object sender, EventArgs e)
        {
            PersonalTriner pt = new PersonalTriner();
            pt.Show();
            this.Hide();
        }

        // button10: open the Profile page
        private void button10_Click(object sender, EventArgs e)
        {
            Profile pro = new Profile();
            pro.Show();
            this.Hide();
        }

        // A second Load method created by the designer (nothing extra to set up)
        private void Payment_Load_1(object sender, EventArgs e)
        {

        }
    }
}