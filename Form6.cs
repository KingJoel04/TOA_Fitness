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
    // Simple placeholder Cart form.
    // The working Cart page is the CartForm class, which the Store opens from its Cart button.
    // This form only has a Return button that goes back to the Store.
    public partial class Cart : Form
    {
        public Cart()
        {
            InitializeComponent();
        }

        // Return button: go back to the Store that is already open, then close this form
        private void btnReturn_Click(object sender, EventArgs e)
        {
            // Look through every form that is open and show the Store again
            foreach (Form f in Application.OpenForms)
            {
                if (f is Store) { f.Show(); break; }
            }

            // Close this Cart form
            this.Close();
        }
    }
}