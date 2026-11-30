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
    public partial class Cart : Form
    {
        public Cart()
        {
            InitializeComponent();
       
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is Store) { f.Show(); break; }
            }
            this.Close();
        }

        private void Cart_Load(object sender, EventArgs e)
        {

        }
    }
}
