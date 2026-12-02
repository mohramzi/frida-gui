using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FridaGui.Components
{
    public enum BootstrapVariant
    {
        Primary,
        Secondary,
        Success,
        Danger,
        Warning,
        Info,
        Light,
        Dark,
        Link,
        Custom
    }

    public class BootstrapButton : Control, IButtonControl
    {
        private readonly System.Windows.Forms.Timer _animTimer;

        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private bool _isOutline = false;
        private bool _isPill = false;
        private int _borderRadius = 6;
        private int _borderSize = 1;
        private bool _showFocusRing = true;
        private int _focusRingSize = 3;
        private Image? _image;
        private DialogResult _dialogResult = DialogResult.None;
        private bool _isDefault;

        private Color _customBackColor = Color.FromArgb(13, 110, 253);
        private Color _customHoverColor = Color.FromArgb(11, 94, 215);
        private Color _customPressedColor = Color.FromArgb(10, 88, 202);
        private Color _customForeColor = Color.White;
        private Color _customBorderColor = Color.FromArgb(13, 110, 253);

        private bool _isHovered;
        private bool _isPressed;
        private float _hoverProgress;
        private float _pressProgress;

        public BootstrapButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable |
                ControlStyles.StandardClick |
                ControlStyles.SupportsTransparentBackColor,
                true);
            SetStyle(ControlStyles.StandardDoubleClick, false);

            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            Size = new Size(124, 42);

            _animTimer = new System.Windows.Forms.Timer
            {
                Interval = 15
            };
            _animTimer.Tick += AnimTimer_Tick;
        }

        protected override Cursor DefaultCursor => Cursors.Hand;
        protected override Size DefaultSize => new Size(124, 42);

        #region Properties

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant
        {
            get => _variant;
            set
            {
                if (_variant == value) return;
                _variant = value;
                Invalidate();
            }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool IsOutline
        {
            get => _isOutline;
            set
            {
                if (_isOutline == value) return;
                _isOutline = value;
                Invalidate();
            }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool IsPill
        {
            get => _isPill;
            set
            {
                if (_isPill == value) return;
                _isPill = value;
                Invalidate();
            }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(6)]
        public int BorderRadius
        {
            get => _borderRadius;
            set
            {
                int clamped = Math.Max(0, value);
                if (_borderRadius == clamped) return;
                _borderRadius = clamped;
                Invalidate();
            }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(1)]
        public int BorderSize
        {
            get => _borderSize;
            set
            {
                int clamped = Math.Clamp(value, 0, 5);
                if (_borderSize == clamped) return;
                _borderSize = clamped;
                Invalidate();
            }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowFocusRing
        {
            get => _showFocusRing;
            set
            {
                if (_showFocusRing == value) return;
                _showFocusRing = value;
                Invalidate();
            }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(3)]
        public int FocusRingSize
        {
            get => _focusRingSize;
            set
            {
                int clamped = Math.Clamp(value, 1, 6);
                if (_focusRingSize == clamped) return;
                _focusRingSize = clamped;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(null)]
        public Image? Image
        {
            get => _image;
            set
            {
                if (ReferenceEquals(_image, value)) return;
                _image = value;
                Invalidate();
            }
        }

        [Category("Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(DialogResult.None)]
        public DialogResult DialogResult
        {
            get => _dialogResult;
            set => _dialogResult = value;
        }

        [Category("Bootstrap Custom")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "13, 110, 253")]
        public Color CustomBackColor
        {
            get => _customBackColor;
            set { _customBackColor = value; Invalidate(); }
        }

        [Category("Bootstrap Custom")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "11, 94, 215")]
        public Color CustomHoverColor
        {
            get => _customHoverColor;
            set { _customHoverColor = value; Invalidate(); }
        }

        [Category("Bootstrap Custom")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "10, 88, 202")]
        public Color CustomPressedColor
        {
            get => _customPressedColor;
            set { _customPressedColor = value; Invalidate(); }
        }

        [Category("Bootstrap Custom")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "White")]
        public Color CustomForeColor
        {
            get => _customForeColor;
            set { _customForeColor = value; Invalidate(); }
        }

        [Category("Bootstrap Custom")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "13, 110, 253")]
        public Color CustomBorderColor
        {
            get => _customBorderColor;
            set { _customBorderColor = value; Invalidate(); }
        }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "Transparent")]
        public override Color BackColor
        {
            get => base.BackColor;
            set => base.BackColor = value;
        }

        #endregion

        #region IButtonControl

        public void NotifyDefault(bool value)
        {
            if (_isDefault == value) return;
            _isDefault = value;
            Invalidate();
        }

        public void PerformClick()
        {
            if (CanSelect)
            {
                OnClick(EventArgs.Empty);
            }
        }

        #endregion

        #region Palette & Animation

        private readonly record struct VariantPalette(
            Color NormalBg,
            Color HoverBg,
            Color PressedBg,
            Color Border,
            Color Text,
            Color OutlineTextHover,
            Color FocusRing);

        private VariantPalette GetPalette() => _variant switch
        {
            BootstrapVariant.Primary => new(
                Color.FromArgb(13, 110, 253),
                Color.FromArgb(11, 94, 215),
                Color.FromArgb(10, 88, 202),
                Color.FromArgb(13, 110, 253),
                Color.White,
                Color.White,
                Color.FromArgb(128, 49, 132, 253)),

            BootstrapVariant.Secondary => new(
                Color.FromArgb(108, 117, 125),
                Color.FromArgb(92, 99, 106),
                Color.FromArgb(86, 94, 100),
                Color.FromArgb(108, 117, 125),
                Color.White,
                Color.White,
                Color.FromArgb(128, 130, 138, 145)),

            BootstrapVariant.Success => new(
                Color.FromArgb(25, 135, 84),
                Color.FromArgb(21, 115, 71),
                Color.FromArgb(20, 108, 67),
                Color.FromArgb(25, 135, 84),
                Color.White,
                Color.White,
                Color.FromArgb(128, 60, 153, 110)),

            BootstrapVariant.Danger => new(
                Color.FromArgb(220, 53, 69),
                Color.FromArgb(187, 45, 59),
                Color.FromArgb(176, 42, 55),
                Color.FromArgb(220, 53, 69),
                Color.White,
                Color.White,
                Color.FromArgb(128, 225, 83, 97)),

            BootstrapVariant.Warning => new(
                Color.FromArgb(255, 193, 7),
                Color.FromArgb(255, 202, 44),
                Color.FromArgb(255, 205, 57),
                Color.FromArgb(255, 193, 7),
                Color.Black,
                Color.Black,
                Color.FromArgb(128, 217, 164, 6)),

            BootstrapVariant.Info => new(
                Color.FromArgb(13, 202, 240),
                Color.FromArgb(49, 210, 242),
                Color.FromArgb(61, 213, 243),
                Color.FromArgb(13, 202, 240),
                Color.Black,
                Color.Black,
                Color.FromArgb(128, 11, 172, 204)),

            BootstrapVariant.Light => new(
                Color.FromArgb(248, 249, 250),
                Color.FromArgb(211, 212, 213),
                Color.FromArgb(198, 199, 200),
                Color.FromArgb(222, 226, 230),
                Color.Black,
                Color.Black,
                Color.FromArgb(128, 211, 212, 213)),

            BootstrapVariant.Dark => new(
                Color.FromArgb(33, 37, 41),
                Color.FromArgb(66, 70, 73),
                Color.FromArgb(77, 81, 84),
                Color.FromArgb(33, 37, 41),
                Color.White,
                Color.White,
                Color.FromArgb(128, 66, 70, 73)),

            BootstrapVariant.Link => new(
                Color.Transparent,
                Color.Transparent,
                Color.Transparent,
                Color.Transparent,
                Color.FromArgb(13, 110, 253),
                Color.FromArgb(10, 88, 202),
                Color.FromArgb(128, 49, 132, 253)),

            BootstrapVariant.Custom => new(
                _customBackColor,
                _customHoverColor,
                _customPressedColor,
                _customBorderColor,
                _customForeColor,
                _customForeColor,
                Color.FromArgb(128, _customBorderColor)),

            _ => throw new ArgumentOutOfRangeException()
        };

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            float targetHover = _isHovered && Enabled ? 1f : 0f;
            float targetPress = _isPressed && Enabled ? 1f : 0f;

            _hoverProgress += (targetHover - _hoverProgress) * 0.35f;
            _pressProgress += (targetPress - _pressProgress) * 0.45f;

            if (Math.Abs(targetHover - _hoverProgress) < 0.02f &&
                Math.Abs(targetPress - _pressProgress) < 0.02f)
            {
                _hoverProgress = targetHover;
                _pressProgress = targetPress;
                _animTimer.Stop();
            }

            Invalidate();
        }

        private void StartAnimation()
        {
            if (DesignMode)
            {
                _hoverProgress = _isHovered && Enabled ? 1f : 0f;
                _pressProgress = _isPressed && Enabled ? 1f : 0f;
                Invalidate();
                return;
            }

            if (!_animTimer.Enabled)
            {
                _animTimer.Start();
            }
        }

        #endregion

        #region Input & State Events

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            StartAnimation();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            StartAnimation();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                Focus();
                _isPressed = true;
                StartAnimation();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            if (_isPressed)
            {
                _isPressed = false;
                StartAnimation();
            }
        }

        protected override void OnKeyDown(KeyEventArgs kevent)
        {
            base.OnKeyDown(kevent);
            if (kevent.KeyCode == Keys.Space)
            {
                _isPressed = true;
                StartAnimation();
            }
            else if (kevent.KeyCode == Keys.Enter)
            {
                PerformClick();
            }
        }

        protected override void OnKeyUp(KeyEventArgs kevent)
        {
            base.OnKeyUp(kevent);
            if (kevent.KeyCode == Keys.Space && _isPressed)
            {
                _isPressed = false;
                StartAnimation();
                PerformClick();
            }
        }

        protected override void OnClick(EventArgs e)
        {
            if (_dialogResult != DialogResult.None && FindForm() is Form form)
            {
                form.DialogResult = _dialogResult;
            }
            base.OnClick(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            _isPressed = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (!Enabled)
            {
                _isHovered = false;
                _isPressed = false;
            }
            StartAnimation();
        }

        #endregion

        #region Painting

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (Parent == null && BackColor == Color.Transparent)
            {
                pevent.Graphics.Clear(SystemColors.Control);
                return;
            }
            base.OnPaintBackground(pevent);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            if (Width <= 0 || Height <= 0)
                return;

            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            VariantPalette p = GetPalette();
            float inset = _showFocusRing ? _focusRingSize : 0.5f;

            RectangleF bodyRect = new RectangleF(
                inset,
                inset,
                Math.Max(1f, Width - (inset * 2f)),
                Math.Max(1f, Height - (inset * 2f)));

            float radius = _isPill
                ? Math.Min(bodyRect.Width, bodyRect.Height) / 2f
                : Math.Min(_borderRadius, Math.Min(bodyRect.Width, bodyRect.Height) / 2f);

            Color fillColor;
            Color borderColor;
            Color textColor;

            if (_variant == BootstrapVariant.Link)
            {
                fillColor = Color.Transparent;
                borderColor = Color.Transparent;
                textColor = LerpColor(p.Text, p.OutlineTextHover, Math.Max(_hoverProgress, _pressProgress));
            }
            else if (_isOutline)
            {
                float fillAmount = Math.Max(_hoverProgress, _pressProgress);
                Color activeBg = LerpColor(p.NormalBg, p.PressedBg, _pressProgress);
                fillColor = fillAmount <= 0.01f
                    ? Color.Transparent
                    : Color.FromArgb((int)(fillAmount * 255), activeBg);

                borderColor = p.Border;
                Color baseOutlineText = _variant == BootstrapVariant.Light ? Color.FromArgb(108, 117, 125) : p.NormalBg;
                textColor = LerpColor(baseOutlineText, p.OutlineTextHover, fillAmount);
            }
            else
            {
                fillColor = LerpColor(p.NormalBg, p.HoverBg, _hoverProgress);
                fillColor = LerpColor(fillColor, p.PressedBg, _pressProgress);
                borderColor = LerpColor(p.Border, fillColor, Math.Max(_hoverProgress, _pressProgress));
                textColor = p.Text;
            }

            if (!Enabled)
            {
                Color disabledBackdrop = Parent?.BackColor ?? Color.White;
                if (fillColor.A > 0) fillColor = LerpColor(disabledBackdrop, fillColor, 0.65f);
                if (borderColor.A > 0) borderColor = LerpColor(disabledBackdrop, borderColor, 0.65f);
                textColor = LerpColor(disabledBackdrop, textColor, 0.65f);
            }

            if (_showFocusRing && (Focused || _isDefault) && Enabled)
            {
                RectangleF ringRect = new RectangleF(
                    0.5f,
                    0.5f,
                    Math.Max(1f, Width - 1f),
                    Math.Max(1f, Height - 1f));
                float ringRadius = _isPill
                    ? Math.Min(ringRect.Width, ringRect.Height) / 2f
                    : Math.Min(radius + _focusRingSize, Math.Min(ringRect.Width, ringRect.Height) / 2f);

                using GraphicsPath ringPath = CreateRoundedRectPath(ringRect, ringRadius);
                using var ringBrush = new SolidBrush(p.FocusRing);
                g.FillPath(ringBrush, ringPath);
            }

            using GraphicsPath bodyPath = CreateRoundedRectPath(bodyRect, radius);
            if (fillColor.A > 0)
            {
                using var fillBrush = new SolidBrush(fillColor);
                g.FillPath(fillBrush, bodyPath);
            }

            if (_borderSize > 0 && borderColor.A > 0)
            {
                using var borderPen = new Pen(borderColor, _borderSize)
                {
                    Alignment = PenAlignment.Inset
                };
                g.DrawPath(borderPen, bodyPath);
            }

            DrawContent(g, Rectangle.Round(bodyRect), textColor);
        }

        private void DrawContent(Graphics g, Rectangle bounds, Color textColor)
        {
            Font drawFont = Font;
            bool disposeFont = false;

            if (_variant == BootstrapVariant.Link && (_isHovered || _isPressed) && Enabled)
            {
                drawFont = new Font(Font, Font.Style | FontStyle.Underline);
                disposeFont = true;
            }

            try
            {
                if (_image == null)
                {
                    TextRenderer.DrawText(
                        g,
                        Text,
                        drawFont,
                        bounds,
                        textColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                    return;
                }

                int gap = string.IsNullOrEmpty(Text) ? 0 : 6;
                Size textSize = string.IsNullOrEmpty(Text)
                    ? Size.Empty
                    : TextRenderer.MeasureText(Text, drawFont, bounds.Size, TextFormatFlags.SingleLine);

                int totalWidth = _image.Width + gap + textSize.Width;
                int startX = bounds.X + Math.Max(4, (bounds.Width - totalWidth) / 2);
                int imgY = bounds.Y + (bounds.Height - _image.Height) / 2;

                g.DrawImage(_image, new Rectangle(startX, imgY, _image.Width, _image.Height));

                if (!string.IsNullOrEmpty(Text))
                {
                    Rectangle textRect = new Rectangle(
                        startX + _image.Width + gap,
                        bounds.Y,
                        Math.Max(0, bounds.Right - (startX + _image.Width + gap) - 4),
                        bounds.Height);

                    TextRenderer.DrawText(
                        g,
                        Text,
                        drawFont,
                        textRect,
                        textColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                }
            }
            finally
            {
                if (disposeFont)
                {
                    drawFont.Dispose();
                }
            }
        }

        private static Color LerpColor(Color from, Color to, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            int a = (int)Math.Round(from.A + (to.A - from.A) * t);
            int r = (int)Math.Round(from.R + (to.R - from.R) * t);
            int g = (int)Math.Round(from.G + (to.G - from.G) * t);
            int b = (int)Math.Round(from.B + (to.B - from.B) * t);
            return Color.FromArgb(a, r, g, b);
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
