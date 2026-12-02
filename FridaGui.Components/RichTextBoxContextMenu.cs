using FridaGui.Extensions;

namespace FridaGui.Components
{
    public class RichTextBoxContextMenu : RichTextBox
    {
        private ContextMenuStrip _menu;

        public RichTextBoxContextMenu()
        {
            InitializeContextMenu();
        }

        private void InitializeContextMenu()
        {
            _menu = new ContextMenuStrip();

            var cut = new ToolStripMenuItem("Cut", null, (s, e) => this.Cut());
            var copy = new ToolStripMenuItem("Copy", null, (s, e) => this.Copy());
            var paste = new ToolStripMenuItem("Paste", null, (s, e) => this.Paste());
            var replace = new ToolStripMenuItem("Replace", null, (s, e) => Replace());
            var clear = new ToolStripMenuItem("Clear", null, (s, e) => this.Clear());
            var copyAll = new ToolStripMenuItem("Copy All", null, (s, e) => Clipboard.SetText(this.Text));
            var selectAll = new ToolStripMenuItem("Select All", null, (s, e) => this.SelectAll());
            var export = new ToolStripMenuItem("Export Text...", null, (s, e) => ExportToFile());

            _menu.Items.AddRange(new ToolStripItem[]
            {
                cut,
                copy,
                paste,
                replace,
                clear,
                new ToolStripSeparator(),
                copyAll,
                selectAll,
                new ToolStripSeparator(),
                export
            });

            this.ContextMenuStrip = _menu;

            // Update kondisi menu (aktif/nonaktif) sebelum ditampilkan
            _menu.Opening += (s, e) =>
            {
                cut.Enabled = this.SelectionLength > 0;
                copy.Enabled = this.SelectionLength > 0;
                replace.Enabled = Clipboard.ContainsText();
                paste.Enabled = Clipboard.ContainsText();
                clear.Enabled = this.TextLength > 0;
                copyAll.Enabled = this.TextLength > 0;
                selectAll.Enabled = this.TextLength > 0;
                export.Enabled = this.TextLength > 0;
            };
        }

        private void Replace()
        {
            this.Clear();
            this.Paste();
        }

        private void ExportToFile()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                sfd.Title = "Export Text";
                sfd.FileName = ".txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(sfd.FileName, this.Text);
                        MessageBox.Show("Text exported successfully!",
                                        "Export",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error exporting text:\n" + ex.GetAllMessages(),
                                        "Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
