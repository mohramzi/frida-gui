namespace FridaGui.UiForms
{
    partial class HelpUpdatePip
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
            lblSubtitle = new Label();
            lblTitle = new Label();
            panelPip = new BorderedPanel();
            btnUpdate = new BootstrapButton();
            lblStatus = new Label();
            lblInstalled = new Label();
            lblInstalledCaption = new Label();
            lblPipTitle = new Label();
            panelHeader.SuspendLayout();
            panelPip.SuspendLayout();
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
            panelHeader.Size = new Size(595, 64);
            panelHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(22, 37);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(233, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Keep Python's package installer up to date.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitle.Location = new Point(20, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(112, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Update PIP";
            // 
            // panelPip
            // 
            panelPip.BackColor = Color.White;
            panelPip.BorderColor = Color.FromArgb(226, 232, 240);
            panelPip.BorderThickness = 1;
            panelPip.Controls.Add(btnUpdate);
            panelPip.Controls.Add(lblStatus);
            panelPip.Controls.Add(lblInstalled);
            panelPip.Controls.Add(lblInstalledCaption);
            panelPip.Controls.Add(lblPipTitle);
            panelPip.CornerRadius = 12;
            panelPip.Location = new Point(18, 79);
            panelPip.Name = "panelPip";
            panelPip.RoundCorners = true;
            panelPip.Size = new Size(565, 262);
            panelPip.TabIndex = 1;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUpdate.Font = new Font("Segoe UI", 10F);
            btnUpdate.Location = new Point(397, 215);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 37);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Install / Update";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoEllipsis = true;
            lblStatus.ForeColor = Color.FromArgb(100, 110, 125);
            lblStatus.Location = new Point(17, 182);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(470, 24);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Checking Python pip availability.";
            // 
            // lblInstalled
            // 
            lblInstalled.AutoEllipsis = true;
            lblInstalled.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblInstalled.Location = new Point(17, 58);
            lblInstalled.Name = "lblInstalled";
            lblInstalled.Size = new Size(530, 112);
            lblInstalled.TabIndex = 2;
            lblInstalled.Text = "Checking...";
            // 
            // lblInstalledCaption
            // 
            lblInstalledCaption.AutoSize = true;
            lblInstalledCaption.ForeColor = Color.FromArgb(100, 110, 125);
            lblInstalledCaption.Location = new Point(17, 41);
            lblInstalledCaption.Name = "lblInstalledCaption";
            lblInstalledCaption.Size = new Size(92, 15);
            lblInstalledCaption.TabIndex = 1;
            lblInstalledCaption.Text = "Installed version";
            // 
            // lblPipTitle
            // 
            lblPipTitle.AutoSize = true;
            lblPipTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPipTitle.ForeColor = Color.FromArgb(45, 55, 72);
            lblPipTitle.Location = new Point(16, 14);
            lblPipTitle.Name = "lblPipTitle";
            lblPipTitle.Size = new Size(32, 20);
            lblPipTitle.TabIndex = 0;
            lblPipTitle.Text = "PIP";
            // 
            // HelpUpdatePip
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(595, 353);
            Controls.Add(panelPip);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "HelpUpdatePip";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Update Python PIP";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelPip.ResumeLayout(false);
            panelPip.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Components.BorderedPanel panelPip;
        private Label lblPipTitle;
        private Label lblInstalledCaption;
        private Label lblInstalled;
        private Label lblStatus;
        private Components.BootstrapButton btnUpdate;
    }
}
