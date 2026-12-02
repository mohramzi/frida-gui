using System.ComponentModel;

namespace FridaGui.Components
{
    [ToolboxItem(true)]
    public class BorderedPanel : Panel
    {
        private Color _borderColor = Color.LightGray;
        private int _borderThickness = 1;
        private bool _roundCorners = false;
        private int _cornerRadius = 6;

        public BorderedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.OptimizedDoubleBuffer, true);
            UpdateStyles();
        }

        [Category("Appearance")]
        [Description("Border panel color.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        [Description("Border thickness (pixel).")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BorderThickness
        {
            get => _borderThickness;
            set { _borderThickness = Math.Max(1, value); Invalidate(); }
        }

        [Category("Appearance")]
        [Description("Use rounded corners or not (rounded corners).")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool RoundCorners
        {
            get => _roundCorners;
            set { _roundCorners = value; Invalidate(); }
        }

        [Category("Appearance")]
        [Description("Rounded corners radius.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (Width <= 0 || Height <= 0) return;

            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int w = Math.Max(1, _borderThickness);

            // Rectangle integer, dikurangi setengah border di kanan/bawah agar tidak lebih tebal
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            rect.Inflate(-w / 2, -w / 2);

            using (var pen = new Pen(_borderColor, w))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;

                if (_roundCorners && _cornerRadius > 0)
                {
                    using (var path = RoundedRect(rect, _cornerRadius))
                        g.DrawPath(pen, path);
                }
                else
                {
                    g.DrawRectangle(pen, rect);
                }
            }
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();

            int r = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
            if (r == 0)
            {
                path.AddRectangle(rect);
                path.CloseFigure();
                return path;
            }

            int d = r * 2;
            var arc = new Rectangle(rect.X, rect.Y, d, d);

            path.AddArc(arc, 180, 90);
            arc.X = rect.Right - d;
            path.AddArc(arc, 270, 90);
            arc.Y = rect.Bottom - d;
            path.AddArc(arc, 0, 90);
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
}
