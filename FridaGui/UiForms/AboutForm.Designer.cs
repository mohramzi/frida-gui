namespace FridaGui.UiForms
{
    partial class AboutForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTagline = new Label();
            lblProduct = new Label();
            panelAbout = new BorderedPanel();
            lblAboutTitle = new Label();
            lblDescription = new Label();
            lblFeatureTitle = new Label();
            lblFeatures = new Label();
            lblCurrentCaption = new Label();
            lblCurrentVersion = new Label();
            lblLatestCaption = new Label();
            lblLatestVersion = new Label();
            lblUpdateStatus = new Label();
            lnkRelease = new LinkLabel();
            btnCheckUpdates = new BootstrapButton();
            panelFooter = new Panel();
            lblCopyright = new Label();
            lnkRepository = new LinkLabel();
            panelHeader.SuspendLayout();
            panelAbout.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(239, 246, 255);
            panelHeader.Controls.Add(lblTagline);
            panelHeader.Controls.Add(lblProduct);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(540, 81);
            panelHeader.TabIndex = 0;
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.ForeColor = Color.FromArgb(100, 116, 139);
            lblTagline.Location = new Point(27, 49);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(336, 15);
            lblTagline.TabIndex = 1;
            lblTagline.Text = "A desktop companion for managing Frida on Android devices.";
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblProduct.ForeColor = Color.FromArgb(31, 41, 55);
            lblProduct.Location = new Point(24, 11);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(205, 37);
            lblProduct.TabIndex = 0;
            lblProduct.Text = "Frida Assistant";
            // 
            // panelAbout
            // 
            panelAbout.BackColor = Color.White;
            panelAbout.BorderColor = Color.FromArgb(226, 232, 240);
            panelAbout.BorderThickness = 1;
            panelAbout.Controls.Add(lblAboutTitle);
            panelAbout.Controls.Add(lblDescription);
            panelAbout.Controls.Add(lblFeatureTitle);
            panelAbout.Controls.Add(lblFeatures);
            panelAbout.Controls.Add(lblCurrentCaption);
            panelAbout.Controls.Add(lblCurrentVersion);
            panelAbout.Controls.Add(lblLatestCaption);
            panelAbout.Controls.Add(lblLatestVersion);
            panelAbout.Controls.Add(lblUpdateStatus);
            panelAbout.Controls.Add(lnkRelease);
            panelAbout.Controls.Add(btnCheckUpdates);
            panelAbout.CornerRadius = 12;
            panelAbout.Location = new Point(20, 92);
            panelAbout.Name = "panelAbout";
            panelAbout.RoundCorners = true;
            panelAbout.Size = new Size(500, 286);
            panelAbout.TabIndex = 1;
            // 
            // lblAboutTitle
            // 
            lblAboutTitle.AutoSize = true;
            lblAboutTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAboutTitle.ForeColor = Color.FromArgb(45, 55, 72);
            lblAboutTitle.Location = new Point(20, 15);
            lblAboutTitle.Name = "lblAboutTitle";
            lblAboutTitle.Size = new Size(124, 21);
            lblAboutTitle.TabIndex = 0;
            lblAboutTitle.Text = "About this tool";
            // 
            // lblDescription
            // 
            lblDescription.ForeColor = Color.FromArgb(71, 85, 105);
            lblDescription.Location = new Point(21, 43);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(456, 38);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Frida Assistant helps you connect to Android devices, inspect installed apps, manage Frida server, and run Frida workflows from one place.";
            // 
            // lblFeatureTitle
            // 
            lblFeatureTitle.AutoSize = true;
            lblFeatureTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFeatureTitle.ForeColor = Color.FromArgb(45, 55, 72);
            lblFeatureTitle.Location = new Point(21, 91);
            lblFeatureTitle.Name = "lblFeatureTitle";
            lblFeatureTitle.Size = new Size(60, 17);
            lblFeatureTitle.TabIndex = 2;
            lblFeatureTitle.Text = "Features";
            // 
            // lblFeatures
            // 
            lblFeatures.ForeColor = Color.FromArgb(71, 85, 105);
            lblFeatures.Location = new Point(21, 112);
            lblFeatures.Name = "lblFeatures";
            lblFeatures.Size = new Size(456, 53);
            lblFeatures.TabIndex = 3;
            lblFeatures.Text = "• Browse installed and running apps\r\n• Install and manage Frida on PC and Android\r\n• Run scripts and inspect device logs";
            // 
            // lblCurrentCaption
            // 
            lblCurrentCaption.AutoSize = true;
            lblCurrentCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblCurrentCaption.Location = new Point(21, 175);
            lblCurrentCaption.Name = "lblCurrentCaption";
            lblCurrentCaption.Size = new Size(92, 15);
            lblCurrentCaption.TabIndex = 4;
            lblCurrentCaption.Text = "Installed version";
            // 
            // lblCurrentVersion
            // 
            lblCurrentVersion.AutoSize = true;
            lblCurrentVersion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCurrentVersion.ForeColor = Color.FromArgb(31, 41, 55);
            lblCurrentVersion.Location = new Point(21, 193);
            lblCurrentVersion.Name = "lblCurrentVersion";
            lblCurrentVersion.Size = new Size(41, 19);
            lblCurrentVersion.TabIndex = 5;
            lblCurrentVersion.Text = "1.0.0";
            // 
            // lblLatestCaption
            // 
            lblLatestCaption.AutoSize = true;
            lblLatestCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblLatestCaption.Location = new Point(181, 175);
            lblLatestCaption.Name = "lblLatestCaption";
            lblLatestCaption.Size = new Size(77, 15);
            lblLatestCaption.TabIndex = 6;
            lblLatestCaption.Text = "Latest release";
            // 
            // lblLatestVersion
            // 
            lblLatestVersion.AutoSize = true;
            lblLatestVersion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLatestVersion.ForeColor = Color.FromArgb(31, 41, 55);
            lblLatestVersion.Location = new Point(181, 193);
            lblLatestVersion.Name = "lblLatestVersion";
            lblLatestVersion.Size = new Size(82, 19);
            lblLatestVersion.TabIndex = 7;
            lblLatestVersion.Text = "Checking...";
            // 
            // lblUpdateStatus
            // 
            lblUpdateStatus.AutoEllipsis = true;
            lblUpdateStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblUpdateStatus.Location = new Point(21, 223);
            lblUpdateStatus.Name = "lblUpdateStatus";
            lblUpdateStatus.Size = new Size(292, 34);
            lblUpdateStatus.TabIndex = 8;
            lblUpdateStatus.Text = "Checking for updates...";
            // 
            // lnkRelease
            // 
            lnkRelease.AutoSize = true;
            lnkRelease.LinkColor = Color.FromArgb(37, 99, 235);
            lnkRelease.Location = new Point(21, 259);
            lnkRelease.Name = "lnkRelease";
            lnkRelease.Size = new Size(106, 15);
            lnkRelease.TabIndex = 9;
            lnkRelease.TabStop = true;
            lnkRelease.Text = "Open latest release";
            lnkRelease.Visible = false;
            lnkRelease.LinkClicked += lnkRelease_LinkClicked;
            // 
            // btnCheckUpdates
            // 
            btnCheckUpdates.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCheckUpdates.Font = new Font("Segoe UI", 9.5F);
            btnCheckUpdates.Location = new Point(327, 236);
            btnCheckUpdates.Name = "btnCheckUpdates";
            btnCheckUpdates.Size = new Size(150, 33);
            btnCheckUpdates.TabIndex = 10;
            btnCheckUpdates.Text = "Check again";
            btnCheckUpdates.Click += btnCheckUpdates_Click;
            // 
            // panelFooter
            // 
            panelFooter.Controls.Add(lblCopyright);
            panelFooter.Controls.Add(lnkRepository);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 387);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(540, 45);
            panelFooter.TabIndex = 2;
            // 
            // lblCopyright
            // 
            lblCopyright.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCopyright.ForeColor = Color.FromArgb(100, 116, 139);
            lblCopyright.Location = new Point(290, 7);
            lblCopyright.Name = "lblCopyright";
            lblCopyright.Size = new Size(230, 25);
            lblCopyright.TabIndex = 1;
            lblCopyright.Text = "Open source project";
            lblCopyright.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lnkRepository
            // 
            lnkRepository.AutoSize = true;
            lnkRepository.LinkColor = Color.FromArgb(37, 99, 235);
            lnkRepository.Location = new Point(20, 11);
            lnkRepository.Name = "lnkRepository";
            lnkRepository.Size = new Size(179, 15);
            lnkRepository.TabIndex = 0;
            lnkRepository.TabStop = true;
            lnkRepository.Text = "github.com/mohramzi/frida-gui";
            lnkRepository.LinkClicked += lnkRepository_LinkClicked;
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(540, 432);
            Controls.Add(panelAbout);
            Controls.Add(panelFooter);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AboutForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "About Frida Assistant";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelAbout.ResumeLayout(false);
            panelAbout.PerformLayout();
            panelFooter.ResumeLayout(false);
            panelFooter.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelHeader;
        private Label lblProduct;
        private Label lblTagline;
        private Components.BorderedPanel panelAbout;
        private Label lblAboutTitle;
        private Label lblDescription;
        private Label lblFeatureTitle;
        private Label lblFeatures;
        private Label lblCurrentCaption;
        private Label lblCurrentVersion;
        private Label lblLatestCaption;
        private Label lblLatestVersion;
        private Label lblUpdateStatus;
        private LinkLabel lnkRelease;
        private Components.BootstrapButton btnCheckUpdates;
        private Panel panelFooter;
        private LinkLabel lnkRepository;
        private Label lblCopyright;
    }
}
