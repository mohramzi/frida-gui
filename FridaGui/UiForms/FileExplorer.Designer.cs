namespace FridaGui.UiForms
{
    partial class FileExplorer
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
            tree = new BufferedTreeView();
            smallIcons = new ImageList(components);
            splitter = new Splitter();
            headerPanel = new Panel();
            lblHeaderSubtitle = new Label();
            lblHeaderTitle = new Label();
            list = new ListView();
            columnHeaderName = new ColumnHeader();
            columnHeaderType = new ColumnHeader();
            columnHeaderSize = new ColumnHeader();
            columnHeaderModified = new ColumnHeader();
            columnHeaderPermission = new ColumnHeader();
            breadcrumb = new ToolStrip();
            panel1 = new Panel();
            lblFolders = new Label();
            leftPanel = new Panel();
            statusStrip1 = new StatusStrip();
            headerPanel.SuspendLayout();
            panel1.SuspendLayout();
            leftPanel.SuspendLayout();
            SuspendLayout();
            // 
            // tree
            // 
            tree.Dock = DockStyle.Fill;
            tree.FullRowSelect = true;
            tree.HideSelection = false;
            tree.HotTracking = true;
            tree.ImageIndex = 0;
            tree.ImageList = smallIcons;
            tree.ItemHeight = 24;
            tree.Location = new Point(0, 42);
            tree.Name = "tree";
            tree.SelectedImageIndex = 0;
            tree.ShowRootLines = false;
            tree.Size = new Size(312, 400);
            tree.TabIndex = 0;
            // 
            // smallIcons
            // 
            smallIcons.ColorDepth = ColorDepth.Depth32Bit;
            smallIcons.ImageSize = new Size(16, 16);
            smallIcons.TransparentColor = Color.Transparent;
            // 
            // splitter
            // 
            splitter.Location = new Point(0, 72);
            splitter.MinExtra = 50;
            splitter.MinSize = 60;
            splitter.Name = "splitter";
            splitter.Size = new Size(3, 489);
            splitter.TabIndex = 2;
            splitter.TabStop = false;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(239, 246, 255);
            headerPanel.Controls.Add(lblHeaderSubtitle);
            headerPanel.Controls.Add(lblHeaderTitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(997, 72);
            headerPanel.TabIndex = 5;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblHeaderSubtitle.Location = new Point(22, 42);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(264, 15);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Browse and manage files on the attached phone.";
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblHeaderTitle.Location = new Point(20, 10);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(123, 25);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "File explorer";
            // 
            // list
            // 
            list.AllowDrop = true;
            list.Columns.AddRange(new ColumnHeader[] { columnHeaderName, columnHeaderType, columnHeaderSize, columnHeaderModified, columnHeaderPermission });
            list.Dock = DockStyle.Fill;
            list.FullRowSelect = true;
            list.Location = new Point(315, 97);
            list.Name = "list";
            list.Size = new Size(682, 442);
            list.TabIndex = 0;
            list.UseCompatibleStateImageBehavior = false;
            list.View = View.Details;
            // 
            // columnHeaderName
            // 
            columnHeaderName.Text = "Name";
            columnHeaderName.Width = 200;
            // 
            // columnHeaderType
            // 
            columnHeaderType.Text = "Type";
            columnHeaderType.Width = 80;
            // 
            // columnHeaderSize
            // 
            columnHeaderSize.Text = "Size";
            columnHeaderSize.Width = 70;
            // 
            // columnHeaderModified
            // 
            columnHeaderModified.Text = "Modified";
            columnHeaderModified.Width = 130;
            // 
            // columnHeaderPermission
            // 
            columnHeaderPermission.Text = "Permission";
            columnHeaderPermission.Width = 80;
            // 
            // breadcrumb
            // 
            breadcrumb.BackColor = Color.White;
            breadcrumb.GripStyle = ToolStripGripStyle.Hidden;
            breadcrumb.Location = new Point(3, 72);
            breadcrumb.Name = "breadcrumb";
            breadcrumb.Size = new Size(994, 25);
            breadcrumb.TabIndex = 4;
            breadcrumb.Text = "toolStrip1";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(248, 250, 252);
            panel1.Controls.Add(lblFolders);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(312, 42);
            panel1.TabIndex = 1;
            // 
            // lblFolders
            // 
            lblFolders.AutoSize = true;
            lblFolders.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFolders.ForeColor = Color.FromArgb(71, 85, 105);
            lblFolders.Location = new Point(15, 13);
            lblFolders.Name = "lblFolders";
            lblFolders.Size = new Size(58, 15);
            lblFolders.TabIndex = 0;
            lblFolders.Text = "FOLDERS";
            // 
            // leftPanel
            // 
            leftPanel.BackColor = Color.White;
            leftPanel.Controls.Add(tree);
            leftPanel.Controls.Add(panel1);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Location = new Point(3, 97);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(312, 442);
            leftPanel.TabIndex = 1;
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(3, 539);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(994, 22);
            statusStrip1.TabIndex = 6;
            statusStrip1.Text = "statusStrip1";
            // 
            // FileExplorer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(997, 561);
            Controls.Add(list);
            Controls.Add(leftPanel);
            Controls.Add(statusStrip1);
            Controls.Add(breadcrumb);
            Controls.Add(splitter);
            Controls.Add(headerPanel);
            MinimumSize = new Size(900, 600);
            Name = "FileExplorer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "File Explorer";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            leftPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel headerPanel;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Splitter splitter;
        private BufferedTreeView tree;
        private ListView list;
        private ColumnHeader columnHeaderName;
        private ColumnHeader columnHeaderType;
        private ColumnHeader columnHeaderSize;
        private ColumnHeader columnHeaderModified;
        private ColumnHeader columnHeaderPermission;
        private ToolStrip breadcrumb;
        private Panel panel1;
        private Label lblFolders;
        private Panel leftPanel;
        private StatusStrip statusStrip1;
    }
}