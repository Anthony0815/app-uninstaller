using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace AppUninstaller
{
    // ---------- 外观主题（GitHub Dark / Primer 配色） ----------

    internal static class Theme
    {
        // Primer functional/color/dark tokens
        public static readonly Color Bg = Color.FromArgb(13, 17, 23);           // #0D1117 canvas.default
        public static readonly Color BgInset = Color.FromArgb(1, 4, 9);         // #010409 canvas.inset
        public static readonly Color Panel = Color.FromArgb(22, 27, 34);        // #161B22 canvas.subtle
        public static readonly Color PanelHover = Color.FromArgb(33, 38, 45);   // #21262D canvas.overlay
        public static readonly Color RowHover = Color.FromArgb(22, 27, 34);
        public static readonly Color RowAlt = Color.FromArgb(15, 20, 27);
        public static readonly Color Border = Color.FromArgb(48, 54, 61);       // #30363D border.default
        public static readonly Color BorderMuted = Color.FromArgb(33, 38, 45);  // #21262D border.muted
        public static readonly Color Text = Color.FromArgb(230, 237, 243);      // #E6EDF3 fg.default
        public static readonly Color TextMuted = Color.FromArgb(139, 148, 158); // #8B949E fg.muted
        public static readonly Color TextFaint = Color.FromArgb(110, 118, 129); // #6E7681 fg.subtle
        public static readonly Color Accent = Color.FromArgb(47, 129, 247);     // #2F81F7 accent.fg
        public static readonly Color AccentHover = Color.FromArgb(88, 166, 255); // #58A6FF
        public static readonly Color AccentPressed = Color.FromArgb(31, 111, 235); // #1F6FEB accent.emphasis
        public static readonly Color Green = Color.FromArgb(63, 185, 80);       // #3FB950 success.fg
        public static readonly Color GreenDim = Color.FromArgb(35, 134, 54);    // #238636 success.emphasis
        public static readonly Color Danger = Color.FromArgb(218, 54, 51);      // #DA3633 danger.emphasis
        public static readonly Color DangerHover = Color.FromArgb(248, 81, 73); // #F85149 danger.fg
        public static readonly Color DangerPressed = Color.FromArgb(182, 35, 36);
        public static readonly Color Warning = Color.FromArgb(210, 153, 34);    // #D29922 attention.fg
        public static readonly Color Selection = Color.FromArgb(21, 44, 72);
        public static readonly Color SelectionText = Color.FromArgb(230, 237, 243);
        public static readonly Color DisabledBack = Color.FromArgb(28, 33, 40);
        public static readonly Color DisabledText = Color.FromArgb(110, 118, 129);

        // 科技感点缀色
        public static readonly Color Cyan = Color.FromArgb(86, 212, 221);        // #56D4DD
        public static readonly Color CyanDim = Color.FromArgb(38, 166, 154);     // #26A69A
        public static readonly Color CardHeader = Color.FromArgb(18, 23, 31);    // 卡片标题条
        public static readonly Color TabActive = Color.FromArgb(20, 40, 66);     // 激活页签底色
        public static readonly Color PillBg = Color.FromArgb(28, 33, 40);        // 徽章 / chip 底色
        public static readonly Color GridDot = Color.FromArgb(26, 33, 43);       // 背景点阵
        public static readonly Color HeaderText = Color.FromArgb(176, 186, 196); // 表头文字

        private static readonly float ScaleFactor = ComputeScale();

        public static float Scale
        {
            get { return ScaleFactor; }
        }

        // 把 96 DPI 下的像素尺寸换算为当前系统 DPI 的物理像素
        public static int S(int px)
        {
            return (int)Math.Round(px * ScaleFactor);
        }

        public static float SF(float px)
        {
            return px * ScaleFactor;
        }

        private static float ComputeScale()
        {
            try
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                {
                    float s = g.DpiX / 96F;
                    if (s < 1F)
                    {
                        s = 1F;
                    }
                    if (s > 4F)
                    {
                        s = 4F;
                    }
                    return s;
                }
            }
            catch (Exception)
            {
                return 1F;
            }
        }

        public static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = Math.Max(1, radius * 2);
            if (d > r.Height)
            {
                d = r.Height;
            }
            if (d > r.Width)
            {
                d = r.Width;
            }
            if (d <= 2)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static readonly FontFamily MonoFamily = ResolveMono();
        private static readonly FontFamily UiFamily = SafeFamily("Microsoft YaHei UI");

        public static Font Mono(float size)
        {
            return new Font(MonoFamily, size);
        }

        public static Font MonoBold(float size)
        {
            return new Font(MonoFamily, size, FontStyle.Bold);
        }

        public static Font Ui(float size)
        {
            return new Font(UiFamily, size);
        }

        public static Font UiBold(float size)
        {
            return new Font(UiFamily, size, FontStyle.Bold);
        }

        public static void UseDarkScrollbar(IntPtr hwnd)
        {
            try
            {
                AllowDarkModeForWindow(hwnd, true);
                SetWindowTheme(hwnd, "DarkMode_Explorer", null);
            }
            catch (Exception)
            {
            }
        }

        public static void EnableDarkAppMode()
        {
            try
            {
                int mode = SetPreferredAppMode(2); // ForceDark（Win11 暗色 Explorer 主题）
                if (mode >= 0)
                {
                    FlushMenuThemes();
                }
            }
            catch (Exception)
            {
            }
        }

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);

        [DllImport("uxtheme.dll", EntryPoint = "#133")]
        private static extern bool AllowDarkModeForWindow(IntPtr hwnd, bool allow);

        [DllImport("uxtheme.dll", EntryPoint = "#135")]
        private static extern int SetPreferredAppMode(int mode);

        [DllImport("uxtheme.dll", EntryPoint = "#136")]
        private static extern void FlushMenuThemes();

        // 优先使用 GitHub 开源等宽字体 Cascadia Code / Mono，其次 JetBrains Mono，最后系统自带 Consolas
        private static FontFamily ResolveMono()
        {
            string[] candidates = new string[] { "Cascadia Mono", "Cascadia Code", "JetBrains Mono", "Consolas" };
            foreach (string name in candidates)
            {
                try
                {
                    return new FontFamily(name);
                }
                catch (Exception)
                {
                }
            }
            return SafeFamily("Consolas");
        }

        private static FontFamily SafeFamily(string name)
        {
            try
            {
                return new FontFamily(name);
            }
            catch (Exception)
            {
                return SystemFonts.MessageBoxFont.FontFamily;
            }
        }
    }

    // ---------- Windows 原生能力（暗色标题栏 / 图标释放） ----------

    internal static class Native
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindow(IntPtr hwnd, int cmd);

        public static IntPtr GetWindowHandle(IntPtr hwnd, int cmd)
        {
            try
            {
                return GetWindow(hwnd, cmd);
            }
            catch (Exception)
            {
                return IntPtr.Zero;
            }
        }

        // 声明 DPI 感知，避免 Windows 在 125% / 150% 缩放下位图拉伸导致文字发糊
        public static void EnableDpiAwareness()
        {
            try
            {
                SetProcessDPIAware();
            }
            catch (Exception)
            {
            }
        }

        public static void UseDarkTitleBar(IntPtr hwnd)
        {
            try
            {
                int on = 1;
                DwmSetWindowAttribute(hwnd, 20, ref on, 4); // DWMWA_USE_IMMERSIVE_DARK_MODE (Win10 2004+)
                DwmSetWindowAttribute(hwnd, 19, ref on, 4); // 旧版属性号 (Win10 1809)
                int caption = 0x00221B16;                   // #161B22 -> COLORREF (Win11)
                DwmSetWindowAttribute(hwnd, 35, ref caption, 4);
                int text = 0x00F3EDE6;                      // #E6EDF3 -> COLORREF (Win11)
                DwmSetWindowAttribute(hwnd, 36, ref text, 4);
            }
            catch (Exception)
            {
            }
        }

        public static void DestroyIconHandle(IntPtr hIcon)
        {
            if (hIcon != IntPtr.Zero)
            {
                DestroyIcon(hIcon);
            }
        }
    }

    internal sealed class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    // ---------- 通用控件 ----------

    internal sealed class FlatButton : Button
    {
        private Color _back;
        private Color _hover;
        private Color _pressed;
        private Color _fore;
        private Color _border;
        private bool _bordered;
        private bool _active;
        private bool _hovering;
        private bool _pressing;

        public FlatButton(string text, int width, int height)
        {
            Text = text;
            Size = new Size(Theme.S(width), Theme.S(height));
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor, true);
            Font = Theme.Ui(9.5F);
            Cursor = Cursors.Hand;
            TabStop = false;
            SetColors(Theme.Panel, Theme.PanelHover, Theme.Border, Theme.Text, Theme.Border, true);
        }

        public bool Active
        {
            get { return _active; }
            set
            {
                if (_active != value)
                {
                    _active = value;
                    Invalidate();
                }
            }
        }

        public void SetColors(Color back, Color hover, Color pressed, Color fore, Color border, bool bordered)
        {
            _back = back;
            _hover = hover;
            _pressed = pressed;
            _fore = fore;
            _border = border;
            _bordered = bordered;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovering = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovering = false;
            _pressing = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            _pressing = true;
            Invalidate();
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressing = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = new Rectangle(0, 0, Width, Height);
            Color back = !Enabled ? Theme.DisabledBack : (_pressing ? _pressed : (_hovering ? _hover : _back));
            Color fore = !Enabled ? Theme.DisabledText : _fore;

            if (_active && Enabled)
            {
                back = Theme.TabActive;
            }
            using (SolidBrush b = new SolidBrush(back))
            {
                g.FillRectangle(b, r);
            }

            if (_bordered && Enabled)
            {
                using (Pen p = new Pen((_hovering || _active) ? Theme.Accent : _border))
                {
                    g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
                }
            }
            if (_active && Enabled)
            {
                using (SolidBrush b = new SolidBrush(Theme.Accent))
                {
                    g.FillRectangle(b, 0, Height - Math.Max(2, Theme.S(2)), Width, Math.Max(2, Theme.S(2)));
                }
            }
            else if (_hovering && Enabled)
            {
                using (SolidBrush hl = new SolidBrush(Color.FromArgb(30, Theme.Accent)))
                {
                    g.FillRectangle(hl, 0, 0, Width, Math.Max(1, Theme.S(2)));
                }
            }

            TextRenderer.DrawText(g, Text, Font, r, (_active && Enabled) ? Theme.AccentHover : fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    // 终端风格开关：[x] 静默卸载 / [ ] 静默卸载
    internal sealed class ToggleCheck : Control
    {
        private bool _checked;
        private bool _hover;

        public ToggleCheck(string text)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            Text = text;
            Font = Theme.Ui(9.5F);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            TabStop = false;
            Height = Theme.S(30);
            Width = MeasureWidth();
        }

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    Invalidate();
                }
            }
        }

        private int MeasureWidth()
        {
            Size box = TextRenderer.MeasureText("[x]", Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            Size text = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            return box.Width + Theme.S(4) + text.Width + Theme.S(16);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Checked = !Checked;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            string box = _checked ? "[x]" : "[ ]";
            Size boxSize = TextRenderer.MeasureText(g, box, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            Size textSize = TextRenderer.MeasureText(g, Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            int y = (Height - Math.Max(boxSize.Height, textSize.Height)) / 2;
            int padX = Theme.S(8);

            if (_checked || _hover)
            {
                Rectangle chip = new Rectangle(0, 0, Width - 1, Height - 1);
                using (SolidBrush bg = new SolidBrush(_checked ? Theme.TabActive : Theme.PanelHover))
                {
                    g.FillRectangle(bg, chip);
                }
                using (Pen border = new Pen(_checked ? Theme.Accent : Theme.Border))
                {
                    g.DrawRectangle(border, chip.X, chip.Y, chip.Width, chip.Height);
                }
            }

            Color boxColor = _checked ? Theme.Green : (_hover ? Theme.Text : Theme.TextFaint);
            TextRenderer.DrawText(g, box, Font, new Point(padX, y), boxColor, TextFormatFlags.NoPadding);

            Color textColor = (_checked || _hover) ? Theme.Text : Theme.TextMuted;
            TextRenderer.DrawText(g, Text, Font, new Point(padX + boxSize.Width + Theme.S(4), y), textColor,
                TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }
    }

    // 状态栏：状态灯 + 状态文本 + 统计 + 细滚动进度条
    internal sealed class StatusBarEx : Control
    {
        private readonly int BarW = Theme.S(150);
        private readonly int BarH = Theme.S(6);
        private readonly int MarginX = Theme.S(16);

        private readonly Font _font = Theme.Ui(9F);
        private readonly Font _chipFont = Theme.MonoBold(8.5F);
        private readonly Timer _timer = new Timer();
        private string _status = "就绪";
        private string _stats = string.Empty;
        private Color _dot = Theme.Green;
        private bool _marquee;
        private int _phase;

        public StatusBarEx()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Panel;
            _timer.Interval = 30;
            _timer.Tick += delegate
            {
                _phase += 3;
                if (_phase > 100)
                {
                    _phase = 0;
                }
                Invalidate();
            };
        }

        public void SetState(string status, Color dotColor, bool marquee)
        {
            bool changed = _status != status || _dot != dotColor || _marquee != marquee;
            _status = status;
            _dot = dotColor;
            _marquee = marquee;
            _timer.Enabled = marquee;
            if (!marquee)
            {
                _phase = 0;
            }
            if (changed)
            {
                Invalidate();
            }
        }

        public void SetStats(string stats)
        {
            if (_stats != stats)
            {
                _stats = stats;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = Width;
            int h = Height;
            int cy = h / 2;

            using (Pen top = new Pen(Theme.Border))
            {
                g.DrawLine(top, 0, 0, w, 0);
            }

            // 状态灯：外圈光晕 + 灯点
            int dotR = Theme.S(6);
            using (SolidBrush halo = new SolidBrush(Color.FromArgb(46, _dot)))
            {
                g.FillEllipse(halo, MarginX - Theme.S(3), cy - dotR / 2 - Theme.S(3), dotR + Theme.S(6), dotR + Theme.S(6));
            }
            using (SolidBrush dotBrush = new SolidBrush(_dot))
            {
                g.FillEllipse(dotBrush, MarginX, cy - dotR / 2, dotR, dotR);
            }

            int barX = w - MarginX - BarW;
            int statsRight = barX - Theme.S(16);
            int textLeft = MarginX + dotR + Theme.S(10);

            Rectangle leftRect = new Rectangle(textLeft, 1, Math.Max(0, statsRight - textLeft - Theme.S(12)), h - 2);
            TextRenderer.DrawText(g, _status, _font, leftRect, Theme.TextMuted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            Rectangle statsRect = new Rectangle(textLeft, 1, Math.Max(0, statsRight - textLeft), h - 2);
            TextRenderer.DrawText(g, _stats, _chipFont, statsRect, Theme.TextFaint,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            Rectangle trackRect = new Rectangle(barX, cy - BarH / 2, BarW, BarH);
            using (SolidBrush track = new SolidBrush(Theme.BorderMuted))
            {
                g.FillRectangle(track, trackRect);
            }
            using (Pen trackBorder = new Pen(Theme.Border))
            {
                g.DrawRectangle(trackBorder, trackRect.X - 1, trackRect.Y - 1, trackRect.Width + 1, trackRect.Height + 1);
            }

            if (_marquee)
            {
                int segW = BarW * 30 / 100;
                int segStart = (_phase * (BarW + segW)) / 100 - segW;
                int x0 = Math.Max(0, segStart);
                int x1 = Math.Min(BarW, segStart + segW);
                if (x1 > x0)
                {
                    Rectangle seg = new Rectangle(barX + x0, cy - BarH / 2, x1 - x0, BarH);
                    using (LinearGradientBrush fill = new LinearGradientBrush(seg, Theme.Accent, Theme.Cyan, LinearGradientMode.Horizontal))
                    {
                        g.FillRectangle(fill, seg);
                    }
                }
            }
            else
            {
                int fillW = Math.Max(2, BarW * 6 / 100);
                Rectangle seg = new Rectangle(barX, cy - BarH / 2, fillW, BarH);
                using (LinearGradientBrush fill = new LinearGradientBrush(seg, Theme.Cyan, Theme.Accent, LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(fill, seg);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // 暗色终端风格对话框，替代系统 MessageBox
    internal sealed class GeekDialog : Form
    {
        private readonly Label _titleLabel = new Label();
        private readonly TextBox _bodyBox = new TextBox();
        private readonly FlatButton _okButton;
        private readonly FlatButton _cancelButton;
        private readonly Color _stripColor;
        private bool _confirmed;

        private GeekDialog(string title, string body, string confirmText, bool showCancel, bool danger, bool warning, bool safeDefault)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Theme.Bg;
            DoubleBuffered = true;
            Font = Theme.Ui(9.5F);
            KeyPreview = true;
            _stripColor = warning ? Theme.Warning : (danger ? Theme.DangerHover : Theme.Accent);

            _titleLabel.AutoSize = false;
            _titleLabel.Font = Theme.UiBold(11F);
            _titleLabel.ForeColor = warning ? Theme.Warning : (danger ? Theme.DangerHover : Theme.Green);
            _titleLabel.Text = title;
            _titleLabel.BackColor = Theme.Bg;

            _bodyBox.Multiline = true;
            _bodyBox.ReadOnly = true;
            _bodyBox.BorderStyle = BorderStyle.None;
            _bodyBox.BackColor = Theme.BgInset;
            _bodyBox.ForeColor = Theme.Text;
            _bodyBox.Font = Theme.Ui(9.5F);
            _bodyBox.TabStop = false;
            _bodyBox.Text = body;

            int margin = Theme.S(20);
            int dlgW = Theme.S(540);
            int bodyWidth = dlgW - 2 * margin - Theme.S(8);
            Size measured = TextRenderer.MeasureText(body, _bodyBox.Font, new Size(bodyWidth, int.MaxValue), TextFormatFlags.WordBreak);
            int bodyH = Math.Max(Theme.S(52), Math.Min(measured.Height + Theme.S(16), Theme.S(260)));
            _bodyBox.ScrollBars = (measured.Height + Theme.S(16) > Theme.S(260)) ? ScrollBars.Vertical : ScrollBars.None;
            _bodyBox.WordWrap = true;
            ClientSize = new Size(dlgW, Theme.S(52) + bodyH + Theme.S(18) + Theme.S(32) + Theme.S(24));

            _okButton = new FlatButton(confirmText, 118, 32);
            if (danger)
            {
                _okButton.SetColors(Theme.Danger, Theme.DangerHover, Theme.DangerPressed, Color.White, Theme.Danger, false);
            }
            else
            {
                _okButton.SetColors(Theme.AccentPressed, Theme.AccentHover, Theme.AccentPressed, Color.White, Theme.Accent, false);
            }
            _okButton.Click += delegate
            {
                _confirmed = true;
                DialogResult = DialogResult.OK;
                Close();
            };

            if (showCancel)
            {
                _cancelButton = new FlatButton("取消", 88, 32);
                _cancelButton.Click += delegate
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                };
                Controls.Add(_cancelButton);
            }

            Controls.Add(_titleLabel);
            Controls.Add(_bodyBox);
            Controls.Add(_okButton);

            AcceptButton = _okButton;
            CancelButton = _cancelButton != null ? (IButtonControl)_cancelButton : (IButtonControl)_okButton;
            if (safeDefault && _cancelButton != null)
            {
                // 高风险操作默认停在“取消”，避免回车误触
                AcceptButton = null;
                Shown += delegate { _cancelButton.Focus(); };
            }

            Load += delegate { LayoutDialog(); };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.UseDarkTitleBar(Handle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            int w = ClientSize.Width;
            int h = ClientSize.Height;
            // 顶部彩色指示条 + 细边框
            using (SolidBrush strip = new SolidBrush(_stripColor))
            {
                g.FillRectangle(strip, 0, 0, w, Math.Max(2, Theme.S(3)));
            }
            using (Pen border = new Pen(Theme.Border))
            {
                g.DrawRectangle(border, 0, 0, w - 1, h - 1);
            }
        }

        private void LayoutDialog()
        {
            int margin = Theme.S(20);
            int w = ClientSize.Width;
            int buttonsH = Theme.S(32);
            _titleLabel.SetBounds(margin, Theme.S(20), w - margin * 2, Theme.S(24));

            int bodyTop = Theme.S(52);
            int bodyBottom = ClientSize.Height - margin - buttonsH - Theme.S(18);
            _bodyBox.SetBounds(margin, bodyTop, w - margin * 2, Math.Max(Theme.S(20), bodyBottom - bodyTop));

            _okButton.Location = new Point(w - margin - _okButton.Width, ClientSize.Height - margin - buttonsH);
            if (_cancelButton != null)
            {
                _cancelButton.Location = new Point(_okButton.Left - _cancelButton.Width - Theme.S(10), _okButton.Top);
            }
        }

        public static bool Confirm(IWin32Window owner, string title, string body, string confirmText, bool safeDefault)
        {
            using (GeekDialog dialog = new GeekDialog(title, body, confirmText, true, true, false, safeDefault))
            {
                dialog.ShowDialog(owner);
                return dialog._confirmed;
            }
        }

        public static void Info(IWin32Window owner, string title, string body, bool warning)
        {
            using (GeekDialog dialog = new GeekDialog(title, body, "确定", false, false, warning, false))
            {
                dialog.ShowDialog(owner);
            }
        }
    }

    // ---------- 数据模型 ----------

    internal sealed class AppEntry
    {
        public string Name = string.Empty;
        public string Version = string.Empty;
        public string Publisher = string.Empty;
        public string Kind = string.Empty;      // 桌面 / Store
        public string Scope = string.Empty;     // 64位 / 32位 / 当前用户
        public string SearchKey = string.Empty; // Name + 包名 + Publisher，筛选时复用
        public string PackageName = string.Empty; // Store 包身份名（如 3AD8A913.xxx）
        public bool ProtectionAcknowledged;       // 用户已阅读受保护提示并确认选择
        public string MsiGuid;
        public string Uninstall;
        public string QuietUninstall;
        public string PackageFullName;
    }

    internal sealed class ProcResult
    {
        public int ExitCode;
        public string Output;

        public ProcResult(int exitCode, string output)
        {
            ExitCode = exitCode;
            Output = output ?? string.Empty;
        }
    }

    // ---------- 入口 ----------

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Native.EnableDpiAwareness();
            Theme.EnableDarkAppMode();
#if !NO_ELEVATION
            if (!IsAdmin())
            {
                RelaunchAsAdmin();
                return;
            }
#endif
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate(object sender, System.Threading.ThreadExceptionEventArgs e)
            {
                MessageBox.Show(e.Exception.Message, "出错了", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            try
            {
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "程序错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal static bool IsAdmin()
        {
            try
            {
                WindowsIdentity identity = WindowsIdentity.GetCurrent();
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static void RelaunchAsAdmin()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(Application.ExecutablePath);
                psi.UseShellExecute = true;
                psi.Verb = "runas";
                Process.Start(psi);
            }
            catch (Exception)
            {
                // 用户在 UAC 弹窗点了取消
            }
        }
    }

    // ---------- 主窗口 ----------

    internal sealed class MainForm : Form
    {
        private const string AppVersion = "v2.2";

        private readonly List<AppEntry> _all = new List<AppEntry>();
        private readonly Timer _searchTimer = new Timer();
        private readonly Timer _cursorTimer = new Timer();

        private int _filter;      // 0=全部 1=桌面 2=Store
        private int _shown;
        private int _loadGeneration;
        private int _loadingParts;
        private bool _loading;
        private bool _busy;
        private bool _suppressCheckEvents;
        private bool _emptyBlink = true;
        private bool _searchFocused;
        private int _hoverRow = -1;
        private int _uninstallTotal;
        private int _uninstallDone;
        private string _uninstallCurrent = string.Empty;

        private readonly Font _titleFont = Theme.MonoBold(15F);
        private readonly Font _subFont = Theme.Ui(9.5F);
        private readonly Font _headerFont = Theme.MonoBold(9F);
        private readonly Font _chipFont = Theme.MonoBold(8F);
        private readonly Font _uiSmall = Theme.UiBold(8.5F);
        private readonly Font _pillFont = Theme.UiBold(8.5F);
        private readonly Font _checkFont = Theme.MonoBold(10.5F);
        private readonly Font _cellFont = Theme.Ui(9.5F);
        private readonly Font _emptyFont = Theme.Ui(10.5F);

        private readonly TableLayoutPanel _root = new TableLayoutPanel();
        private readonly DoubleBufferedPanel _header = new DoubleBufferedPanel();
        private readonly DoubleBufferedPanel _searchBox = new DoubleBufferedPanel();
        private readonly TextBox _search = new TextBox();
        private readonly Label _searchPlaceholder = new Label();
        private readonly DoubleBufferedPanel _toolbar = new DoubleBufferedPanel();
        private readonly FlowLayoutPanel _leftTools = new FlowLayoutPanel();
        private readonly FlowLayoutPanel _rightTools = new FlowLayoutPanel();
        private readonly FlatButton _filterAll = new FlatButton("全部", 84, 30);
        private readonly FlatButton _filterDesktop = new FlatButton("桌面程序", 104, 30);
        private readonly FlatButton _filterStore = new FlatButton("Store 应用", 104, 30);
        private readonly FlatButton _selectAll = new FlatButton("全选", 56, 30);
        private readonly FlatButton _clearSelection = new FlatButton("清空选择", 84, 30);
        private readonly ToggleCheck _silent = new ToggleCheck("静默卸载");
        private readonly ToggleCheck _provisioned = new ToggleCheck("移除 Store 预装包");
        private readonly FlatButton _refresh = new FlatButton("刷新", 76, 30);
        private readonly FlatButton _uninstall = new FlatButton("卸载选中", 132, 30);
        private readonly DoubleBufferedPanel _card = new DoubleBufferedPanel();
        private readonly DoubleBufferedPanel _listHeader = new DoubleBufferedPanel();
        private readonly Panel _gridHost = new Panel();
        private readonly DataGridView _grid = new DataGridView();
        private readonly Label _empty = new Label();
        private readonly StatusBarEx _status = new StatusBarEx();
        private readonly ToolTip _tip = new ToolTip();

        public MainForm()
        {
            Text = "AppUninstaller " + AppVersion + " // 应用卸载工具";
            Font = Theme.Ui(9.5F);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(Theme.S(1200), Theme.S(740));
            MinimumSize = new Size(Theme.S(1100), Theme.S(540));
            BackColor = Theme.Bg;
            AutoScaleMode = AutoScaleMode.None;
            KeyPreview = true;
            DoubleBuffered = true;
            try
            {
                Icon = BuildIcon();
            }
            catch (Exception)
            {
            }

            BuildUi();

            _searchTimer.Interval = 120;
            _searchTimer.Tick += delegate
            {
                _searchTimer.Stop();
                ApplyFilter();
            };
            _cursorTimer.Interval = 500;
            _cursorTimer.Tick += delegate
            {
                _emptyBlink = !_emptyBlink;
                if (_empty.Visible)
                {
                    UpdateEmptyText();
                }
            };

            KeyDown += OnFormKeyDown;
            Load += delegate
            {
                LayoutHeader();
                LoadApps();
            };
            FormClosing += OnFormClosing;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // 启动时焦点给列表而不是搜索框，避免误输入；搜索用 Ctrl+F
            _grid.Focus();
            UpdatePlaceholder();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.UseDarkTitleBar(Handle);
        }

        private static Icon BuildIcon()
        {
            int size = 32;
            using (Bitmap bmp = new Bitmap(size, size))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Theme.Bg);
                    using (Pen p = new Pen(Theme.Accent))
                    {
                        g.DrawRectangle(p, 0, 0, size - 1, size - 1);
                    }
                    TextRenderer.DrawText(g, ">_", Theme.MonoBold(11F), new Rectangle(0, 0, size, size), Theme.Cyan,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                IntPtr hIcon = bmp.GetHicon();
                Icon icon = (Icon)Icon.FromHandle(hIcon).Clone();
                Native.DestroyIconHandle(hIcon);
                return icon;
            }
        }

        private void ApplyDarkScrollbars()
        {
            Theme.UseDarkScrollbar(_grid.Handle);
            IntPtr child = Native.GetWindowHandle(_grid.Handle, 5); // GW_CHILD
            int guard = 0;
            while (child != IntPtr.Zero && guard < 64)
            {
                Theme.UseDarkScrollbar(child);
                IntPtr grand = Native.GetWindowHandle(child, 5);
                while (grand != IntPtr.Zero && guard < 64)
                {
                    Theme.UseDarkScrollbar(grand);
                    grand = Native.GetWindowHandle(grand, 2);
                    guard++;
                }
                child = Native.GetWindowHandle(child, 2); // GW_HWNDNEXT
                guard++;
            }
        }

        private static void TryEnableDoubleBuffer(Control control)
        {
            try
            {
                PropertyInfo pi = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
                if (pi != null)
                {
                    pi.SetValue(control, true, null);
                }
            }
            catch (Exception)
            {
            }
        }

        // ---------- 界面搭建 ----------

        private void BuildUi()
        {
            TryEnableDoubleBuffer(_root);

            _root.Dock = DockStyle.Fill;
            _root.BackColor = Theme.Bg;
            _root.ColumnCount = 1;
            _root.RowCount = 4;
            _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.S(76)));
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.S(56)));
            _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _root.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.S(34)));
            _root.Paint += PaintRoot;
            Controls.Add(_root);

            BuildHeader();
            BuildToolbar();
            BuildCard();
            BuildStatusBar();
        }

        // 主背景：纵向渐变 + 科技感点阵（只在卡片留白处露出）
        private void PaintRoot(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = _root.ClientRectangle;
            if (r.Width <= 0 || r.Height <= 0)
            {
                return;
            }
            using (LinearGradientBrush bg = new LinearGradientBrush(r, Theme.Bg, Theme.BgInset, LinearGradientMode.Vertical))
            {
                g.FillRectangle(bg, r);
            }
            int step = Math.Max(8, Theme.S(26));
            int dot = Math.Max(1, Theme.S(2));
            using (SolidBrush brush = new SolidBrush(Theme.GridDot))
            {
                for (int y = step; y < r.Height; y += step)
                {
                    for (int x = step; x < r.Width; x += step)
                    {
                        g.FillRectangle(brush, x, y, dot, dot);
                    }
                }
            }
        }

        private void BuildHeader()
        {
            _header.Dock = DockStyle.Fill;
            _header.Margin = new Padding(0);
            _header.BackColor = Theme.Panel;
            _header.Paint += PaintHeader;
            _header.Resize += delegate { LayoutHeader(); };

            _searchBox.Size = new Size(Theme.S(360), Theme.S(36));
            _searchBox.BackColor = Theme.BgInset;
            _searchBox.Paint += PaintSearchBox;
            _searchBox.Resize += delegate { LayoutSearchBox(); };

            _search.BorderStyle = BorderStyle.None;
            _search.Font = Theme.Ui(10F);
            _search.BackColor = Theme.BgInset;
            _search.ForeColor = Theme.Text;
            _search.TextChanged += delegate
            {
                UpdatePlaceholder();
                _searchTimer.Stop();
                _searchTimer.Start();
            };
            _search.Enter += delegate
            {
                _searchFocused = true;
                _searchBox.Invalidate();
                UpdatePlaceholder();
            };
            _search.Leave += delegate
            {
                _searchFocused = false;
                _searchBox.Invalidate();
                UpdatePlaceholder();
            };
            _search.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape)
                {
                    if (_search.TextLength > 0)
                    {
                        _search.Clear();
                    }
                    else
                    {
                        _grid.Focus();
                    }
                    e.SuppressKeyPress = true;
                }
                else if (e.KeyCode == Keys.Enter)
                {
                    _searchTimer.Stop();
                    ApplyFilter();
                    e.SuppressKeyPress = true;
                }
                else if (e.KeyCode == Keys.Down)
                {
                    _grid.Focus();
                    e.SuppressKeyPress = true;
                }
            };

            _searchPlaceholder.Text = "搜索应用名称或发布者…";
            _searchPlaceholder.Font = Theme.Ui(9.5F);
            _searchPlaceholder.ForeColor = Theme.TextFaint;
            _searchPlaceholder.BackColor = Theme.BgInset;
            _searchPlaceholder.AutoSize = false;
            _searchPlaceholder.TextAlign = ContentAlignment.MiddleLeft;
            _searchPlaceholder.Cursor = Cursors.IBeam;
            _searchPlaceholder.Click += delegate { FocusSearch(); };
            _searchBox.Click += delegate { FocusSearch(); };

            _searchBox.Controls.Add(_search);
            _searchBox.Controls.Add(_searchPlaceholder);
            _searchPlaceholder.BringToFront();
            LayoutSearchBox();

            _header.Controls.Add(_searchBox);
            _root.Controls.Add(_header, 0, 0);
        }

        private void BuildToolbar()
        {
            _toolbar.Dock = DockStyle.Fill;
            _toolbar.Margin = new Padding(0);
            _toolbar.BackColor = Theme.Panel;
            _toolbar.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    e.Graphics.DrawLine(pen, 0, _toolbar.Height - 1, _toolbar.Width, _toolbar.Height - 1);
                }
            };

            _leftTools.Dock = DockStyle.Left;
            _leftTools.AutoSize = true;
            _leftTools.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _leftTools.WrapContents = false;
            _leftTools.FlowDirection = FlowDirection.LeftToRight;
            _leftTools.Padding = new Padding(Theme.S(18), Theme.S(12), 0, Theme.S(12));
            _leftTools.BackColor = Theme.Panel;

            _filterAll.Margin = new Padding(0);
            _filterDesktop.Margin = new Padding(Theme.S(6), 0, 0, 0);
            _filterStore.Margin = new Padding(Theme.S(6), 0, 0, 0);
            _selectAll.Margin = new Padding(0);
            _clearSelection.Margin = new Padding(Theme.S(6), 0, 0, 0);
            _silent.Margin = new Padding(0, Theme.S(3), 0, 0);
            _provisioned.Margin = new Padding(Theme.S(12), Theme.S(3), 0, 0);

            _filterAll.Click += delegate { SetFilter(0); };
            _filterDesktop.Click += delegate { SetFilter(1); };
            _filterStore.Click += delegate { SetFilter(2); };
            _selectAll.Click += delegate { SetAllChecked(true); };
            _clearSelection.Click += delegate { SetAllChecked(false); };

            _leftTools.Controls.Add(_filterAll);
            _leftTools.Controls.Add(_filterDesktop);
            _leftTools.Controls.Add(_filterStore);
            _leftTools.Controls.Add(NewSeparator());
            _leftTools.Controls.Add(_selectAll);
            _leftTools.Controls.Add(_clearSelection);
            _leftTools.Controls.Add(NewSeparator());
            _leftTools.Controls.Add(_silent);
            _leftTools.Controls.Add(_provisioned);

            _tip.BackColor = Theme.Panel;
            _tip.ForeColor = Theme.Text;
            _tip.SetToolTip(_silent, "优先使用程序自带的静默卸载命令（MSI 程序始终静默）");
            _tip.SetToolTip(_provisioned, "同时从系统映像移除该 Store 应用，新用户不再预装");
            _tip.SetToolTip(_search, "按名称或发布者筛选（Ctrl+F 聚焦，Esc 清空）");
            _tip.SetToolTip(_refresh, "重新扫描已安装应用（F5）");
            _tip.SetToolTip(_uninstall, "卸载列表中勾选的应用");
            _tip.SetToolTip(_selectAll, "勾选全部未受保护的条目；系统/框架等受保护组件需单独点击并确认");

            _rightTools.Dock = DockStyle.Right;
            _rightTools.AutoSize = true;
            _rightTools.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _rightTools.WrapContents = false;
            _rightTools.FlowDirection = FlowDirection.RightToLeft;
            _rightTools.Padding = new Padding(0, Theme.S(12), Theme.S(18), Theme.S(12));
            _rightTools.BackColor = Theme.Panel;

            _uninstall.Font = Theme.UiBold(9.5F);
            _uninstall.Margin = new Padding(0);
            _uninstall.SetColors(Theme.Danger, Theme.DangerHover, Theme.DangerPressed, Color.White, Theme.Danger, false);
            _uninstall.Enabled = false;
            _uninstall.Click += OnUninstallClick;

            _refresh.Margin = new Padding(0, 0, Theme.S(8), 0);
            _refresh.SetColors(Theme.Panel, Theme.PanelHover, Theme.Border, Theme.Text, Theme.Border, true);
            _refresh.Click += delegate { LoadApps(); };

            _selectAll.SetColors(Theme.Panel, Theme.PanelHover, Theme.Border, Theme.TextMuted, Theme.Border, true);
            _clearSelection.SetColors(Theme.Panel, Theme.PanelHover, Theme.Border, Theme.TextMuted, Theme.Border, true);

            _rightTools.Controls.Add(_uninstall);
            _rightTools.Controls.Add(_refresh);

            _toolbar.Controls.Add(_rightTools);
            _toolbar.Controls.Add(_leftTools);
            _root.Controls.Add(_toolbar, 0, 1);
        }

        private static Panel NewSeparator()
        {
            Panel sep = new Panel();
            sep.Size = new Size(Math.Max(1, Theme.S(1)), Theme.S(16));
            sep.Margin = new Padding(Theme.S(14), Theme.S(7), Theme.S(14), Theme.S(7));
            sep.BackColor = Theme.Border;
            return sep;
        }

        private void BuildCard()
        {
            _card.Dock = DockStyle.Fill;
            _card.Margin = new Padding(Theme.S(16), Theme.S(12), Theme.S(16), Theme.S(12));
            _card.Padding = new Padding(Theme.S(1));
            _card.BackColor = Theme.Bg;
            _card.Paint += PaintCard;

            _listHeader.Dock = DockStyle.Top;
            _listHeader.Height = Theme.S(36);
            _listHeader.BackColor = Theme.CardHeader;
            _listHeader.Paint += PaintListHeader;

            _gridHost.Dock = DockStyle.Fill;
            _gridHost.BackColor = Theme.Bg;

            BuildGrid();

            _empty.Text = "> 没有匹配的应用 █";
            _empty.ForeColor = Theme.TextMuted;
            _empty.BackColor = Theme.Bg;
            _empty.Font = _emptyFont;
            _empty.TextAlign = ContentAlignment.MiddleCenter;
            _empty.Dock = DockStyle.Fill;
            _empty.Visible = false;

            _gridHost.Controls.Add(_grid);
            _gridHost.Controls.Add(_empty);
            _card.Controls.Add(_gridHost);
            _card.Controls.Add(_listHeader);
            _root.Controls.Add(_card, 0, 2);
        }

        // 卡片外框：细边线 + 四角科技感角标
        private void PaintCard(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = _card.Width;
            int h = _card.Height;
            if (w <= 0 || h <= 0)
            {
                return;
            }
            using (Pen pen = new Pen(Theme.Border))
            {
                g.DrawRectangle(pen, 0, 0, w - 1, h - 1);
            }
            int len = Theme.S(12);
            int rx = w - 1;
            int by = h - 1;
            using (Pen corner = new Pen(Theme.Cyan, Math.Max(1, Theme.S(2))))
            {
                g.DrawLine(corner, 0, 0, len, 0);
                g.DrawLine(corner, 0, 0, 0, len);
                g.DrawLine(corner, rx, 0, rx - len, 0);
                g.DrawLine(corner, rx, 0, rx, len);
                g.DrawLine(corner, 0, by, len, by);
                g.DrawLine(corner, 0, by, 0, by - len);
                g.DrawLine(corner, rx, by, rx - len, by);
                g.DrawLine(corner, rx, by, rx, by - len);
            }
        }

        // 列表标题条：// INSTALLED PACKAGES + 数量 chip + 类型图例
        private void PaintListHeader(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = _listHeader.Width;
            int h = _listHeader.Height;
            if (w <= 0 || h <= 0)
            {
                return;
            }
            using (Pen bottom = new Pen(Theme.Border))
            {
                g.DrawLine(bottom, 0, h - 1, w, h - 1);
            }

            int x = Theme.S(14);
            Size slash = TextRenderer.MeasureText(g, "//", _chipFont, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, "//", _chipFont, new Rectangle(x, 0, slash.Width, h), Theme.Cyan,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            x += slash.Width + Theme.S(6);

            Size label = TextRenderer.MeasureText(g, "INSTALLED PACKAGES", _headerFont, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, "INSTALLED PACKAGES", _headerFont, new Rectangle(x, 0, label.Width + Theme.S(4), h), Theme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            x += label.Width + Theme.S(12);

            string countText = "共 " + _all.Count + " 项";
            Size countSize = TextRenderer.MeasureText(g, countText, _uiSmall, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            int chipH = Math.Max(Theme.S(20), countSize.Height + Theme.S(4));
            Rectangle chip = new Rectangle(x, (h - chipH) / 2, countSize.Width + Theme.S(16), chipH);
            if (chip.Right < w - Theme.S(16))
            {
                using (GraphicsPath gp = Theme.RoundRect(chip, Theme.S(4)))
                {
                    using (SolidBrush cb = new SolidBrush(Theme.PillBg))
                    {
                        g.FillPath(cb, gp);
                    }
                    using (Pen cp = new Pen(Theme.Border))
                    {
                        g.DrawPath(cp, gp);
                    }
                }
                TextRenderer.DrawText(g, countText, _uiSmall, chip, Theme.AccentHover,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            // 右侧类型图例（从右向左绘制）
            string[] legendText = new string[] { "系统", "框架", "Store", "桌面" };
            Color[] legendColor = new Color[] { Theme.Warning, Theme.TextFaint, Theme.Accent, Theme.TextMuted };
            int lx = w - Theme.S(14);
            int dotSize = Theme.S(7);
            for (int i = 0; i < legendText.Length; i++)
            {
                Size ts = TextRenderer.MeasureText(g, legendText[i], _uiSmall, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                lx -= ts.Width;
                if (lx < chip.Right + Theme.S(12))
                {
                    break;
                }
                TextRenderer.DrawText(g, legendText[i], _uiSmall, new Rectangle(lx, 0, ts.Width, h), legendColor[i],
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                lx -= dotSize + Theme.S(4);
                using (SolidBrush db = new SolidBrush(legendColor[i]))
                {
                    g.FillRectangle(db, lx, (h - dotSize) / 2, dotSize, dotSize);
                }
                lx -= Theme.S(16);
            }
        }

        private void BuildStatusBar()
        {
            _status.Dock = DockStyle.Fill;
            _status.Margin = new Padding(0);
            _root.Controls.Add(_status, 0, 3);
        }

        private void BuildGrid()
        {
            _grid.Dock = DockStyle.Fill;
            _grid.BackgroundColor = Theme.Bg;
            _grid.BorderStyle = BorderStyle.None;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            _grid.EnableHeadersVisualStyles = false;
            _grid.GridColor = Theme.BorderMuted;
            _grid.RowHeadersVisible = false;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.AllowUserToOrderColumns = true;
            _grid.MultiSelect = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.ColumnHeadersHeight = Theme.S(40);
            _grid.RowTemplate.Height = Theme.S(32);
            _grid.ScrollBars = ScrollBars.Both;
            _grid.ShowCellToolTips = true;
            TryEnableDoubleBuffer(_grid);
            _grid.HandleCreated += delegate { ApplyDarkScrollbars(); };
            _grid.Layout += delegate { ApplyDarkScrollbars(); };

            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            headerStyle.BackColor = Theme.Panel;
            headerStyle.SelectionBackColor = Theme.Panel;
            headerStyle.ForeColor = Theme.HeaderText;
            headerStyle.SelectionForeColor = Theme.HeaderText;
            headerStyle.Font = _headerFont;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.Padding = new Padding(0);
            _grid.ColumnHeadersDefaultCellStyle = headerStyle;

            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            cellStyle.BackColor = Theme.Bg;
            cellStyle.ForeColor = Theme.Text;
            cellStyle.SelectionBackColor = Theme.Selection;
            cellStyle.SelectionForeColor = Theme.SelectionText;
            cellStyle.Padding = new Padding(Theme.S(12), 0, Theme.S(6), 0);
            cellStyle.WrapMode = DataGridViewTriState.False;
            cellStyle.Font = _cellFont;
            _grid.DefaultCellStyle = cellStyle;

            DataGridViewCellStyle altStyle = new DataGridViewCellStyle();
            altStyle.BackColor = Theme.RowAlt;
            _grid.AlternatingRowsDefaultCellStyle = altStyle;

            DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
            checkColumn.HeaderText = string.Empty;
            checkColumn.Name = "colCheck";
            checkColumn.FillWeight = 26F;
            checkColumn.MinimumWidth = Theme.S(44);
            checkColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            checkColumn.ReadOnly = false;
            DataGridViewCellStyle checkStyle = new DataGridViewCellStyle();
            checkStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            checkStyle.Padding = new Padding(0);
            checkColumn.DefaultCellStyle = checkStyle;

            DataGridViewTextBoxColumn nameColumn = NewTextColumn("NAME", 280F, 180);
            DataGridViewTextBoxColumn versionColumn = NewTextColumn("VERSION", 90F, 80);
            DataGridViewTextBoxColumn publisherColumn = NewTextColumn("PUBLISHER", 190F, 120);
            DataGridViewTextBoxColumn kindColumn = NewTextColumn("TYPE", 76F, 88);
            DataGridViewTextBoxColumn scopeColumn = NewTextColumn("SCOPE", 80F, 80);

            _grid.Columns.AddRange(new DataGridViewColumn[]
            {
                checkColumn, nameColumn, versionColumn, publisherColumn, kindColumn, scopeColumn
            });

            _grid.CurrentCellDirtyStateChanged += delegate
            {
                if (_grid.IsCurrentCellDirty)
                {
                    _grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };
            _grid.CellValueChanged += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.ColumnIndex != 0 || _suppressCheckEvents)
                {
                    return;
                }
                if (e.RowIndex < 0 || e.RowIndex >= _grid.Rows.Count)
                {
                    return;
                }
                DataGridViewRow row = _grid.Rows[e.RowIndex];
                AppEntry app = row.Tag as AppEntry;
                object value = row.Cells[0].Value;
                if (app != null && value is bool && (bool)value && IsProtected(app) && !app.ProtectionAcknowledged)
                {
                    // 先撤销勾选，弹窗确认后再勾上，避免在编辑事件里直接弹模态框
                    _suppressCheckEvents = true;
                    try
                    {
                        row.Cells[0].Value = false;
                    }
                    finally
                    {
                        _suppressCheckEvents = false;
                    }
                    DataGridViewRow targetRow = row;
                    AppEntry targetApp = app;
                    BeginInvoke((Action)delegate { ConfirmProtectedSelection(targetRow, targetApp); });
                }
                UpdateUiState();
            };
            _grid.CellPainting += OnCellPainting;
            _grid.CellFormatting += OnCellFormatting;
            _grid.CellToolTipTextNeeded += delegate(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
            {
                if (e.RowIndex < 0 || e.RowIndex >= _grid.Rows.Count)
                {
                    return;
                }
                AppEntry app = _grid.Rows[e.RowIndex].Tag as AppEntry;
                if (app == null)
                {
                    return;
                }
                if (e.ColumnIndex == 0 && IsProtected(app))
                {
                    e.ToolTipText = "受保护组件（" + app.Kind + "），点击勾选会先弹出说明并要求确认";
                }
                else if (e.ColumnIndex == 1)
                {
                    if (app.Kind != "桌面" && app.PackageName.Length > 0 && app.PackageName != app.Name)
                    {
                        e.ToolTipText = "包名：" + app.PackageName + "\n" + app.PackageFullName;
                    }
                    else
                    {
                        e.ToolTipText = app.Name;
                    }
                }
            };
            _grid.DataError += delegate(object sender, DataGridViewDataErrorEventArgs e)
            {
                e.ThrowException = false;
            };
            _grid.CellMouseEnter += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                {
                    SetHoverRow(e.RowIndex);
                }
            };
            _grid.MouseLeave += delegate { SetHoverRow(-1); };
            _grid.ColumnHeaderMouseClick += delegate { _hoverRow = -1; };
            _grid.SortCompare += delegate(object sender, DataGridViewSortCompareEventArgs e)
            {
                string left = e.CellValue1 as string;
                string right = e.CellValue2 as string;
                e.SortResult = string.Compare(left ?? string.Empty, right ?? string.Empty,
                    StringComparison.CurrentCultureIgnoreCase);
                e.Handled = true;
            };
        }

        private static DataGridViewTextBoxColumn NewTextColumn(string header, float fillWeight, int minimumWidth)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.HeaderText = header;
            column.FillWeight = fillWeight;
            column.MinimumWidth = Theme.S(minimumWidth);
            column.ReadOnly = true;
            column.SortMode = DataGridViewColumnSortMode.Automatic;
            return column;
        }

        // ---------- 自绘：标题栏 / 搜索框 / 表格 ----------

        private void PaintHeader(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int h = _header.ClientSize.Height;
            int w = _header.ClientSize.Width;

            // 纵向渐变底：面板色 -> 背景色
            using (LinearGradientBrush bg = new LinearGradientBrush(new Rectangle(0, 0, Math.Max(1, w), Math.Max(1, h)), Theme.Panel, Theme.Bg, LinearGradientMode.Vertical))
            {
                g.FillRectangle(bg, 0, 0, w, h);
            }

            // 左侧渐变竖条 + 柔光
            int barX = Theme.S(24);
            int barY = Theme.S(16);
            int barH = h - Theme.S(32);
            using (SolidBrush glow = new SolidBrush(Color.FromArgb(30, Theme.Accent)))
            {
                g.FillRectangle(glow, barX - Theme.S(4), barY, Theme.S(12), barH);
            }
            using (LinearGradientBrush bar = new LinearGradientBrush(new Rectangle(barX, barY, Math.Max(2, Theme.S(4)), Math.Max(2, barH)), Theme.Cyan, Theme.Accent, LinearGradientMode.Vertical))
            {
                g.FillRectangle(bar, barX, barY, Math.Max(2, Theme.S(4)), barH);
            }

            string title = "APP_UNINSTALLER";
            Size titleSize = TextRenderer.MeasureText(g, title, _titleFont, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            int titleX = barX + Theme.S(20);
            Rectangle titleRect = new Rectangle(titleX, Theme.S(9), titleSize.Width + Theme.S(6), Theme.S(32));
            TextRenderer.DrawText(g, title, _titleFont, titleRect, Theme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            int x = titleX + titleSize.Width + Theme.S(14);
            int chipH = Theme.S(22);
            int chipY = Theme.S(9) + (Theme.S(32) - chipH) / 2;

            // 版本 chip
            Size verSize = TextRenderer.MeasureText(g, AppVersion, _chipFont, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            Rectangle verChip = new Rectangle(x, chipY, verSize.Width + Theme.S(16), chipH);
            using (GraphicsPath gp = Theme.RoundRect(verChip, Theme.S(4)))
            {
                using (SolidBrush vb = new SolidBrush(Theme.PillBg))
                {
                    g.FillPath(vb, gp);
                }
                using (Pen vp = new Pen(Theme.Border))
                {
                    g.DrawPath(vp, gp);
                }
            }
            TextRenderer.DrawText(g, AppVersion, _chipFont, verChip, Theme.AccentHover,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            x = verChip.Right + Theme.S(8);

            // 权限徽章：圆点 + 文字
            bool admin = Program.IsAdmin();
            string badgeText = admin ? "ADMIN" : "STANDARD";
            Color badgeColor = admin ? Theme.Green : Theme.Warning;
            Color badgeBorder = admin ? Theme.GreenDim : Theme.Warning;
            Size badgeSize = TextRenderer.MeasureText(g, badgeText, _chipFont, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            int dot = Theme.S(7);
            int badgeW = Theme.S(10) + dot + Theme.S(6) + badgeSize.Width + Theme.S(10);
            Rectangle badge = new Rectangle(x, chipY, badgeW, chipH);
            using (GraphicsPath gp = Theme.RoundRect(badge, Theme.S(4)))
            {
                using (SolidBrush bb = new SolidBrush(Theme.BgInset))
                {
                    g.FillPath(bb, gp);
                }
                using (Pen bp = new Pen(badgeBorder))
                {
                    g.DrawPath(bp, gp);
                }
            }
            using (SolidBrush db = new SolidBrush(badgeColor))
            {
                g.FillEllipse(db, badge.X + Theme.S(10), badge.Y + (chipH - dot) / 2, dot, dot);
            }
            TextRenderer.DrawText(g, badgeText, _chipFont,
                new Rectangle(badge.X + Theme.S(10) + dot + Theme.S(6), badge.Y, badgeSize.Width + Theme.S(2), chipH), badgeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            TextRenderer.DrawText(g, "应用卸载工具 · 批量卸载桌面程序与 Microsoft Store 应用", _subFont,
                new Rectangle(titleX, Theme.S(44), Math.Max(0, w - titleX - _searchBox.Width - Theme.S(48)), Theme.S(22)), Theme.TextMuted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

            // 底部：细分隔线 + 高亮渐变线（透明蓝 -> 蓝 -> 青）
            using (Pen pen = new Pen(Theme.Border))
            {
                g.DrawLine(pen, 0, h - 1, w, h - 1);
            }
            int lineH = Math.Max(1, Theme.S(2));
            Rectangle lineRect = new Rectangle(0, h - Theme.S(1) - lineH, Math.Max(1, w), lineH);
            using (LinearGradientBrush line = new LinearGradientBrush(lineRect, Theme.Accent, Theme.Cyan, LinearGradientMode.Horizontal))
            {
                ColorBlend blend = new ColorBlend(3);
                blend.Colors = new Color[] { Color.FromArgb(0, Theme.Cyan), Theme.Accent, Theme.Cyan };
                blend.Positions = new float[] { 0F, 0.62F, 1F };
                line.InterpolationColors = blend;
                g.FillRectangle(line, lineRect);
            }
        }

        private void PaintSearchBox(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = _searchBox.Width;
            int h = _searchBox.Height;
            using (SolidBrush bg = new SolidBrush(Theme.BgInset))
            {
                g.FillRectangle(bg, 0, 0, w, h);
            }
            if (_searchFocused)
            {
                using (Pen glow = new Pen(Color.FromArgb(70, Theme.Accent)))
                {
                    g.DrawRectangle(glow, 1, 1, w - 3, h - 3);
                }
            }
            using (Pen border = new Pen(_searchFocused ? Theme.Accent : Theme.Border))
            {
                g.DrawRectangle(border, 0, 0, w - 1, h - 1);
            }
            TextRenderer.DrawText(g, ">", _checkFont, new Rectangle(Theme.S(11), 0, Theme.S(16), h), Theme.Green,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            // 右侧快捷键提示 chip
            string hint = "Ctrl+F";
            Size hs = TextRenderer.MeasureText(g, hint, _chipFont, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            int cw = hs.Width + Theme.S(12);
            int ch = hs.Height + Theme.S(6);
            Rectangle chip = new Rectangle(w - cw - Theme.S(8), (h - ch) / 2, cw, ch);
            using (GraphicsPath gp = Theme.RoundRect(chip, Theme.S(3)))
            {
                using (SolidBrush cb = new SolidBrush(Theme.PillBg))
                {
                    g.FillPath(cb, gp);
                }
                using (Pen cp = new Pen(Theme.Border))
                {
                    g.DrawPath(cp, gp);
                }
            }
            TextRenderer.DrawText(g, hint, _chipFont, chip, Theme.TextFaint,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void OnCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            Graphics g = e.Graphics;

            if (e.RowIndex == -1)
            {
                Rectangle cell = e.CellBounds;
                if (cell.Width <= 0 || cell.Height <= 0)
                {
                    e.Handled = true;
                    return;
                }
                using (LinearGradientBrush bg = new LinearGradientBrush(cell, Color.FromArgb(30, 36, 44), Theme.Panel, LinearGradientMode.Vertical))
                {
                    g.FillRectangle(bg, cell);
                }
                using (Pen line = new Pen(Theme.Border))
                {
                    g.DrawLine(line, cell.Left, cell.Bottom - 1, cell.Right, cell.Bottom - 1);
                }
                bool sorted = _grid.SortedColumn != null && _grid.SortedColumn.Index == e.ColumnIndex
                    && _grid.SortOrder != SortOrder.None;
                if (sorted)
                {
                    int ulH = Math.Max(2, Theme.S(2));
                    using (SolidBrush sb = new SolidBrush(Theme.Accent))
                    {
                        g.FillRectangle(sb, cell.X, cell.Bottom - ulH, cell.Width, ulH);
                    }
                }

                string text = e.FormattedValue == null ? string.Empty : e.FormattedValue.ToString();
                if (text.Length > 0)
                {
                    int padX = Theme.S(12);
                    Rectangle r = new Rectangle(cell.X + padX, cell.Y,
                        cell.Width - padX - Theme.S(6), cell.Height - 1);
                    TextRenderer.DrawText(g, text, _headerFont, r, sorted ? Theme.Text : Theme.HeaderText,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

                    if (sorted)
                    {
                        Size ts = TextRenderer.MeasureText(g, text, _headerFont,
                            new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                        int triW = Theme.S(8);
                        int cx = Math.Min(r.X + ts.Width + Theme.S(8), cell.Right - triW - Theme.S(8));
                        int cy = cell.Y + (cell.Height - 1) / 2;
                        int half = Theme.S(4);
                        Point[] tri;
                        if (_grid.SortOrder == SortOrder.Ascending)
                        {
                            tri = new Point[] { new Point(cx, cy + half / 2), new Point(cx + triW, cy + half / 2), new Point(cx + triW / 2, cy - half) };
                        }
                        else
                        {
                            tri = new Point[] { new Point(cx, cy - half), new Point(cx + triW, cy - half), new Point(cx + triW / 2, cy + half / 2) };
                        }
                        using (SolidBrush sb = new SolidBrush(Theme.AccentHover))
                        {
                            g.FillPolygon(sb, tri);
                        }
                    }
                }
                e.Handled = true;
                return;
            }

            if (e.ColumnIndex == 0)
            {
                e.PaintBackground(e.ClipBounds, true);
                bool on = e.Value is bool && (bool)e.Value;
                // 行状态指示条：已勾选 -> 绿色；悬停 -> 蓝色
                int barW = Math.Max(2, Theme.S(2));
                if (on)
                {
                    using (SolidBrush sb = new SolidBrush(Theme.Green))
                    {
                        g.FillRectangle(sb, e.CellBounds.X, e.CellBounds.Y + Theme.S(2), barW, Math.Max(0, e.CellBounds.Height - Theme.S(4)));
                    }
                }
                else if (e.RowIndex == _hoverRow)
                {
                    using (SolidBrush sb = new SolidBrush(Theme.Accent))
                    {
                        g.FillRectangle(sb, e.CellBounds.X, e.CellBounds.Y + Theme.S(2), barW, Math.Max(0, e.CellBounds.Height - Theme.S(4)));
                    }
                }
                string glyph = on ? "[x]" : "[ ]";
                Color color = on ? Theme.Green : Theme.TextFaint;
                TextRenderer.DrawText(g, glyph, _checkFont, e.CellBounds, color,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                e.Handled = true;
                return;
            }

            if (e.ColumnIndex == 4 && e.Value != null)
            {
                e.PaintBackground(e.ClipBounds, true);
                string kind = Convert.ToString(e.Value);
                Color fg, border, bg;
                GetKindColors(kind, out fg, out border, out bg);
                Size ts = TextRenderer.MeasureText(g, kind, _pillFont, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                int padX = Theme.S(8);
                int pillH = Math.Max(Theme.S(20), ts.Height + Theme.S(4));
                int pillW = Math.Max(ts.Width + padX * 2, Theme.S(44));
                int availW = Math.Max(0, e.CellBounds.Width - Theme.S(12));
                Rectangle pill = new Rectangle(
                    e.CellBounds.X + Theme.S(8),
                    e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2,
                    Math.Min(pillW, availW),
                    Math.Min(pillH, Math.Max(1, e.CellBounds.Height - Theme.S(4))));
                using (GraphicsPath gp = Theme.RoundRect(pill, Theme.S(4)))
                {
                    using (SolidBrush b = new SolidBrush(bg))
                    {
                        g.FillPath(b, gp);
                    }
                    using (Pen p = new Pen(border))
                    {
                        g.DrawPath(p, gp);
                    }
                }
                TextRenderer.DrawText(g, kind, _pillFont, pill, fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                e.Handled = true;
            }
        }

        private static void GetKindColors(string kind, out Color fg, out Color border, out Color bg)
        {
            if (kind == "Store")
            {
                fg = Color.FromArgb(88, 166, 255);
                border = Theme.AccentPressed;
                bg = Color.FromArgb(17, 34, 58);
            }
            else if (kind == "系统")
            {
                fg = Color.FromArgb(227, 179, 65);
                border = Color.FromArgb(158, 106, 3);
                bg = Color.FromArgb(46, 34, 14);
            }
            else if (kind == "桌面")
            {
                fg = Color.FromArgb(201, 209, 217);
                border = Color.FromArgb(72, 79, 88);
                bg = Color.FromArgb(28, 33, 40);
            }
            else
            {
                fg = Theme.TextMuted;
                border = Color.FromArgb(72, 79, 88);
                bg = Color.FromArgb(28, 33, 40);
            }
        }

        private void OnCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null)
            {
                return;
            }
            if (e.ColumnIndex == 2 || e.ColumnIndex == 3)
            {
                e.CellStyle.ForeColor = Theme.TextMuted;
                e.CellStyle.SelectionForeColor = Theme.Text;
            }
            else if (e.ColumnIndex == 4)
            {
                string kind = Convert.ToString(e.Value);
                Color color = Theme.TextMuted;
                if (kind == "Store")
                {
                    color = Theme.Accent;
                }
                else if (kind == "系统")
                {
                    color = Theme.Warning;
                }
                else if (kind == "框架")
                {
                    color = Theme.TextFaint;
                }
                e.CellStyle.ForeColor = color;
                e.CellStyle.SelectionForeColor = color;
            }
            else if (e.ColumnIndex == 5)
            {
                e.CellStyle.ForeColor = Theme.TextFaint;
                e.CellStyle.SelectionForeColor = Theme.TextMuted;
            }
        }

        private void SetHoverRow(int rowIndex)
        {
            if (_hoverRow == rowIndex)
            {
                return;
            }
            try
            {
                if (_hoverRow >= 0 && _hoverRow < _grid.Rows.Count)
                {
                    _grid.Rows[_hoverRow].DefaultCellStyle.BackColor = Color.Empty;
                }
                _hoverRow = rowIndex;
                if (_hoverRow >= 0 && _hoverRow < _grid.Rows.Count)
                {
                    _grid.Rows[_hoverRow].DefaultCellStyle.BackColor = Theme.RowHover;
                }
            }
            catch (Exception)
            {
                _hoverRow = -1;
            }
        }

        // ---------- 布局 ----------

        private void LayoutHeader()
        {
            int edge = Theme.S(24);
            int left = _header.ClientSize.Width - _searchBox.Width - edge;
            int top = Math.Max(0, (_header.Height - _searchBox.Height) / 2);
            _searchBox.Location = new Point(Math.Max(edge, left), top);
        }

        private void LayoutSearchBox()
        {
            int h = _searchBox.Height;
            int left = Theme.S(32);
            int right = Theme.S(70);
            int th = _search.PreferredHeight;
            _search.SetBounds(left, Math.Max(0, (h - th) / 2), Math.Max(10, _searchBox.Width - left - right), th);
            int ph = _searchPlaceholder.PreferredHeight;
            _searchPlaceholder.SetBounds(left, Math.Max(0, (h - ph) / 2), Math.Max(10, _searchBox.Width - left - right), ph);
        }

        private void UpdatePlaceholder()
        {
            _searchPlaceholder.Visible = _search.TextLength == 0 && !_search.Focused;
        }

        private void FocusSearch()
        {
            _search.Focus();
            _search.SelectAll();
        }

        // ---------- 数据读取（异步） ----------

        private void LoadApps()
        {
            if (_busy)
            {
                return;
            }

            _loadGeneration++;
            int generation = _loadGeneration;
            _loading = true;
            _loadingParts = 2;
            _hoverRow = -1;
            _all.Clear();
            _suppressCheckEvents = true;
            _grid.Rows.Clear();
            _suppressCheckEvents = false;
            _shown = 0;

            UpdateFilterButtons();
            UpdateUiState();

            Task.Factory.StartNew(delegate
            {
                List<AppEntry> entries = new List<AppEntry>();
                try
                {
                    entries.AddRange(ReadRegistryApps(RegistryHive.LocalMachine, RegistryView.Registry64, "64位"));
                    entries.AddRange(ReadRegistryApps(RegistryHive.LocalMachine, RegistryView.Registry32, "32位"));
                    entries.AddRange(ReadRegistryApps(RegistryHive.CurrentUser, RegistryView.Default, "当前用户"));
                }
                catch (Exception)
                {
                }
                PostToUi(delegate { MergePart(generation, entries); });
            });

            Task.Factory.StartNew(delegate
            {
                List<AppEntry> store = new List<AppEntry>();
                try
                {
                    store = ReadStoreApps();
                }
                catch (Exception)
                {
                }
                PostToUi(delegate { MergePart(generation, store); });
            });
        }

        private void PostToUi(Action action)
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
            {
                return;
            }
            try
            {
                BeginInvoke(action);
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void MergePart(int generation, List<AppEntry> entries)
        {
            if (generation != _loadGeneration)
            {
                return;
            }
            if (entries != null && entries.Count > 0)
            {
                _all.AddRange(entries);
                _all.Sort(delegate(AppEntry a, AppEntry b)
                {
                    return string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase);
                });
                UpdateFilterButtons();
                ApplyFilter();
            }
            _loadingParts--;
            if (_loadingParts <= 0)
            {
                _loading = false;
            }
            UpdateUiState();
        }

        private static List<AppEntry> ReadRegistryApps(RegistryHive hive, RegistryView view, string scope)
        {
            List<AppEntry> result = new List<AppEntry>();

            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, view))
            using (RegistryKey root = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"))
            {
                if (root == null)
                {
                    return result;
                }

                foreach (string subName in root.GetSubKeyNames())
                {
                    using (RegistryKey key = root.OpenSubKey(subName))
                    {
                        if (key == null)
                        {
                            continue;
                        }

                        string displayName = GetStringValue(key, "DisplayName");
                        if (displayName.Length == 0)
                        {
                            continue;
                        }
                        if (GetIntValue(key, "SystemComponent") == 1)
                        {
                            continue;
                        }

                        string uninstall = GetStringValue(key, "UninstallString");
                        string quiet = GetStringValue(key, "QuietUninstallString");
                        if (uninstall.Length == 0 && quiet.Length == 0)
                        {
                            continue;
                        }

                        string msiGuid = null;
                        if (GetIntValue(key, "WindowsInstaller") == 1 && IsGuid(subName))
                        {
                            msiGuid = subName;
                        }

                        AppEntry entry = new AppEntry();
                        entry.Name = displayName;
                        entry.Version = GetStringValue(key, "DisplayVersion");
                        entry.Publisher = GetStringValue(key, "Publisher");
                        entry.Kind = "桌面";
                        entry.Scope = scope;
                        entry.MsiGuid = msiGuid;
                        entry.Uninstall = uninstall;
                        entry.QuietUninstall = quiet;
                        entry.PackageName = entry.Name;
                        entry.SearchKey = entry.Name + "\n" + entry.Publisher;
                        result.Add(entry);
                    }
                }
            }

            return result;
        }

        private static List<AppEntry> ReadStoreApps()
        {
            List<AppEntry> result = new List<AppEntry>();

            // 解析 Store 包的友好显示名：清单 DisplayName -> 开始菜单名称 -> 安装目录名 -> 包名
            string ps =
                "$start = @{}; " +
                "Get-StartApps | ForEach-Object { if ($_.AppID -match '!') { $f = $_.AppID.Split('!')[0]; if (-not $start.ContainsKey($f)) { $start[$f] = $_.Name } } }; " +
                "Get-AppxPackage | ForEach-Object { " +
                "$p = $_; $dn = ''; $pub = ''; " +
                "try { $m = Get-AppxPackageManifest -Package $p.PackageFullName; $dn = [string]$m.Package.Properties.DisplayName; $pub = [string]$m.Package.Properties.PublisherDisplayName } catch { }; " +
                "if ($dn -like 'ms-resource:*') { $dn = '' }; " +
                "$fam = $p.PackageFamilyName; " +
                "if ([string]::IsNullOrWhiteSpace($dn) -and $start.ContainsKey($fam)) { $dn = [string]$start[$fam] }; " +
                "if ([string]::IsNullOrWhiteSpace($dn) -and $p.InstallLocation) { $leaf = Split-Path $p.InstallLocation -Leaf; if ($leaf) { $dn = $leaf.Split('_')[0] } }; " +
                "if ([string]::IsNullOrWhiteSpace($dn)) { $dn = $p.Name }; " +
                "$dn = ($dn -replace '[\\t\\r\\n]', ' ').Trim(); " +
                "$pub = ($pub -replace '[\\t\\r\\n]', ' ').Trim(); " +
                "Write-Output ($p.Name + \"`t\" + $dn + \"`t\" + $p.Version + \"`t\" + $p.PackageFullName + \"`t\" + $pub + \"`t\" + $p.IsFramework + \"`t\" + $p.NonRemovable) " +
                "}";
            ProcResult run = RunPowerShell(WrapPowerShell(ps));

            foreach (string line in SplitLines(run.Output))
            {
                if (line.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string[] parts = line.Split(new char[] { '\t' });
                if (parts.Length < 7)
                {
                    continue;
                }

                AppEntry entry = new AppEntry();
                entry.PackageName = parts[0].Trim();
                string display = parts[1].Trim();
                entry.Name = display.Length > 0 ? display : entry.PackageName;
                entry.Version = parts[2].Trim();
                entry.PackageFullName = parts[3].Trim();
                entry.Publisher = parts[4].Trim();
                bool isFramework = string.Equals(parts[5].Trim(), "True", StringComparison.OrdinalIgnoreCase);
                bool nonRemovable = string.Equals(parts[6].Trim(), "True", StringComparison.OrdinalIgnoreCase);
                entry.Kind = nonRemovable ? "系统" : (isFramework ? "框架" : "Store");
                entry.Scope = "当前用户";
                entry.SearchKey = entry.Name + "\n" + entry.PackageName + "\n" + entry.Publisher;
                if (entry.PackageName.Length == 0 || entry.PackageFullName.Length == 0)
                {
                    continue;
                }
                result.Add(entry);
            }

            return result;
        }

        // ---------- 列表与筛选 ----------

        private void SetFilter(int filter)
        {
            if (_busy)
            {
                return;
            }
            _filter = filter;
            UpdateFilterButtons();
            ApplyFilter();
        }

        private void UpdateFilterButtons()
        {
            int desktop = 0;
            int store = 0;
            foreach (AppEntry app in _all)
            {
                if (app.Kind == "桌面")
                {
                    desktop++;
                }
                else
                {
                    store++;
                }
            }

            _filterAll.Text = "全部 " + _all.Count;
            _filterDesktop.Text = "桌面程序 " + desktop;
            _filterStore.Text = "Store 应用 " + store;
            FitButton(_filterAll, 84);
            FitButton(_filterDesktop, 104);
            FitButton(_filterStore, 104);

            StyleToggle(_filterAll, _filter == 0);
            StyleToggle(_filterDesktop, _filter == 1);
            StyleToggle(_filterStore, _filter == 2);
        }

        private static void FitButton(FlatButton button, int minWidth)
        {
            Size size = TextRenderer.MeasureText(button.Text, button.Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
            button.Width = Math.Max(Theme.S(minWidth), size.Width + Theme.S(28));
        }

        private static void StyleToggle(FlatButton button, bool active)
        {
            button.Active = active;
            if (active)
            {
                button.SetColors(Theme.TabActive, Theme.TabActive, Theme.TabActive, Theme.AccentHover, Theme.Accent, true);
            }
            else
            {
                button.SetColors(Theme.Panel, Theme.PanelHover, Theme.Border, Theme.TextMuted, Theme.Border, true);
            }
        }

        private void ApplyFilter()
        {
            if (_busy)
            {
                return;
            }
            string keyword = _search.Text.Trim();
            _hoverRow = -1;

            _suppressCheckEvents = true;
            _grid.SuspendLayout();
            try
            {
                _grid.Rows.Clear();
                int shown = 0;
                foreach (AppEntry app in _all)
                {
                    if (_filter == 1 && app.Kind != "桌面")
                    {
                        continue;
                    }
                    if (_filter == 2 && app.Kind == "桌面")
                    {
                        continue;
                    }
                    if (keyword.Length > 0 && app.SearchKey.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        continue;
                    }

                    int index = _grid.Rows.Add(new object[] { false, app.Name, app.Version, app.Publisher, app.Kind, app.Scope });
                    _grid.Rows[index].Tag = app;
                    shown++;
                }
                _shown = shown;
            }
            finally
            {
                _suppressCheckEvents = false;
                _grid.ResumeLayout();
            }
            UpdateUiState();
        }

        private void SetAllChecked(bool value)
        {
            if (_busy || _loading)
            {
                return;
            }
            _suppressCheckEvents = true;
            try
            {
                foreach (DataGridViewRow row in _grid.Rows)
                {
                    AppEntry app = row.Tag as AppEntry;
                    if (value && app != null && IsProtected(app))
                    {
                        continue; // 受保护组件不会被全选，需单独点击并确认
                    }
                    row.Cells[0].Value = value;
                }
            }
            finally
            {
                _suppressCheckEvents = false;
            }
            UpdateUiState();
        }

        private int CountSelected()
        {
            int count = 0;
            foreach (DataGridViewRow row in _grid.Rows)
            {
                object value = row.Cells[0].Value;
                if (value is bool && (bool)value)
                {
                    count++;
                }
            }
            return count;
        }

        private void UpdateUiState()
        {
            if (IsDisposed)
            {
                return;
            }
            bool locked = _busy || _loading;
            int selected = CountSelected();

            _refresh.Enabled = !locked;
            _selectAll.Enabled = !locked;
            _clearSelection.Enabled = !locked;
            _filterAll.Enabled = !_busy;
            _filterDesktop.Enabled = !_busy;
            _filterStore.Enabled = !_busy;

            _uninstall.Text = selected > 0 ? "卸载选中 (" + selected + ")" : "卸载选中";
            _uninstall.Enabled = selected > 0 && !locked;

            bool showEmpty = _shown == 0;
            if (_empty.Visible != showEmpty)
            {
                _empty.Visible = showEmpty;
            }
            if (showEmpty)
            {
                _empty.BringToFront();
                UpdateEmptyText();
                _cursorTimer.Enabled = !_loading;
            }
            else
            {
                _cursorTimer.Enabled = false;
            }

            string status;
            Color dot;
            bool marquee;
            if (_busy)
            {
                status = "正在卸载 " + _uninstallCurrent + "（" + _uninstallDone + "/" + _uninstallTotal + "）";
                dot = Theme.Warning;
                marquee = true;
            }
            else if (_loading)
            {
                status = "正在扫描已安装应用…";
                dot = Theme.Warning;
                marquee = true;
            }
            else
            {
                status = "就绪 · Ctrl+F 搜索 · F5 刷新";
                dot = Theme.Green;
                marquee = false;
            }
            _status.SetState(status, dot, marquee);
            _status.SetStats(string.Format("TOTAL {0}   SHOWN {1}   SELECTED {2}", _all.Count, _shown, selected));
            _listHeader.Invalidate();
        }

        private void UpdateEmptyText()
        {
            if (_loading)
            {
                _empty.Text = "> 正在扫描已安装应用…";
            }
            else
            {
                _empty.Text = "> 没有匹配的应用 " + (_emptyBlink ? "█" : " ");
            }
        }

        // ---------- 受保护组件（系统保留 / 运行库框架） ----------

        private static bool IsProtected(AppEntry app)
        {
            return app.Kind == "系统" || app.Kind == "框架";
        }

        private static string ProtectionReason(AppEntry app)
        {
            if (app.Kind == "系统")
            {
                return "Windows 保留的系统组件（NonRemovable），系统通常不允许移除，强行卸载可能导致对应功能失效、系统界面异常。";
            }
            if (app.Kind == "框架")
            {
                return "运行库 / 依赖框架包，多个 Store 应用共享使用，移除后依赖它的应用可能无法启动或崩溃。";
            }
            return string.Empty;
        }

        private bool AskProtected(AppEntry app)
        {
            bool system = app.Kind == "系统";
            StringBuilder body = new StringBuilder();
            body.AppendLine("你选择的是受保护组件：");
            body.AppendLine();
            body.AppendLine("  ▸ " + app.Name + "  [" + app.Kind + "]");
            if (app.PackageName.Length > 0 && app.PackageName != app.Name)
            {
                body.AppendLine("    包名：" + app.PackageName);
            }
            body.AppendLine();
            body.AppendLine("原因：" + ProtectionReason(app));
            body.AppendLine();
            body.AppendLine("确定仍要选择并卸载它吗？");
            return GeekDialog.Confirm(this,
                system ? "受保护组件 · 系统保留" : "受保护组件 · 运行库/框架",
                body.ToString(), "仍要选择", true);
        }

        private void ConfirmProtectedSelection(DataGridViewRow row, AppEntry app)
        {
            if (IsDisposed || Disposing || _busy)
            {
                return;
            }
            try
            {
                if (!_grid.Rows.Contains(row))
                {
                    return;
                }
            }
            catch (Exception)
            {
                return;
            }
            if (AskProtected(app))
            {
                app.ProtectionAcknowledged = true;
                if (_grid.Rows.Contains(row))
                {
                    _suppressCheckEvents = true;
                    try
                    {
                        row.Cells[0].Value = true;
                    }
                    finally
                    {
                        _suppressCheckEvents = false;
                    }
                }
                UpdateUiState();
            }
        }

        private void OnFormKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F)
            {
                FocusSearch();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F5)
            {
                if (!_busy)
                {
                    LoadApps();
                }
                e.Handled = true;
            }
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            if (_busy)
            {
                e.Cancel = true;
            }
        }

        // ---------- 卸载 ----------

        private async void OnUninstallClick(object sender, EventArgs e)
        {
            if (_busy || _loading)
            {
                return;
            }

            List<AppEntry> selected = new List<AppEntry>();
            foreach (DataGridViewRow row in _grid.Rows)
            {
                object value = row.Cells[0].Value;
                if (value is bool && (bool)value && row.Tag is AppEntry)
                {
                    selected.Add((AppEntry)row.Tag);
                }
            }

            if (selected.Count == 0)
            {
                return;
            }

            StringBuilder confirm = new StringBuilder();
            confirm.AppendLine("即将卸载以下 " + selected.Count + " 个应用：");
            confirm.AppendLine();
            foreach (AppEntry app in selected)
            {
                confirm.AppendLine("  ▸ " + app.Name + "  [" + app.Kind + "]");
            }

            int protectedCount = 0;
            foreach (AppEntry app in selected)
            {
                if (IsProtected(app))
                {
                    protectedCount++;
                }
            }
            if (protectedCount > 0)
            {
                confirm.AppendLine();
                confirm.AppendLine("！所选包含 " + protectedCount + " 个受保护组件：");
                foreach (AppEntry app in selected)
                {
                    if (IsProtected(app))
                    {
                        confirm.AppendLine("  ▸ " + app.Name + "（" + app.Kind + "）— " + ProtectionReason(app));
                    }
                }
            }
            confirm.AppendLine();
            confirm.AppendLine("卸载后无法自动还原，确定继续？");

            if (!GeekDialog.Confirm(this, "确认卸载", confirm.ToString(), "卸载 " + selected.Count + " 项", protectedCount > 0))
            {
                return;
            }

            bool silent = _silent.Checked;
            bool provisioned = _provisioned.Checked;

            _busy = true;
            _uninstallTotal = selected.Count;
            _uninstallDone = 0;
            _uninstallCurrent = string.Empty;
            UpdateUiState();

            int ok = 0;
            StringBuilder failures = new StringBuilder();

            try
            {
                await Task.Run(delegate
                {
                    for (int i = 0; i < selected.Count; i++)
                    {
                        AppEntry app = selected[i];
                        string appName = app.Name;
                        int order = i + 1;
                        PostToUi(delegate
                        {
                            _uninstallCurrent = appName;
                            _uninstallDone = order;
                            UpdateUiState();
                        });

                        ProcResult run = (app.Kind == "桌面")
                            ? UninstallDesktopApp(app, silent)
                            : RemoveStoreApp(app, provisioned);

                        if (run.ExitCode == 0 || run.ExitCode == 3010 || run.ExitCode == 1641)
                        {
                            ok++;
                        }
                        else
                        {
                            string detail = run.Output.Trim();
                            if (detail.Length > 200)
                            {
                                detail = detail.Substring(0, 200) + "...";
                            }
                            failures.AppendLine("  ▸ " + appName + " → 退出码 " + run.ExitCode
                                + (detail.Length > 0 ? "：" + detail : string.Empty));
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                failures.AppendLine("  ▸ 内部错误：" + ex.Message);
            }

            if (IsDisposed)
            {
                return;
            }

            _busy = false;
            _uninstallCurrent = string.Empty;
            UpdateUiState();

            StringBuilder result = new StringBuilder();
            result.AppendFormat("成功 {0} 个，失败 {1} 个。", ok, selected.Count - ok);
            if (failures.Length > 0)
            {
                result.AppendLine();
                result.AppendLine();
                result.Append(failures.ToString().TrimEnd());
            }
            result.AppendLine();
            result.AppendLine();
            result.Append("部分卸载程序会另起进程并立即返回，请确认列表已刷新。");

            GeekDialog.Info(this, "卸载结果", result.ToString(), failures.Length > 0);
            LoadApps();
        }

        private static ProcResult UninstallDesktopApp(AppEntry app, bool silent)
        {
            string fileName;
            string arguments;

            if (!string.IsNullOrEmpty(app.MsiGuid))
            {
                fileName = "msiexec.exe";
                arguments = "/x " + app.MsiGuid + " /qn /norestart";
            }
            else
            {
                string command = app.Uninstall;
                if (command.Length == 0 || (silent && app.QuietUninstall.Length > 0))
                {
                    command = app.QuietUninstall;
                }
                SplitCommandLine(command, out fileName, out arguments);
            }

            return RunProcess(fileName, arguments);
        }

        private static ProcResult RemoveStoreApp(AppEntry app, bool includeProvisioned)
        {
            ProcResult removed = RunPowerShell(WrapPowerShell(
                "Remove-AppxPackage -Package '" + EscapePowerShell(app.PackageFullName) + "'"));
            if (!includeProvisioned || removed.ExitCode != 0)
            {
                return removed;
            }

            string identity = app.PackageName.Length > 0 ? app.PackageName : app.Name;
            ProcResult provisioned = RunPowerShell(WrapPowerShell(
                "Get-AppxProvisionedPackage -Online | Where-Object { $_.DisplayName -like '*"
                + EscapePowerShell(identity) + "*' } | Remove-AppxProvisionedPackage -Online"));

            if (provisioned.ExitCode != 0)
            {
                return new ProcResult(provisioned.ExitCode, "当前用户已移除，但预装包移除失败：" + provisioned.Output);
            }
            return removed;
        }

        // ---------- 进程 / PowerShell ----------

        private static ProcResult RunProcess(string fileName, string arguments)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(Environment.ExpandEnvironmentVariables(fileName), arguments);
                psi.UseShellExecute = false;
                using (Process process = Process.Start(psi))
                {
                    process.WaitForExit();
                    return new ProcResult(process.ExitCode, string.Empty);
                }
            }
            catch (Exception ex)
            {
                return new ProcResult(-1, ex.Message);
            }
        }

        private static ProcResult RunPowerShell(string script)
        {
            string encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));

            ProcessStartInfo psi = new ProcessStartInfo("powershell.exe",
                "-NoProfile -NonInteractive -ExecutionPolicy Bypass -EncodedCommand " + encoded);
            psi.UseShellExecute = false;
            psi.RedirectStandardOutput = true;
            psi.CreateNoWindow = true;
            psi.StandardOutputEncoding = new UTF8Encoding(false);

            try
            {
                using (Process process = Process.Start(psi))
                {
                    string output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();
                    return new ProcResult(process.ExitCode, output);
                }
            }
            catch (Exception ex)
            {
                return new ProcResult(-1, ex.Message);
            }
        }

        private static string WrapPowerShell(string body)
        {
            return "[Console]::OutputEncoding = New-Object System.Text.UTF8Encoding $false; "
                + "$ErrorActionPreference = 'Stop'; try { " + body
                + " } catch { Write-Output ('ERROR: ' + $_.Exception.Message); exit 1 }";
        }

        private static string EscapePowerShell(string value)
        {
            return (value ?? string.Empty).Replace("'", "''");
        }

        // ---------- 小工具 ----------

        private static void SplitCommandLine(string commandLine, out string fileName, out string arguments)
        {
            string text = (commandLine ?? string.Empty).Trim();

            if (text.Length > 0 && text[0] == '"')
            {
                int end = text.IndexOf('"', 1);
                if (end > 0)
                {
                    fileName = text.Substring(1, end - 1);
                    arguments = text.Substring(end + 1).Trim();
                    return;
                }
            }

            int exeIndex = text.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
            if (exeIndex >= 0)
            {
                fileName = text.Substring(0, exeIndex + 4);
                arguments = text.Substring(exeIndex + 4).Trim();
                return;
            }

            fileName = text;
            arguments = string.Empty;
        }

        private static IEnumerable<string> SplitLines(string text)
        {
            return (text ?? string.Empty).Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        }

        private static string GetStringValue(RegistryKey key, string name)
        {
            object value = key.GetValue(name);
            return value == null ? string.Empty : Convert.ToString(value).Trim();
        }

        private static int GetIntValue(RegistryKey key, string name)
        {
            object value = key.GetValue(name);
            if (value == null)
            {
                return 0;
            }
            try
            {
                return Convert.ToInt32(value);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        private static bool IsGuid(string text)
        {
            if (text == null || text.Length != 38 || text[0] != '{' || text[37] != '}')
            {
                return false;
            }
            Guid parsed;
            return Guid.TryParse(text, out parsed);
        }
    }
}
