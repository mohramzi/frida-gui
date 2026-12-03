namespace FridaGui.UiForms
{
    public sealed class LoadingSpinner : Form
    {
        private readonly System.Windows.Forms.Timer animationTimer;
        private readonly string message;
        private int animationAngle;
        private readonly Form owner;

        public LoadingSpinner(Form owner, string message = "Processing. Please wait...")
        {
            this.owner = owner ?? throw new ArgumentNullException(nameof(owner));
            EnableOwnerControls(false);
            this.message = message;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            ShowIcon = false;
            ControlBox = false;
            StartPosition = FormStartPosition.Manual;
            ClientSize = new Size(240, 130);
            BackColor = Color.FromArgb(248, 250, 252);
            Opacity = 1;
            DoubleBuffered = true;
            Region = new Region(CreateRoundedRectangle(ClientRectangle, 14));
            owner.LocationChanged += OwnerLocationChanged;
            owner.SizeChanged += OwnerSizeChanged;
            FormClosed += (_, _) =>
            {
                owner.LocationChanged -= OwnerLocationChanged;
                owner.SizeChanged -= OwnerSizeChanged;
            };

            animationTimer = new System.Windows.Forms.Timer { Interval = 70 };
            animationTimer.Tick += (_, _) =>
            {
                animationAngle = (animationAngle + 30) % 360;
                Invalidate();
            };
        }

        protected override void OnLoad(EventArgs e)
        {
            CenterOnOwner();
            base.OnLoad(e);
        }

        private void OwnerLocationChanged(object sender, EventArgs e) => CenterOnOwner();

        private void OwnerSizeChanged(object sender, EventArgs e) => CenterOnOwner();

        private void CenterOnOwner()
        {
            if (owner.IsDisposed || !owner.IsHandleCreated)
                return;

            var ownerBounds = owner.Bounds;
            Location = new Point(
                ownerBounds.Left + (ownerBounds.Width - Width) / 2,
                ownerBounds.Top + (ownerBounds.Height - Height) / 2);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            animationTimer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var card = new Rectangle(1, 1, ClientSize.Width - 3, ClientSize.Height - 3);
            using var cardPath = CreateRoundedRectangle(card, 14);
            using var cardBrush = new SolidBrush(BackColor);
            using var borderPen = new Pen(Color.FromArgb(203, 213, 225));
            e.Graphics.FillPath(cardBrush, cardPath);
            e.Graphics.DrawPath(borderPen, cardPath);

            const int dotCount = 12;
            const float radius = 23f;
            const float dotSize = 7f;
            var center = new PointF(ClientSize.Width / 2f, 43f);
            for (var i = 0; i < dotCount; i++)
            {
                var angle = (animationAngle + i * 360f / dotCount) * Math.PI / 180f;
                var x = center.X + (float)Math.Cos(angle) * radius - dotSize / 2f;
                var y = center.Y + (float)Math.Sin(angle) * radius - dotSize / 2f;
                var opacity = 35 + (i * 220 / dotCount);
                using var dotBrush = new SolidBrush(Color.FromArgb(opacity, 37, 99, 235));
                e.Graphics.FillEllipse(dotBrush, x, y, dotSize, dotSize);
            }

            using var textBrush = new SolidBrush(Color.FromArgb(31, 41, 55));
            using var textFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            var textBounds = new RectangleF(20, 82, ClientSize.Width - 40, 24);
            var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            e.Graphics.DrawString(message, textFont, textBrush, textBounds, format);
            format.Dispose();
        }

        public void CloseLoading()
        {
            EnableOwnerControls(true);
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                if (IsHandleCreated)
                    BeginInvoke(new Action(CloseLoading));
                return;
            }

            animationTimer.Stop();
            Close();
        }

        private void EnableOwnerControls(bool enable)
        {
            if (owner == null || owner.IsDisposed || !owner.IsHandleCreated)
                return;

            if (owner.InvokeRequired)
            {
                owner.BeginInvoke(new Action(() => EnableOwnerControls(enable)));
                return;
            }

            foreach(Control control in owner.Controls)
            {
                if (control is not Form)
                    control.Enabled = enable;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                animationTimer.Dispose();
            base.Dispose(disposing);
        }

        private static System.Drawing.Drawing2D.GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
        {
            var diameter = radius * 2;
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
