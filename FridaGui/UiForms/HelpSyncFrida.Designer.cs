namespace FridaGui.UiForms
{
    partial class HelpSyncFrida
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
            panelHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            panelPc = new BorderedPanel();
            btnUpdatePc = new BootstrapButton();
            lblPcLatest = new Label();
            lblPcLatestCaption = new Label();
            lblPcInstalled = new Label();
            lblPcInstalledCaption = new Label();
            lblPcTitle = new Label();
            panelPhone = new BorderedPanel();
            btnUpdatePhone = new BootstrapButton();
            lblPhoneLatest = new Label();
            lblPhoneLatestCaption = new Label();
            lblPhoneInstalled = new Label();
            lblPhoneInstalledCaption = new Label();
            lblPhoneTitle = new Label();
            panelHeader.SuspendLayout();
            panelPc.SuspendLayout();
            panelPhone.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(239, 246, 255);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(780, 64);
            panelHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(22, 37);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(257, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Check and update Frida on your PC and phone.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitle.Location = new Point(20, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(171, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Frida version sync";
            // 
            // panelPc
            // 
            panelPc.BackColor = Color.White;
            panelPc.BorderColor = Color.FromArgb(226, 232, 240);
            panelPc.BorderThickness = 1;
            panelPc.Controls.Add(btnUpdatePc);
            panelPc.Controls.Add(lblPcLatest);
            panelPc.Controls.Add(lblPcLatestCaption);
            panelPc.Controls.Add(lblPcInstalled);
            panelPc.Controls.Add(lblPcInstalledCaption);
            panelPc.Controls.Add(lblPcTitle);
            panelPc.CornerRadius = 12;
            panelPc.Location = new Point(18, 79);
            panelPc.Name = "panelPc";
            panelPc.RoundCorners = true;
            panelPc.Size = new Size(360, 247);
            panelPc.TabIndex = 1;
            // 
            // btnUpdatePc
            // 
            btnUpdatePc.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUpdatePc.Font = new Font("Segoe UI", 10F);
            btnUpdatePc.Location = new Point(192, 194);
            btnUpdatePc.Name = "btnUpdatePc";
            btnUpdatePc.Size = new Size(150, 37);
            btnUpdatePc.TabIndex = 5;
            btnUpdatePc.Text = "Update PC";
            btnUpdatePc.Click += btnUpdatePc_Click;
            // 
            // lblPcLatest
            // 
            lblPcLatest.AutoEllipsis = true;
            lblPcLatest.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPcLatest.Location = new Point(17, 121);
            lblPcLatest.Name = "lblPcLatest";
            lblPcLatest.Size = new Size(320, 19);
            lblPcLatest.TabIndex = 4;
            lblPcLatest.Text = "Checking...";
            // 
            // lblPcLatestCaption
            // 
            lblPcLatestCaption.AutoSize = true;
            lblPcLatestCaption.ForeColor = Color.FromArgb(100, 110, 125);
            lblPcLatestCaption.Location = new Point(17, 103);
            lblPcLatestCaption.Name = "lblPcLatestCaption";
            lblPcLatestCaption.Size = new Size(79, 15);
            lblPcLatestCaption.TabIndex = 3;
            lblPcLatestCaption.Text = "Latest version";
            // 
            // lblPcInstalled
            // 
            lblPcInstalled.AutoEllipsis = true;
            lblPcInstalled.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPcInstalled.Location = new Point(17, 72);
            lblPcInstalled.Name = "lblPcInstalled";
            lblPcInstalled.Size = new Size(320, 19);
            lblPcInstalled.TabIndex = 2;
            lblPcInstalled.Text = "Checking...";
            // 
            // lblPcInstalledCaption
            // 
            lblPcInstalledCaption.AutoSize = true;
            lblPcInstalledCaption.ForeColor = Color.FromArgb(100, 110, 125);
            lblPcInstalledCaption.Location = new Point(17, 55);
            lblPcInstalledCaption.Name = "lblPcInstalledCaption";
            lblPcInstalledCaption.Size = new Size(92, 15);
            lblPcInstalledCaption.TabIndex = 1;
            lblPcInstalledCaption.Text = "Installed version";
            // 
            // lblPcTitle
            // 
            lblPcTitle.AutoSize = true;
            lblPcTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPcTitle.ForeColor = Color.FromArgb(45, 55, 72);
            lblPcTitle.Location = new Point(16, 14);
            lblPcTitle.Name = "lblPcTitle";
            lblPcTitle.Size = new Size(60, 20);
            lblPcTitle.TabIndex = 0;
            lblPcTitle.Text = "This PC";
            // 
            // panelPhone
            // 
            panelPhone.BackColor = Color.White;
            panelPhone.BorderColor = Color.FromArgb(226, 232, 240);
            panelPhone.BorderThickness = 1;
            panelPhone.Controls.Add(btnUpdatePhone);
            panelPhone.Controls.Add(lblPhoneLatest);
            panelPhone.Controls.Add(lblPhoneLatestCaption);
            panelPhone.Controls.Add(lblPhoneInstalled);
            panelPhone.Controls.Add(lblPhoneInstalledCaption);
            panelPhone.Controls.Add(lblPhoneTitle);
            panelPhone.CornerRadius = 12;
            panelPhone.Location = new Point(402, 79);
            panelPhone.Name = "panelPhone";
            panelPhone.RoundCorners = true;
            panelPhone.Size = new Size(360, 247);
            panelPhone.TabIndex = 2;
            // 
            // btnUpdatePhone
            // 
            btnUpdatePhone.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUpdatePhone.Font = new Font("Segoe UI", 10F);
            btnUpdatePhone.Location = new Point(192, 194);
            btnUpdatePhone.Name = "btnUpdatePhone";
            btnUpdatePhone.Size = new Size(150, 37);
            btnUpdatePhone.TabIndex = 5;
            btnUpdatePhone.Text = "Update phone";
            btnUpdatePhone.Click += btnUpdatePhone_Click;
            // 
            // lblPhoneLatest
            // 
            lblPhoneLatest.AutoEllipsis = true;
            lblPhoneLatest.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPhoneLatest.Location = new Point(17, 121);
            lblPhoneLatest.Name = "lblPhoneLatest";
            lblPhoneLatest.Size = new Size(320, 19);
            lblPhoneLatest.TabIndex = 4;
            lblPhoneLatest.Text = "Checking...";
            // 
            // lblPhoneLatestCaption
            // 
            lblPhoneLatestCaption.AutoSize = true;
            lblPhoneLatestCaption.ForeColor = Color.FromArgb(100, 110, 125);
            lblPhoneLatestCaption.Location = new Point(17, 103);
            lblPhoneLatestCaption.Name = "lblPhoneLatestCaption";
            lblPhoneLatestCaption.Size = new Size(79, 15);
            lblPhoneLatestCaption.TabIndex = 3;
            lblPhoneLatestCaption.Text = "Latest version";
            // 
            // lblPhoneInstalled
            // 
            lblPhoneInstalled.AutoEllipsis = true;
            lblPhoneInstalled.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPhoneInstalled.Location = new Point(17, 72);
            lblPhoneInstalled.Name = "lblPhoneInstalled";
            lblPhoneInstalled.Size = new Size(320, 19);
            lblPhoneInstalled.TabIndex = 2;
            lblPhoneInstalled.Text = "Checking...";
            // 
            // lblPhoneInstalledCaption
            // 
            lblPhoneInstalledCaption.AutoSize = true;
            lblPhoneInstalledCaption.ForeColor = Color.FromArgb(100, 110, 125);
            lblPhoneInstalledCaption.Location = new Point(17, 55);
            lblPhoneInstalledCaption.Name = "lblPhoneInstalledCaption";
            lblPhoneInstalledCaption.Size = new Size(92, 15);
            lblPhoneInstalledCaption.TabIndex = 1;
            lblPhoneInstalledCaption.Text = "Installed version";
            // 
            // lblPhoneTitle
            // 
            lblPhoneTitle.AutoEllipsis = true;
            lblPhoneTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPhoneTitle.ForeColor = Color.FromArgb(45, 55, 72);
            lblPhoneTitle.Location = new Point(16, 14);
            lblPhoneTitle.Name = "lblPhoneTitle";
            lblPhoneTitle.Size = new Size(266, 21);
            lblPhoneTitle.TabIndex = 0;
            lblPhoneTitle.Text = "Android phone";
            // 
            // HelpSyncFrida
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(780, 355);
            Controls.Add(panelPhone);
            Controls.Add(panelPc);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "HelpSyncFrida";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sync Frida Version";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelPc.ResumeLayout(false);
            panelPc.PerformLayout();
            panelPhone.ResumeLayout(false);
            panelPhone.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Components.BorderedPanel panelPc;
        private Label lblPcTitle;
        private Label lblPcInstalledCaption;
        private Label lblPcInstalled;
        private Label lblPcLatestCaption;
        private Label lblPcLatest;
        private Components.BootstrapButton btnUpdatePc;
        private Components.BorderedPanel panelPhone;
        private Label lblPhoneTitle;
        private Label lblPhoneInstalledCaption;
        private Label lblPhoneInstalled;
        private Label lblPhoneLatestCaption;
        private Label lblPhoneLatest;
        private Components.BootstrapButton btnUpdatePhone;
    }
}