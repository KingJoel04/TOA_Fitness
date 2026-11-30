using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TOA_Fitness
{
    public partial class PersonalTriner : Form
    {
        // ---------- Data ----------
        private class Trainer
        {
            public string Name { get; set; }
            public string Specialty { get; set; }
            public int Experience { get; set; }
            public decimal Rate { get; set; }
        }

        private readonly List<Trainer> _trainers = new List<Trainer>
        {
            new Trainer { Name = "Aroha Ngata",  Specialty = "Strength",    Experience = 8,  Rate = 60 },
            new Trainer { Name = "Liam Foster",  Specialty = "Weight Loss", Experience = 5,  Rate = 50 },
            new Trainer { Name = "Mele Tuilagi", Specialty = "Boxing",      Experience = 10, Rate = 70 },
            new Trainer { Name = "Sophie Chen",  Specialty = "Yoga",        Experience = 6,  Rate = 45 },
            new Trainer { Name = "Joel Leader",  Specialty = "Muscle Gain", Experience = 7,  Rate = 65 },
        };

        // ---------- Form ----------
        public PersonalTriner()
        {
            InitializeComponent();
           
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
            this.Load += PersonalTriner_Load;
            txtSearch.TextChanged += txtSearch_TextChanged;
            cboSpecialty.SelectedIndexChanged += cboSpecialty_SelectedIndexChanged;
        }

        private void PersonalTriner_Load(object sender, EventArgs e)
        {
            // Match the dark theme
            flpTrainers.BackColor = Color.FromArgb(0, 0, 30);
            txtSearch.BackColor = Color.FromArgb(27, 30, 34);
            txtSearch.ForeColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            cboSpecialty.BackColor = Color.FromArgb(27, 30, 34);
            cboSpecialty.ForeColor = Color.White;
            cboSpecialty.FlatStyle = FlatStyle.Flat;

            cboSpecialty.Items.Clear();
            cboSpecialty.Items.Add("All");
            cboSpecialty.Items.AddRange(
                _trainers.Select(t => t.Specialty).Distinct().Cast<object>().ToArray());
            cboSpecialty.SelectedIndex = 0;   // triggers the filter
        }

        // ---------- Filtering ----------
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void cboSpecialty_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string text = txtSearch.Text.Trim();
            string spec = cboSpecialty.SelectedItem?.ToString() ?? "All";

            var results = _trainers.Where(t =>
                (spec == "All" || t.Specialty == spec) &&
                (text.Length == 0 ||
                 t.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 t.Specialty.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0));

            flpTrainers.SuspendLayout();
            flpTrainers.Controls.Clear();
            foreach (var t in results)
                flpTrainers.Controls.Add(BuildCard(t));
            flpTrainers.ResumeLayout();
        }

        // ---------- Cards ----------
        private System.Windows.Forms.Panel BuildCard(Trainer t)
        {
            var card = new Panel
            {
                Size = new Size(220, 170),
                BackColor = Color.FromArgb(27, 30, 34),
                Margin = new Padding(12)
            };

            card.Controls.Add(new Label
            {
                Text = t.Name,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(12, 12),
                AutoSize = true
            });
            card.Controls.Add(new Label
            {
                Text = t.Specialty,
                ForeColor = Color.FromArgb(120, 180, 255),
                Location = new Point(12, 42),
                AutoSize = true
            });
            card.Controls.Add(new Label
            {
                Text = $"{t.Experience} yrs experience",
                ForeColor = Color.Gainsboro,
                Location = new Point(12, 68),
                AutoSize = true
            });
            card.Controls.Add(new Label
            {
                Text = $"${t.Rate:0}/session",
                ForeColor = Color.Gainsboro,
                Location = new Point(12, 92),
                AutoSize = true
            });

            var btn = new Button
            {
                Text = "Book Session",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                Size = new Size(196, 32),
                Location = new Point(12, 126),
                Cursor = Cursors.Hand,
                Tag = t
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += BookTrainer_Click;
            card.Controls.Add(btn);

            return card;
        }

        private void BookTrainer_Click(object sender, EventArgs e)
        {
            var t = (Trainer)((Button)sender).Tag;

            var result = MessageBox.Show(
                $"Book a session with {t.Name} ({t.Specialty}) for ${t.Rate:0}?",
                "Confirm Booking",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                MessageBox.Show("Session booked!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------- Sidebar ----------
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnTrainer_Click(object sender, EventArgs e)
        {
            
        }

        private void btnStore_Click(object sender, EventArgs e)
        {
            Store store = new Store();
            store.Show();
            this.Hide();
        }

        private void btnMembership_Click(object sender, EventArgs e)
        {
            Membership membership = new Membership();
            membership.Show();
            this.Hide();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile();
            profile.Show();
            this.Hide();
        }

        private void flpTrainers_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LblPersonalTrainer_Click(object sender, EventArgs e)
        {

        }
    }
}