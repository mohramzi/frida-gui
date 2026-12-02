namespace FridaGui.Components
{
    [System.ComponentModel.ToolboxItem(true)]
    [System.ComponentModel.DefaultEvent("IconClick")]
    public class IconTextBox : UserControl
    {
        private readonly TextBox _textBox;
        private readonly PictureBox _iconBox;
        private int _iconSize = 16;
        private int _iconPadding = 6;
        private bool _iconVisible = true;
        private Image _iconImage;

        public IconTextBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint |
                     ControlStyles.SupportsTransparentBackColor, true);

            _iconBox = new PictureBox
            {
                Dock = DockStyle.Right,
                SizeMode = PictureBoxSizeMode.CenterImage,
                Cursor = Cursors.Hand,
                Width = _iconSize + (_iconPadding * 2),
                Margin = Padding.Empty
            };
            _iconBox.Click += (s, e) => IconClick?.Invoke(this, EventArgs.Empty);

            _textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 4, 4, 4)
            };

            Padding = new Padding(6, 4, 6, 4);
            BackColor = SystemColors.Window;
            ForeColor = SystemColors.WindowText;
            Height = Math.Max(_textBox.PreferredHeight + Padding.Vertical - 1, _iconSize + Padding.Vertical - 1);

            Controls.Add(_textBox);
            Controls.Add(_iconBox);

            FontChanged += (_, __) => UpdateLayout();
            Resize += (_, __) => UpdateLayout();
        }

        public event EventHandler IconClick;

        [System.ComponentModel.Category("Appearance")]
        [System.ComponentModel.Description("Icon image on the right.")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public Image IconImage
        {
            get => _iconImage;
            set { _iconImage = value; _iconBox.Image = value; Invalidate(); }
        }

        [System.ComponentModel.Category("Appearance")]
        [System.ComponentModel.Description("Icon size in pixels.")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public int IconSize
        {
            get => _iconSize;
            set { _iconSize = Math.Max(8, value); _iconBox.Width = _iconSize + (_iconPadding * 2); UpdateLayout(); Invalidate(); }
        }

        [System.ComponentModel.Category("Layout")]
        [System.ComponentModel.Description("Padding around the icon.")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public int IconPadding
        {
            get => _iconPadding;
            set { _iconPadding = Math.Max(0, value); _iconBox.Width = _iconSize + (_iconPadding * 2); Invalidate(); }
        }

        [System.ComponentModel.Category("Appearance")]
        [System.ComponentModel.Description("Show or hide the icon.")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public bool IconVisible
        {
            get => _iconVisible;
            set { _iconVisible = value; _iconBox.Visible = value; Invalidate(); }
        }

        [System.ComponentModel.Category("Behavior")]
        [System.ComponentModel.Description("Cursor when hovering the icon.")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public Cursor IconCursor
        {
            get => _iconBox.Cursor;
            set { _iconBox.Cursor = value ?? Cursors.Default; }
        }

        [System.ComponentModel.Category("Appearance")]
        [System.ComponentModel.Description("Text of the control.")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public override string Text
        {
            get => _textBox.Text;
            set => _textBox.Text = value;
        }

        [System.ComponentModel.Category("Appearance")]
        [System.ComponentModel.Description("Text alignment.")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public HorizontalAlignment TextAlign
        {
            get => _textBox.TextAlign;
            set => _textBox.TextAlign = value;
        }

        [System.ComponentModel.Category("Appearance")]
        [System.ComponentModel.Description("Use system password character.")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public bool UseSystemPasswordChar
        {
            get => _textBox.UseSystemPasswordChar;
            set => _textBox.UseSystemPasswordChar = value;
        }

        [System.ComponentModel.Category("Behavior")]
        [System.ComponentModel.Description("Read-only text.")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public bool ReadOnly
        {
            get => _textBox.ReadOnly;
            set => _textBox.ReadOnly = value;
        }

        [System.ComponentModel.Category("Appearance")]
        [System.ComponentModel.Description("Fore color of text.")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public override Color ForeColor
        {
            get => base.ForeColor;
            set { base.ForeColor = value; _textBox.ForeColor = value; Invalidate(); }
        }

        [System.ComponentModel.Category("Appearance")]
        [System.ComponentModel.Description("Back color of control.")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public override Color BackColor
        {
            get => base.BackColor;
            set { base.BackColor = value; _textBox.BackColor = value; Invalidate(); }
        }

        [System.ComponentModel.Category("Appearance")]
        [System.ComponentModel.Description("Font of the text.")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public override Font Font
        {
            get => base.Font;
            set { base.Font = value; _textBox.Font = value; UpdateLayout(); Invalidate(); }
        }

        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public TextBox InnerTextBox => _textBox;

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _textBox.Enabled = Enabled;
            _iconBox.Enabled = Enabled;
            _iconBox.Image = _iconImage;
        }

        private void UpdateLayout()
        {
            Height = Math.Max(_textBox.PreferredHeight + Padding.Vertical - 1, _iconSize + Padding.Vertical - 1);
            _iconBox.Width = _iconVisible ? _iconSize + (_iconPadding * 2) : 0;
            _iconBox.Padding = new Padding(_iconPadding);
            _textBox.Margin = new Padding(4, (Height - _textBox.PreferredHeight) / 2 - 1, 4, 0);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;
            using (var superLightPen = new Pen(Color.FromArgb(230, 230, 230))) // kanan, kiri, atas
            using (var lightPen = new Pen(Color.FromArgb(200, 200, 200))) // bawah
            {
                g.DrawLine(superLightPen, 0, 0, Width - 1, 0);                      // atas
                g.DrawLine(superLightPen, 0, 0, 0, Height - 1);                     // kiri
                g.DrawLine(superLightPen, Width - 1, 0, Width - 1, Height - 1);     // kanan
                g.DrawLine(lightPen, 0, Height - 1, Width - 1, Height - 1);         // bawah
            }
        }

        public void LoadIconFromFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                using (var img = Image.FromFile(filePath))
                {
                    IconImage = new Bitmap(img);
                }
            }
        }

        public void ChooseIconFromDialog()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Image Files|*.png;*.jpg;*.jpeg;*.ico;*.bmp|All Files|*.*";
                dlg.Title = "Select Icon Image";
                if (dlg.ShowDialog() == DialogResult.OK)
                    LoadIconFromFile(dlg.FileName);
            }
        }
    }
}