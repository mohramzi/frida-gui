using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FridaGui.Components
{
    public class TabSlide : TabControl
    {
        private const int WM_NCHITTEST = 0x0084;
        private const int HTCLIENT = 1;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONDBLCLK = 0x0203;
        private const int TCM_SETITEMA = 0x1306;
        private const int TCM_HITTEST = 0x130D;
        private const int TCM_SETITEMW = 0x133D;

        private static readonly Font DefaultTabFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);

        private readonly System.Windows.Forms.Timer _animTimer;

        private Font _tabFont = DefaultTabFont;
        private Color _backColor = Color.White;
        private Color _activeTabColor = Color.FromArgb(107, 91, 226);
        private Color _inactiveTabColor = Color.FromArgb(24, 24, 27);
        private Color _hoverTabColor = Color.FromArgb(107, 91, 226);
        private Color _dividerColor = Color.FromArgb(229, 231, 235);

        private int _headerHeight = 56;
        private int _tabHorizontalPadding = 18;
        private int _tabSpacing = 8;
        private int _indicatorHeight = 4;
        private int _dividerThickness = 1;
        private bool _centerTabs = true;
        private bool _fullWidthDivider = false;
        private float _animationSpeed = 0.25f;

        private int _hoveredIndex = -1;
        private float _currentX;
        private float _currentWidth;
        private float _targetX;
        private float _targetWidth;
        private bool _indicatorInitialized;

        public TabSlide()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            Appearance = TabAppearance.Normal;
            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(1, 1);
            Multiline = false;

            Size = new Size(560, 320);

            _animTimer = new System.Windows.Forms.Timer
            {
                Interval = 15
            };
            _animTimer.Tick += AnimTimer_Tick;
        }

        public override Rectangle DisplayRectangle
        {
            get
            {
                int headerH = GetEffectiveHeaderHeight();
                return new Rectangle(0, headerH, Math.Max(0, Width), Math.Max(0, Height - headerH));
            }
        }

        #region Properties

        [Browsable(true)]
        [Category("TabSlide Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "White")]
        public override Color BackColor
        {
            get => _backColor;
            set
            {
                if (_backColor == value) return;
                _backColor = value;
                foreach (TabPage page in TabPages)
                {
                    page.UseVisualStyleBackColor = false;
                    page.BackColor = value;
                }
                Invalidate();
                OnBackColorChanged(EventArgs.Empty);
            }
        }

        [Category("TabSlide Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Font TabFont
        {
            get => _tabFont;
            set
            {
                if (value == null || _tabFont.Equals(value)) return;
                _tabFont = value;
                SyncTabPageBounds();
                UpdateIndicatorTarget(animate: false);
                InvalidateHeader();
            }
        }

        private bool ShouldSerializeTabFont() => !_tabFont.Equals(DefaultTabFont);
        private void ResetTabFont() => TabFont = DefaultTabFont;

        [Category("TabSlide Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "107, 91, 226")]
        public Color ActiveTabColor
        {
            get => _activeTabColor;
            set
            {
                if (_activeTabColor == value) return;
                _activeTabColor = value;
                InvalidateHeader();
            }
        }

        [Category("TabSlide Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "24, 24, 27")]
        public Color InactiveTabColor
        {
            get => _inactiveTabColor;
            set
            {
                if (_inactiveTabColor == value) return;
                _inactiveTabColor = value;
                InvalidateHeader();
            }
        }

        [Category("TabSlide Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "107, 91, 226")]
        public Color HoverTabColor
        {
            get => _hoverTabColor;
            set
            {
                if (_hoverTabColor == value) return;
                _hoverTabColor = value;
                InvalidateHeader();
            }
        }

        [Category("TabSlide Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "229, 231, 235")]
        public Color DividerColor
        {
            get => _dividerColor;
            set
            {
                if (_dividerColor == value) return;
                _dividerColor = value;
                InvalidateHeader();
            }
        }

        [Category("TabSlide Layout")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(56)]
        public int HeaderHeight
        {
            get => _headerHeight;
            set
            {
                int clamped = Math.Max(32, value);
                if (_headerHeight == clamped) return;
                _headerHeight = clamped;
                SyncTabPageBounds();
                PerformLayout();
                Invalidate();
            }
        }

        [Category("TabSlide Layout")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(18)]
        public int TabHorizontalPadding
        {
            get => _tabHorizontalPadding;
            set
            {
                int clamped = Math.Max(4, value);
                if (_tabHorizontalPadding == clamped) return;
                _tabHorizontalPadding = clamped;
                UpdateIndicatorTarget(animate: false);
                InvalidateHeader();
            }
        }

        [Category("TabSlide Layout")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(8)]
        public int TabSpacing
        {
            get => _tabSpacing;
            set
            {
                int clamped = Math.Max(0, value);
                if (_tabSpacing == clamped) return;
                _tabSpacing = clamped;
                UpdateIndicatorTarget(animate: false);
                InvalidateHeader();
            }
        }

        [Category("TabSlide Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(4)]
        public int IndicatorHeight
        {
            get => _indicatorHeight;
            set
            {
                int clamped = Math.Clamp(value, 2, 10);
                if (_indicatorHeight == clamped) return;
                _indicatorHeight = clamped;
                SyncTabPageBounds();
                InvalidateHeader();
            }
        }

        [Category("TabSlide Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(1)]
        public int DividerThickness
        {
            get => _dividerThickness;
            set
            {
                int clamped = Math.Clamp(value, 0, 5);
                if (_dividerThickness == clamped) return;
                _dividerThickness = clamped;
                InvalidateHeader();
            }
        }

        [Category("TabSlide Layout")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool CenterTabs
        {
            get => _centerTabs;
            set
            {
                if (_centerTabs == value) return;
                _centerTabs = value;
                UpdateIndicatorTarget(animate: false);
                InvalidateHeader();
            }
        }

        [Category("TabSlide Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool FullWidthDivider
        {
            get => _fullWidthDivider;
            set
            {
                if (_fullWidthDivider == value) return;
                _fullWidthDivider = value;
                InvalidateHeader();
            }
        }

        [Category("TabSlide Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(0.25f)]
        public float AnimationSpeed
        {
            get => _animationSpeed;
            set => _animationSpeed = Math.Clamp(value, 0.05f, 1.0f);
        }

        #endregion

        #region Win32 Overrides

        [StructLayout(LayoutKind.Sequential)]
        private struct TCHITTESTINFO
        {
            public Point pt;
            public int flags;
        }

        private static Point GetPointFromLParam(IntPtr lParam)
        {
            long v = lParam.ToInt64();
            int x = unchecked((short)(v & 0xFFFF));
            int y = unchecked((short)((v >> 16) & 0xFFFF));
            return new Point(x, y);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == TCM_HITTEST && m.LParam != IntPtr.Zero)
            {
                var hitInfo = Marshal.PtrToStructure<TCHITTESTINFO>(m.LParam);
                int index = HitTestTab(hitInfo.pt);
                hitInfo.flags = index >= 0 ? 6 : 1; // TCHT_ONITEM : TCHT_NOWHERE
                Marshal.StructureToPtr(hitInfo, m.LParam, true);
                m.Result = (IntPtr)index;
                return;
            }

            if (!DesignMode && m.Msg == WM_NCHITTEST)
            {
                Point clientPt = PointToClient(GetPointFromLParam(m.LParam));
                if (clientPt.X >= 0 && clientPt.X < Width && clientPt.Y >= 0 && clientPt.Y < GetEffectiveHeaderHeight())
                {
                    m.Result = (IntPtr)HTCLIENT;
                    return;
                }
            }

            if (!DesignMode && (m.Msg == WM_LBUTTONDOWN || m.Msg == WM_LBUTTONDBLCLK))
            {
                Point pt = GetPointFromLParam(m.LParam);
                if (pt.Y >= 0 && pt.Y < GetEffectiveHeaderHeight())
                {
                    int hitIndex = HitTestTab(pt);
                    if (hitIndex >= 0 && hitIndex != SelectedIndex)
                    {
                        SelectedIndex = hitIndex;
                    }

                    if (m.Msg == WM_LBUTTONDBLCLK)
                    {
                        OnMouseDoubleClick(new MouseEventArgs(MouseButtons.Left, 2, pt.X, pt.Y, 0));
                    }
                    else
                    {
                        OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, pt.X, pt.Y, 0));
                    }

                    m.Result = IntPtr.Zero;
                    return;
                }
            }

            base.WndProc(ref m);

            if (m.Msg == TCM_SETITEMW || m.Msg == TCM_SETITEMA)
            {
                InvalidateHeader();
            }
        }

        #endregion

        #region Events & Animation

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            NormalizeTabPages();
            SyncTabPageBounds();
            UpdateIndicatorTarget(animate: false);
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (e.Control is TabPage page)
            {
                page.UseVisualStyleBackColor = false;
                page.BackColor = _backColor;
            }
            SyncTabPageBounds();
            UpdateIndicatorTarget(animate: false);
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);
            UpdateIndicatorTarget(animate: false);
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            NormalizeTabPages();
            SyncTabPageBounds();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            SyncTabPageBounds();
            UpdateIndicatorTarget(animate: false);
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            NormalizeTabPages();
            SyncTabPageBounds();
            UpdateIndicatorTarget(animate: !DesignMode && Visible && IsHandleCreated);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (DesignMode && e.Button == MouseButtons.Left)
            {
                int hitIndex = HitTestTab(e.Location);
                if (hitIndex >= 0 && hitIndex != SelectedIndex)
                {
                    SelectedIndex = hitIndex;
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hitIndex = HitTestTab(e.Location);
            if (hitIndex != _hoveredIndex)
            {
                _hoveredIndex = hitIndex;
                Cursor = _hoveredIndex >= 0 ? Cursors.Hand : Cursors.Default;
                InvalidateHeader();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredIndex != -1)
            {
                _hoveredIndex = -1;
                Cursor = Cursors.Default;
                InvalidateHeader();
            }
        }

        private void NormalizeTabPages()
        {
            foreach (TabPage page in TabPages)
            {
                if (page.UseVisualStyleBackColor)
                {
                    page.UseVisualStyleBackColor = false;
                    page.BackColor = _backColor;
                }
            }
        }

        private void SyncTabPageBounds()
        {
            if (!IsHandleCreated) return;
            Rectangle area = DisplayRectangle;
            foreach (TabPage page in TabPages)
            {
                if (page.Bounds != area)
                {
                    page.Bounds = area;
                }
            }
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            _currentX += (_targetX - _currentX) * _animationSpeed;
            _currentWidth += (_targetWidth - _currentWidth) * _animationSpeed;

            if (Math.Abs(_targetX - _currentX) < 0.5f && Math.Abs(_targetWidth - _currentWidth) < 0.5f)
            {
                _currentX = _targetX;
                _currentWidth = _targetWidth;
                _animTimer.Stop();
            }

            InvalidateHeader();
        }

        private void UpdateIndicatorTarget(bool animate)
        {
            RectangleF[] rects = CalculateTabRects();
            if (SelectedIndex < 0 || SelectedIndex >= rects.Length)
            {
                _indicatorInitialized = false;
                InvalidateHeader();
                return;
            }

            _targetX = rects[SelectedIndex].X;
            _targetWidth = rects[SelectedIndex].Width;

            if (!_indicatorInitialized || !animate)
            {
                _currentX = _targetX;
                _currentWidth = _targetWidth;
                _indicatorInitialized = true;
                _animTimer.Stop();
                InvalidateHeader();
            }
            else if (!_animTimer.Enabled)
            {
                _animTimer.Start();
            }
        }

        #endregion

        #region Layout & Painting

        private int GetEffectiveHeaderHeight()
        {
            int minRequired = _tabFont.Height + _indicatorHeight + 16;
            return Math.Max(_headerHeight, minRequired);
        }

        private RectangleF[] CalculateTabRects()
        {
            if (TabCount == 0)
                return Array.Empty<RectangleF>();

            int headerH = GetEffectiveHeaderHeight();
            var widths = new float[TabCount];
            float totalWidth = 0f;

            for (int i = 0; i < TabCount; i++)
            {
                string text = string.IsNullOrEmpty(TabPages[i].Text) ? $"Tab {i + 1}" : TabPages[i].Text;
                Size textSize = TextRenderer.MeasureText(
                    text,
                    _tabFont,
                    new Size(int.MaxValue, headerH),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

                widths[i] = textSize.Width + (_tabHorizontalPadding * 2);
                totalWidth += widths[i];
                if (i > 0) totalWidth += _tabSpacing;
            }

            float x = _centerTabs ? Math.Max(8f, (Width - totalWidth) / 2f) : 12f;
            float tabHeight = Math.Max(20f, headerH - _indicatorHeight - 6f);

            var rects = new RectangleF[TabCount];
            for (int i = 0; i < TabCount; i++)
            {
                rects[i] = new RectangleF(x, 4f, widths[i], tabHeight);
                x += widths[i] + _tabSpacing;
            }

            return rects;
        }

        private int HitTestTab(Point point)
        {
            int headerH = GetEffectiveHeaderHeight();
            if (point.Y < 0 || point.Y > headerH)
                return -1;

            RectangleF[] rects = CalculateTabRects();
            for (int i = 0; i < rects.Length; i++)
            {
                if (point.X >= rects[i].Left && point.X <= rects[i].Right)
                    return i;
            }
            return -1;
        }

        private void InvalidateHeader()
        {
            if (IsHandleCreated && Width > 0)
            {
                Invalidate(new Rectangle(0, 0, Width, GetEffectiveHeaderHeight()));
            }
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (_backColor.A < 255)
            {
                base.OnPaintBackground(pevent);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_backColor.A == 255)
            {
                g.Clear(_backColor);
            }

            int headerH = GetEffectiveHeaderHeight();
            RectangleF[] rects = CalculateTabRects();
            if (rects.Length == 0)
            {
                if (DesignMode)
                {
                    TextRenderer.DrawText(
                        g,
                        "TabSlide (Tambahkan TabPage melalui Properties -> TabPages)",
                        _tabFont,
                        new Rectangle(0, 0, Width, headerH),
                        Color.Gray,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                }
                return;
            }

            if (!_animTimer.Enabled && SelectedIndex >= 0 && SelectedIndex < rects.Length)
            {
                _currentX = _targetX = rects[SelectedIndex].X;
                _currentWidth = _targetWidth = rects[SelectedIndex].Width;
                _indicatorInitialized = true;
            }

            float indicatorY = headerH - _indicatorHeight - 4f;
            float dividerY = indicatorY + (_indicatorHeight / 2f);

            // Gambar garis pemisah tipis
            if (_dividerThickness > 0)
            {
                float lineStartX = _fullWidthDivider ? 0f : rects[0].Left;
                float lineEndX = _fullWidthDivider ? Width : rects[^1].Right;

                using var dividerPen = new Pen(_dividerColor, _dividerThickness);
                g.DrawLine(dividerPen, lineStartX, dividerY, lineEndX, dividerY);
            }

            // Gambar teks tab
            for (int i = 0; i < TabCount; i++)
            {
                string text = string.IsNullOrEmpty(TabPages[i].Text) ? $"Tab {i + 1}" : TabPages[i].Text;
                Color textColor = i == SelectedIndex
                    ? _activeTabColor
                    : (i == _hoveredIndex ? _hoverTabColor : _inactiveTabColor);

                Rectangle textBounds = Rectangle.Round(rects[i]);
                TextRenderer.DrawText(
                    g,
                    text,
                    _tabFont,
                    textBounds,
                    textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }

            // Gambar indikator geser (rounded pill)
            if (SelectedIndex >= 0 && SelectedIndex < rects.Length && _currentWidth > 0)
            {
                var indicatorRect = new RectangleF(_currentX, indicatorY, _currentWidth, _indicatorHeight);
                using GraphicsPath path = CreateRoundedRectPath(indicatorRect, _indicatorHeight / 2f);
                using var indicatorBrush = new SolidBrush(_activeTabColor);
                g.FillPath(indicatorBrush, path);
            }
        }

        private static GraphicsPath CreateRoundedRectPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f);
            if (r <= 0f)
            {
                path.AddRectangle(rect);
                return path;
            }

            float d = r * 2f;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer.Stop();
                _animTimer.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion
    }

}
