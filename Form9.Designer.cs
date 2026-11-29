namespace TOA_Fitness
{
    partial class PersonalTriner
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSideBar = new System.Windows.Forms.Panel();
            this.btnProfile = new FontAwesome.Sharp.IconButton();
            this.btnTrainer = new FontAwesome.Sharp.IconButton();
            this.btnMembership = new FontAwesome.Sharp.IconButton();
            this.btnStore = new FontAwesome.Sharp.IconButton();
            this.btnDashboard = new FontAwesome.Sharp.IconButton();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.flpTrainers = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.cboSpecialty = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.LblPersonalTrainer = new System.Windows.Forms.Label();
            this.pnlSideBar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSideBar
            // 
            this.pnlSideBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(30)))), ((int)(((byte)(34)))));
            this.pnlSideBar.Controls.Add(this.btnProfile);
            this.pnlSideBar.Controls.Add(this.btnTrainer);
            this.pnlSideBar.Controls.Add(this.btnMembership);
            this.pnlSideBar.Controls.Add(this.btnStore);
            this.pnlSideBar.Controls.Add(this.btnDashboard);
            this.pnlSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSideBar.Location = new System.Drawing.Point(0, 0);
            this.pnlSideBar.Name = "pnlSideBar";
            this.pnlSideBar.Size = new System.Drawing.Size(168, 669);
            this.pnlSideBar.TabIndex = 0;
            // 
            // btnProfile
            // 
            this.btnProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfile.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnProfile.FlatAppearance.BorderSize = 0;
            this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfile.ForeColor = System.Drawing.Color.White;
            this.btnProfile.IconChar = FontAwesome.Sharp.IconChar.Portrait;
            this.btnProfile.IconColor = System.Drawing.Color.White;
            this.btnProfile.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnProfile.IconSize = 28;
            this.btnProfile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProfile.Location = new System.Drawing.Point(0, 619);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(168, 50);
            this.btnProfile.TabIndex = 5;
            this.btnProfile.Text = "Profile";
            this.btnProfile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProfile.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnProfile.UseVisualStyleBackColor = true;
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            // 
            // btnTrainer
            // 
            this.btnTrainer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrainer.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTrainer.FlatAppearance.BorderSize = 0;
            this.btnTrainer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrainer.ForeColor = System.Drawing.Color.White;
            this.btnTrainer.IconChar = FontAwesome.Sharp.IconChar.Dumbbell;
            this.btnTrainer.IconColor = System.Drawing.Color.White;
            this.btnTrainer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnTrainer.IconSize = 28;
            this.btnTrainer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTrainer.Location = new System.Drawing.Point(0, 150);
            this.btnTrainer.Name = "btnTrainer";
            this.btnTrainer.Size = new System.Drawing.Size(168, 50);
            this.btnTrainer.TabIndex = 4;
            this.btnTrainer.Text = "Personal Trainer";
            this.btnTrainer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTrainer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTrainer.UseVisualStyleBackColor = true;
            this.btnTrainer.Click += new System.EventHandler(this.btnTrainer_Click);
            // 
            // btnMembership
            // 
            this.btnMembership.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMembership.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMembership.FlatAppearance.BorderSize = 0;
            this.btnMembership.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMembership.ForeColor = System.Drawing.Color.White;
            this.btnMembership.IconChar = FontAwesome.Sharp.IconChar.IdCard;
            this.btnMembership.IconColor = System.Drawing.Color.White;
            this.btnMembership.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnMembership.IconSize = 28;
            this.btnMembership.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMembership.Location = new System.Drawing.Point(0, 100);
            this.btnMembership.Name = "btnMembership";
            this.btnMembership.Size = new System.Drawing.Size(168, 50);
            this.btnMembership.TabIndex = 3;
            this.btnMembership.Text = "Membership";
            this.btnMembership.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMembership.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMembership.UseVisualStyleBackColor = true;
            this.btnMembership.Click += new System.EventHandler(this.btnMembership_Click);
            // 
            // btnStore
            // 
            this.btnStore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStore.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnStore.FlatAppearance.BorderSize = 0;
            this.btnStore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStore.ForeColor = System.Drawing.Color.White;
            this.btnStore.IconChar = FontAwesome.Sharp.IconChar.Store;
            this.btnStore.IconColor = System.Drawing.Color.White;
            this.btnStore.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnStore.IconSize = 28;
            this.btnStore.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStore.Location = new System.Drawing.Point(0, 50);
            this.btnStore.Name = "btnStore";
            this.btnStore.Size = new System.Drawing.Size(168, 50);
            this.btnStore.TabIndex = 2;
            this.btnStore.Text = "Store";
            this.btnStore.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStore.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnStore.UseVisualStyleBackColor = true;
            this.btnStore.Click += new System.EventHandler(this.btnStore_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.IconChar = FontAwesome.Sharp.IconChar.House;
            this.btnDashboard.IconColor = System.Drawing.Color.White;
            this.btnDashboard.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnDashboard.IconSize = 28;
            this.btnDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Location = new System.Drawing.Point(0, 0);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(168, 50);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackgroundImage = global::TOA_Fitness.Properties.Resources.download__13_;
            this.pnlContent.Controls.Add(this.flpTrainers);
            this.pnlContent.Controls.Add(this.pnlFilter);
            this.pnlContent.Controls.Add(this.LblPersonalTrainer);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(168, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(924, 669);
            this.pnlContent.TabIndex = 2;
            // 
            // flpTrainers
            // 
            this.flpTrainers.AutoScroll = true;
            this.flpTrainers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(30)))));
            this.flpTrainers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpTrainers.Location = new System.Drawing.Point(0, 140);
            this.flpTrainers.Name = "flpTrainers";
            this.flpTrainers.Padding = new System.Windows.Forms.Padding(10);
            this.flpTrainers.Size = new System.Drawing.Size(924, 529);
            this.flpTrainers.TabIndex = 4;
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(30)))));
            this.pnlFilter.Controls.Add(this.cboSpecialty);
            this.pnlFilter.Controls.Add(this.txtSearch);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 80);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(924, 60);
            this.pnlFilter.TabIndex = 3;
            // 
            // cboSpecialty
            // 
            this.cboSpecialty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSpecialty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboSpecialty.FormattingEnabled = true;
            this.cboSpecialty.Location = new System.Drawing.Point(340, 15);
            this.cboSpecialty.Name = "cboSpecialty";
            this.cboSpecialty.Size = new System.Drawing.Size(160, 24);
            this.cboSpecialty.TabIndex = 1;
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(30)))), ((int)(((byte)(34)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.ForeColor = System.Drawing.Color.White;
            this.txtSearch.Location = new System.Drawing.Point(20, 15);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 22);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // LblPersonalTrainer
            // 
            this.LblPersonalTrainer.BackColor = System.Drawing.Color.Transparent;
            this.LblPersonalTrainer.Dock = System.Windows.Forms.DockStyle.Top;
            this.LblPersonalTrainer.Font = new System.Drawing.Font("Garamond", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblPersonalTrainer.ForeColor = System.Drawing.Color.White;
            this.LblPersonalTrainer.Location = new System.Drawing.Point(0, 0);
            this.LblPersonalTrainer.Name = "LblPersonalTrainer";
            this.LblPersonalTrainer.Size = new System.Drawing.Size(924, 80);
            this.LblPersonalTrainer.TabIndex = 2;
            this.LblPersonalTrainer.Text = "Personal Trainer";
            this.LblPersonalTrainer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PersonalTriner
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::TOA_Fitness.Properties.Resources.download__13_;
            this.ClientSize = new System.Drawing.Size(1092, 669);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSideBar);
            this.ForeColor = System.Drawing.SystemColors.Control;
            this.Name = "PersonalTriner";
            this.Text = "Personal Trainer";
            this.Load += new System.EventHandler(this.PersonalTriner_Load);
            this.pnlSideBar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSideBar;
        private FontAwesome.Sharp.IconButton btnDashboard;
        private FontAwesome.Sharp.IconButton btnStore;
        private FontAwesome.Sharp.IconButton btnMembership;
        private FontAwesome.Sharp.IconButton btnTrainer;
        private FontAwesome.Sharp.IconButton btnProfile;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label LblPersonalTrainer;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboSpecialty;
        private System.Windows.Forms.FlowLayoutPanel flpTrainers;
    }
}