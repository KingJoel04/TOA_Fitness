using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TOA_Fitness
{
    // Personal Trainer page.
    // Shows a list of trainers as cards. The member can search by name or specialty,
    // filter by specialty with the dropdown, and book a session with a trainer.
    public partial class PersonalTriner : Form
    {
        // ---------- Data ----------

        // Holds the details of one trainer (shown on one card).
        private class Trainer
        {
            public string Name { get; set; }        // Trainer's full name
            public string Specialty { get; set; }   // Area they train, e.g. Yoga
            public int Experience { get; set; }     // Years of experience
            public decimal Rate { get; set; }       // Price per session in dollars
        }

        // The list of available trainers (sample data). The cards on the page are built from this list.
        private readonly List<Trainer> _trainers = new List<Trainer>
        {
            new Trainer { Name = "Aroha Ngata",  Specialty = "Strength",    Experience = 8,  Rate = 60 },
            new Trainer { Name = "Liam Foster",  Specialty = "Weight Loss", Experience = 5,  Rate = 50 },
            new Trainer { Name = "Mele Tuilagi", Specialty = "Boxing",      Experience = 10, Rate = 70 },
            new Trainer { Name = "Sophie Chen",  Specialty = "Yoga",        Experience = 6,  Rate = 45 },
            new Trainer { Name = "Joel Leader",  Specialty = "Muscle Gain", Experience = 7,  Rate = 65 },
        };

        // ---------- Form ----------

        // Constructor: runs when the page is created.
        public PersonalTriner()
        {
            InitializeComponent();

            // Connect the events in code so each one runs exactly once.
            // Without these lines the page opens empty, because nothing builds the trainer cards.
            this.Load += PersonalTriner_Load;                                       // page opens
            txtSearch.TextChanged += txtSearch_TextChanged;                         // member types in the search box
            cboSpecialty.SelectedIndexChanged += cboSpecialty_SelectedIndexChanged; // member picks a specialty
        }

        // Runs when the page opens: sets the colours and fills the specialty dropdown.
        private void PersonalTriner_Load(object sender, EventArgs e)
        {
            // Match the dark theme used on the other pages
            flpTrainers.BackColor = Color.FromArgb(0, 0, 30);
            txtSearch.BackColor = Color.FromArgb(27, 30, 34);
            txtSearch.ForeColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            cboSpecialty.BackColor = Color.FromArgb(27, 30, 34);
            cboSpecialty.ForeColor = Color.White;
            cboSpecialty.FlatStyle = FlatStyle.Flat;

            // Fill the dropdown with "All" plus each different specialty from the trainer list
            cboSpecialty.Items.Clear();
            cboSpecialty.Items.Add("All");
            cboSpecialty.Items.AddRange(
                _trainers.Select(t => t.Specialty).Distinct().Cast<object>().ToArray());
            cboSpecialty.SelectedIndex = 0;   // selecting "All" also shows every trainer (triggers the filter)
        }

        // ---------- Filtering ----------

        // Runs each time the text in the search box changes.
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        // Runs each time a different specialty is chosen in the dropdown.
        private void cboSpecialty_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        // Works out which trainers match the search text and the chosen specialty,
        // then rebuilds the cards on the page.
        private void ApplyFilter()
        {
            string text = txtSearch.Text.Trim();                          // what the member typed
            string spec = cboSpecialty.SelectedItem?.ToString() ?? "All"; // chosen specialty ("All" if none)

            // Keep a trainer if the specialty matches (or "All" is chosen) AND
            // the search box is empty or the text appears in their name or specialty
            // (the search ignores upper/lower case).
            var results = _trainers.Where(t =>
                (spec == "All" || t.Specialty == spec) &&
                (text.Length == 0 ||
                 t.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 t.Specialty.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0));

            // Clear the old cards and add a new card for each matching trainer.
            // SuspendLayout/ResumeLayout stops the panel flickering while it updates.
            flpTrainers.SuspendLayout();
            flpTrainers.Controls.Clear();
            foreach (var t in results)
                flpTrainers.Controls.Add(BuildCard(t));
            flpTrainers.ResumeLayout();
        }

        // ---------- Cards ----------

        // Builds one trainer card: name, specialty, experience, rate and a Book Session button.
        private Panel BuildCard(Trainer t)
        {
            // The card background
            var card = new Panel
            {
                Size = new Size(220, 170),
                BackColor = Color.FromArgb(27, 30, 34),
                Margin = new Padding(12)
            };

            // Trainer name (large, bold)
            card.Controls.Add(new Label
            {
                Text = t.Name,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(12, 12),
                AutoSize = true
            });
            // Specialty (blue)
            card.Controls.Add(new Label
            {
                Text = t.Specialty,
                ForeColor = Color.FromArgb(120, 180, 255),
                Location = new Point(12, 42),
                AutoSize = true
            });
            // Years of experience
            card.Controls.Add(new Label
            {
                Text = $"{t.Experience} yrs experience",
                ForeColor = Color.Gainsboro,
                Location = new Point(12, 68),
                AutoSize = true
            });
            // Price per session
            card.Controls.Add(new Label
            {
                Text = $"${t.Rate:0}/session",
                ForeColor = Color.Gainsboro,
                Location = new Point(12, 92),
                AutoSize = true
            });

            // The Book Session button.
            // Tag stores which trainer this button belongs to, so the click handler knows who was chosen.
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
            btn.Click += BookTrainer_Click;   // connect the button to the booking code below
            card.Controls.Add(btn);

            return card;
        }

        // Runs when a member clicks Book Session on a card.
        private void BookTrainer_Click(object sender, EventArgs e)
        {
            // Get the trainer stored in the clicked button's Tag
            var t = (Trainer)((Button)sender).Tag;

            // Ask the member to confirm the booking
            var result = MessageBox.Show(
                $"Book a session with {t.Name} ({t.Specialty}) for ${t.Rate:0}?",
                "Confirm Booking",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // Only show the success message if the member chose Yes
            if (result == DialogResult.Yes)
                MessageBox.Show("Session booked!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------- Sidebar ----------
        // Each sidebar button opens its page and hides this one.

        // Go to the Dashboard (home) page
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        // Personal Trainer button: we are already on this page, so nothing to do
        // (opening a new copy of this page would just stack another window)
        private void btnTrainer_Click(object sender, EventArgs e)
        {

        }

        // Go to the Store page
        private void btnStore_Click(object sender, EventArgs e)
        {
            Store store = new Store();
            store.Show();
            this.Hide();
        }

        // Go to the Membership page
        private void btnMembership_Click(object sender, EventArgs e)
        {
            Membership membership = new Membership();
            membership.Show();
            this.Hide();
        }

        // Go to the Profile page
        private void btnProfile_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile();
            profile.Show();
            this.Hide();
        }
    }
}