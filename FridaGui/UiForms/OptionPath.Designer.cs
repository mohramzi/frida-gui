namespace FridaGui.UiForms
{
    partial class OptionPath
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            textBox4 = new TextBox();
            label4 = new Label();
            textBox3 = new TextBox();
            label3 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label3);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(640, 567);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Path";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(17, 92);
            textBox4.MaxLength = 5;
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Inpurt port. Leave blank to use default 27042";
            textBox4.Size = new Size(407, 23);
            textBox4.TabIndex = 8;
            textBox4.Tag = "FridaPort";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 74);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 7;
            label4.Text = "Frida Port";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(17, 44);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "frida-server";
            textBox3.Size = new Size(407, 23);
            textBox3.TabIndex = 6;
            textBox3.Tag = "FridaServerName";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 26);
            label3.Name = "label3";
            label3.Size = new Size(103, 15);
            label3.TabIndex = 5;
            label3.Text = "Frida Server Name";
            // 
            // OptionPath
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Name = "OptionPath";
            Size = new Size(640, 567);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox4;
        private Label label4;
    }
}
