namespace FridaGui
{
    partial class MainUi
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainUi));
            menuStrip = new MenuStrip();
            mnuFile = new ToolStripMenuItem();
            fmnuFileNew = new ToolStripMenuItem();
            fmnuFileNewScript = new ToolStripMenuItem();
            fmnuFileSaveScript = new ToolStripMenuItem();
            toolStripMenuItem5 = new ToolStripSeparator();
            fmnuFileKill = new ToolStripMenuItem();
            fmnuFileExit = new ToolStripMenuItem();
            mnuView = new ToolStripMenuItem();
            fmnuViewSavedScript = new ToolStripMenuItem();
            mnuTools = new ToolStripMenuItem();
            fmnuToolsApkTools = new ToolStripMenuItem();
            fmnuToolsDevices = new ToolStripMenuItem();
            fmnuToolsOptions = new ToolStripMenuItem();
            mnuHelp = new ToolStripMenuItem();
            fmnuHelpInstallFrida = new ToolStripMenuItem();
            fmnuHelpSyncVersion = new ToolStripMenuItem();
            toolStripMenuItem8 = new ToolStripSeparator();
            fmnuHelpUpdatePIP = new ToolStripMenuItem();
            toolStripMenuItem7 = new ToolStripSeparator();
            fmnuHelpAbout = new ToolStripMenuItem();
            headerPanel = new Panel();
            lblHeaderSubtitle = new Label();
            lblHeaderTitle = new Label();
            statusStripMain = new StatusStrip();
            panelLeft = new Panel();
            tv = new TreeView();
            imageList1 = new ImageList(components);
            panel1 = new Panel();
            lblPhoneRefreshHint = new Label();
            lblPanelTitle = new Label();
            panelLeftTop = new Panel();
            label1 = new Label();
            txtFilter = new TextBox();
            splitter1 = new Splitter();
            pnlRight = new Panel();
            tabRight = new TabSlide();
            tabPageLog = new TabPage();
            txtLog = new RichTextBoxContextMenu();
            tabPageLogCat = new TabPage();
            txtLogCat = new RichTextBoxContextMenu();
            tabPage1 = new TabPage();
            txtScript = new FastColoredTextBox();
            mnuMain = new ContextMenuStrip(components);
            mnuMainReload = new ToolStripMenuItem();
            mnuDevice = new ContextMenuStrip(components);
            mnuDeviceApps = new ToolStripMenuItem();
            mnuDeviceRunningApps = new ToolStripMenuItem();
            mnuDeviceInstall = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            mnuDeviceStart = new ToolStripMenuItem();
            mnuDeviceFridaInstall = new ToolStripMenuItem();
            mnuDeviceFridaGadget = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            mnuDeviceReboot = new ToolStripMenuItem();
            mnuDeviceFastboot = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripSeparator();
            mnuDeviceInfo = new ToolStripMenuItem();
            mnuDeviceFileExplorer = new ToolStripMenuItem();
            mnuApps = new ContextMenuStrip(components);
            mnuAppsSpawn = new ToolStripMenuItem();
            mnuAppsAttach = new ToolStripMenuItem();
            mnuAppsPatch = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripSeparator();
            mnuAppsStart = new ToolStripMenuItem();
            mnuAppsForceStop = new ToolStripMenuItem();
            mnuAppsClear = new ToolStripMenuItem();
            mnuAppsPull = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripSeparator();
            mnuAppsUninstall = new ToolStripMenuItem();
            menuStrip.SuspendLayout();
            headerPanel.SuspendLayout();
            panelLeft.SuspendLayout();
            panel1.SuspendLayout();
            panelLeftTop.SuspendLayout();
            tabRight.SuspendLayout();
            tabPageLog.SuspendLayout();
            tabPageLogCat.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtScript).BeginInit();
            mnuMain.SuspendLayout();
            mnuDevice.SuspendLayout();
            mnuApps.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.BackColor = Color.FromArgb(248, 250, 252);
            menuStrip.ForeColor = Color.FromArgb(45, 55, 72);
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuFile, mnuView, mnuTools, mnuHelp });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(6, 3, 0, 3);
            menuStrip.Size = new Size(1140, 25);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // mnuFile
            // 
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { fmnuFileNew, fmnuFileSaveScript, toolStripMenuItem5, fmnuFileKill, fmnuFileExit });
            mnuFile.Name = "mnuFile";
            mnuFile.Size = new Size(37, 19);
            mnuFile.Text = "File";
            mnuFile.DropDownOpening += menuFile_DropDownOpening;
            // 
            // fmnuFileNew
            // 
            fmnuFileNew.DropDownItems.AddRange(new ToolStripItem[] { fmnuFileNewScript });
            fmnuFileNew.Name = "fmnuFileNew";
            fmnuFileNew.Size = new Size(203, 22);
            fmnuFileNew.Text = "New";
            // 
            // fmnuFileNewScript
            // 
            fmnuFileNewScript.Name = "fmnuFileNewScript";
            fmnuFileNewScript.Size = new Size(104, 22);
            fmnuFileNewScript.Text = "Script";
            fmnuFileNewScript.Click += fmnuFileNewScript_Click;
            // 
            // fmnuFileSaveScript
            // 
            fmnuFileSaveScript.Image = (Image)resources.GetObject("fmnuFileSaveScript.Image");
            fmnuFileSaveScript.Name = "fmnuFileSaveScript";
            fmnuFileSaveScript.ShortcutKeys = Keys.Control | Keys.S;
            fmnuFileSaveScript.Size = new Size(203, 22);
            fmnuFileSaveScript.Text = "Save Script";
            fmnuFileSaveScript.Click += fmnuFileSaveScript_Click;
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(200, 6);
            // 
            // fmnuFileKill
            // 
            fmnuFileKill.Image = (Image)resources.GetObject("fmnuFileKill.Image");
            fmnuFileKill.Name = "fmnuFileKill";
            fmnuFileKill.ShortcutKeys = Keys.Control | Keys.K;
            fmnuFileKill.Size = new Size(203, 22);
            fmnuFileKill.Text = "Kill Frida Process";
            fmnuFileKill.Click += fmnuFileKill_Click;
            // 
            // fmnuFileExit
            // 
            fmnuFileExit.Name = "fmnuFileExit";
            fmnuFileExit.Size = new Size(203, 22);
            fmnuFileExit.Text = "Exit";
            fmnuFileExit.Click += fmnuFileExit_Click;
            // 
            // mnuView
            // 
            mnuView.DropDownItems.AddRange(new ToolStripItem[] { fmnuViewSavedScript });
            mnuView.Name = "mnuView";
            mnuView.Size = new Size(44, 19);
            mnuView.Text = "View";
            mnuView.Visible = false;
            // 
            // fmnuViewSavedScript
            // 
            fmnuViewSavedScript.Name = "fmnuViewSavedScript";
            fmnuViewSavedScript.Size = new Size(143, 22);
            fmnuViewSavedScript.Text = "Saved Scripts";
            // 
            // mnuTools
            // 
            mnuTools.DropDownItems.AddRange(new ToolStripItem[] { fmnuToolsApkTools, fmnuToolsDevices, fmnuToolsOptions });
            mnuTools.Name = "mnuTools";
            mnuTools.Size = new Size(47, 19);
            mnuTools.Text = "Tools";
            // 
            // fmnuToolsApkTools
            // 
            fmnuToolsApkTools.Image = (Image)resources.GetObject("fmnuToolsApkTools.Image");
            fmnuToolsApkTools.Name = "fmnuToolsApkTools";
            fmnuToolsApkTools.Size = new Size(150, 22);
            fmnuToolsApkTools.Text = "APK Tools";
            fmnuToolsApkTools.Click += fmnuToolsApkTools_Click;
            // 
            // fmnuToolsDevices
            // 
            fmnuToolsDevices.Image = (Image)resources.GetObject("fmnuToolsDevices.Image");
            fmnuToolsDevices.Name = "fmnuToolsDevices";
            fmnuToolsDevices.Size = new Size(150, 22);
            fmnuToolsDevices.Text = "Refresh Phone";
            fmnuToolsDevices.Click += fmnuToolsDevices_Click;
            // 
            // fmnuToolsOptions
            // 
            fmnuToolsOptions.Image = (Image)resources.GetObject("fmnuToolsOptions.Image");
            fmnuToolsOptions.Name = "fmnuToolsOptions";
            fmnuToolsOptions.Size = new Size(150, 22);
            fmnuToolsOptions.Text = "Options";
            fmnuToolsOptions.Click += fmnuToolsOptions_Click;
            // 
            // mnuHelp
            // 
            mnuHelp.DropDownItems.AddRange(new ToolStripItem[] { fmnuHelpInstallFrida, fmnuHelpSyncVersion, toolStripMenuItem8, fmnuHelpUpdatePIP, toolStripMenuItem7, fmnuHelpAbout });
            mnuHelp.Name = "mnuHelp";
            mnuHelp.Size = new Size(44, 19);
            mnuHelp.Text = "Help";
            // 
            // fmnuHelpInstallFrida
            // 
            fmnuHelpInstallFrida.Image = (Image)resources.GetObject("fmnuHelpInstallFrida.Image");
            fmnuHelpInstallFrida.Name = "fmnuHelpInstallFrida";
            fmnuHelpInstallFrida.Size = new Size(194, 22);
            fmnuHelpInstallFrida.Text = "Install Frida on This PC";
            fmnuHelpInstallFrida.Click += fmnuHelpInstallFrida_Click;
            // 
            // fmnuHelpSyncVersion
            // 
            fmnuHelpSyncVersion.Image = (Image)resources.GetObject("fmnuHelpSyncVersion.Image");
            fmnuHelpSyncVersion.Name = "fmnuHelpSyncVersion";
            fmnuHelpSyncVersion.Size = new Size(194, 22);
            fmnuHelpSyncVersion.Text = "Sync Frida Version";
            fmnuHelpSyncVersion.Click += fmnuHelpSyncVersion_Click;
            // 
            // toolStripMenuItem8
            // 
            toolStripMenuItem8.Name = "toolStripMenuItem8";
            toolStripMenuItem8.Size = new Size(191, 6);
            // 
            // fmnuHelpUpdatePIP
            // 
            fmnuHelpUpdatePIP.Name = "fmnuHelpUpdatePIP";
            fmnuHelpUpdatePIP.Size = new Size(194, 22);
            fmnuHelpUpdatePIP.Text = "Update PIP";
            fmnuHelpUpdatePIP.Click += fmnuHelpUpdatePIP_Click;
            // 
            // toolStripMenuItem7
            // 
            toolStripMenuItem7.Name = "toolStripMenuItem7";
            toolStripMenuItem7.Size = new Size(191, 6);
            // 
            // fmnuHelpAbout
            // 
            fmnuHelpAbout.Name = "fmnuHelpAbout";
            fmnuHelpAbout.Size = new Size(194, 22);
            fmnuHelpAbout.Text = "About";
            fmnuHelpAbout.Click += fmnuHelpAbout_Click;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(239, 246, 255);
            headerPanel.Controls.Add(lblHeaderSubtitle);
            headerPanel.Controls.Add(lblHeaderTitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 25);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1140, 72);
            headerPanel.TabIndex = 7;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblHeaderSubtitle.Location = new Point(22, 42);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(404, 17);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Inspect Android apps, manage Frida sessions, and view device logs.";
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblHeaderTitle.Location = new Point(20, 10);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(140, 25);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Frida Assistant";
            // 
            // statusStripMain
            // 
            statusStripMain.BackColor = Color.FromArgb(248, 250, 252);
            statusStripMain.ForeColor = Color.FromArgb(100, 116, 139);
            statusStripMain.Location = new Point(0, 633);
            statusStripMain.Name = "statusStripMain";
            statusStripMain.Size = new Size(1140, 22);
            statusStripMain.TabIndex = 1;
            statusStripMain.Text = "statusStrip1";
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.White;
            panelLeft.Controls.Add(tv);
            panelLeft.Controls.Add(panel1);
            panelLeft.Controls.Add(panelLeftTop);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 97);
            panelLeft.MinimumSize = new Size(250, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(302, 536);
            panelLeft.TabIndex = 2;
            // 
            // tv
            // 
            tv.BorderStyle = BorderStyle.None;
            tv.Dock = DockStyle.Fill;
            tv.Font = new Font("Segoe UI", 9.5F);
            tv.ForeColor = Color.FromArgb(45, 55, 72);
            tv.HideSelection = false;
            tv.ImageIndex = 0;
            tv.ImageList = imageList1;
            tv.Location = new Point(0, 58);
            tv.Name = "tv";
            tv.SelectedImageIndex = 0;
            tv.Size = new Size(302, 438);
            tv.TabIndex = 4;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "phone.png");
            imageList1.Images.SetKeyName(1, "apps.png");
            imageList1.Images.SetKeyName(2, "andro.png");
            imageList1.Images.SetKeyName(3, "start.png");
            imageList1.Images.SetKeyName(4, "stop.png");
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(239, 246, 255);
            panel1.Controls.Add(lblPhoneRefreshHint);
            panel1.Controls.Add(lblPanelTitle);
            panel1.Cursor = Cursors.Hand;
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(302, 58);
            panel1.TabIndex = 6;
            panel1.Click += fmnuToolsDevices_Click;
            panel1.MouseEnter += panel1_MouseEnter;
            panel1.MouseLeave += panel1_MouseLeave;
            // 
            // lblPhoneRefreshHint
            // 
            lblPhoneRefreshHint.AutoSize = true;
            lblPhoneRefreshHint.Cursor = Cursors.Hand;
            lblPhoneRefreshHint.Font = new Font("Segoe UI", 8F);
            lblPhoneRefreshHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblPhoneRefreshHint.Location = new Point(15, 31);
            lblPhoneRefreshHint.Name = "lblPhoneRefreshHint";
            lblPhoneRefreshHint.Size = new Size(145, 13);
            lblPhoneRefreshHint.TabIndex = 1;
            lblPhoneRefreshHint.Text = "Click to refresh connection";
            lblPhoneRefreshHint.Click += fmnuToolsDevices_Click;
            lblPhoneRefreshHint.MouseEnter += panel1_MouseEnter;
            lblPhoneRefreshHint.MouseLeave += panel1_MouseLeave;
            // 
            // lblPanelTitle
            // 
            lblPanelTitle.AutoSize = true;
            lblPanelTitle.Cursor = Cursors.Hand;
            lblPanelTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPanelTitle.ForeColor = Color.FromArgb(30, 64, 110);
            lblPanelTitle.Location = new Point(14, 8);
            lblPanelTitle.Name = "lblPanelTitle";
            lblPanelTitle.Size = new Size(115, 19);
            lblPanelTitle.TabIndex = 0;
            lblPanelTitle.Text = "Attached phone";
            lblPanelTitle.Click += fmnuToolsDevices_Click;
            lblPanelTitle.MouseEnter += panel1_MouseEnter;
            lblPanelTitle.MouseLeave += panel1_MouseLeave;
            // 
            // panelLeftTop
            // 
            panelLeftTop.BackColor = Color.FromArgb(248, 250, 252);
            panelLeftTop.Controls.Add(label1);
            panelLeftTop.Controls.Add(txtFilter);
            panelLeftTop.Dock = DockStyle.Bottom;
            panelLeftTop.Location = new Point(0, 496);
            panelLeftTop.Name = "panelLeftTop";
            panelLeftTop.Size = new Size(302, 40);
            panelLeftTop.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(100, 116, 139);
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(32, 17);
            label1.TabIndex = 1;
            label1.Text = "Find";
            // 
            // txtFilter
            // 
            txtFilter.BorderStyle = BorderStyle.FixedSingle;
            txtFilter.Font = new Font("Segoe UI", 9F);
            txtFilter.Location = new Point(52, 9);
            txtFilter.Name = "txtFilter";
            txtFilter.PlaceholderText = "Search applications";
            txtFilter.Size = new Size(233, 23);
            txtFilter.TabIndex = 0;
            txtFilter.TextChanged += txtFilter_TextChanged;
            // 
            // splitter1
            // 
            splitter1.BackColor = Color.FromArgb(226, 232, 240);
            splitter1.Location = new Point(302, 97);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(3, 536);
            splitter1.TabIndex = 2;
            splitter1.TabStop = false;
            // 
            // pnlRight
            // 
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(1135, 97);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(5, 536);
            pnlRight.TabIndex = 4;
            // 
            // tabRight
            // 
            tabRight.Controls.Add(tabPageLog);
            tabRight.Controls.Add(tabPageLogCat);
            tabRight.Controls.Add(tabPage1);
            tabRight.Dock = DockStyle.Fill;
            tabRight.HotTrack = true;
            tabRight.ItemSize = new Size(1, 1);
            tabRight.Location = new Point(305, 97);
            tabRight.Name = "tabRight";
            tabRight.SelectedIndex = 0;
            tabRight.Size = new Size(830, 536);
            tabRight.SizeMode = TabSizeMode.Fixed;
            tabRight.TabIndex = 5;
            // 
            // tabPageLog
            // 
            tabPageLog.BackColor = Color.White;
            tabPageLog.Controls.Add(txtLog);
            tabPageLog.Location = new Point(0, 56);
            tabPageLog.Name = "tabPageLog";
            tabPageLog.Padding = new Padding(8);
            tabPageLog.Size = new Size(830, 480);
            tabPageLog.TabIndex = 0;
            tabPageLog.Text = "Log";
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.FromArgb(64, 64, 64);
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Cascadia Mono", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLog.ForeColor = Color.FromArgb(226, 232, 240);
            txtLog.Location = new Point(8, 8);
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.Size = new Size(814, 464);
            txtLog.TabIndex = 1;
            txtLog.Text = "";
            // 
            // tabPageLogCat
            // 
            tabPageLogCat.BackColor = Color.White;
            tabPageLogCat.Controls.Add(txtLogCat);
            tabPageLogCat.Location = new Point(0, 56);
            tabPageLogCat.Name = "tabPageLogCat";
            tabPageLogCat.Padding = new Padding(8);
            tabPageLogCat.Size = new Size(830, 480);
            tabPageLogCat.TabIndex = 1;
            tabPageLogCat.Text = "Log Cat";
            // 
            // txtLogCat
            // 
            txtLogCat.BackColor = Color.FromArgb(15, 23, 42);
            txtLogCat.BorderStyle = BorderStyle.None;
            txtLogCat.Dock = DockStyle.Fill;
            txtLogCat.Font = new Font("Cascadia Mono", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLogCat.ForeColor = Color.FromArgb(203, 213, 225);
            txtLogCat.Location = new Point(8, 8);
            txtLogCat.Name = "txtLogCat";
            txtLogCat.Size = new Size(814, 464);
            txtLogCat.TabIndex = 1;
            txtLogCat.Text = "";
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.White;
            tabPage1.Controls.Add(txtScript);
            tabPage1.Location = new Point(0, 56);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(8);
            tabPage1.Size = new Size(830, 480);
            tabPage1.TabIndex = 2;
            tabPage1.Text = "Script";
            // 
            // txtScript
            // 
            txtScript.AutoCompleteBracketsList = new char[]
    {
    '(',
    ')',
    '{',
    '}',
    '[',
    ']',
    '"',
    '"',
    '\'',
    '\''
    };
            txtScript.AutoIndentCharsPatterns = "\n^\\s*[\\w\\.]+(\\s\\w+)?\\s*(?<range>=)\\s*(?<range>[^;]+);\n";
            txtScript.AutoScrollMinSize = new Size(18, 31);
            txtScript.BackBrush = null;
            txtScript.BackColor = Color.FromArgb(250, 252, 255);
            txtScript.BracketsHighlightStrategy = BracketsHighlightStrategy.Strategy2;
            txtScript.CharHeight = 15;
            txtScript.CharWidth = 8;
            txtScript.DefaultMarkerSize = 8;
            txtScript.DisabledColor = Color.FromArgb(100, 180, 180, 180);
            txtScript.Dock = DockStyle.Fill;
            txtScript.Font = new Font("Cascadia Code", 10F);
            txtScript.Hotkeys = resources.GetString("txtScript.Hotkeys");
            txtScript.IsReplaceMode = false;
            txtScript.Language = Language.JS;
            txtScript.LeftBracket = '(';
            txtScript.LeftBracket2 = '{';
            txtScript.Location = new Point(8, 8);
            txtScript.Name = "txtScript";
            txtScript.Paddings = new Padding(8);
            txtScript.RightBracket = ')';
            txtScript.RightBracket2 = '}';
            txtScript.SelectionColor = Color.FromArgb(60, 0, 0, 255);
            txtScript.ServiceColors = (ServiceColors)resources.GetObject("txtScript.ServiceColors");
            txtScript.Size = new Size(814, 464);
            txtScript.TabIndex = 0;
            // 
            // mnuMain
            // 
            mnuMain.BackColor = Color.White;
            mnuMain.ForeColor = Color.FromArgb(45, 55, 72);
            mnuMain.Items.AddRange(new ToolStripItem[] { mnuMainReload });
            mnuMain.Name = "mnuDevice";
            mnuMain.Size = new Size(151, 26);
            // 
            // mnuMainReload
            // 
            mnuMainReload.Image = (Image)resources.GetObject("mnuMainReload.Image");
            mnuMainReload.Name = "mnuMainReload";
            mnuMainReload.Size = new Size(150, 22);
            mnuMainReload.Text = "Refresh Phone";
            mnuMainReload.Click += mnuMainReload_Click;
            // 
            // mnuDevice
            // 
            mnuDevice.BackColor = Color.White;
            mnuDevice.ForeColor = Color.FromArgb(45, 55, 72);
            mnuDevice.Items.AddRange(new ToolStripItem[] { mnuDeviceApps, mnuDeviceRunningApps, mnuDeviceInstall, toolStripMenuItem2, mnuDeviceStart, mnuDeviceFridaInstall, mnuDeviceFridaGadget, toolStripMenuItem1, mnuDeviceReboot, mnuDeviceFastboot, toolStripMenuItem3, mnuDeviceInfo, mnuDeviceFileExplorer });
            mnuDevice.Name = "mnuApps";
            mnuDevice.Size = new Size(199, 242);
            mnuDevice.Opening += mnuDevice_Opening;
            // 
            // mnuDeviceApps
            // 
            mnuDeviceApps.Image = (Image)resources.GetObject("mnuDeviceApps.Image");
            mnuDeviceApps.Name = "mnuDeviceApps";
            mnuDeviceApps.Size = new Size(198, 22);
            mnuDeviceApps.Text = "Get All Apps";
            mnuDeviceApps.Click += mnuDeviceApps_Click;
            // 
            // mnuDeviceRunningApps
            // 
            mnuDeviceRunningApps.Image = (Image)resources.GetObject("mnuDeviceRunningApps.Image");
            mnuDeviceRunningApps.Name = "mnuDeviceRunningApps";
            mnuDeviceRunningApps.Size = new Size(198, 22);
            mnuDeviceRunningApps.Text = "Get Running Apps";
            mnuDeviceRunningApps.Click += mnuDeviceRunningApps_Click;
            // 
            // mnuDeviceInstall
            // 
            mnuDeviceInstall.Image = (Image)resources.GetObject("mnuDeviceInstall.Image");
            mnuDeviceInstall.Name = "mnuDeviceInstall";
            mnuDeviceInstall.Size = new Size(198, 22);
            mnuDeviceInstall.Text = "Install App";
            mnuDeviceInstall.Click += mnuDeviceInstall_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(195, 6);
            // 
            // mnuDeviceStart
            // 
            mnuDeviceStart.Name = "mnuDeviceStart";
            mnuDeviceStart.Size = new Size(198, 22);
            mnuDeviceStart.Text = "Start Frida";
            mnuDeviceStart.Click += mnuDeviceStart_Click;
            // 
            // mnuDeviceFridaInstall
            // 
            mnuDeviceFridaInstall.Image = (Image)resources.GetObject("mnuDeviceFridaInstall.Image");
            mnuDeviceFridaInstall.Name = "mnuDeviceFridaInstall";
            mnuDeviceFridaInstall.Size = new Size(198, 22);
            mnuDeviceFridaInstall.Text = "Install/Upgrade Frida";
            mnuDeviceFridaInstall.Click += mnuDeviceFridaInstall_Click;
            // 
            // mnuDeviceFridaGadget
            // 
            mnuDeviceFridaGadget.Name = "mnuDeviceFridaGadget";
            mnuDeviceFridaGadget.Size = new Size(198, 22);
            mnuDeviceFridaGadget.Text = "Download Frida Gadget";
            mnuDeviceFridaGadget.Click += mnuDeviceFridaGadget_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(195, 6);
            // 
            // mnuDeviceReboot
            // 
            mnuDeviceReboot.Image = (Image)resources.GetObject("mnuDeviceReboot.Image");
            mnuDeviceReboot.Name = "mnuDeviceReboot";
            mnuDeviceReboot.Size = new Size(198, 22);
            mnuDeviceReboot.Text = "Reboot";
            mnuDeviceReboot.Click += mnuDeviceReboot_Click;
            // 
            // mnuDeviceFastboot
            // 
            mnuDeviceFastboot.Image = (Image)resources.GetObject("mnuDeviceFastboot.Image");
            mnuDeviceFastboot.Name = "mnuDeviceFastboot";
            mnuDeviceFastboot.Size = new Size(198, 22);
            mnuDeviceFastboot.Text = "Reboot Fastboot";
            mnuDeviceFastboot.Click += mnuDeviceFastboot_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(195, 6);
            // 
            // mnuDeviceInfo
            // 
            mnuDeviceInfo.Image = (Image)resources.GetObject("mnuDeviceInfo.Image");
            mnuDeviceInfo.Name = "mnuDeviceInfo";
            mnuDeviceInfo.Size = new Size(198, 22);
            mnuDeviceInfo.Text = "Device Info";
            mnuDeviceInfo.Click += mnuDeviceInfo_Click;
            // 
            // mnuDeviceFileExplorer
            // 
            mnuDeviceFileExplorer.Image = (Image)resources.GetObject("mnuDeviceFileExplorer.Image");
            mnuDeviceFileExplorer.Name = "mnuDeviceFileExplorer";
            mnuDeviceFileExplorer.Size = new Size(198, 22);
            mnuDeviceFileExplorer.Text = "File Explorer";
            mnuDeviceFileExplorer.Click += mnuDeviceFileExplorer_Click;
            // 
            // mnuApps
            // 
            mnuApps.BackColor = Color.White;
            mnuApps.ForeColor = Color.FromArgb(45, 55, 72);
            mnuApps.Items.AddRange(new ToolStripItem[] { mnuAppsSpawn, mnuAppsAttach, mnuAppsPatch, toolStripMenuItem4, mnuAppsStart, mnuAppsForceStop, mnuAppsClear, mnuAppsPull, toolStripMenuItem6, mnuAppsUninstall });
            mnuApps.Name = "mnuApps";
            mnuApps.Size = new Size(203, 192);
            mnuApps.Opening += mnuApps_Opening;
            // 
            // mnuAppsSpawn
            // 
            mnuAppsSpawn.Image = (Image)resources.GetObject("mnuAppsSpawn.Image");
            mnuAppsSpawn.Name = "mnuAppsSpawn";
            mnuAppsSpawn.Size = new Size(202, 22);
            mnuAppsSpawn.Text = "Spawn";
            mnuAppsSpawn.Click += mnuAppsSpawn_Click;
            // 
            // mnuAppsAttach
            // 
            mnuAppsAttach.Image = (Image)resources.GetObject("mnuAppsAttach.Image");
            mnuAppsAttach.Name = "mnuAppsAttach";
            mnuAppsAttach.Size = new Size(202, 22);
            mnuAppsAttach.Text = "Attach";
            mnuAppsAttach.Click += mnuAppsAttach_Click;
            // 
            // mnuAppsPatch
            // 
            mnuAppsPatch.Name = "mnuAppsPatch";
            mnuAppsPatch.Size = new Size(202, 22);
            mnuAppsPatch.Text = "Patch With Frida Gadget";
            mnuAppsPatch.Click += mnuAppsPatch_Click;
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(199, 6);
            // 
            // mnuAppsStart
            // 
            mnuAppsStart.Name = "mnuAppsStart";
            mnuAppsStart.ShortcutKeys = Keys.Control | Keys.F5;
            mnuAppsStart.Size = new Size(202, 22);
            mnuAppsStart.Text = "Start";
            mnuAppsStart.Click += mnuAppsStart_Click;
            // 
            // mnuAppsForceStop
            // 
            mnuAppsForceStop.Image = (Image)resources.GetObject("mnuAppsForceStop.Image");
            mnuAppsForceStop.Name = "mnuAppsForceStop";
            mnuAppsForceStop.Size = new Size(202, 22);
            mnuAppsForceStop.Text = "Force Stop";
            mnuAppsForceStop.Click += mnuAppsForceStop_Click;
            // 
            // mnuAppsClear
            // 
            mnuAppsClear.Image = (Image)resources.GetObject("mnuAppsClear.Image");
            mnuAppsClear.Name = "mnuAppsClear";
            mnuAppsClear.Size = new Size(202, 22);
            mnuAppsClear.Text = "Clear";
            mnuAppsClear.Click += mnuAppsClear_Click;
            // 
            // mnuAppsPull
            // 
            mnuAppsPull.Image = (Image)resources.GetObject("mnuAppsPull.Image");
            mnuAppsPull.Name = "mnuAppsPull";
            mnuAppsPull.Size = new Size(202, 22);
            mnuAppsPull.Text = "Pull";
            mnuAppsPull.Click += mnuAppsPull_Click;
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(199, 6);
            // 
            // mnuAppsUninstall
            // 
            mnuAppsUninstall.Image = (Image)resources.GetObject("mnuAppsUninstall.Image");
            mnuAppsUninstall.Name = "mnuAppsUninstall";
            mnuAppsUninstall.Size = new Size(202, 22);
            mnuAppsUninstall.Text = "Uninstall";
            mnuAppsUninstall.Click += mnuAppsUninstall_Click;
            // 
            // MainUi
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1140, 655);
            Controls.Add(tabRight);
            Controls.Add(pnlRight);
            Controls.Add(splitter1);
            Controls.Add(panelLeft);
            Controls.Add(headerPanel);
            Controls.Add(statusStripMain);
            Controls.Add(menuStrip);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(1000, 650);
            Name = "MainUi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Frida GUI";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            panelLeft.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelLeftTop.ResumeLayout(false);
            panelLeftTop.PerformLayout();
            tabRight.ResumeLayout(false);
            tabPageLog.ResumeLayout(false);
            tabPageLogCat.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtScript).EndInit();
            mnuMain.ResumeLayout(false);
            mnuDevice.ResumeLayout(false);
            mnuApps.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private Panel headerPanel;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private StatusStrip statusStripMain;
        private ToolStripMenuItem mnuFile;
        private ToolStripMenuItem mnuView;
        private ToolStripMenuItem mnuTools;
        private ToolStripMenuItem mnuHelp;
        private Panel panelLeft;
        private Splitter splitter1;
        private Panel pnlRight;
        private Components.TabSlide tabRight;
        private TabPage tabPageLog;
        private TabPage tabPageLogCat;
        private TreeView tv;
        private Panel panelLeftTop;
        private ImageList imageList1;
        private ContextMenuStrip mnuMain;
        private ContextMenuStrip mnuDevice;
        private ToolStripMenuItem mnuMainReload;
        private ToolStripMenuItem mnuDeviceApps;
        private ToolStripMenuItem mnuDeviceRunningApps;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem mnuDeviceReboot;
        private ToolStripMenuItem mnuDeviceFastboot;
        private ToolStripMenuItem mnuDeviceInfo;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripSeparator toolStripMenuItem3;
        private ToolStripMenuItem mnuDeviceFridaInstall;
        private Panel panel1;
        private Label lblPanelTitle;
        private Label lblPhoneRefreshHint;
        private ContextMenuStrip mnuApps;
        private ToolStripMenuItem mnuAppsSpawn;
        private ToolStripMenuItem mnuAppsAttach;
        private ToolStripSeparator toolStripMenuItem4;
        private ToolStripMenuItem mnuAppsUninstall;
        private ToolStripMenuItem fmnuFileNew;
        private ToolStripMenuItem fmnuFileNewScript;
        private ToolStripSeparator toolStripMenuItem5;
        private ToolStripMenuItem fmnuFileExit;
        private ToolStripMenuItem fmnuViewSavedScript;
        private ToolStripMenuItem fmnuToolsOptions;
        private ToolStripMenuItem fmnuHelpAbout;
        private ToolStripMenuItem mnuDeviceStart;
        private TabPage tabPage1;
        private ToolStripMenuItem fmnuFileSaveScript;
        private ToolStripMenuItem mnuAppsStart;
        private ToolStripSeparator toolStripMenuItem6;
        private ToolStripMenuItem fmnuFileKill;
        private Components.RichTextBoxContextMenu txtLog;
        private Components.RichTextBoxContextMenu txtLogCat;
        private ToolStripMenuItem mnuDeviceInstall;
        private ToolStripMenuItem mnuAppsPull;
        private ToolStripMenuItem mnuAppsForceStop;
        private ToolStripMenuItem fmnuHelpInstallFrida;
        private ToolStripSeparator toolStripMenuItem7;
        private FastColoredTextBoxNS.FastColoredTextBox txtScript;
        private Label label1;
        private TextBox txtFilter;
        private ToolStripMenuItem mnuAppsClear;
        private ToolStripMenuItem fmnuToolsApkTools;
        private ToolStripMenuItem fmnuHelpSyncVersion;
        private ToolStripMenuItem mnuDeviceFridaGadget;
        private ToolStripMenuItem mnuAppsPatch;
        private ToolStripMenuItem fmnuToolsDevices;
        private ToolStripMenuItem mnuDeviceFileExplorer;
        private ToolStripSeparator toolStripMenuItem8;
        private ToolStripMenuItem fmnuHelpUpdatePIP;
    }
}
