namespace FridaGui.UiForms
{
    partial class ToolsApkTools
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ToolsApkTools));
            statusStrip1 = new StatusStrip();
            headerPanel = new Panel();
            lblHeaderSubtitle = new Label();
            lblHeaderTitle = new Label();
            panelDown = new BorderedPanel();
            txtLog = new RichTextBoxContextMenu();
            tabControl1 = new TabSlide();
            tabPage1 = new TabPage();
            panelTop = new Panel();
            sectionSign = new BorderedPanel();
            lblSign = new Label();
            txtPathZipalign = new IconTextBox();
            btnZipalign = new BootstrapButton();
            chkSignUber = new CheckBox();
            chkAutoSign = new CheckBox();
            chkAutoSignUber = new CheckBox();
            sectionCompile = new BorderedPanel();
            lblCompile = new Label();
            txtPathCompile = new IconTextBox();
            btnCompile = new BootstrapButton();
            sectionDecompile = new BorderedPanel();
            lblDecompile = new Label();
            txtPathDecompile = new IconTextBox();
            btnDecompile = new BootstrapButton();
            tabPage2 = new TabPage();
            groupKeystore = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtKeyStoreLocal = new IconTextBox();
            txtKeyStoreState = new IconTextBox();
            txtKeyStoreCountry = new IconTextBox();
            txtKeyStoreOrg = new IconTextBox();
            label3 = new Label();
            label2 = new Label();
            txtKeyStoreOrgUnit = new IconTextBox();
            txtKeyStorePassword = new IconTextBox();
            label1 = new Label();
            btnKeyStoreOk = new BootstrapButton();
            headerPanel.SuspendLayout();
            panelDown.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            panelTop.SuspendLayout();
            sectionSign.SuspendLayout();
            sectionCompile.SuspendLayout();
            sectionDecompile.SuspendLayout();
            tabPage2.SuspendLayout();
            groupKeystore.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 559);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1120, 22);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(239, 246, 255);
            headerPanel.Controls.Add(lblHeaderSubtitle);
            headerPanel.Controls.Add(lblHeaderTitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1120, 72);
            headerPanel.TabIndex = 3;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblHeaderSubtitle.Location = new Point(22, 42);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(340, 15);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Decompile, build, align and sign Android application packages.";
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblHeaderTitle.Location = new Point(20, 10);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(100, 25);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "APK Tools";
            // 
            // panelDown
            // 
            panelDown.BorderColor = Color.FromArgb(224, 231, 240);
            panelDown.BorderThickness = 1;
            panelDown.Controls.Add(txtLog);
            panelDown.CornerRadius = 10;
            panelDown.Dock = DockStyle.Fill;
            panelDown.Location = new Point(500, 72);
            panelDown.Name = "panelDown";
            panelDown.Padding = new Padding(1);
            panelDown.RoundCorners = true;
            panelDown.Size = new Size(620, 487);
            panelDown.TabIndex = 1;
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.FromArgb(64, 64, 64);
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Cascadia Mono", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLog.ForeColor = Color.Yellow;
            txtLog.Location = new Point(1, 1);
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.Size = new Size(618, 485);
            txtLog.TabIndex = 9;
            txtLog.Text = "";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Left;
            tabControl1.ItemSize = new Size(1, 1);
            tabControl1.Location = new Point(0, 72);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(500, 487);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.White;
            tabPage1.Controls.Add(panelTop);
            tabPage1.Location = new Point(0, 56);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(500, 431);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Tools";
            // 
            // panelTop
            // 
            panelTop.Controls.Add(sectionSign);
            panelTop.Controls.Add(sectionCompile);
            panelTop.Controls.Add(sectionDecompile);
            panelTop.Dock = DockStyle.Fill;
            panelTop.Location = new Point(3, 3);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(12);
            panelTop.Size = new Size(494, 425);
            panelTop.TabIndex = 9;
            // 
            // sectionSign
            // 
            sectionSign.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sectionSign.BackColor = Color.White;
            sectionSign.BorderColor = Color.FromArgb(226, 232, 240);
            sectionSign.BorderThickness = 1;
            sectionSign.Controls.Add(lblSign);
            sectionSign.Controls.Add(txtPathZipalign);
            sectionSign.Controls.Add(btnZipalign);
            sectionSign.Controls.Add(chkSignUber);
            sectionSign.Controls.Add(chkAutoSign);
            sectionSign.Controls.Add(chkAutoSignUber);
            sectionSign.CornerRadius = 9;
            sectionSign.Location = new Point(12, 180);
            sectionSign.Name = "sectionSign";
            sectionSign.RoundCorners = true;
            sectionSign.Size = new Size(464, 144);
            sectionSign.TabIndex = 2;
            // 
            // lblSign
            // 
            lblSign.AutoSize = true;
            lblSign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSign.ForeColor = Color.FromArgb(71, 85, 105);
            lblSign.Location = new Point(14, 8);
            lblSign.Name = "lblSign";
            lblSign.Size = new Size(127, 17);
            lblSign.TabIndex = 0;
            lblSign.Text = "Align and sign APK";
            // 
            // txtPathZipalign
            // 
            txtPathZipalign.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPathZipalign.BackColor = SystemColors.Window;
            txtPathZipalign.ForeColor = SystemColors.WindowText;
            txtPathZipalign.IconCursor = Cursors.Hand;
            txtPathZipalign.IconImage = (Image)resources.GetObject("txtPathZipalign.IconImage");
            txtPathZipalign.IconPadding = 6;
            txtPathZipalign.IconSize = 16;
            txtPathZipalign.IconVisible = true;
            txtPathZipalign.Location = new Point(14, 31);
            txtPathZipalign.Name = "txtPathZipalign";
            txtPathZipalign.Padding = new Padding(8, 6, 8, 6);
            txtPathZipalign.ReadOnly = true;
            txtPathZipalign.Size = new Size(314, 27);
            txtPathZipalign.TabIndex = 5;
            txtPathZipalign.TextAlign = HorizontalAlignment.Left;
            txtPathZipalign.UseSystemPasswordChar = false;
            txtPathZipalign.IconClick += txtPath_IconClick;
            // 
            // btnZipalign
            // 
            btnZipalign.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnZipalign.Font = new Font("Segoe UI", 10F);
            btnZipalign.Location = new Point(340, 27);
            btnZipalign.Name = "btnZipalign";
            btnZipalign.Size = new Size(110, 36);
            btnZipalign.TabIndex = 7;
            btnZipalign.Text = "Sign";
            btnZipalign.Click += btnZipalign_Click;
            // 
            // chkSignUber
            // 
            chkSignUber.AutoSize = true;
            chkSignUber.Location = new Point(14, 78);
            chkSignUber.Name = "chkSignUber";
            chkSignUber.Size = new Size(134, 19);
            chkSignUber.TabIndex = 6;
            chkSignUber.Text = "Use Uber APK Signer";
            chkSignUber.UseVisualStyleBackColor = true;
            // 
            // chkAutoSign
            // 
            chkAutoSign.AutoSize = true;
            chkAutoSign.Location = new Point(14, 106);
            chkAutoSign.Name = "chkAutoSign";
            chkAutoSign.Size = new Size(78, 19);
            chkAutoSign.TabIndex = 3;
            chkAutoSign.Text = "Auto Sign";
            chkAutoSign.UseVisualStyleBackColor = true;
            chkAutoSign.CheckedChanged += chkAutoSign_CheckedChanged;
            // 
            // chkAutoSignUber
            // 
            chkAutoSignUber.AutoSize = true;
            chkAutoSignUber.Enabled = false;
            chkAutoSignUber.Location = new Point(132, 106);
            chkAutoSignUber.Name = "chkAutoSignUber";
            chkAutoSignUber.Size = new Size(134, 19);
            chkAutoSignUber.TabIndex = 10;
            chkAutoSignUber.Text = "Use Uber APK Signer";
            chkAutoSignUber.UseVisualStyleBackColor = true;
            // 
            // sectionCompile
            // 
            sectionCompile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sectionCompile.BackColor = Color.White;
            sectionCompile.BorderColor = Color.FromArgb(226, 232, 240);
            sectionCompile.BorderThickness = 1;
            sectionCompile.Controls.Add(lblCompile);
            sectionCompile.Controls.Add(txtPathCompile);
            sectionCompile.Controls.Add(btnCompile);
            sectionCompile.CornerRadius = 9;
            sectionCompile.Location = new Point(12, 96);
            sectionCompile.Name = "sectionCompile";
            sectionCompile.RoundCorners = true;
            sectionCompile.Size = new Size(464, 72);
            sectionCompile.TabIndex = 1;
            // 
            // lblCompile
            // 
            lblCompile.AutoSize = true;
            lblCompile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCompile.ForeColor = Color.FromArgb(71, 85, 105);
            lblCompile.Location = new Point(14, 8);
            lblCompile.Name = "lblCompile";
            lblCompile.Size = new Size(106, 17);
            lblCompile.TabIndex = 0;
            lblCompile.Text = "Compile project";
            // 
            // txtPathCompile
            // 
            txtPathCompile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPathCompile.BackColor = SystemColors.Window;
            txtPathCompile.ForeColor = SystemColors.WindowText;
            txtPathCompile.IconCursor = Cursors.Hand;
            txtPathCompile.IconImage = (Image)resources.GetObject("txtPathCompile.IconImage");
            txtPathCompile.IconPadding = 6;
            txtPathCompile.IconSize = 16;
            txtPathCompile.IconVisible = true;
            txtPathCompile.Location = new Point(14, 31);
            txtPathCompile.Name = "txtPathCompile";
            txtPathCompile.Padding = new Padding(8, 6, 8, 6);
            txtPathCompile.ReadOnly = true;
            txtPathCompile.Size = new Size(314, 27);
            txtPathCompile.TabIndex = 2;
            txtPathCompile.TextAlign = HorizontalAlignment.Left;
            txtPathCompile.UseSystemPasswordChar = false;
            txtPathCompile.IconClick += txtPath_IconClick;
            // 
            // btnCompile
            // 
            btnCompile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCompile.Font = new Font("Segoe UI", 10F);
            btnCompile.Location = new Point(340, 27);
            btnCompile.Name = "btnCompile";
            btnCompile.Size = new Size(110, 36);
            btnCompile.TabIndex = 4;
            btnCompile.Text = "Compile";
            btnCompile.Click += btnCompile_Click;
            // 
            // sectionDecompile
            // 
            sectionDecompile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            sectionDecompile.BackColor = Color.White;
            sectionDecompile.BorderColor = Color.FromArgb(226, 232, 240);
            sectionDecompile.BorderThickness = 1;
            sectionDecompile.Controls.Add(lblDecompile);
            sectionDecompile.Controls.Add(txtPathDecompile);
            sectionDecompile.Controls.Add(btnDecompile);
            sectionDecompile.CornerRadius = 9;
            sectionDecompile.Location = new Point(12, 12);
            sectionDecompile.Name = "sectionDecompile";
            sectionDecompile.RoundCorners = true;
            sectionDecompile.Size = new Size(464, 72);
            sectionDecompile.TabIndex = 0;
            // 
            // lblDecompile
            // 
            lblDecompile.AutoSize = true;
            lblDecompile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDecompile.ForeColor = Color.FromArgb(71, 85, 105);
            lblDecompile.Location = new Point(14, 8);
            lblDecompile.Name = "lblDecompile";
            lblDecompile.Size = new Size(103, 17);
            lblDecompile.TabIndex = 0;
            lblDecompile.Text = "Decompile APK";
            // 
            // txtPathDecompile
            // 
            txtPathDecompile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPathDecompile.BackColor = SystemColors.Window;
            txtPathDecompile.ForeColor = SystemColors.WindowText;
            txtPathDecompile.IconCursor = Cursors.Hand;
            txtPathDecompile.IconImage = (Image)resources.GetObject("txtPathDecompile.IconImage");
            txtPathDecompile.IconPadding = 6;
            txtPathDecompile.IconSize = 16;
            txtPathDecompile.IconVisible = true;
            txtPathDecompile.Location = new Point(14, 31);
            txtPathDecompile.Name = "txtPathDecompile";
            txtPathDecompile.Padding = new Padding(8, 6, 8, 6);
            txtPathDecompile.ReadOnly = true;
            txtPathDecompile.Size = new Size(314, 27);
            txtPathDecompile.TabIndex = 0;
            txtPathDecompile.TextAlign = HorizontalAlignment.Left;
            txtPathDecompile.UseSystemPasswordChar = false;
            txtPathDecompile.IconClick += txtPath_IconClick;
            // 
            // btnDecompile
            // 
            btnDecompile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDecompile.Font = new Font("Segoe UI", 10F);
            btnDecompile.Location = new Point(340, 27);
            btnDecompile.Name = "btnDecompile";
            btnDecompile.Size = new Size(110, 36);
            btnDecompile.TabIndex = 1;
            btnDecompile.Text = "Decompile";
            btnDecompile.Click += btnDecompile_Click;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.White;
            tabPage2.Controls.Add(groupKeystore);
            tabPage2.Location = new Point(0, 56);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(500, 431);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Settings";
            // 
            // groupKeystore
            // 
            groupKeystore.Controls.Add(label7);
            groupKeystore.Controls.Add(label6);
            groupKeystore.Controls.Add(label5);
            groupKeystore.Controls.Add(label4);
            groupKeystore.Controls.Add(txtKeyStoreLocal);
            groupKeystore.Controls.Add(txtKeyStoreState);
            groupKeystore.Controls.Add(txtKeyStoreCountry);
            groupKeystore.Controls.Add(txtKeyStoreOrg);
            groupKeystore.Controls.Add(label3);
            groupKeystore.Controls.Add(label2);
            groupKeystore.Controls.Add(txtKeyStoreOrgUnit);
            groupKeystore.Controls.Add(txtKeyStorePassword);
            groupKeystore.Controls.Add(label1);
            groupKeystore.Controls.Add(btnKeyStoreOk);
            groupKeystore.Dock = DockStyle.Fill;
            groupKeystore.Location = new Point(3, 3);
            groupKeystore.Name = "groupKeystore";
            groupKeystore.Size = new Size(494, 425);
            groupKeystore.TabIndex = 2;
            groupKeystore.TabStop = false;
            groupKeystore.Text = "Keystore";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Variable Small", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(17, 321);
            label7.Name = "label7";
            label7.Size = new Size(148, 32);
            label7.TabIndex = 14;
            label7.Text = "Only password is required.\r\nOhters are optional.";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 264);
            label6.Name = "label6";
            label6.Size = new Size(35, 15);
            label6.TabIndex = 13;
            label6.Text = "Local";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 216);
            label5.Name = "label5";
            label5.Size = new Size(33, 15);
            label5.TabIndex = 12;
            label5.Text = "State";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 168);
            label4.Name = "label4";
            label4.Size = new Size(81, 15);
            label4.TabIndex = 11;
            label4.Text = "Country Code";
            // 
            // txtKeyStoreLocal
            // 
            txtKeyStoreLocal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyStoreLocal.BackColor = SystemColors.Window;
            txtKeyStoreLocal.ForeColor = SystemColors.WindowText;
            txtKeyStoreLocal.IconCursor = Cursors.Hand;
            txtKeyStoreLocal.IconImage = null;
            txtKeyStoreLocal.IconPadding = 6;
            txtKeyStoreLocal.IconSize = 16;
            txtKeyStoreLocal.IconVisible = true;
            txtKeyStoreLocal.Location = new Point(17, 282);
            txtKeyStoreLocal.Name = "txtKeyStoreLocal";
            txtKeyStoreLocal.Padding = new Padding(8, 6, 8, 6);
            txtKeyStoreLocal.ReadOnly = false;
            txtKeyStoreLocal.Size = new Size(333, 27);
            txtKeyStoreLocal.TabIndex = 10;
            txtKeyStoreLocal.Tag = "KeyStoreLocal";
            txtKeyStoreLocal.TextAlign = HorizontalAlignment.Left;
            txtKeyStoreLocal.UseSystemPasswordChar = false;
            // 
            // txtKeyStoreState
            // 
            txtKeyStoreState.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyStoreState.BackColor = SystemColors.Window;
            txtKeyStoreState.ForeColor = SystemColors.WindowText;
            txtKeyStoreState.IconCursor = Cursors.Hand;
            txtKeyStoreState.IconImage = null;
            txtKeyStoreState.IconPadding = 6;
            txtKeyStoreState.IconSize = 16;
            txtKeyStoreState.IconVisible = true;
            txtKeyStoreState.Location = new Point(17, 234);
            txtKeyStoreState.Name = "txtKeyStoreState";
            txtKeyStoreState.Padding = new Padding(8, 6, 8, 6);
            txtKeyStoreState.ReadOnly = false;
            txtKeyStoreState.Size = new Size(335, 27);
            txtKeyStoreState.TabIndex = 9;
            txtKeyStoreState.Tag = "KeyStoreState";
            txtKeyStoreState.TextAlign = HorizontalAlignment.Left;
            txtKeyStoreState.UseSystemPasswordChar = false;
            // 
            // txtKeyStoreCountry
            // 
            txtKeyStoreCountry.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyStoreCountry.BackColor = SystemColors.Window;
            txtKeyStoreCountry.ForeColor = SystemColors.WindowText;
            txtKeyStoreCountry.IconCursor = Cursors.Hand;
            txtKeyStoreCountry.IconImage = null;
            txtKeyStoreCountry.IconPadding = 6;
            txtKeyStoreCountry.IconSize = 16;
            txtKeyStoreCountry.IconVisible = true;
            txtKeyStoreCountry.Location = new Point(17, 186);
            txtKeyStoreCountry.Name = "txtKeyStoreCountry";
            txtKeyStoreCountry.Padding = new Padding(8, 6, 8, 6);
            txtKeyStoreCountry.ReadOnly = false;
            txtKeyStoreCountry.Size = new Size(333, 27);
            txtKeyStoreCountry.TabIndex = 8;
            txtKeyStoreCountry.Tag = "KeyStoreCountryCode";
            txtKeyStoreCountry.TextAlign = HorizontalAlignment.Left;
            txtKeyStoreCountry.UseSystemPasswordChar = false;
            // 
            // txtKeyStoreOrg
            // 
            txtKeyStoreOrg.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyStoreOrg.BackColor = SystemColors.Window;
            txtKeyStoreOrg.ForeColor = SystemColors.WindowText;
            txtKeyStoreOrg.IconCursor = Cursors.Hand;
            txtKeyStoreOrg.IconImage = null;
            txtKeyStoreOrg.IconPadding = 6;
            txtKeyStoreOrg.IconSize = 16;
            txtKeyStoreOrg.IconVisible = true;
            txtKeyStoreOrg.Location = new Point(17, 138);
            txtKeyStoreOrg.Name = "txtKeyStoreOrg";
            txtKeyStoreOrg.Padding = new Padding(8, 6, 8, 6);
            txtKeyStoreOrg.ReadOnly = false;
            txtKeyStoreOrg.Size = new Size(333, 27);
            txtKeyStoreOrg.TabIndex = 7;
            txtKeyStoreOrg.Tag = "KeyStoreOrg";
            txtKeyStoreOrg.TextAlign = HorizontalAlignment.Left;
            txtKeyStoreOrg.UseSystemPasswordChar = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 120);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 6;
            label3.Text = "Organization";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 24);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 5;
            label2.Text = "Password";
            // 
            // txtKeyStoreOrgUnit
            // 
            txtKeyStoreOrgUnit.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyStoreOrgUnit.BackColor = SystemColors.Window;
            txtKeyStoreOrgUnit.ForeColor = SystemColors.WindowText;
            txtKeyStoreOrgUnit.IconCursor = Cursors.Hand;
            txtKeyStoreOrgUnit.IconImage = null;
            txtKeyStoreOrgUnit.IconPadding = 6;
            txtKeyStoreOrgUnit.IconSize = 16;
            txtKeyStoreOrgUnit.IconVisible = true;
            txtKeyStoreOrgUnit.Location = new Point(17, 90);
            txtKeyStoreOrgUnit.Name = "txtKeyStoreOrgUnit";
            txtKeyStoreOrgUnit.Padding = new Padding(8, 6, 8, 6);
            txtKeyStoreOrgUnit.ReadOnly = false;
            txtKeyStoreOrgUnit.Size = new Size(333, 27);
            txtKeyStoreOrgUnit.TabIndex = 4;
            txtKeyStoreOrgUnit.Tag = "KeyStoreOrgUnit";
            txtKeyStoreOrgUnit.TextAlign = HorizontalAlignment.Left;
            txtKeyStoreOrgUnit.UseSystemPasswordChar = false;
            // 
            // txtKeyStorePassword
            // 
            txtKeyStorePassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyStorePassword.BackColor = SystemColors.Window;
            txtKeyStorePassword.ForeColor = SystemColors.WindowText;
            txtKeyStorePassword.IconCursor = Cursors.Hand;
            txtKeyStorePassword.IconImage = (Image)resources.GetObject("txtKeyStorePassword.IconImage");
            txtKeyStorePassword.IconPadding = 6;
            txtKeyStorePassword.IconSize = 16;
            txtKeyStorePassword.IconVisible = true;
            txtKeyStorePassword.Location = new Point(17, 42);
            txtKeyStorePassword.Name = "txtKeyStorePassword";
            txtKeyStorePassword.Padding = new Padding(8, 6, 8, 6);
            txtKeyStorePassword.ReadOnly = false;
            txtKeyStorePassword.Size = new Size(333, 27);
            txtKeyStorePassword.TabIndex = 3;
            txtKeyStorePassword.Tag = "KeyStorePassword";
            txtKeyStorePassword.TextAlign = HorizontalAlignment.Left;
            txtKeyStorePassword.UseSystemPasswordChar = true;
            txtKeyStorePassword.IconClick += txtKeyStorePassword_IconClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 72);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 2;
            label1.Text = "Org. Unit";
            // 
            // btnKeyStoreOk
            // 
            btnKeyStoreOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnKeyStoreOk.Font = new Font("Segoe UI", 10F);
            btnKeyStoreOk.Location = new Point(338, 371);
            btnKeyStoreOk.Name = "btnKeyStoreOk";
            btnKeyStoreOk.Size = new Size(135, 40);
            btnKeyStoreOk.TabIndex = 0;
            btnKeyStoreOk.Text = "OK";
            btnKeyStoreOk.Click += btnKeyStoreOk_Click;
            // 
            // ToolsApkTools
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 581);
            Controls.Add(panelDown);
            Controls.Add(tabControl1);
            Controls.Add(statusStrip1);
            Controls.Add(headerPanel);
            MinimumSize = new Size(1000, 620);
            Name = "ToolsApkTools";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "APK Tools";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            panelDown.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            sectionSign.ResumeLayout(false);
            sectionSign.PerformLayout();
            sectionCompile.ResumeLayout(false);
            sectionCompile.PerformLayout();
            sectionDecompile.ResumeLayout(false);
            sectionDecompile.PerformLayout();
            tabPage2.ResumeLayout(false);
            groupKeystore.ResumeLayout(false);
            groupKeystore.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private Panel headerPanel;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Components.BorderedPanel panelDown;
        private Components.TabSlide tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private GroupBox groupKeystore;
        private Components.IconTextBox txtPathDecompile;
        private Components.BootstrapButton btnDecompile;
        private Components.BootstrapButton btnZipalign;
        private Components.IconTextBox txtPathZipalign;
        private Components.BootstrapButton btnCompile;
        private Components.IconTextBox txtPathCompile;
        private CheckBox chkSignUber;
        private Components.BootstrapButton btnKeyStoreOk;
        private Label label1;
        private Components.IconTextBox txtKeyStorePassword;
        private Label label2;
        private Components.IconTextBox txtKeyStoreOrgUnit;
        private Components.IconTextBox txtKeyStoreLocal;
        private Components.IconTextBox txtKeyStoreState;
        private Components.IconTextBox txtKeyStoreCountry;
        private Components.IconTextBox txtKeyStoreOrg;
        private Label label3;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label7;
        private Components.RichTextBoxContextMenu txtLog;
        private Panel panelTop;
        private Components.BorderedPanel sectionDecompile;
        private Components.BorderedPanel sectionCompile;
        private Components.BorderedPanel sectionSign;
        private Label lblDecompile;
        private Label lblCompile;
        private Label lblSign;
        private CheckBox chkAutoSign;
        private CheckBox chkAutoSignUber;
    }
}