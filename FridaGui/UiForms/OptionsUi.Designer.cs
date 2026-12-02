namespace FridaGui
{
    partial class OptionsUi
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
            TreeNode treeNode1 = new TreeNode("Path");
            tree = new TreeView();
            imageList1 = new ImageList(components);
            panelContainer = new Panel();
            headerPanel = new Panel();
            lblHeaderSubtitle = new Label();
            lblHeaderTitle = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            btnCancel = new BootstrapButton();
            btnOk = new BootstrapButton();
            headerPanel.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tree
            // 
            tree.BackColor = Color.White;
            tree.Dock = DockStyle.Left;
            tree.FullRowSelect = true;
            tree.HideSelection = false;
            tree.ImageIndex = 0;
            tree.ImageList = imageList1;
            tree.Location = new Point(0, 72);
            tree.Name = "tree";
            treeNode1.Name = "Node0";
            treeNode1.Text = "Path";
            tree.Nodes.AddRange(new TreeNode[] { treeNode1 });
            tree.SelectedImageIndex = 0;
            tree.Size = new Size(285, 319);
            tree.TabIndex = 0;
            tree.AfterSelect += tree_AfterSelect;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // panelContainer
            // 
            panelContainer.BackColor = Color.FromArgb(245, 248, 252);
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(285, 72);
            panelContainer.Name = "panelContainer";
            panelContainer.Padding = new Padding(12);
            panelContainer.Size = new Size(490, 319);
            panelContainer.TabIndex = 1;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(239, 246, 255);
            headerPanel.Controls.Add(lblHeaderSubtitle);
            headerPanel.Controls.Add(lblHeaderTitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(775, 72);
            headerPanel.TabIndex = 3;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblHeaderSubtitle.Location = new Point(24, 42);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(255, 15);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Configure Frida server and connection options.";
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblHeaderTitle.Location = new Point(22, 10);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(84, 25);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Settings";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 391);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(0, 4, 12, 4);
            panel1.Size = new Size(775, 53);
            panel1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnCancel);
            panel2.Controls.Add(btnOk);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(562, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(201, 45);
            panel2.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.IsOutline = true;
            btnCancel.Location = new Point(104, 7);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(83, 34);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.Variant = BootstrapVariant.Secondary;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOk
            // 
            btnOk.Font = new Font("Segoe UI", 10F);
            btnOk.Location = new Point(15, 7);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(83, 34);
            btnOk.TabIndex = 0;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // OptionsUi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(775, 444);
            Controls.Add(panelContainer);
            Controls.Add(tree);
            Controls.Add(panel1);
            Controls.Add(headerPanel);
            MinimumSize = new Size(500, 300);
            Name = "OptionsUi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Options";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TreeView tree;
        private ImageList imageList1;
        private Panel panelContainer;
        private Panel headerPanel;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Panel panel1;
        private Panel panel2;
        private Components.BootstrapButton btnCancel;
        private Components.BootstrapButton btnOk;
    }
}