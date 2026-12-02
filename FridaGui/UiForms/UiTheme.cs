using System.Drawing;
using System.Windows.Forms;

namespace FridaGui
{
    internal static class UiTheme
    {
        internal static readonly Color Canvas = Color.FromArgb(245, 248, 252);
        internal static readonly Color Surface = Color.White;
        internal static readonly Color Ink = Color.FromArgb(31, 41, 55);
        internal static readonly Color Muted = Color.FromArgb(100, 116, 139);
        internal static readonly Color Accent = Color.FromArgb(37, 99, 235);
        internal static readonly Color AccentHover = Color.FromArgb(29, 78, 216);
        internal static readonly Color Border = Color.FromArgb(224, 231, 240);
        internal static readonly Color HeaderSurface = Color.FromArgb(239, 246, 255);

        internal static void Apply(Control root)
        {
            root.BackColor = Canvas;
            root.ForeColor = Ink;
            root.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            ApplyToChildren(root);
        }

        private static void ApplyToChildren(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                switch (control)
                {
                    case StatusStrip statusStrip:
                        statusStrip.BackColor = Surface;
                        statusStrip.ForeColor = Muted;
                        statusStrip.Renderer = new ToolStripProfessionalRenderer(new FridaColorTable());
                        break;
                    case ToolStrip strip:
                        strip.BackColor = Surface;
                        strip.ForeColor = Ink;
                        strip.Renderer = new ToolStripProfessionalRenderer(new FridaColorTable());
                        break;
                    case Components.BootstrapButton:
                        break;
                    case Button button:
                        StyleButton(button);
                        break;
                    case TextBox textBox:
                        textBox.BackColor = Surface;
                        textBox.ForeColor = Ink;
                        textBox.BorderStyle = BorderStyle.FixedSingle;
                        textBox.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
                        break;
                    case ComboBox comboBox:
                        comboBox.BackColor = Surface;
                        comboBox.ForeColor = Ink;
                        comboBox.FlatStyle = FlatStyle.Flat;
                        break;
                    case TreeView treeView:
                        treeView.BackColor = Surface;
                        treeView.ForeColor = Ink;
                        treeView.BorderStyle = BorderStyle.None;
                        treeView.HideSelection = false;
                        treeView.FullRowSelect = true;
                        treeView.ItemHeight = Math.Max(treeView.ItemHeight, 25);
                        break;
                    case ListView listView:
                        listView.BackColor = Surface;
                        listView.ForeColor = Ink;
                        listView.BorderStyle = BorderStyle.None;
                        listView.FullRowSelect = true;
                        listView.GridLines = false;
                        break;
                    case TabControl tabControl:
                        tabControl.HotTrack = true;
                        break;
                    case TabPage tabPage:
                        tabPage.ForeColor = Ink;
                        break;
                    case GroupBox groupBox:
                        groupBox.ForeColor = Ink;
                        break;
                    case CheckBox checkBox:
                        checkBox.ForeColor = Ink;
                        break;
                    case Label label when !label.Name.StartsWith("lbl", StringComparison.Ordinal):
                        label.ForeColor = Muted;
                        break;
                }

                if (control is not FastColoredTextBoxNS.FastColoredTextBox
                    and not Components.IconTextBox)
                    ApplyToChildren(control);
            }
        }

        private static void StyleButton(Button button)
        {
            bool secondary = string.Equals(button.Text, "Cancel", StringComparison.OrdinalIgnoreCase)
                || string.Equals(button.Text, "Close", StringComparison.OrdinalIgnoreCase);

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = secondary ? 1 : 0;
            button.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            button.FlatAppearance.MouseOverBackColor = secondary ? Color.FromArgb(248, 250, 252) : AccentHover;
            button.FlatAppearance.MouseDownBackColor = secondary ? Color.FromArgb(241, 245, 249) : Color.FromArgb(29, 78, 216);
            button.BackColor = secondary ? Surface : Accent;
            button.ForeColor = secondary ? Ink : Color.White;
            button.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.MinimumSize = new Size(Math.Max(button.MinimumSize.Width, 88), Math.Max(button.MinimumSize.Height, 36));
        }

        private sealed class FridaColorTable : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground => Surface;
            public override Color MenuBorder => Border;
            public override Color MenuItemSelected => HeaderSurface;
            public override Color MenuItemBorder => Border;
            public override Color ToolStripBorder => Border;
            public override Color ToolStripGradientBegin => Surface;
            public override Color ToolStripGradientMiddle => Surface;
            public override Color ToolStripGradientEnd => Surface;
            public override Color ImageMarginGradientBegin => Surface;
            public override Color ImageMarginGradientMiddle => Surface;
            public override Color ImageMarginGradientEnd => Surface;
        }
    }
}
