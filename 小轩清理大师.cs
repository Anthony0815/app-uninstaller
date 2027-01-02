using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace XiaoXuanCleaner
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

        public event EventHandler CheckedChanged;

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    Invalidate();
                    OnCheckedChanged(EventArgs.Empty);
                }
            }
        }

        private void OnCheckedChanged(EventArgs e)
        {
            EventHandler handler = CheckedChanged;
            if (handler != null) handler(this, e);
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

    // ---------- 可读名称：把包名 / 技术名翻译成普通用户能看懂的显示名 ----------

    internal static class FriendlyCatalog
    {
        private static readonly Dictionary<string, string> ExactPackages = BuildExactPackages();
        private static readonly Dictionary<string, string> ExactDesktop = BuildExactDesktop();
        private static readonly Dictionary<string, string> PythonParts = BuildPythonParts();

        public static string Resolve(string raw, string packageName, string kind)
        {
            string value;
            if (!string.IsNullOrEmpty(packageName) && ExactPackages.TryGetValue(packageName, out value))
            {
                return value;
            }
            if (!string.IsNullOrEmpty(packageName))
            {
                string ruled = RuleByPackage(packageName);
                if (ruled.Length > 0)
                {
                    return ruled;
                }
            }
            string text = raw ?? string.Empty;
            if (text.Length > 0 && ExactDesktop.TryGetValue(text, out value))
            {
                return value;
            }
            string ruledRaw = RuleByRaw(text);
            if (ruledRaw.Length > 0)
            {
                return ruledRaw;
            }
            return TechnicalFallback(text, kind);
        }

        private static string RuleByPackage(string name)
        {
            Match m;
            m = Regex.Match(name, @"^Microsoft\.WindowsAppRuntime\.(\d+(?:\.\d+)?)$");
            if (m.Success) return "Windows 应用运行时 " + m.Groups[1].Value + "（组件库）";
            m = Regex.Match(name, @"^Microsoft\.WindowsAppRuntime\.CBS\.(.+)$");
            if (m.Success) return "Windows 应用运行时 CBS " + m.Groups[1].Value + "（系统组件库）";
            m = Regex.Match(name, @"^Microsoft\.WinAppRuntime\.DDLM\.(.+)$");
            if (m.Success) return "Windows 应用运行时 DDLM（组件）";
            m = Regex.Match(name, @"^MicrosoftCorporationII\.WinAppRuntime\.Main\.(.+)$");
            if (m.Success) return "Windows 应用运行时主组件 " + m.Groups[1].Value;
            if (name == "MicrosoftCorporationII.WinAppRuntime.Singleton") return "Windows 应用运行时单例组件";
            m = Regex.Match(name, @"^Microsoft\.UI\.Xaml\.(\d+(?:\.\d+)?)$");
            if (m.Success) return "WinUI XAML 界面组件库 " + m.Groups[1].Value;
            if (name == "Microsoft.UI.Xaml.CBS") return "WinUI XAML 界面组件库（系统）";
            if (name == "Microsoft.VCLibs.140.00") return "Microsoft Visual C++ UWP 运行库";
            if (name == "Microsoft.VCLibs.140.00.UWPDesktop") return "Microsoft Visual C++ UWP 桌面运行库";
            m = Regex.Match(name, @"^Microsoft\.NET\.Native\.Framework\.(.+)$");
            if (m.Success) return "Microsoft .NET Native 框架包 " + m.Groups[1].Value;
            m = Regex.Match(name, @"^Microsoft\.NET\.Native\.Runtime\.(.+)$");
            if (m.Success) return "Microsoft .NET Native 运行时包 " + m.Groups[1].Value;
            if (name == "Microsoft.Services.Store.Engagement") return "Microsoft Store 互动组件";
            if (name.StartsWith("Microsoft.Ink.Handwriting.", StringComparison.OrdinalIgnoreCase))
            {
                return "微软手写识别组件（" + name.Substring("Microsoft.Ink.Handwriting.".Length) + "）";
            }
            if (name.StartsWith("OpenAI.CodexPrimaryRuntime", StringComparison.OrdinalIgnoreCase))
            {
                return "Codex 主运行时（组件库）";
            }
            m = Regex.Match(name, @"^Microsoft\.AIFabric\.CBS\.(.+)$");
            if (m.Success) return "Windows AI 组件库 " + m.Groups[1].Value;
            if (name == "Microsoft.Windows.AugLoop.CBS") return "Windows 后台更新组件（AugLoop）";
            return string.Empty;
        }

        private static string RuleByRaw(string raw)
        {
            if (raw.Length == 0)
            {
                return string.Empty;
            }
            Match m;
            m = Regex.Match(raw, @"^Python ([\d.]+) (.+?) \((64-bit|32-bit)\)$");
            if (m.Success)
            {
                string part;
                if (!PythonParts.TryGetValue(m.Groups[2].Value, out part))
                {
                    part = m.Groups[2].Value;
                }
                return "Python " + m.Groups[1].Value + " 组件：" + part + "（" + (m.Groups[3].Value == "64-bit" ? "64 位" : "32 位") + "）";
            }
            m = Regex.Match(raw, @"^Python ([\d.]+) \((64-bit|32-bit)\)$");
            if (m.Success)
            {
                return "Python " + m.Groups[1].Value + "（" + (m.Groups[2].Value == "64-bit" ? "64 位" : "32 位") + "）";
            }
            if (raw == "Python Launcher") return "Python 启动器";
            m = Regex.Match(raw, @"^TAP-Windows (.+)$");
            if (m.Success) return "TAP-Windows 虚拟网卡驱动 " + m.Groups[1].Value;
            m = Regex.Match(raw, @"^Microsoft \.NET Runtime - (.+) \(x64\)$");
            if (m.Success) return "Microsoft .NET 运行时 " + m.Groups[1].Value + "（x64）";
            m = Regex.Match(raw, @"^Microsoft \.NET Host - (.+) \(x64\)$");
            if (m.Success) return "Microsoft .NET 运行时主机 " + m.Groups[1].Value + "（x64）";
            m = Regex.Match(raw, @"^Microsoft \.NET Host FX Resolver - (.+) \(x64\)$");
            if (m.Success) return "Microsoft .NET 主机 FX 解析器 " + m.Groups[1].Value + "（x64）";
            m = Regex.Match(raw, @"^Microsoft Visual C\+\+ (\d{4})\s+(x64|x86) Redistributable - (.+)$");
            if (m.Success) return "Microsoft Visual C++ " + m.Groups[1].Value + " 运行库（" + m.Groups[2].Value + "）";
            m = Regex.Match(raw, @"^Microsoft Visual C\+\+ v14 Redistributable \((x64|x86)\) - (.+)$");
            if (m.Success) return "Microsoft Visual C++ 2015-2022 运行库（" + m.Groups[1].Value + "）";
            m = Regex.Match(raw, @"^Microsoft Visual C\+\+ 2022 (X64|X86) (Minimum|Additional) Runtime - (.+)$");
            if (m.Success)
            {
                string part = m.Groups[2].Value == "Minimum" ? "最小运行库" : "附加运行库";
                return "Microsoft Visual C++ 2022 " + part + "（" + m.Groups[1].Value + "）";
            }
            m = Regex.Match(raw, @"^Office 16 Click-to-Run (.+)$");
            if (m.Success)
            {
                string part = m.Groups[1].Value;
                if (part == "Extensibility Component") part = "扩展组件";
                else if (part == "Localization Component") part = "本地化组件";
                return "Office 即点即用组件（" + part + "）";
            }
            if (raw.StartsWith("ASUS ", StringComparison.OrdinalIgnoreCase)) return "华硕 " + raw.Substring(5);
            if (raw.StartsWith("AURA ", StringComparison.OrdinalIgnoreCase)) return "华硕 AURA 灯效组件";
            return string.Empty;
        }

        private static string TechnicalFallback(string raw, string kind)
        {
            if (raw.Length == 0 || !LooksTechnical(raw))
            {
                return raw;
            }
            if (kind == "系统") return "Windows 系统组件 · " + raw;
            if (kind == "框架") return "运行库 · " + raw;
            return raw;
        }

        private static bool LooksTechnical(string s)
        {
            bool hasSpace = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c >= 0x4E00) return false;
                if (c == ' ') hasSpace = true;
            }
            return !hasSpace;
        }

        private static Dictionary<string, string> BuildPythonParts()
        {
            Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            d["Documentation"] = "文档";
            d["Executables"] = "可执行文件";
            d["Test Suite"] = "测试套件";
            d["Core Interpreter"] = "核心解释器";
            d["Development Libraries"] = "开发库";
            d["Tcl/Tk Support"] = "Tcl/Tk 支持";
            d["Standard Library"] = "标准库";
            d["pip Bootstrap"] = "pip 引导组件";
            return d;
        }

        private static Dictionary<string, string> BuildExactDesktop()
        {
            Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            // 华硕预装驱动 / 服务组件
            d["AI Noise Cancelation Audio Software"] = "华硕 AI 降噪音频软件";
            d["ASUS Aac_NBDT HAL"] = "华硕音频驱动组件（Aac_NBDT HAL）";
            d["ASUS Aac_GmAcc HAL"] = "华硕音频加速组件（Aac_GmAcc HAL）";
            d["ASUS Ambient HAL"] = "华硕环境光感应组件（Ambient HAL）";
            d["ASUS Mouse HAL"] = "华硕鼠标驱动组件（Mouse HAL）";
            d["ASUS Keyboard HAL"] = "华硕键盘驱动组件（Keyboard HAL）";
            d["ASUS Hotplug Controller"] = "华硕热插拔控制器";
            d["ASUS MS Control"] = "华硕键鼠控制组件（MS Control）";
            d["ASUS Monitor Control"] = "华硕显示器控制组件";
            d["ASUS Smart Display Control"] = "华硕智能显示控制";
            d["ASUS Framework Service"] = "华硕框架服务";
            d["ASUS Update Helper"] = "华硕更新助手";
            d["ASUS Aura SDK"] = "华硕 AURA 灯效 SDK";
            d["AURA Service"] = "华硕 AURA 灯效服务";
            d["AURA lighting effect add-on"] = "华硕 AURA 灯效插件（32 位）";
            d["AURA lighting effect add-on x64"] = "华硕 AURA 灯效插件（64 位）";
            d["Armoury Crate Service"] = "Armoury Crate 奥创中心服务";
            d["ROG Live Service"] = "ROG 玩家国度服务";
            d["GameSDK Service"] = "华硕 GameSDK 游戏服务";
            d["GlideX Service Installer"] = "华硕 GlideX 跨屏服务安装器";
            // 其他技术名
            d["AntiCheatExpert"] = "AntiCheatExpert 反作弊组件";
            d["Office 16 Click-to-Run Extensibility Component"] = "Office 即点即用扩展组件";
            d["Office 16 Click-to-Run Localization Component"] = "Office 即点即用本地化组件";
            d["Microsoft 365 - zh-cn"] = "Microsoft 365（中文版）";
            d["Microsoft Edge WebView2 Runtime"] = "Microsoft Edge WebView2 网页运行时";
            d["Microsoft Edge Update"] = "Microsoft Edge 更新服务";
            d["Microsoft Visual Studio Code (User)"] = "Visual Studio Code（用户版）";
            return d;
        }

        private static Dictionary<string, string> BuildExactPackages()
        {
            Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            // Windows 内置应用
            d["Microsoft.WindowsCalculator"] = "计算器";
            d["Microsoft.Paint"] = "画图";
            d["Microsoft.WindowsNotepad"] = "记事本";
            d["Microsoft.Windows.Photos"] = "照片";
            d["Microsoft.ScreenSketch"] = "截图工具";
            d["Microsoft.WindowsTerminal"] = "终端";
            d["Microsoft.WindowsCamera"] = "相机";
            d["Microsoft.ZuneMusic"] = "媒体播放器";
            d["Microsoft.ZuneVideo"] = "电影和电视";
            d["Microsoft.WindowsAlarms"] = "时钟（闹钟）";
            d["Microsoft.WindowsSoundRecorder"] = "录音机";
            d["Microsoft.WindowsMaps"] = "地图";
            d["Microsoft.BingWeather"] = "天气";
            d["Microsoft.BingSearch"] = "必应搜索（网页组件）";
            d["Microsoft.MicrosoftStickyNotes"] = "便笺";
            d["Microsoft.Todos"] = "Microsoft To Do（待办）";
            d["Microsoft.YourPhone"] = "手机连接";
            d["Microsoft.WindowsFeedbackHub"] = "反馈中心";
            d["Microsoft.GetHelp"] = "获取帮助";
            d["Microsoft.MicrosoftSolitaireCollection"] = "纸牌合集";
            d["Microsoft.WindowsStore"] = "Microsoft Store（应用商店）";
            d["Microsoft.StorePurchaseApp"] = "Microsoft Store 购买组件";
            d["Microsoft.DesktopAppInstaller"] = "应用安装程序（winget）";
            d["Microsoft.Windows.SecHealthUI"] = "Windows 安全中心";
            d["Microsoft.6365217CE6EB4"] = "Microsoft Defender 安全中心";
            d["Windows.CBSPreview"] = "系统预览组件（CBS）";
            d["windows.immersivecontrolpanel"] = "Windows 设置";
            d["Windows.PrintDialog"] = "打印对话框";
            d["Microsoft.Windows.CapturePicker"] = "截图选择器";
            d["Microsoft.Windows.PinningConfirmationDialog"] = "固定确认对话框";
            d["Microsoft.Windows.XGpuEjectDialog"] = "显卡弹出对话框";
            // Windows 系统组件（受保护）
            d["Microsoft.Windows.StartMenuExperienceHost"] = "开始菜单组件";
            d["Microsoft.Windows.ShellExperienceHost"] = "桌面外壳组件（系统界面）";
            d["Microsoft.Windows.Search"] = "Windows 搜索";
            d["Microsoft.Windows.CloudExperienceHost"] = "Windows 云体验组件";
            d["Microsoft.Windows.ContentDeliveryManager"] = "系统内容管理（锁屏/推荐）";
            d["Microsoft.Windows.OOBENetworkCaptivePortal"] = "网络登录组件（OOBE）";
            d["Microsoft.Windows.OOBENetworkConnectionFlow"] = "联网流程组件（OOBE）";
            d["Microsoft.Windows.Apprep.ChxApp"] = "应用就绪组件（ChxApp）";
            d["Microsoft.Windows.PrintQueueActionCenter"] = "打印队列组件";
            d["Microsoft.Windows.NarratorQuickStart"] = "讲述人入门";
            d["Microsoft.Windows.ParentalControls"] = "家长控制组件";
            d["Microsoft.Windows.PeopleExperienceHost"] = "人脉组件";
            d["Microsoft.ECApp"] = "Windows 辅助组件（ECApp）";
            d["Microsoft.LockApp"] = "锁屏界面";
            d["Microsoft.AAD.BrokerPlugin"] = "微软账户登录插件";
            d["Microsoft.AccountsControl"] = "微软账户控制组件";
            d["Microsoft.AsyncTextService"] = "异步文本输入服务";
            d["Microsoft.BioEnrollment"] = "Windows Hello 生物识别注册";
            d["Microsoft.CredDialogHost"] = "凭据对话框组件";
            d["Microsoft.MicrosoftEdgeDevToolsClient"] = "Edge 开发者工具客户端";
            d["Microsoft.Win32WebViewHost"] = "网页视图宿主（系统）";
            d["MicrosoftXboxGameCallableUI"] = "Xbox 游戏界面组件";
            d["Microsoft.XboxGameCallableUI"] = "Xbox 游戏界面组件";
            d["Microsoft.Xbox.TCUI"] = "Xbox 界面组件";
            d["Microsoft.XboxIdentityProvider"] = "Xbox 登录组件";
            d["Microsoft.XboxSpeechToTextOverlay"] = "Xbox 语音转文字组件";
            d["MicrosoftWindows.Client.Photon"] = "Windows 核心界面组件";
            d["MicrosoftWindows.Client.CBS"] = "Windows 任务栏/开始菜单组件";
            d["MicrosoftWindows.Client.Core"] = "Windows 核心组件";
            d["MicrosoftWindows.Client.CoreAI"] = "Windows AI 组件";
            d["MicrosoftWindows.Client.FileExp"] = "文件资源管理器组件";
            d["MicrosoftWindows.Client.OOBE"] = "Windows 初始设置组件";
            d["MicrosoftWindows.Client.WebExperience"] = "Windows 网页体验包（小组件）";
            d["MicrosoftWindows.CrossDevice"] = "跨设备互联组件";
            d["MicrosoftWindows.UndockedDevKit"] = "Windows 开发工具包（UDK）";
            d["MicrosoftWindows.Speech.zh-CN.1"] = "中文（简体）语音包";
            d["Microsoft.LanguageExperiencePackzh-CN"] = "中文（简体）本地体验包";
            d["MicrosoftWindows.NarratorExtension-OutlookWebApp"] = "讲述人扩展（Outlook 网页版）";
            d["MicrosoftWindows.NarratorExtension-Word"] = "讲述人扩展（Word）";
            d["Microsoft.Windows.AugLoop.CBS"] = "Windows 后台更新组件（AugLoop）";
            d["MicrosoftWindows.57242383.Tasbar"] = "Windows 任务栏组件（Tasbar）";
            d["MicrosoftWindows.61869836.InpApp"] = "Windows 输入组件（InpApp）";
            d["MicrosoftWindows.61869721.Livtop"] = "Windows 桌面组件（Livtop）";
            d["MicrosoftWindows.61869722.Speion"] = "Windows 语音组件（Speion）";
            d["MicrosoftWindows.61869720.Voiess"] = "Windows 语音组件（Voiess）";
            d["Microsoft.Ink.Handwriting.Main.zh-Hans.1.0"] = "微软手写识别组件（简体中文）";
            d["Microsoft.Ink.Handwriting.zh-Hans.1.0"] = "微软手写识别数据（简体中文）";
            // 普通 Store 应用
            d["Microsoft.OutlookForWindows"] = "Outlook（邮件）";
            d["MSTeams"] = "Microsoft Teams（协作）";
            d["Microsoft.GamingApp"] = "Xbox";
            d["Microsoft.XboxGamingOverlay"] = "Xbox Game Bar（游戏栏）";
            d["Microsoft.Windows.DevHome"] = "Dev Home（开发主页）";
            d["Microsoft.PowerAutomateDesktop"] = "Power Automate（自动化）";
            d["Microsoft.MicrosoftPCManager"] = "Microsoft PC 管家";
            d["Microsoft.OneDriveSync"] = "OneDrive（云盘）";
            d["MicrosoftCorporationII.MicrosoftFamily"] = "Microsoft Family（家庭）";
            d["MicrosoftCorporationII.QuickAssist"] = "Quick Assist（远程协助）";
            d["Clipchamp.Clipchamp"] = "Clipchamp（视频剪辑）";
            d["Microsoft.WidgetsPlatformRuntime"] = "小组件平台运行时";
            d["Microsoft.ApplicationCompatibilityEnhancements"] = "应用兼容性增强组件";
            d["Microsoft.StartExperiencesApp"] = "Windows 推荐内容组件";
            d["Microsoft.HEIFImageExtension"] = "HEIF 图片解码扩展";
            d["Microsoft.HEVCVideoExtension"] = "HEVC 视频解码扩展";
            d["Microsoft.WebpImageExtension"] = "WebP 图片解码扩展";
            d["Microsoft.RawImageExtension"] = "RAW 图片解码扩展";
            d["Microsoft.AVCEncoderVideoExtension"] = "AVC 视频编码扩展";
            d["Microsoft.VP9VideoExtensions"] = "VP9 视频解码扩展";
            d["Microsoft.WebMediaExtensions"] = "网页媒体扩展";
            d["NVIDIACorp.NVIDIAControlPanel"] = "NVIDIA 控制面板";
            d["RealtekSemiconductorCorp.RealtekAudioControl"] = "Realtek 音频控制台";
            d["BaiduNetdisk.DesktopSyncClient"] = "百度网盘（同步组件）";
            d["Microsoft.VisualStudioCode"] = "Visual Studio Code";
            d["OpenAI.Codex"] = "ChatGPT（OpenAI）";
            d["AppUp.IntelOptaneMemoryandStorageManagement"] = "英特尔 傲腾内存与存储管理";
            d["AppUp.IntelArcSoftware"] = "英特尔 显卡软件（Arc）";
            d["DolbyLaboratories.DolbyAccess"] = "Dolby Access（杜比音效）";
            d["DolbyLaboratories.DolbyDigitalPlusDecoderOEM"] = "Dolby Digital Plus 音频解码器";
            d["B9ECED6F.ScreenPadMaster"] = "华硕 ScreenPad 副屏组件";
            d["B9ECED6F.ASUSPCAssistant"] = "华硕电脑管家";
            d["B9ECED6F.Glidex"] = "华硕 GlideX 跨屏协作";
            d["B9ECED6F.ArmouryCrate"] = "Armoury Crate 奥创中心";
            d["ASUS.PersonalStorage.ShellExt"] = "华硕个人存储扩展（资源管理器）";
            d["Microsoft.Winget.Source"] = "winget 软件源（Windows 包管理器）";
            // 伴随组件 / Sparse Package
            d["3AD8A913.49937325EFC59"] = "百度网盘 服务组件";
            d["ASUSAmbientHAL64"] = "Armoury Crate 组件（华硕环境光）";
            d["qqextension"] = "QQ 扩展组件";
            d["wpsappext1"] = "WPS 扩展组件 1";
            d["wpsappext2"] = "WPS 扩展组件 2";
            d["wpsappext3"] = "WPS 扩展组件 3";
            d["ksystemsharehostzhCN"] = "WPS 系统分享组件";
            d["WeixinShare"] = "微信 分享组件";
            d["WorkBuddyShareTarget"] = "WorkBuddy 分享组件";
            d["Microsoft.Office.ActionsServer"] = "Office 后台操作组件";
            d["Microsoft.OfficePushNotificationUtility"] = "Office 推送通知组件";
            d["aimgr"] = "Microsoft 365 本地 AI 管理器";
            d["903DB504.store"] = "腾讯视频 极速播放组件";
            return d;
        }
    }

    // ---------- 迷你 JSON 解析 / 序列化（无第三方依赖） ----------

    internal static class MiniJson
    {
        public static object Parse(string text)
        {
            int i = 0;
            return ParseValue(text ?? string.Empty, ref i);
        }

        private static void SkipWs(string s, ref int i)
        {
            while (i < s.Length && (s[i] == ' ' || s[i] == '\t' || s[i] == '\r' || s[i] == '\n')) i++;
        }

        private static object ParseValue(string s, ref int i)
        {
            SkipWs(s, ref i);
            if (i >= s.Length) return null;
            char c = s[i];
            if (c == '{') return ParseObject(s, ref i);
            if (c == '[') return ParseArray(s, ref i);
            if (c == '"') return ParseString(s, ref i);
            if (c == 't' && string.CompareOrdinal(s, i, "true", 0, 4) == 0) { i += 4; return true; }
            if (c == 'f' && string.CompareOrdinal(s, i, "false", 0, 5) == 0) { i += 5; return false; }
            if (c == 'n' && string.CompareOrdinal(s, i, "null", 0, 4) == 0) { i += 4; return null; }
            return ParseNumber(s, ref i);
        }

        private static string ParseString(string s, ref int i)
        {
            StringBuilder sb = new StringBuilder();
            i++;
            while (i < s.Length)
            {
                char c = s[i++];
                if (c == '"') break;
                if (c != '\\') { sb.Append(c); continue; }
                if (i >= s.Length) break;
                char e = s[i++];
                if (e == 'n') sb.Append('\n');
                else if (e == 'r') sb.Append('\r');
                else if (e == 't') sb.Append('\t');
                else if (e == 'b') sb.Append('\b');
                else if (e == 'f') sb.Append('\f');
                else if (e == 'u' && i + 4 <= s.Length)
                {
                    int code;
                    if (int.TryParse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out code)) sb.Append((char)code);
                    i += 4;
                }
                else sb.Append(e);
            }
            return sb.ToString();
        }

        private static object ParseNumber(string s, ref int i)
        {
            int start = i;
            while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
            double d;
            if (double.TryParse(s.Substring(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture, out d)) return d;
            return null;
        }

        private static List<object> ParseArray(string s, ref int i)
        {
            List<object> list = new List<object>();
            i++;
            SkipWs(s, ref i);
            if (i < s.Length && s[i] == ']') { i++; return list; }
            while (i < s.Length)
            {
                list.Add(ParseValue(s, ref i));
                SkipWs(s, ref i);
                if (i >= s.Length) break;
                if (s[i] == ',') { i++; continue; }
                if (s[i] == ']') { i++; break; }
                i++;
            }
            return list;
        }

        private static Dictionary<string, object> ParseObject(string s, ref int i)
        {
            Dictionary<string, object> dict = new Dictionary<string, object>();
            i++;
            SkipWs(s, ref i);
            if (i < s.Length && s[i] == '}') { i++; return dict; }
            while (i < s.Length)
            {
                SkipWs(s, ref i);
                if (i >= s.Length || s[i] != '"') break;
                string key = ParseString(s, ref i);
                SkipWs(s, ref i);
                if (i < s.Length && s[i] == ':') i++;
                dict[key] = ParseValue(s, ref i);
                SkipWs(s, ref i);
                if (i >= s.Length) break;
                if (s[i] == ',') { i++; continue; }
                if (s[i] == '}') { i++; break; }
                i++;
            }
            return dict;
        }

        public static string Escape(string s)
        {
            if (s == null) return string.Empty;
            StringBuilder sb = new StringBuilder(s.Length + 16);
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    default:
                        if (c < 32) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }

        public static string Serialize(object value)
        {
            if (value == null) return "null";
            string s = value as string;
            if (s != null) return "\"" + Escape(s) + "\"";
            if (value is bool) return (bool)value ? "true" : "false";
            if (value is double) return ((double)value).ToString("R", CultureInfo.InvariantCulture);
            if (value is float || value is int || value is long) return Convert.ToString(value, CultureInfo.InvariantCulture);
            Dictionary<string, object> dict = value as Dictionary<string, object>;
            if (dict != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append('{');
                bool first = true;
                foreach (KeyValuePair<string, object> kv in dict)
                {
                    if (!first) sb.Append(',');
                    first = false;
                    sb.Append('"').Append(Escape(kv.Key)).Append("\":").Append(Serialize(kv.Value));
                }
                sb.Append('}');
                return sb.ToString();
            }
            List<object> list = value as List<object>;
            if (list != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append('[');
                for (int i = 0; i < list.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(Serialize(list[i]));
                }
                sb.Append(']');
                return sb.ToString();
            }
            return "\"" + Escape(value.ToString()) + "\"";
        }

        public static Dictionary<string, object> AsObject(object o) { return o as Dictionary<string, object>; }
        public static List<object> AsArray(object o) { return o as List<object>; }

        public static Dictionary<string, object> GetDict(Dictionary<string, object> o, string key)
        {
            object v;
            if (o != null && o.TryGetValue(key, out v)) return v as Dictionary<string, object>;
            return null;
        }

        public static List<object> GetList(Dictionary<string, object> o, string key)
        {
            object v;
            if (o != null && o.TryGetValue(key, out v)) return v as List<object>;
            return null;
        }

        public static string GetString(Dictionary<string, object> o, string key)
        {
            object v;
            if (o != null && o.TryGetValue(key, out v) && v != null)
            {
                string s = v as string;
                if (s != null) return s;
                return Convert.ToString(v, CultureInfo.InvariantCulture);
            }
            return string.Empty;
        }
    }

    // ---------- AI 配置（保存在本机 %APPDATA%\小轩清理大师\ai.cfg） ----------

    internal sealed class AiPreset
    {
        public string Name;
        public string Protocol;
        public string BaseUrl;
        public string Model;

        public AiPreset(string name, string protocol, string baseUrl, string model)
        {
            Name = name; Protocol = protocol; BaseUrl = baseUrl; Model = model;
        }
    }

    internal sealed class AiConfig
    {
        public string PresetName = "DeepSeek";
        public string Protocol = "openai";
        public string BaseUrl = "https://api.deepseek.com/v1";
        public string Model = "deepseek-chat";
        public string ApiKey = string.Empty;
        public int MaxSteps = 12;
        public int TimeoutSeconds = 90;

        public static List<AiPreset> GetPresets()
        {
            List<AiPreset> list = new List<AiPreset>();
            list.Add(new AiPreset("DeepSeek", "openai", "https://api.deepseek.com/v1", "deepseek-chat"));
            list.Add(new AiPreset("OpenAI", "openai", "https://api.openai.com/v1", "gpt-4o-mini"));
            list.Add(new AiPreset("通义千问（阿里云百炼）", "openai", "https://dashscope.aliyuncs.com/compatible-mode/v1", "qwen-plus"));
            list.Add(new AiPreset("Kimi（月之暗面）", "openai", "https://api.moonshot.cn/v1", "moonshot-v1-8k"));
            list.Add(new AiPreset("智谱 GLM", "openai", "https://open.bigmodel.cn/api/paas/v4", "glm-4-flash"));
            list.Add(new AiPreset("硅基流动 SiliconFlow", "openai", "https://api.siliconflow.cn/v1", "deepseek-ai/DeepSeek-V3"));
            list.Add(new AiPreset("OpenRouter", "openai", "https://openrouter.ai/api/v1", "openai/gpt-4o-mini"));
            list.Add(new AiPreset("Ollama 本地模型", "openai", "http://localhost:11434/v1", "qwen2.5:7b"));
            list.Add(new AiPreset("Anthropic Claude", "anthropic", "https://api.anthropic.com", "claude-sonnet-4-5"));
            list.Add(new AiPreset("自定义", "openai", string.Empty, string.Empty));
            return list;
        }

        public static string ConfigDir()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "小轩清理大师");
        }

        public static string ConfigPath()
        {
            return Path.Combine(ConfigDir(), "ai.cfg");
        }

        public static bool IsLocalUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;
            return url.IndexOf("localhost", StringComparison.OrdinalIgnoreCase) >= 0
                || url.IndexOf("127.0.0.1", StringComparison.Ordinal) >= 0;
        }

        public bool IsConfigured
        {
            get { return BaseUrl.Trim().Length > 0 && Model.Trim().Length > 0 && (ApiKey.Trim().Length > 0 || IsLocalUrl(BaseUrl)); }
        }

        public static AiConfig Load()
        {
            AiConfig cfg = new AiConfig();
            try
            {
                string path = ConfigPath();
                if (!File.Exists(path)) return cfg;
                foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
                {
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim();
                    string v = line.Substring(eq + 1).Trim();
                    if (k == "preset") cfg.PresetName = v;
                    else if (k == "protocol") cfg.Protocol = v;
                    else if (k == "baseUrl") cfg.BaseUrl = v;
                    else if (k == "model") cfg.Model = v;
                    else if (k == "apiKey") cfg.ApiKey = v;
                    else if (k == "maxSteps") { int n; if (int.TryParse(v, out n) && n > 0) cfg.MaxSteps = Math.Min(n, 30); }
                    else if (k == "timeout") { int n; if (int.TryParse(v, out n) && n > 0) cfg.TimeoutSeconds = Math.Max(10, Math.Min(n, 300)); }
                }
            }
            catch (Exception)
            {
            }
            return cfg;
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(ConfigDir());
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("preset=" + PresetName);
                sb.AppendLine("protocol=" + Protocol);
                sb.AppendLine("baseUrl=" + BaseUrl);
                sb.AppendLine("model=" + Model);
                sb.AppendLine("apiKey=" + ApiKey);
                sb.AppendLine("maxSteps=" + MaxSteps);
                sb.AppendLine("timeout=" + TimeoutSeconds);
                File.WriteAllText(ConfigPath(), sb.ToString(), new UTF8Encoding(false));
            }
            catch (Exception)
            {
            }
        }
    }

    // ---------- Agent 消息 / 工具调用 / AI 客户端 ----------

    internal sealed class AgentToolCall
    {
        public string Id = string.Empty;
        public string Name = string.Empty;
        public string Arguments = "{}";
    }

    internal sealed class ChatReply
    {
        public string Text = string.Empty;
        public List<AgentToolCall> Calls = new List<AgentToolCall>();
        public string Error = string.Empty;
    }

    internal sealed class AgentMessage
    {
        public string Role = "user"; // user / assistant / tool
        public string Text = string.Empty;
        public List<AgentToolCall> Calls;
        public string ToolCallId = string.Empty;
        public string ToolName = string.Empty;
    }

    internal sealed class AgentToolSpec
    {
        public string Name = string.Empty;
        public string Description = string.Empty;
        public string SchemaJson = "{\"type\":\"object\",\"properties\":{}}";
    }

    internal static class AiClient
    {
        public static ChatReply Chat(AiConfig cfg, string systemPrompt, List<AgentMessage> history, List<AgentToolSpec> tools)
        {
            ChatReply reply = new ChatReply();
            bool anthropic = string.Equals(cfg.Protocol, "anthropic", StringComparison.OrdinalIgnoreCase);
            string url;
            string body;
            Dictionary<string, string> headers = new Dictionary<string, string>();
            try
            {
                string b = (cfg.BaseUrl ?? string.Empty).Trim().TrimEnd('/');
                if (anthropic)
                {
                    if (b.EndsWith("/v1/messages", StringComparison.OrdinalIgnoreCase)) url = b;
                    else if (b.EndsWith("/v1", StringComparison.OrdinalIgnoreCase)) url = b + "/messages";
                    else url = b + "/v1/messages";
                    headers["x-api-key"] = (cfg.ApiKey ?? string.Empty).Trim();
                    headers["anthropic-version"] = "2023-06-01";
                    body = BuildAnthropicBody(cfg, systemPrompt, history, tools);
                }
                else
                {
                    if (b.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase)) url = b;
                    else url = b + "/chat/completions";
                    headers["Authorization"] = "Bearer " + (cfg.ApiKey ?? string.Empty).Trim();
                    body = BuildOpenAiBody(cfg, systemPrompt, history, tools);
                }
            }
            catch (Exception ex)
            {
                reply.Error = "构造请求失败：" + ex.Message;
                return reply;
            }
            string error;
            string response = HttpPost(url, headers, body, Math.Max(10, cfg.TimeoutSeconds) * 1000, out error);
            if (error != null)
            {
                reply.Error = error;
                return reply;
            }
            try
            {
                if (anthropic) ParseAnthropicResponse(response, reply);
                else ParseOpenAiResponse(response, reply);
            }
            catch (Exception ex)
            {
                reply.Error = "解析响应失败：" + ex.Message;
            }
            return reply;
        }

        public static string Ping(AiConfig cfg)
        {
            List<AgentMessage> history = new List<AgentMessage>();
            AgentMessage m = new AgentMessage();
            m.Role = "user";
            m.Text = "请只回复两个字母：OK";
            history.Add(m);
            ChatReply r = Chat(cfg, "你是 API 连接测试助手，只用极简文字回应。", history, null);
            if (r.Error.Length > 0) return "✖ " + r.Error;
            string t = r.Text.Trim();
            if (t.Length > 120) t = t.Substring(0, 120) + "…";
            return "✔ 连接成功，模型回复：" + t;
        }

        private static string BuildOpenAiBody(AiConfig cfg, string systemPrompt, List<AgentMessage> history, List<AgentToolSpec> tools)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{\"model\":\"").Append(MiniJson.Escape(cfg.Model)).Append("\",\"temperature\":0.2,\"stream\":false,\"messages\":[");
            sb.Append("{\"role\":\"system\",\"content\":\"").Append(MiniJson.Escape(systemPrompt ?? string.Empty)).Append("\"}");
            foreach (AgentMessage m in history)
            {
                sb.Append(',');
                if (m.Role == "assistant")
                {
                    sb.Append("{\"role\":\"assistant\",\"content\":");
                    if (string.IsNullOrEmpty(m.Text)) sb.Append("null");
                    else sb.Append('"').Append(MiniJson.Escape(m.Text)).Append('"');
                    if (m.Calls != null && m.Calls.Count > 0)
                    {
                        sb.Append(",\"tool_calls\":[");
                        for (int i = 0; i < m.Calls.Count; i++)
                        {
                            AgentToolCall c = m.Calls[i];
                            if (i > 0) sb.Append(',');
                            sb.Append("{\"id\":\"").Append(MiniJson.Escape(c.Id)).Append("\",\"type\":\"function\",\"function\":{\"name\":\"")
                              .Append(MiniJson.Escape(c.Name)).Append("\",\"arguments\":\"").Append(MiniJson.Escape(string.IsNullOrEmpty(c.Arguments) ? "{}" : c.Arguments)).Append("\"}}");
                        }
                        sb.Append(']');
                    }
                    sb.Append('}');
                }
                else if (m.Role == "tool")
                {
                    sb.Append("{\"role\":\"tool\",\"tool_call_id\":\"").Append(MiniJson.Escape(m.ToolCallId))
                      .Append("\",\"content\":\"").Append(MiniJson.Escape(m.Text ?? string.Empty)).Append("\"}");
                }
                else
                {
                    sb.Append("{\"role\":\"user\",\"content\":\"").Append(MiniJson.Escape(m.Text ?? string.Empty)).Append("\"}");
                }
            }
            sb.Append(']');
            if (tools != null && tools.Count > 0)
            {
                sb.Append(",\"tools\":[");
                for (int i = 0; i < tools.Count; i++)
                {
                    AgentToolSpec t = tools[i];
                    if (i > 0) sb.Append(',');
                    sb.Append("{\"type\":\"function\",\"function\":{\"name\":\"").Append(MiniJson.Escape(t.Name))
                      .Append("\",\"description\":\"").Append(MiniJson.Escape(t.Description))
                      .Append("\",\"parameters\":").Append(t.SchemaJson).Append("}}");
                }
                sb.Append("],\"tool_choice\":\"auto\"");
            }
            sb.Append('}');
            return sb.ToString();
        }

        private static string BuildAnthropicBody(AiConfig cfg, string systemPrompt, List<AgentMessage> history, List<AgentToolSpec> tools)
        {
            List<string> msgs = new List<string>();
            bool inToolGroup = false;
            foreach (AgentMessage m in history)
            {
                if (m.Role == "tool")
                {
                    string block = "{\"type\":\"tool_result\",\"tool_use_id\":\"" + MiniJson.Escape(m.ToolCallId)
                        + "\",\"content\":\"" + MiniJson.Escape(m.Text ?? string.Empty) + "\"}";
                    if (inToolGroup && msgs.Count > 0)
                    {
                        string last = msgs[msgs.Count - 1];
                        msgs[msgs.Count - 1] = last.Substring(0, last.Length - 2) + "," + block + "]}";
                    }
                    else
                    {
                        msgs.Add("{\"role\":\"user\",\"content\":[" + block + "]}");
                        inToolGroup = true;
                    }
                    continue;
                }
                inToolGroup = false;
                if (m.Role == "assistant")
                {
                    StringBuilder blocks = new StringBuilder();
                    blocks.Append('[');
                    bool firstBlock = true;
                    if (!string.IsNullOrEmpty(m.Text))
                    {
                        blocks.Append("{\"type\":\"text\",\"text\":\"").Append(MiniJson.Escape(m.Text)).Append("\"}");
                        firstBlock = false;
                    }
                    if (m.Calls != null)
                    {
                        foreach (AgentToolCall c in m.Calls)
                        {
                            if (!firstBlock) blocks.Append(',');
                            firstBlock = false;
                            object input = null;
                            try { input = MiniJson.Parse(string.IsNullOrEmpty(c.Arguments) ? "{}" : c.Arguments); }
                            catch (Exception) { }
                            if (!(input is Dictionary<string, object>)) input = new Dictionary<string, object>();
                            blocks.Append("{\"type\":\"tool_use\",\"id\":\"").Append(MiniJson.Escape(c.Id))
                                  .Append("\",\"name\":\"").Append(MiniJson.Escape(c.Name))
                                  .Append("\",\"input\":").Append(MiniJson.Serialize(input)).Append('}');
                        }
                    }
                    if (firstBlock) blocks.Append("{\"type\":\"text\",\"text\":\"(空)\"}");
                    blocks.Append(']');
                    msgs.Add("{\"role\":\"assistant\",\"content\":" + blocks.ToString() + "}");
                }
                else
                {
                    msgs.Add("{\"role\":\"user\",\"content\":[{\"type\":\"text\",\"text\":\"" + MiniJson.Escape(m.Text ?? string.Empty) + "\"}]}");
                }
            }
            StringBuilder sb = new StringBuilder();
            sb.Append("{\"model\":\"").Append(MiniJson.Escape(cfg.Model)).Append("\",\"max_tokens\":2048,\"system\":\"")
              .Append(MiniJson.Escape(systemPrompt ?? string.Empty)).Append("\",\"messages\":[");
            sb.Append(string.Join(",", msgs.ToArray()));
            sb.Append(']');
            if (tools != null && tools.Count > 0)
            {
                sb.Append(",\"tools\":[");
                for (int i = 0; i < tools.Count; i++)
                {
                    AgentToolSpec t = tools[i];
                    if (i > 0) sb.Append(',');
                    sb.Append("{\"name\":\"").Append(MiniJson.Escape(t.Name)).Append("\",\"description\":\"").Append(MiniJson.Escape(t.Description))
                      .Append("\",\"input_schema\":").Append(t.SchemaJson).Append('}');
                }
                sb.Append(']');
            }
            sb.Append('}');
            return sb.ToString();
        }

        private static void ParseOpenAiResponse(string response, ChatReply reply)
        {
            Dictionary<string, object> root = MiniJson.AsObject(MiniJson.Parse(response));
            if (root == null) { reply.Error = "响应不是有效 JSON"; return; }
            object errObj;
            if (root.TryGetValue("error", out errObj) && errObj != null)
            {
                Dictionary<string, object> err = MiniJson.AsObject(errObj);
                reply.Error = err != null ? MiniJson.GetString(err, "message") : MiniJson.GetString(root, "error");
                if (reply.Error.Length == 0) reply.Error = "API 返回错误";
                return;
            }
            List<object> choices = MiniJson.GetList(root, "choices");
            if (choices == null || choices.Count == 0) { reply.Error = "响应缺少 choices"; return; }
            Dictionary<string, object> choice = MiniJson.AsObject(choices[0]);
            Dictionary<string, object> message = MiniJson.GetDict(choice, "message");
            if (message == null) { reply.Error = "响应缺少 message"; return; }
            reply.Text = MiniJson.GetString(message, "content");
            List<object> calls = MiniJson.GetList(message, "tool_calls");
            if (calls != null)
            {
                foreach (object cObj in calls)
                {
                    Dictionary<string, object> c = MiniJson.AsObject(cObj);
                    if (c == null) continue;
                    Dictionary<string, object> fn = MiniJson.GetDict(c, "function");
                    if (fn == null) continue;
                    AgentToolCall call = new AgentToolCall();
                    call.Id = MiniJson.GetString(c, "id");
                    if (call.Id.Length == 0) call.Id = "call_" + (reply.Calls.Count + 1);
                    call.Name = MiniJson.GetString(fn, "name");
                    call.Arguments = MiniJson.GetString(fn, "arguments");
                    if (call.Arguments.Length == 0) call.Arguments = "{}";
                    reply.Calls.Add(call);
                }
            }
        }

        private static void ParseAnthropicResponse(string response, ChatReply reply)
        {
            Dictionary<string, object> root = MiniJson.AsObject(MiniJson.Parse(response));
            if (root == null) { reply.Error = "响应不是有效 JSON"; return; }
            object errObj;
            if (root.TryGetValue("error", out errObj) && errObj != null)
            {
                string em = MiniJson.GetString(MiniJson.AsObject(errObj), "message");
                reply.Error = em.Length > 0 ? em : MiniJson.GetString(root, "error");
                if (reply.Error.Length == 0) reply.Error = "API 返回错误";
                return;
            }
            List<object> content = MiniJson.GetList(root, "content");
            if (content == null) { reply.Error = "响应缺少 content"; return; }
            StringBuilder text = new StringBuilder();
            foreach (object bObj in content)
            {
                Dictionary<string, object> block = MiniJson.AsObject(bObj);
                string type = MiniJson.GetString(block, "type");
                if (type == "text") text.Append(MiniJson.GetString(block, "text"));
                else if (type == "tool_use")
                {
                    AgentToolCall call = new AgentToolCall();
                    call.Id = MiniJson.GetString(block, "id");
                    if (call.Id.Length == 0) call.Id = "call_" + (reply.Calls.Count + 1);
                    call.Name = MiniJson.GetString(block, "name");
                    object input;
                    if (block != null && block.TryGetValue("input", out input)) call.Arguments = MiniJson.Serialize(input);
                    reply.Calls.Add(call);
                }
            }
            reply.Text = text.ToString();
        }

        private static string HttpPost(string url, Dictionary<string, string> headers, string body, int timeoutMs, out string error)
        {
            error = null;
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)(3072 | 768 | 192);
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "POST";
                req.ContentType = "application/json; charset=utf-8";
                req.Accept = "application/json";
                req.Timeout = timeoutMs;
                req.ReadWriteTimeout = timeoutMs;
                req.ServicePoint.Expect100Continue = false;
                foreach (KeyValuePair<string, string> kv in headers)
                {
                    req.Headers[kv.Key] = kv.Value;
                }
                byte[] data = Encoding.UTF8.GetBytes(body);
                req.ContentLength = data.Length;
                using (Stream s = req.GetRequestStream())
                {
                    s.Write(data, 0, data.Length);
                }
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    string r = sr.ReadToEnd();
                    error = null;
                    return r;
                }
            }
            catch (WebException wex)
            {
                string detail = string.Empty;
                try
                {
                    if (wex.Response != null)
                    {
                        using (StreamReader sr = new StreamReader(wex.Response.GetResponseStream(), Encoding.UTF8))
                        {
                            detail = sr.ReadToEnd();
                        }
                    }
                }
                catch (Exception)
                {
                }
                if (detail.Length > 0)
                {
                    string parsed = string.Empty;
                    try
                    {
                        Dictionary<string, object> root = MiniJson.AsObject(MiniJson.Parse(detail));
                        Dictionary<string, object> err = MiniJson.GetDict(root, "error");
                        if (err != null) parsed = MiniJson.GetString(err, "message");
                        if (parsed.Length == 0) parsed = MiniJson.GetString(root, "error");
                        if (parsed.Length == 0) parsed = MiniJson.GetString(root, "message");
                    }
                    catch (Exception)
                    {
                    }
                    if (parsed.Length == 0) parsed = detail.Length > 300 ? detail.Substring(0, 300) : detail;
                    error = parsed;
                }
                else
                {
                    error = wex.Message;
                }
                return null;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return null;
            }
        }
    }

    // ---------- 垃圾 / 缓存清理（系统垃圾扫描与清理；清理前必须经用户确认） ----------

    internal sealed class JunkTarget
    {
        public string Path;
        public string[] Patterns;
        public bool Recursive;
        public long MinBytes;
        public bool SmartExe;
    }

    internal sealed class JunkFileSample
    {
        public string Name;
        public string FullPath;
        public long Bytes;
    }

    internal sealed class JunkCategory
    {
        public string Id;
        public string Name;
        public string Description;
        public string Risk;
        public bool IsRecycleBin;
        public bool SelectedByDefault;
        public bool CollectSamples;
        public long Bytes;
        public int Files;
        public int Skipped;
        public bool Scanned;
        public string Detected = string.Empty;
        public readonly List<JunkFileSample> Samples = new List<JunkFileSample>();
        public readonly List<JunkTarget> Targets = new List<JunkTarget>();

        public bool HasJunk
        {
            get { return Bytes > 0 || Files > 0; }
        }
    }

    internal sealed class JunkCleanResult
    {
        public long FreedBytes;
        public int RemovedFiles;
        public int RemovedDirs;
        public int SkippedFiles;

        public void Add(JunkCleanResult other)
        {
            if (other == null) return;
            FreedBytes += other.FreedBytes;
            RemovedFiles += other.RemovedFiles;
            RemovedDirs += other.RemovedDirs;
            SkippedFiles += other.SkippedFiles;
        }
    }

    internal static class JunkCleaner
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct SHQUERYRBINFO
        {
            public int cbSize;
            public long i64Size;
            public long i64NumItems;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHQueryRecycleBin(string pszRootPath, ref SHQUERYRBINFO pSHQueryRBInfo);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, uint dwFlags);

        private const uint SHERB_NOCONFIRMATION = 0x00000001;
        private const uint SHERB_NOPROGRESSUI = 0x00000002;
        private const uint SHERB_NOSOUND = 0x00000004;

        public static string FormatSize(long bytes)
        {
            if (bytes >= 1073741824L) return (bytes / 1073741824.0).ToString("0.##") + " GB";
            if (bytes >= 1048576L) return (bytes / 1048576.0).ToString("0.##") + " MB";
            if (bytes >= 1024L) return (bytes / 1024.0).ToString("0.#") + " KB";
            if (bytes <= 0) return "0 B";
            return bytes + " B";
        }

        public static List<JunkCategory> BuildCategories()
        {
            List<JunkCategory> list = new List<JunkCategory>();
            string win = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

            // 1) 临时文件
            JunkCategory temp = NewCat("temp", "临时文件", "系统与程序的临时文件夹（%TEMP%、Windows\\Temp），正在使用的文件会自动跳过", "安全");
            AddDir(temp, Path.GetTempPath(), null, true);
            if (win.Length > 0) AddDir(temp, Path.Combine(win, "Temp"), null, true);
            if (local.Length > 0) AddDir(temp, Path.Combine(local, "Temp"), null, true);
            list.Add(temp);

            // 2) 浏览器缓存
            JunkCategory browser = NewCat("browser", "浏览器缓存", "Edge / Chrome / Firefox 等浏览器的网页缓存、代码缓存与 GPU 缓存（不影响书签、密码、历史记录）", "安全");
            string[] chromiumRoots = new string[]
            {
                Path.Combine(local, @"Microsoft\Edge\User Data"),
                Path.Combine(local, @"Google\Chrome\User Data"),
                Path.Combine(local, @"BraveSoftware\Brave-Browser\User Data"),
                Path.Combine(local, @"Vivaldi\User Data"),
                Path.Combine(local, @"Chromium\User Data"),
                Path.Combine(local, @"360Chrome\Chrome\User Data"),
                Path.Combine(local, @"Tencent\QQBrowser\User Data")
            };
            string[] profileCacheDirs = new string[]
            {
                "Cache", "Code Cache", "GPUCache", "DawnCache", "DawnGraphiteCache", "DawnWebGPUCache",
                "GrShaderCache", "ShaderCache", "Media Cache",
                @"Service Worker\CacheStorage", @"Service Worker\ScriptCache"
            };
            foreach (string root in chromiumRoots)
            {
                if (!Directory.Exists(root)) continue;
                string[] profiles;
                try { profiles = Directory.GetDirectories(root); }
                catch (Exception) { continue; }
                foreach (string prof in profiles)
                {
                    string pname = Path.GetFileName(prof);
                    bool isProfile = string.Equals(pname, "Default", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(pname, "Guest Profile", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(pname, "System Profile", StringComparison.OrdinalIgnoreCase)
                        || pname.StartsWith("Profile", StringComparison.OrdinalIgnoreCase);
                    if (!isProfile) continue;
                    foreach (string cache in profileCacheDirs)
                    {
                        AddDir(browser, Path.Combine(prof, cache), null, true);
                    }
                }
            }
            string[] operaRoots = new string[]
            {
                Path.Combine(roaming, @"Opera Software\Opera Stable"),
                Path.Combine(local, @"Opera Software\Opera Stable")
            };
            foreach (string opera in operaRoots)
            {
                AddDir(browser, Path.Combine(opera, "Cache"), null, true);
                AddDir(browser, Path.Combine(opera, "System Cache"), null, true);
            }
            string[] firefoxRoots = new string[]
            {
                Path.Combine(local, @"Mozilla\Firefox\Profiles"),
                Path.Combine(roaming, @"Mozilla\Firefox\Profiles")
            };
            foreach (string ffRoot in firefoxRoots)
            {
                if (!Directory.Exists(ffRoot)) continue;
                string[] ffProfiles;
                try { ffProfiles = Directory.GetDirectories(ffRoot); }
                catch (Exception) { continue; }
                foreach (string prof in ffProfiles)
                {
                    AddDir(browser, Path.Combine(prof, "cache2"), null, true);
                    AddDir(browser, Path.Combine(prof, "startupCache"), null, true);
                    AddDir(browser, Path.Combine(prof, "thumbnails"), null, true);
                }
            }
            list.Add(browser);

            // 3) 系统缩略图与着色器缓存
            JunkCategory syscache = NewCat("syscache", "系统缩略图与着色器缓存", "资源管理器缩略图 / 图标缓存、DirectX、NVIDIA / AMD / Intel 着色器缓存，系统会自动重建", "安全");
            if (local.Length > 0)
            {
                AddDir(syscache, Path.Combine(local, @"Microsoft\Windows\Explorer"), new string[] { "thumbcache_*.db", "iconcache_*.db" }, false);
                AddDir(syscache, Path.Combine(local, "D3DSCache"), null, true);
                AddDir(syscache, Path.Combine(local, @"NVIDIA\DXCache"), null, true);
                AddDir(syscache, Path.Combine(local, @"NVIDIA\GLCache"), null, true);
                AddDir(syscache, Path.Combine(local, @"NVIDIA Corporation\NV_Cache"), null, true);
                AddDir(syscache, Path.Combine(local, @"AMD\DxCache"), null, true);
                AddDir(syscache, Path.Combine(local, @"AMD\GLCache"), null, true);
                AddDir(syscache, Path.Combine(local, @"Intel\ShaderCache"), null, true);
            }
            list.Add(syscache);

            // 4) 错误报告与崩溃转储
            JunkCategory errors = NewCat("errors", "错误报告与崩溃转储", "Windows 错误报告（WER）队列 / 归档与程序崩溃转储（*.dmp），不影响系统运行", "安全");
            if (programData.Length > 0)
            {
                AddDir(errors, Path.Combine(programData, @"Microsoft\Windows\WER\ReportArchive"), null, true);
                AddDir(errors, Path.Combine(programData, @"Microsoft\Windows\WER\ReportQueue"), null, true);
                AddDir(errors, Path.Combine(programData, @"Microsoft\Windows\WER\Temp"), null, true);
            }
            if (local.Length > 0)
            {
                AddDir(errors, Path.Combine(local, @"Microsoft\Windows\WER\ReportArchive"), null, true);
                AddDir(errors, Path.Combine(local, @"Microsoft\Windows\WER\ReportQueue"), null, true);
                AddDir(errors, Path.Combine(local, @"Microsoft\Windows\WER\Temp"), null, true);
                AddDir(errors, Path.Combine(local, "CrashDumps"), null, true);
            }
            list.Add(errors);

            // 5) 开发工具缓存
            JunkCategory dev = NewCat("dev", "开发工具缓存", "pip / uv / npm / Yarn / NuGet 下载缓存与 VS Code 缓存，可自动重新下载", "安全");
            if (local.Length > 0)
            {
                AddDir(dev, Path.Combine(local, @"pip\cache"), null, true);
                AddDir(dev, Path.Combine(local, @"uv\cache"), null, true);
                AddDir(dev, Path.Combine(local, "npm-cache"), null, true);
                AddDir(dev, Path.Combine(local, @"Yarn\Cache"), null, true);
                AddDir(dev, Path.Combine(local, @"NuGet\v3-cache"), null, true);
            }
            if (roaming.Length > 0)
            {
                AddDir(dev, Path.Combine(roaming, "npm-cache"), null, true);
                AddDir(dev, Path.Combine(roaming, @"Code\Cache"), null, true);
                AddDir(dev, Path.Combine(roaming, @"Code\CachedData"), null, true);
                AddDir(dev, Path.Combine(roaming, @"Code\Code Cache"), null, true);
                AddDir(dev, Path.Combine(roaming, @"Code\GPUCache"), null, true);
                AddDir(dev, Path.Combine(roaming, @"Code\CachedExtensionVSIXs"), null, true);
            }
            list.Add(dev);

            // 6) 下载的安装包与大文件（谨慎，自动识别下载的软件 / 游戏 / 视频客户端安装包与压缩包、大文件）
            JunkCategory downloads = NewCat("downloads", "下载的安装包与大文件",
                "下载文件夹中下载的软件安装包与压缩包（游戏、腾讯视频、优酷等安装程序）、超过 50 MB 的大文件，以及桌面上的安装程序；装完或看完后通常可以删除",
                "谨慎");
            downloads.SelectedByDefault = false;
            downloads.CollectSamples = true;
            string[] dlPatterns = new string[]
            {
                "*.exe", "*.msi", "*.msix", "*.msixbundle", "*.appx", "*.appxbundle",
                "*.apk", "*.xapk", "*.apks", "*.iso", "*.zip", "*.rar", "*.7z"
            };
            string downloadsDir = GetDownloadsDir();
            AddDir(downloads, downloadsDir, dlPatterns, true, 50L * 1024 * 1024);
            JunkTarget dlTarget = null;
            foreach (JunkTarget jt in downloads.Targets)
            {
                if (string.Equals(jt.Path, downloadsDir, StringComparison.OrdinalIgnoreCase) || jt.Recursive) dlTarget = jt;
            }
            if (dlTarget != null) dlTarget.SmartExe = true;
            string[] desktopPatterns = new string[]
            {
                "*安装*.exe", "*安装*.msi", "*安装包*.exe", "*安装程序*.exe", "*安装*.zip", "*安装*.rar", "*安装*.7z",
                "*setup*.exe", "*setup*.msi", "*installer*.exe", "*_setup.exe", "*setup_*.exe",
                "*腾讯视频*.exe", "*优酷*.exe", "*youku*.exe", "*爱奇艺*.exe", "*iqiyi*.exe",
                "*steam*.exe", "*wegame*.exe", "*迅雷*.exe", "*thunder*.exe"
            };
            AddDir(downloads, Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), desktopPatterns, false, 0);
            list.Add(downloads);

            // 7) 回收站（谨慎）
            JunkCategory recycle = NewCat("recycle", "回收站", "清空回收站中的全部项目（清空后无法再通过回收站还原，请确认里面没有还要找回的文件）", "谨慎");
            recycle.IsRecycleBin = true;
            recycle.SelectedByDefault = false;
            list.Add(recycle);

            // 8) Windows 更新缓存与预读（谨慎）
            JunkCategory winupdate = NewCat("winupdate", "Windows 更新缓存与预读", "Windows 更新已下载的安装包（SoftwareDistribution\\Download）与系统预读文件（Prefetch），下次更新会自动重新下载", "谨慎");
            winupdate.SelectedByDefault = false;
            if (win.Length > 0)
            {
                AddDir(winupdate, Path.Combine(win, @"SoftwareDistribution\Download"), null, true);
                AddDir(winupdate, Path.Combine(win, "Prefetch"), new string[] { "*.pf" }, false);
            }
            list.Add(winupdate);

            return list;
        }

        private static JunkCategory NewCat(string id, string name, string desc, string risk)
        {
            JunkCategory c = new JunkCategory();
            c.Id = id;
            c.Name = name;
            c.Description = desc;
            c.Risk = risk;
            c.SelectedByDefault = risk == "安全";
            return c;
        }

        private static string GetDownloadsDir()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\User Shell Folders"))
                {
                    if (k != null)
                    {
                        string raw = k.GetValue("{374DE290-123F-4565-9164-39C4925E467B}") as string;
                        if (!string.IsNullOrEmpty(raw))
                        {
                            string expanded = Environment.ExpandEnvironmentVariables(raw);
                            if (expanded.Length >= 4 && Directory.Exists(expanded)) return expanded;
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        }

        private static void AddDir(JunkCategory cat, string path, string[] patterns, bool recursive)
        {
            AddDir(cat, path, patterns, recursive, 0);
        }

        private static void AddDir(JunkCategory cat, string path, string[] patterns, bool recursive, long minBytes)
        {
            if (string.IsNullOrEmpty(path)) return;
            string full;
            try
            {
                full = Path.GetFullPath(path).TrimEnd('\\');
            }
            catch (Exception)
            {
                return;
            }
            if (full.Length < 4 || !Directory.Exists(full)) return;
            foreach (JunkTarget existing in cat.Targets)
            {
                if (string.Equals(existing.Path, full, StringComparison.OrdinalIgnoreCase)
                    && existing.Recursive == recursive
                    && existing.MinBytes == minBytes
                    && SamePatterns(existing.Patterns, patterns))
                {
                    return;
                }
            }
            JunkTarget t = new JunkTarget();
            t.Path = full;
            t.Patterns = patterns;
            t.Recursive = recursive;
            t.MinBytes = minBytes;
            cat.Targets.Add(t);
        }

        private static bool SamePatterns(string[] a, string[] b)
        {
            bool aEmpty = a == null || a.Length == 0;
            bool bEmpty = b == null || b.Length == 0;
            if (aEmpty && bEmpty) return true;
            if (aEmpty || bEmpty) return false;
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (!string.Equals(a[i], b[i], StringComparison.OrdinalIgnoreCase)) return false;
            }
            return true;
        }

        private static bool IsReparse(string dir)
        {
            try
            {
                return (File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0;
            }
            catch (Exception)
            {
                return true;
            }
        }

        private static bool IsSafeRoot(string path)
        {
            string full;
            try
            {
                full = Path.GetFullPath(path).TrimEnd('\\');
            }
            catch (Exception)
            {
                return false;
            }
            if (full.Length < 4) return false;
            string driveRoot;
            try { driveRoot = Path.GetPathRoot(full); }
            catch (Exception) { return false; }
            if (string.IsNullOrEmpty(driveRoot)) return false;
            if (string.Equals(full, driveRoot.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) return false;

            string win = Environment.GetFolderPath(Environment.SpecialFolder.Windows).TrimEnd('\\');
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile).TrimEnd('\\');
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData).TrimEnd('\\');
            string roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData).TrimEnd('\\');
            string programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData).TrimEnd('\\');
            string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles).TrimEnd('\\');
            string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86).TrimEnd('\\');

            if (win.Length > 0)
            {
                if (string.Equals(full, win, StringComparison.OrdinalIgnoreCase)) return false;
                string[] deniedWin = new string[]
                {
                    win + "\\System32", win + "\\SysWOW64", win + "\\WinSxS", win + "\\Fonts",
                    win + "\\Installer", win + "\\System32\\config", win + "\\System32\\drivers",
                    win + "\\System32\\wbem", win + "\\Microsoft.NET", win + "\\Boot", win + "\\servicing"
                };
                foreach (string d in deniedWin)
                {
                    if (string.Equals(full, d, StringComparison.OrdinalIgnoreCase)) return false;
                }
            }
            if (string.Equals(full, userProfile, StringComparison.OrdinalIgnoreCase)) return false;
            if (local.Length > 0 && string.Equals(full, local, StringComparison.OrdinalIgnoreCase)) return false;
            if (roaming.Length > 0 && string.Equals(full, roaming, StringComparison.OrdinalIgnoreCase)) return false;
            if (programData.Length > 0 && string.Equals(full, programData, StringComparison.OrdinalIgnoreCase)) return false;
            if (pf.Length > 0 && string.Equals(full, pf, StringComparison.OrdinalIgnoreCase)) return false;
            if (pf86.Length > 0 && string.Equals(full, pf86, StringComparison.OrdinalIgnoreCase)) return false;

            // 只允许位于用户目录、Windows 目录、ProgramData 之下的缓存目标
            string[] allowParents = new string[] { userProfile, win, programData };
            foreach (string parent in allowParents)
            {
                if (parent.Length >= 3 && full.StartsWith(parent + "\\", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            // 下载文件夹可能被重定向到其他盘（如 D:\Users\xx\Downloads），单独放行
            string downloads = GetDownloadsDir().TrimEnd('\\');
            if (downloads.Length >= 4
                && (string.Equals(full, downloads, StringComparison.OrdinalIgnoreCase)
                    || full.StartsWith(downloads + "\\", StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }
            return false;
        }

        private static bool WildcardMatch(string name, string pattern)
        {
            int n = 0, p = 0, star = -1, mark = 0;
            while (n < name.Length)
            {
                if (p < pattern.Length && (pattern[p] == '?' || char.ToLowerInvariant(pattern[p]) == char.ToLowerInvariant(name[n])))
                {
                    n++;
                    p++;
                }
                else if (p < pattern.Length && pattern[p] == '*')
                {
                    star = p;
                    p++;
                    mark = n;
                }
                else if (star >= 0)
                {
                    p = star + 1;
                    mark++;
                    n = mark;
                }
                else
                {
                    return false;
                }
            }
            while (p < pattern.Length && pattern[p] == '*') p++;
            return p == pattern.Length;
        }

        private static bool MatchAny(string name, string[] patterns)
        {
            if (patterns == null || patterns.Length == 0) return true;
            foreach (string pat in patterns)
            {
                if (WildcardMatch(name, pat)) return true;
            }
            return false;
        }

        private static bool IsExeName(string name)
        {
            return name != null && name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsInstallerLikeName(string name)
        {
            string lower = (name ?? string.Empty).ToLowerInvariant();
            string[] keys = new string[]
            {
                "install", "setup", "安装", "腾讯视频", "优酷", "youku", "爱奇艺", "iqiyi", "tencent",
                "steam", "wegame", "epicgames", "launcher", "启动器", "游戏", "game", "驱动", "driver", "客户端"
            };
            foreach (string k in keys)
            {
                if (lower.IndexOf(k, StringComparison.Ordinal) >= 0) return true;
            }
            return false;
        }

        private static bool MatchesFile(string name, long length, JunkTarget t, bool topLevel)
        {
            if (t.SmartExe && IsExeName(name))
            {
                if (IsInstallerLikeName(name)) return true;
                if (topLevel && length >= 10L * 1024 * 1024) return true;
                if (length >= 100L * 1024 * 1024) return true;
                return false;
            }
            bool hasPatterns = t.Patterns != null && t.Patterns.Length > 0;
            if (!hasPatterns && t.MinBytes <= 0) return true;
            if (hasPatterns && MatchAny(name, t.Patterns)) return true;
            if (t.MinBytes > 0 && length >= t.MinBytes) return true;
            return false;
        }

        private static void FinalizeDetected(JunkCategory cat)
        {
            cat.Detected = string.Empty;
            if (!cat.CollectSamples || cat.Samples.Count == 0) return;
            cat.Samples.Sort(delegate(JunkFileSample a, JunkFileSample b) { return b.Bytes.CompareTo(a.Bytes); });
            StringBuilder sb = new StringBuilder();
            sb.Append("检测到 ").Append(cat.Files).Append(" 个文件：");
            int n = Math.Min(3, cat.Samples.Count);
            for (int i = 0; i < n; i++)
            {
                if (i > 0) sb.Append("、");
                sb.Append(cat.Samples[i].Name).Append("（").Append(FormatSize(cat.Samples[i].Bytes)).Append("）");
            }
            if (cat.Files > n) sb.Append(" 等");
            cat.Detected = sb.ToString();
        }

        public static List<JunkFileSample> TopSamples(JunkCategory cat, int max)
        {
            List<JunkFileSample> list = new List<JunkFileSample>();
            if (cat == null || max <= 0) return list;
            int n = Math.Min(max, cat.Samples.Count);
            for (int i = 0; i < n; i++) list.Add(cat.Samples[i]);
            return list;
        }

        private static bool IsWithinTargets(JunkCategory cat, string full)
        {
            foreach (JunkTarget t in cat.Targets)
            {
                string root;
                try { root = Path.GetFullPath(t.Path).TrimEnd('\\'); }
                catch (Exception) { continue; }
                if (root.Length < 4 || !IsSafeRoot(root)) continue;
                if (!full.StartsWith(root + "\\", StringComparison.OrdinalIgnoreCase)) continue;
                if (!t.Recursive && full.Substring(root.Length + 1).IndexOf('\\') >= 0) continue;
                return true;
            }
            return false;
        }

        // 只删除用户勾选的单个文件（用于「下载的安装包与大文件」的选择性删除）
        public static JunkCleanResult DeleteSamples(JunkCategory cat, List<JunkFileSample> items)
        {
            JunkCleanResult res = new JunkCleanResult();
            if (cat == null || items == null) return res;
            foreach (JunkFileSample s in items)
            {
                if (s == null || string.IsNullOrEmpty(s.FullPath))
                {
                    res.SkippedFiles++;
                    continue;
                }
                string full;
                try { full = Path.GetFullPath(s.FullPath); }
                catch (Exception) { res.SkippedFiles++; continue; }
                if (!IsWithinTargets(cat, full)) { res.SkippedFiles++; continue; }
                if (!File.Exists(full)) { res.SkippedFiles++; continue; }
                TryDeleteFile(full, res);
            }
            return res;
        }

        // ----- 回收站 -----

        private static void QueryRecycle(out long bytes, out long items)
        {
            bytes = 0;
            items = 0;
            try
            {
                DriveInfo[] drives = DriveInfo.GetDrives();
                foreach (DriveInfo d in drives)
                {
                    try
                    {
                        if (d.DriveType != DriveType.Fixed || !d.IsReady) continue;
                        SHQUERYRBINFO info = new SHQUERYRBINFO();
                        info.cbSize = Marshal.SizeOf(typeof(SHQUERYRBINFO));
                        if (SHQueryRecycleBin(d.RootDirectory.FullName, ref info) == 0)
                        {
                            bytes += info.i64Size;
                            items += info.i64NumItems;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        // ----- 扫描 -----

        public static void Scan(JunkCategory cat)
        {
            if (cat == null) return;
            cat.Bytes = 0;
            cat.Files = 0;
            cat.Skipped = 0;
            cat.Scanned = true;
            cat.Samples.Clear();
            cat.Detected = string.Empty;
            if (cat.IsRecycleBin)
            {
                long b, n;
                QueryRecycle(out b, out n);
                cat.Bytes = b;
                cat.Files = n > int.MaxValue ? int.MaxValue : (int)n;
                return;
            }
            foreach (JunkTarget t in cat.Targets)
            {
                if (!Directory.Exists(t.Path)) continue;
                if (!IsSafeRoot(t.Path))
                {
                    cat.Skipped++;
                    continue;
                }
                ScanRoot(t, cat, true);
            }
            FinalizeDetected(cat);
        }

        private static void ScanRoot(JunkTarget t, JunkCategory cat, bool topLevel)
        {
            try
            {
                FileInfo[] files = new DirectoryInfo(t.Path).GetFiles();
                foreach (FileInfo fi in files)
                {
                    long len;
                    try { len = fi.Length; }
                    catch (Exception) { cat.Skipped++; continue; }
                    if (!MatchesFile(fi.Name, len, t, topLevel)) continue;
                    cat.Bytes += len;
                    cat.Files++;
                    if (cat.CollectSamples && cat.Samples.Count < 5000)
                    {
                        JunkFileSample s = new JunkFileSample();
                        s.Name = fi.Name;
                        s.FullPath = fi.FullName;
                        s.Bytes = len;
                        cat.Samples.Add(s);
                    }
                }
            }
            catch (Exception)
            {
                cat.Skipped++;
            }
            if (!t.Recursive) return;
            string[] dirs;
            try
            {
                dirs = Directory.GetDirectories(t.Path);
            }
            catch (Exception)
            {
                cat.Skipped++;
                return;
            }
            foreach (string dir in dirs)
            {
                if (IsReparse(dir))
                {
                    continue;
                }
                JunkTarget sub = new JunkTarget();
                sub.Path = dir;
                sub.Patterns = t.Patterns;
                sub.Recursive = true;
                sub.MinBytes = t.MinBytes;
                sub.SmartExe = t.SmartExe;
                ScanRoot(sub, cat, false);
            }
        }

        // ----- 清理 -----

        public static JunkCleanResult Clean(JunkCategory cat)
        {
            JunkCleanResult res = new JunkCleanResult();
            if (cat == null) return res;
            if (cat.IsRecycleBin)
            {
                long beforeB, beforeN, afterB, afterN;
                QueryRecycle(out beforeB, out beforeN);
                try
                {
                    int hr = SHEmptyRecycleBin(IntPtr.Zero, null, SHERB_NOCONFIRMATION | SHERB_NOPROGRESSUI | SHERB_NOSOUND);
                    if (hr < 0)
                    {
                        res.SkippedFiles = beforeN > int.MaxValue ? int.MaxValue : (int)beforeN;
                    }
                }
                catch (Exception)
                {
                    res.SkippedFiles = beforeN > int.MaxValue ? int.MaxValue : (int)beforeN;
                }
                QueryRecycle(out afterB, out afterN);
                res.FreedBytes = Math.Max(0, beforeB - afterB);
                long removed = Math.Max(0, beforeN - afterN);
                res.RemovedFiles = removed > int.MaxValue ? int.MaxValue : (int)removed;
                if (afterN > 0)
                {
                    int remain = afterN > int.MaxValue ? int.MaxValue : (int)afterN;
                    if (res.SkippedFiles < remain) res.SkippedFiles = remain;
                }
                cat.Bytes = afterB;
                cat.Files = afterN > int.MaxValue ? int.MaxValue : (int)afterN;
                return res;
            }
            foreach (JunkTarget t in cat.Targets)
            {
                if (!Directory.Exists(t.Path)) continue;
                if (!IsSafeRoot(t.Path))
                {
                    res.SkippedFiles++;
                    continue;
                }
                CleanRoot(t, res, true);
            }
            cat.Bytes = 0;
            cat.Files = 0;
            cat.Samples.Clear();
            cat.Detected = string.Empty;
            return res;
        }

        private static void TryDeleteFile(string path, JunkCleanResult res)
        {
            try
            {
                long len = 0;
                try
                {
                    FileInfo fi = new FileInfo(path);
                    if (fi.Exists) len = fi.Length;
                }
                catch (Exception)
                {
                }
                File.SetAttributes(path, FileAttributes.Normal);
                File.Delete(path);
                res.FreedBytes += len;
                res.RemovedFiles++;
            }
            catch (Exception)
            {
                res.SkippedFiles++;
            }
        }

        private static void CleanRoot(JunkTarget t, JunkCleanResult res, bool topLevel)
        {
            bool all = (t.Patterns == null || t.Patterns.Length == 0) && t.MinBytes <= 0;
            try
            {
                FileInfo[] files = new DirectoryInfo(t.Path).GetFiles();
                foreach (FileInfo fi in files)
                {
                    long len;
                    try { len = fi.Length; }
                    catch (Exception) { res.SkippedFiles++; continue; }
                    if (all || MatchesFile(fi.Name, len, t, topLevel))
                    {
                        TryDeleteFile(fi.FullName, res);
                    }
                }
            }
            catch (Exception)
            {
                res.SkippedFiles++;
            }
            if (!t.Recursive) return;
            string[] dirs;
            try
            {
                dirs = Directory.GetDirectories(t.Path);
            }
            catch (Exception)
            {
                res.SkippedFiles++;
                return;
            }
            foreach (string dir in dirs)
            {
                if (IsReparse(dir)) continue;
                JunkTarget sub = new JunkTarget();
                sub.Path = dir;
                sub.Patterns = t.Patterns;
                sub.Recursive = true;
                sub.MinBytes = t.MinBytes;
                sub.SmartExe = t.SmartExe;
                CleanRoot(sub, res, false);
                if (all)
                {
                    try
                    {
                        if (Directory.GetFileSystemEntries(dir).Length == 0)
                        {
                            Directory.Delete(dir, false);
                            res.RemovedDirs++;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
        }
    }

    // ---------- 垃圾清理窗口 ----------

    internal sealed class JunkCleanerForm : Form
    {
        private sealed class JunkRow
        {
            public JunkCategory Cat;
            public Panel Box;
            public ToggleCheck Check;
            public Label Name;
            public Label Desc;
            public Label Size;
            public Label Risk;
            public FlatButton Pick;
        }

        private readonly MainForm _main;
        private readonly Panel _listHost = new Panel();
        private readonly Label _summary = new Label();
        private readonly Label _status = new Label();
        private readonly FlatButton _rescan = new FlatButton("重新扫描", 104, 32);
        private readonly FlatButton _clean = new FlatButton("清理选中", 112, 32);
        private readonly FlatButton _ai = new FlatButton("AI 助手", 92, 32);
        private readonly FlatButton _close = new FlatButton("关闭", 76, 32);
        private readonly List<JunkRow> _rows = new List<JunkRow>();
        private List<JunkCategory> _cats;
        private bool _scanning;
        private bool _cleaning;
        private volatile bool _cancel;

        public JunkCleanerForm(MainForm main)
        {
            _main = main;
            Text = "垃圾清理 · 小轩清理大师";
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            Font = Theme.Ui(9.5F);
            ClientSize = new Size(Theme.S(860), Theme.S(750));
            MinimumSize = new Size(Theme.S(700), Theme.S(480));
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;
            KeyPreview = true;

            int cw = ClientSize.Width;

            // 顶部标题栏
            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = Theme.S(64);
            top.Width = cw;
            top.BackColor = Theme.Bg;
            top.Paint += delegate(object s, PaintEventArgs pe)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    pe.Graphics.DrawLine(pen, 0, top.Height - 1, top.Width, top.Height - 1);
                }
            };
            Label title = new Label();
            title.Text = "垃圾清理 // JUNK CLEANER";
            title.AutoSize = true;
            title.Font = Theme.MonoBold(11F);
            title.ForeColor = Theme.Cyan;
            title.BackColor = Color.Transparent;
            title.Location = new Point(Theme.S(18), Theme.S(9));
            top.Controls.Add(title);
            Label sub = new Label();
            sub.Text = "自动扫描无用的临时文件、软件缓存、系统缓存、回收站垃圾，以及下载的安装包与大文件 · 清理前弹窗确认，清理后不可恢复";
            sub.AutoSize = false;
            sub.AutoEllipsis = true;
            sub.Font = Theme.Ui(9F);
            sub.ForeColor = Theme.TextMuted;
            sub.BackColor = Color.Transparent;
            sub.Location = new Point(Theme.S(20), Theme.S(35));
            sub.Size = new Size(cw - Theme.S(40), Theme.S(20));
            sub.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            top.Controls.Add(sub);

            // 汇总条
            Panel summaryBar = new Panel();
            summaryBar.Dock = DockStyle.Top;
            summaryBar.Height = Theme.S(40);
            summaryBar.Width = cw;
            summaryBar.BackColor = Theme.Panel;
            summaryBar.Paint += delegate(object s, PaintEventArgs pe)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    pe.Graphics.DrawLine(pen, 0, summaryBar.Height - 1, summaryBar.Width, summaryBar.Height - 1);
                }
            };
            _summary.AutoSize = false;
            _summary.AutoEllipsis = true;
            _summary.Font = Theme.UiBold(9.5F);
            _summary.ForeColor = Theme.Text;
            _summary.BackColor = Color.Transparent;
            _summary.Location = new Point(Theme.S(18), Theme.S(10));
            _summary.Size = new Size(cw - Theme.S(300), Theme.S(20));
            _summary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _summary.Text = "正在准备扫描…";
            summaryBar.Controls.Add(_summary);
            _status.AutoSize = false;
            _status.AutoEllipsis = true;
            _status.TextAlign = ContentAlignment.MiddleRight;
            _status.Font = Theme.Ui(9F);
            _status.ForeColor = Theme.Cyan;
            _status.BackColor = Color.Transparent;
            _status.Location = new Point(cw - Theme.S(18) - Theme.S(240), Theme.S(11));
            _status.Size = new Size(Theme.S(240), Theme.S(20));
            _status.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            summaryBar.Controls.Add(_status);

            // 列表区
            _listHost.Dock = DockStyle.Fill;
            _listHost.BackColor = Theme.Bg;
            _listHost.AutoScroll = true;
            _listHost.Resize += delegate { LayoutRows(); };

            // 底部按钮栏
            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = Theme.S(64);
            bottom.Width = cw;
            bottom.BackColor = Theme.Bg;
            bottom.Paint += delegate(object s, PaintEventArgs pe)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    pe.Graphics.DrawLine(pen, 0, 0, bottom.Width, 0);
                }
            };

            int closeX = cw - Theme.S(16) - _close.Width;
            int aiX = closeX - Theme.S(8) - _ai.Width;
            int cleanX = aiX - Theme.S(8) - _clean.Width;
            int scanX = cleanX - Theme.S(8) - _rescan.Width;
            int btnY = Theme.S(16);

            _close.Font = Theme.UiBold(9F);
            _close.Location = new Point(closeX, btnY);
            _close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _close.Click += delegate { Close(); };
            bottom.Controls.Add(_close);

            _ai.Font = Theme.UiBold(9F);
            _ai.SetColors(Theme.Panel, Theme.TabActive, Theme.AccentPressed, Theme.Cyan, Theme.Accent, true);
            _ai.Location = new Point(aiX, btnY);
            _ai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _ai.Click += delegate { OpenAi(); };
            bottom.Controls.Add(_ai);

            _clean.Font = Theme.UiBold(9F);
            _clean.SetColors(Theme.Danger, Theme.DangerHover, Theme.DangerPressed, Color.White, Theme.Danger, false);
            _clean.Location = new Point(cleanX, btnY);
            _clean.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _clean.Click += delegate { OnCleanClick(); };
            bottom.Controls.Add(_clean);

            _rescan.Font = Theme.UiBold(9F);
            _rescan.Location = new Point(scanX, btnY);
            _rescan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _rescan.Click += delegate { StartScan(); };
            bottom.Controls.Add(_rescan);

            Label hint = new Label();
            hint.Text = "安全项默认勾选；谨慎项需手动勾选 · 正在使用的文件会自动跳过";
            hint.AutoSize = false;
            hint.AutoEllipsis = true;
            hint.Font = Theme.Ui(8.5F);
            hint.ForeColor = Theme.TextFaint;
            hint.BackColor = Color.Transparent;
            hint.TextAlign = ContentAlignment.MiddleLeft;
            hint.Location = new Point(Theme.S(18), btnY + Theme.S(4));
            hint.Size = new Size(Math.Max(Theme.S(80), scanX - Theme.S(32)), Theme.S(24));
            hint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            bottom.Controls.Add(hint);

            Controls.Add(_listHost);
            Controls.Add(bottom);
            Controls.Add(summaryBar);
            Controls.Add(top);

            FormClosing += delegate { _cancel = true; };
            Shown += delegate { StartScan(); };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.UseDarkTitleBar(Handle);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && !_cleaning)
            {
                e.SuppressKeyPress = true;
                Close();
                return;
            }
            base.OnKeyDown(e);
        }

        private void PaintRowBox(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (Pen pen = new Pen(Theme.Border))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            }
            using (SolidBrush b = new SolidBrush(Theme.Cyan))
            {
                e.Graphics.FillRectangle(b, 0, 0, Math.Max(2, Theme.S(2)), p.Height);
            }
        }

        private void BuildRows()
        {
            _listHost.SuspendLayout();
            for (int i = _rows.Count - 1; i >= 0; i--)
            {
                try { _rows[i].Box.Dispose(); }
                catch (Exception) { }
            }
            _rows.Clear();
            _listHost.Controls.Clear();

            int rowH = Theme.S(64);
            int stride = Theme.S(70);
            int y = Theme.S(6);
            int rowW = Math.Max(Theme.S(420), _listHost.ClientSize.Width - Theme.S(32));
            foreach (JunkCategory cat in _cats)
            {
                JunkRow row = new JunkRow();
                row.Cat = cat;

                Panel box = new Panel();
                box.BackColor = Theme.Panel;
                box.SetBounds(Theme.S(16), y, rowW, rowH);
                box.Paint += PaintRowBox;
                row.Box = box;

                ToggleCheck chk = new ToggleCheck(string.Empty);
                chk.SetBounds(Theme.S(12), Theme.S(17), Theme.S(46), Theme.S(30));
                chk.Checked = cat.SelectedByDefault;
                chk.Tag = cat;
                chk.CheckedChanged += delegate { UpdateSummary(); };
                row.Check = chk;

                Label name = new Label();
                name.Text = cat.Name;
                name.AutoSize = true;
                name.Font = Theme.UiBold(10.5F);
                name.ForeColor = Theme.Text;
                name.BackColor = Color.Transparent;
                name.Location = new Point(Theme.S(64), Theme.S(10));
                row.Name = name;

                Label desc = new Label();
                desc.Text = cat.Description;
                desc.AutoSize = false;
                desc.AutoEllipsis = true;
                desc.Font = Theme.Ui(8.5F);
                desc.ForeColor = Theme.TextMuted;
                desc.BackColor = Color.Transparent;
                desc.SetBounds(Theme.S(64), Theme.S(35), Math.Max(Theme.S(80), rowW - Theme.S(64) - Theme.S(124)), Theme.S(20));
                row.Desc = desc;

                FlatButton pick = null;
                if (cat.CollectSamples)
                {
                    pick = new FlatButton("选择文件", 84, 26);
                    pick.Font = Theme.UiBold(8.5F);
                    pick.SetColors(Theme.Panel, Theme.PanelHover, Theme.Border, Theme.Cyan, Theme.Accent, true);
                    pick.SetBounds(rowW - Theme.S(112) - Theme.S(10) - pick.Width, Theme.S(32), pick.Width, pick.Height);
                    pick.Click += delegate { OpenFilePicker(cat); };
                    row.Pick = pick;
                }

                Label size = new Label();
                size.Text = "扫描中…";
                size.AutoSize = false;
                size.AutoEllipsis = true;
                size.TextAlign = ContentAlignment.MiddleRight;
                size.Font = Theme.MonoBold(11F);
                size.ForeColor = Theme.TextFaint;
                size.BackColor = Color.Transparent;
                size.SetBounds(rowW - Theme.S(112), Theme.S(9), Theme.S(96), Theme.S(24));
                row.Size = size;

                Label risk = new Label();
                risk.Text = cat.Risk;
                risk.AutoSize = false;
                risk.TextAlign = ContentAlignment.MiddleRight;
                risk.Font = Theme.UiBold(8.5F);
                risk.ForeColor = cat.Risk == "安全" ? Theme.Green : Theme.Warning;
                risk.BackColor = Color.Transparent;
                risk.SetBounds(rowW - Theme.S(112), Theme.S(36), Theme.S(96), Theme.S(18));
                row.Risk = risk;

                EventHandler toggle = delegate
                {
                    if (_scanning || _cleaning) return;
                    row.Check.Checked = !row.Check.Checked;
                };
                box.Click += toggle;
                name.Click += toggle;
                desc.Click += toggle;
                size.Click += toggle;
                risk.Click += toggle;

                box.Controls.Add(chk);
                box.Controls.Add(name);
                box.Controls.Add(desc);
                box.Controls.Add(size);
                box.Controls.Add(risk);
                if (pick != null) box.Controls.Add(pick);
                _listHost.Controls.Add(box);

                _rows.Add(row);
                y += stride;
            }
            _listHost.AutoScrollMinSize = new Size(0, y + Theme.S(6));
            _listHost.ResumeLayout();
            LayoutRows();
        }

        private void LayoutRows()
        {
            if (_rows.Count == 0) return;
            int w = _listHost.ClientSize.Width;
            if (w <= Theme.S(100)) return;
            int rowW = Math.Max(Theme.S(420), w - Theme.S(32));
            foreach (JunkRow r in _rows)
            {
                r.Box.SetBounds(Theme.S(16), r.Box.Top, rowW, Theme.S(64));
                int descRightExtra = r.Pick != null ? r.Pick.Width + Theme.S(18) : 0;
                r.Desc.SetBounds(Theme.S(64), Theme.S(35), Math.Max(Theme.S(80), rowW - Theme.S(64) - Theme.S(124) - descRightExtra), Theme.S(20));
                r.Size.SetBounds(rowW - Theme.S(112), Theme.S(9), Theme.S(96), Theme.S(24));
                r.Risk.SetBounds(rowW - Theme.S(112), Theme.S(36), Theme.S(96), Theme.S(18));
                if (r.Pick != null)
                {
                    r.Pick.SetBounds(rowW - Theme.S(112) - Theme.S(10) - r.Pick.Width, Theme.S(32), r.Pick.Width, r.Pick.Height);
                }
            }
        }

        private void StartScan()
        {
            if (_scanning || _cleaning) return;
            _scanning = true;
            _cancel = false;
            _cats = JunkCleaner.BuildCategories();
            BuildRows();
            _status.Text = "正在扫描…";
            _status.ForeColor = Theme.Cyan;
            UpdateSummary();
            Task.Run(new Action(delegate
            {
                foreach (JunkCategory cat in _cats)
                {
                    if (_cancel) break;
                    JunkCategory c = cat;
                    try { JunkCleaner.Scan(c); }
                    catch (Exception) { c.Scanned = true; }
                    PostUpdate(c);
                }
                bool cancelled = _cancel;
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        if (IsDisposed) return;
                        _scanning = false;
                        if (!cancelled)
                        {
                            _status.Text = "扫描完成";
                            _status.ForeColor = Theme.Green;
                        }
                        UpdateRowsAll();
                        UpdateSummary();
                    }));
                }
                catch (Exception)
                {
                }
            }));
        }

        private void PostUpdate(JunkCategory c)
        {
            try
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke(new Action<JunkCategory>(delegate(JunkCategory cat)
                {
                    if (IsDisposed) return;
                    foreach (JunkRow r in _rows)
                    {
                        if (r.Cat == cat) UpdateRowUi(r);
                    }
                    UpdateSummary();
                }), c);
            }
            catch (Exception)
            {
            }
        }

        private void PostStatus(string text)
        {
            try
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke(new Action(delegate
                {
                    if (IsDisposed) return;
                    _status.Text = text;
                    _status.ForeColor = Theme.Cyan;
                }));
            }
            catch (Exception)
            {
            }
        }

        private void UpdateRowUi(JunkRow row)
        {
            if (row == null || row.Box.IsDisposed) return;
            JunkCategory c = row.Cat;
            if (!c.Scanned)
            {
                row.Size.Text = "扫描中…";
                row.Size.ForeColor = Theme.TextFaint;
                row.Desc.Text = c.Description;
                row.Desc.ForeColor = Theme.TextMuted;
                if (row.Pick != null) row.Pick.Enabled = false;
                return;
            }
            if (row.Pick != null) row.Pick.Enabled = c.Samples.Count > 0;
            row.Size.Text = JunkCleaner.FormatSize(c.Bytes);
            row.Size.ForeColor = c.HasJunk ? Theme.Text : Theme.TextFaint;
            if (c.Detected.Length > 0)
            {
                row.Desc.Text = c.Detected;
                row.Desc.ForeColor = Theme.Cyan;
            }
            else
            {
                row.Desc.Text = c.Description;
                row.Desc.ForeColor = Theme.TextMuted;
            }
        }

        private void UpdateRowsAll()
        {
            foreach (JunkRow r in _rows)
            {
                UpdateRowUi(r);
            }
        }

        private int SelectedJunkCount()
        {
            int n = 0;
            foreach (JunkRow r in _rows)
            {
                if (r.Check.Checked && r.Cat.HasJunk) n++;
            }
            return n;
        }

        private void UpdateSummary()
        {
            if (IsDisposed) return;
            long avail = 0;
            int availFiles = 0;
            long sel = 0;
            int selCount = 0;
            int done = 0;
            if (_rows.Count == 0 || _cats == null)
            {
                _summary.Text = "正在准备扫描…";
                UpdateButtons();
                return;
            }
            foreach (JunkRow r in _rows)
            {
                JunkCategory c = r.Cat;
                if (c.Scanned) done++;
                if (c.HasJunk)
                {
                    avail += c.Bytes;
                    availFiles += c.Files;
                    if (r.Check.Checked)
                    {
                        sel += c.Bytes;
                        selCount++;
                    }
                }
            }
            if (done == 0)
            {
                _summary.Text = "正在扫描垃圾…";
            }
            else if (done < _rows.Count)
            {
                _summary.Text = "正在扫描 " + done + "/" + _rows.Count + " 类 · 已发现 " + JunkCleaner.FormatSize(avail)
                    + " · 已选 " + selCount + " 类 " + JunkCleaner.FormatSize(sel);
            }
            else
            {
                _summary.Text = "发现可清理 " + JunkCleaner.FormatSize(avail) + "（" + availFiles + " 项） · 已选 "
                    + selCount + " 类 " + JunkCleaner.FormatSize(sel);
            }
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool busy = _scanning || _cleaning;
            _rescan.Enabled = !busy;
            _close.Enabled = !_cleaning;
            _ai.Enabled = !busy;
            _clean.Enabled = !busy && SelectedJunkCount() > 0;
        }

        private void OnCleanClick()
        {
            if (_scanning || _cleaning) return;
            List<JunkRow> selected = new List<JunkRow>();
            foreach (JunkRow r in _rows)
            {
                if (r.Check.Checked && r.Cat.HasJunk) selected.Add(r);
            }
            if (selected.Count == 0)
            {
                GeekDialog.Info(this, "没有可清理的项目", "请等待扫描完成，并勾选至少一个扫描出垃圾的类别。", false);
                return;
            }
            long total = 0;
            int totalFiles = 0;
            bool hasCaution = false;
            StringBuilder body = new StringBuilder();
            body.AppendLine("即将清理以下垃圾（不进入回收站，清理后无法恢复）：");
            body.AppendLine();
            foreach (JunkRow r in selected)
            {
                JunkCategory c = r.Cat;
                total += c.Bytes;
                totalFiles += c.Files;
                if (c.Risk != "安全") hasCaution = true;
                body.AppendLine("  · [" + c.Risk + "] " + c.Name + " —— " + JunkCleaner.FormatSize(c.Bytes) + "（" + c.Files + " 项）");
                if (c.Samples.Count > 0)
                {
                    int shown = Math.Min(6, c.Samples.Count);
                    for (int i = 0; i < shown; i++)
                    {
                        JunkFileSample s = c.Samples[i];
                        body.AppendLine("      - " + s.Name + "（" + JunkCleaner.FormatSize(s.Bytes) + "）");
                    }
                    if (c.Files > shown)
                    {
                        body.AppendLine("      … 其余 " + (c.Files - shown) + " 个文件（按大小排序，仅列出最大的 " + shown + " 个）");
                    }
                }
            }
            body.AppendLine();
            if (hasCaution)
            {
                body.AppendLine("注意：包含「谨慎」类别（回收站清空后无法还原；Windows 更新缓存删除后下次更新会自动重新下载；下载的安装包与大文件删除后无法恢复，请确认其中没有还要用到的安装包 / 压缩包 / 游戏文件）。");
            }
            body.AppendLine("正在被程序占用的文件会自动跳过；建议先关闭浏览器等正在缓存的应用。");
            if (!GeekDialog.Confirm(this, "确认清理垃圾（" + JunkCleaner.FormatSize(total) + "）", body.ToString(), "允许清理", true))
            {
                return;
            }
            StartClean(selected);
        }

        private void StartClean(List<JunkRow> selected)
        {
            _cleaning = true;
            _status.Text = "正在清理…";
            _status.ForeColor = Theme.Cyan;
            UpdateButtons();
            Task.Run(new Action(delegate
            {
                JunkCleanResult total = new JunkCleanResult();
                int catDone = 0;
                foreach (JunkRow r in selected)
                {
                    JunkCategory c = r.Cat;
                    PostStatus("正在清理：" + c.Name + " …");
                    JunkCleanResult one;
                    try { one = JunkCleaner.Clean(c); }
                    catch (Exception)
                    {
                        one = new JunkCleanResult();
                        one.SkippedFiles++;
                    }
                    total.Add(one);
                    catDone++;
                    PostStatus("正在清理：" + catDone + "/" + selected.Count + " 类已完成");
                }
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        if (IsDisposed) return;
                        _cleaning = false;
                        UpdateSummary();
                        UpdateButtons();
                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine("已释放空间：" + JunkCleaner.FormatSize(total.FreedBytes));
                        sb.AppendLine("删除项目：" + total.RemovedFiles + " 项"
                            + (total.RemovedDirs > 0 ? "，移除空文件夹：" + total.RemovedDirs + " 个" : string.Empty));
                        if (total.SkippedFiles > 0)
                        {
                            sb.AppendLine("跳过（正在使用或无权限）：" + total.SkippedFiles + " 项");
                        }
                        sb.AppendLine();
                        sb.AppendLine("窗口会自动重新扫描，查看剩余可清理项。");
                        GeekDialog.Info(this, "清理完成", sb.ToString(), false);
                        if (!IsDisposed) StartScan();
                    }));
                }
                catch (Exception)
                {
                }
            }));
        }

        private void OpenFilePicker(JunkCategory cat)
        {
            if (_scanning || _cleaning || cat == null) return;
            if (cat.Samples.Count == 0)
            {
                GeekDialog.Info(this, "没有检测到文件", "这一类当前没有扫描出可选择的文件。", false);
                return;
            }
            using (JunkFilesForm form = new JunkFilesForm(cat))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    StartScan();
                }
            }
        }

        private void OpenAi()
        {
            if (_scanning || _cleaning) return;
            using (AgentForm form = new AgentForm(_main, null, "扫描一下电脑里的垃圾缓存，告诉我有哪些可以安全清理；安全的类别直接帮我清理掉，谨慎的要先问我。"))
            {
                form.ShowDialog(this);
            }
        }
    }

    // ---------- 文件选择删除窗口（「下载的安装包与大文件」逐文件勾选删除） ----------

    internal sealed class JunkFilesForm : Form
    {
        private sealed class FileRow
        {
            public JunkFileSample Sample;
            public Panel Box;
            public ToggleCheck Check;
            public Label Name;
            public Label PathLabel;
            public Label Size;
        }

        private readonly JunkCategory _cat;
        private readonly List<JunkFileSample> _items = new List<JunkFileSample>();
        private readonly List<FileRow> _rows = new List<FileRow>();
        private readonly Panel _listHost = new Panel();
        private readonly Label _summary = new Label();
        private readonly FlatButton _allBtn = new FlatButton("全选", 72, 30);
        private readonly FlatButton _noneBtn = new FlatButton("清空", 72, 30);
        private readonly FlatButton _deleteBtn = new FlatButton("删除选中", 128, 32);
        private readonly FlatButton _cancelBtn = new FlatButton("取消", 88, 32);
        private bool _deleting;

        public JunkFilesForm(JunkCategory cat)
        {
            _cat = cat;
            Text = "选择要删除的文件 · 小轩清理大师";
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            Font = Theme.Ui(9.5F);
            ClientSize = new Size(Theme.S(820), Theme.S(620));
            MinimumSize = new Size(Theme.S(640), Theme.S(440));
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;
            KeyPreview = true;

            _items.AddRange(cat.Samples);
            _items.Sort(delegate(JunkFileSample a, JunkFileSample b) { return b.Bytes.CompareTo(a.Bytes); });
            int cw = ClientSize.Width;

            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = Theme.S(64);
            top.Width = cw;
            top.BackColor = Theme.Bg;
            top.Paint += delegate(object s, PaintEventArgs pe)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    pe.Graphics.DrawLine(pen, 0, top.Height - 1, top.Width, top.Height - 1);
                }
            };
            Label title = new Label();
            title.Text = "选择要删除的文件 // " + cat.Name;
            title.AutoSize = true;
            title.Font = Theme.MonoBold(11F);
            title.ForeColor = Theme.Cyan;
            title.BackColor = Color.Transparent;
            title.Location = new Point(Theme.S(18), Theme.S(9));
            top.Controls.Add(title);
            Label sub = new Label();
            sub.Text = "勾选要删除的文件后点「删除选中」——只有勾选的文件会被删除（不进入回收站，删除后无法恢复）";
            sub.AutoSize = false;
            sub.AutoEllipsis = true;
            sub.Font = Theme.Ui(9F);
            sub.ForeColor = Theme.TextMuted;
            sub.BackColor = Color.Transparent;
            sub.Location = new Point(Theme.S(20), Theme.S(35));
            sub.Size = new Size(cw - Theme.S(40), Theme.S(20));
            sub.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            top.Controls.Add(sub);

            Panel summaryBar = new Panel();
            summaryBar.Dock = DockStyle.Top;
            summaryBar.Height = Theme.S(40);
            summaryBar.Width = cw;
            summaryBar.BackColor = Theme.Panel;
            summaryBar.Paint += delegate(object s, PaintEventArgs pe)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    pe.Graphics.DrawLine(pen, 0, summaryBar.Height - 1, summaryBar.Width, summaryBar.Height - 1);
                }
            };
            _summary.AutoSize = false;
            _summary.AutoEllipsis = true;
            _summary.Font = Theme.UiBold(9.5F);
            _summary.ForeColor = Theme.Text;
            _summary.BackColor = Color.Transparent;
            _summary.Location = new Point(Theme.S(18), Theme.S(10));
            _summary.Size = new Size(cw - Theme.S(36), Theme.S(20));
            _summary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _summary.Text = "正在加载文件列表…";
            summaryBar.Controls.Add(_summary);

            _listHost.Dock = DockStyle.Fill;
            _listHost.BackColor = Theme.Bg;
            _listHost.AutoScroll = true;
            _listHost.Resize += delegate { LayoutRows(); };

            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = Theme.S(64);
            bottom.Width = cw;
            bottom.BackColor = Theme.Bg;
            bottom.Paint += delegate(object s, PaintEventArgs pe)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    pe.Graphics.DrawLine(pen, 0, 0, bottom.Width, 0);
                }
            };
            int btnY = Theme.S(16);

            _allBtn.Font = Theme.UiBold(9F);
            _allBtn.Location = new Point(Theme.S(18), btnY);
            _allBtn.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _allBtn.Click += delegate
            {
                if (_deleting) return;
                foreach (FileRow r in _rows) r.Check.Checked = true;
            };
            bottom.Controls.Add(_allBtn);

            _noneBtn.Font = Theme.UiBold(9F);
            _noneBtn.Location = new Point(Theme.S(18) + _allBtn.Width + Theme.S(8), btnY);
            _noneBtn.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _noneBtn.Click += delegate
            {
                if (_deleting) return;
                foreach (FileRow r in _rows) r.Check.Checked = false;
            };
            bottom.Controls.Add(_noneBtn);

            int cancelX = cw - Theme.S(16) - _cancelBtn.Width;
            int deleteX = cancelX - Theme.S(8) - _deleteBtn.Width;
            _cancelBtn.Font = Theme.UiBold(9F);
            _cancelBtn.Location = new Point(cancelX, btnY);
            _cancelBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _cancelBtn.Click += delegate { Close(); };
            bottom.Controls.Add(_cancelBtn);

            _deleteBtn.Font = Theme.UiBold(9F);
            _deleteBtn.SetColors(Theme.Danger, Theme.DangerHover, Theme.DangerPressed, Color.White, Theme.Danger, false);
            _deleteBtn.Location = new Point(deleteX, btnY);
            _deleteBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _deleteBtn.Click += delegate { OnDeleteClick(); };
            bottom.Controls.Add(_deleteBtn);

            Label hint = new Label();
            hint.Text = "按大小从大到小排序 · 显示文件名、所在文件夹与大小";
            hint.AutoSize = false;
            hint.AutoEllipsis = true;
            hint.Font = Theme.Ui(8.5F);
            hint.ForeColor = Theme.TextFaint;
            hint.BackColor = Color.Transparent;
            hint.TextAlign = ContentAlignment.MiddleLeft;
            hint.Location = new Point(_noneBtn.Right + Theme.S(16), btnY + Theme.S(4));
            hint.Size = new Size(Math.Max(Theme.S(80), deleteX - _noneBtn.Right - Theme.S(24)), Theme.S(24));
            hint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            bottom.Controls.Add(hint);

            Controls.Add(_listHost);
            Controls.Add(bottom);
            Controls.Add(summaryBar);
            Controls.Add(top);

            Shown += delegate
            {
                BuildRows();
                UpdateSummary();
            };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.UseDarkTitleBar(Handle);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && !_deleting)
            {
                e.SuppressKeyPress = true;
                Close();
                return;
            }
            base.OnKeyDown(e);
        }

        private void BuildRows()
        {
            _listHost.SuspendLayout();
            _rows.Clear();
            _listHost.Controls.Clear();
            int rowH = Theme.S(50);
            int stride = Theme.S(56);
            int y = Theme.S(6);
            int rowW = Math.Max(Theme.S(420), _listHost.ClientSize.Width - Theme.S(32));
            foreach (JunkFileSample s in _items)
            {
                FileRow row = new FileRow();
                row.Sample = s;

                Panel box = new Panel();
                box.BackColor = Theme.Panel;
                box.SetBounds(Theme.S(16), y, rowW, rowH);
                box.Paint += delegate(object snd, PaintEventArgs pe)
                {
                    Panel p = (Panel)snd;
                    using (Pen pen = new Pen(Theme.Border))
                    {
                        pe.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                    }
                    using (SolidBrush b = new SolidBrush(Theme.Cyan))
                    {
                        pe.Graphics.FillRectangle(b, 0, 0, Math.Max(2, Theme.S(2)), p.Height);
                    }
                };
                row.Box = box;

                ToggleCheck chk = new ToggleCheck(string.Empty);
                chk.SetBounds(Theme.S(12), Theme.S(11), Theme.S(46), Theme.S(28));
                chk.Checked = false;
                chk.CheckedChanged += delegate { UpdateSummary(); };
                row.Check = chk;

                Label name = new Label();
                name.Text = s.Name;
                name.AutoSize = false;
                name.AutoEllipsis = true;
                name.Font = Theme.UiBold(9.5F);
                name.ForeColor = Theme.Text;
                name.BackColor = Color.Transparent;
                name.SetBounds(Theme.S(64), Theme.S(6), Math.Max(Theme.S(80), rowW - Theme.S(64) - Theme.S(124)), Theme.S(20));
                row.Name = name;

                Label path = new Label();
                try { path.Text = System.IO.Path.GetDirectoryName(s.FullPath) ?? string.Empty; }
                catch (Exception) { path.Text = string.Empty; }
                path.AutoSize = false;
                path.AutoEllipsis = true;
                path.Font = Theme.Ui(8F);
                path.ForeColor = Theme.TextMuted;
                path.BackColor = Color.Transparent;
                path.SetBounds(Theme.S(64), Theme.S(27), Math.Max(Theme.S(80), rowW - Theme.S(64) - Theme.S(124)), Theme.S(17));
                row.PathLabel = path;

                Label size = new Label();
                size.Text = JunkCleaner.FormatSize(s.Bytes);
                size.AutoSize = false;
                size.AutoEllipsis = true;
                size.TextAlign = ContentAlignment.MiddleRight;
                size.Font = Theme.MonoBold(9.5F);
                size.ForeColor = Theme.Text;
                size.BackColor = Color.Transparent;
                size.SetBounds(rowW - Theme.S(112), Theme.S(13), Theme.S(96), Theme.S(24));
                row.Size = size;

                EventHandler toggle = delegate
                {
                    if (_deleting) return;
                    row.Check.Checked = !row.Check.Checked;
                };
                box.Click += toggle;
                name.Click += toggle;
                path.Click += toggle;
                size.Click += toggle;

                box.Controls.Add(chk);
                box.Controls.Add(name);
                box.Controls.Add(path);
                box.Controls.Add(size);
                _listHost.Controls.Add(box);
                _rows.Add(row);
                y += stride;
            }
            _listHost.AutoScrollMinSize = new Size(0, y + Theme.S(6));
            _listHost.ResumeLayout();
            LayoutRows();
        }

        private void LayoutRows()
        {
            if (_rows.Count == 0) return;
            int w = _listHost.ClientSize.Width;
            if (w <= Theme.S(100)) return;
            int rowW = Math.Max(Theme.S(420), w - Theme.S(32));
            foreach (FileRow r in _rows)
            {
                r.Box.SetBounds(Theme.S(16), r.Box.Top, rowW, Theme.S(50));
                int textW = Math.Max(Theme.S(80), rowW - Theme.S(64) - Theme.S(124));
                r.Name.SetBounds(Theme.S(64), Theme.S(6), textW, Theme.S(20));
                r.PathLabel.SetBounds(Theme.S(64), Theme.S(27), textW, Theme.S(17));
                r.Size.SetBounds(rowW - Theme.S(112), Theme.S(13), Theme.S(96), Theme.S(24));
            }
        }

        private void UpdateSummary()
        {
            if (IsDisposed) return;
            int n = 0;
            long sel = 0;
            long total = 0;
            foreach (JunkFileSample s in _items) total += s.Bytes;
            foreach (FileRow r in _rows)
            {
                if (r.Check.Checked)
                {
                    n++;
                    sel += r.Sample.Bytes;
                }
            }
            _summary.Text = "已选 " + n + " 个文件 · " + JunkCleaner.FormatSize(sel)
                + "　（共检测到 " + _items.Count + " 个文件，合计 " + JunkCleaner.FormatSize(total) + "）";
            _deleteBtn.Text = n > 0 ? "删除选中（" + n + "）" : "删除选中";
            _deleteBtn.Enabled = n > 0 && !_deleting;
            _allBtn.Enabled = !_deleting && _rows.Count > 0;
            _noneBtn.Enabled = !_deleting && n > 0;
            _cancelBtn.Enabled = !_deleting;
        }

        private void OnDeleteClick()
        {
            if (_deleting) return;
            List<JunkFileSample> picked = new List<JunkFileSample>();
            long total = 0;
            foreach (FileRow r in _rows)
            {
                if (r.Check.Checked)
                {
                    picked.Add(r.Sample);
                    total += r.Sample.Bytes;
                }
            }
            if (picked.Count == 0)
            {
                GeekDialog.Info(this, "没有选中文件", "请先勾选要删除的文件。", false);
                return;
            }
            StringBuilder body = new StringBuilder();
            body.AppendLine("即将删除以下文件（不进入回收站，删除后无法恢复）：");
            body.AppendLine();
            int shown = Math.Min(12, picked.Count);
            for (int i = 0; i < shown; i++)
            {
                JunkFileSample s = picked[i];
                body.AppendLine("  · " + s.Name + "（" + JunkCleaner.FormatSize(s.Bytes) + "）");
                string dir = null;
                try { dir = System.IO.Path.GetDirectoryName(s.FullPath); }
                catch (Exception) { }
                if (!string.IsNullOrEmpty(dir)) body.AppendLine("      " + dir);
            }
            if (picked.Count > shown)
            {
                body.AppendLine("  … 其余 " + (picked.Count - shown) + " 个文件");
            }
            body.AppendLine();
            body.AppendLine("共 " + picked.Count + " 个文件，合计 " + JunkCleaner.FormatSize(total) + "；正在被程序占用的文件会自动跳过。");
            if (!GeekDialog.Confirm(this, "确认删除选中的文件（" + JunkCleaner.FormatSize(total) + "）", body.ToString(), "允许删除", true))
            {
                return;
            }
            _deleting = true;
            UpdateSummary();
            Cursor = Cursors.WaitCursor;
            JunkCleanResult res;
            try
            {
                res = JunkCleaner.DeleteSamples(_cat, picked);
            }
            catch (Exception)
            {
                res = new JunkCleanResult();
                res.SkippedFiles = picked.Count;
            }
            Cursor = Cursors.Default;
            _deleting = false;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("已删除文件：" + res.RemovedFiles + " 个");
            sb.AppendLine("已释放空间：" + JunkCleaner.FormatSize(res.FreedBytes));
            if (res.SkippedFiles > 0)
            {
                sb.AppendLine("跳过（正在使用 / 无权限 / 已不存在）：" + res.SkippedFiles + " 个");
            }
            sb.AppendLine();
            sb.AppendLine("返回垃圾清理窗口后会自动重新扫描剩余文件。");
            GeekDialog.Info(this, "删除完成", sb.ToString(), false);
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    // ---------- Agent 工具集（本地执行；删除类工具必须经用户弹窗确认） ----------

    internal delegate bool AgentConfirmHandler(string title, string body, string okText);

    internal sealed class AgentContext
    {
        public MainForm Main;
        public AgentConfirmHandler Confirm;
    }

    internal static class AgentTools
    {
        private static List<AgentToolSpec> _specs;

        public static List<AgentToolSpec> GetSpecs()
        {
            if (_specs != null) return _specs;
            List<AgentToolSpec> list = new List<AgentToolSpec>();
            list.Add(Spec("list_installed_apps",
                "列出本机已安装的应用（桌面程序与 Store 应用），可按关键词过滤，返回名称、类型、版本、发布者、安装目录。",
                "{\"type\":\"object\",\"properties\":{\"keyword\":{\"type\":\"string\",\"description\":\"可选，按名称/原名/发布者/包名过滤的关键词\"}},\"required\":[]}"));
            list.Add(Spec("scan_leftovers",
                "对指定桌面应用执行残留扫描（卸载登记项、SOFTWARE 同名键、App Paths、开机启动项、安装目录与同名目录、快捷方式），返回候选残留清单。",
                "{\"type\":\"object\",\"properties\":{\"app_name\":{\"type\":\"string\",\"description\":\"应用名称（显示名或原名，支持部分匹配）\"}},\"required\":[\"app_name\"]}"));
            list.Add(Spec("add_leftover_candidate",
                "把 scan_leftovers 未列出的可疑残留加入该应用的「强制删除」候选清单（本地会先验证路径存在且安全）。",
                "{\"type\":\"object\",\"properties\":{\"app_name\":{\"type\":\"string\"},\"kind\":{\"type\":\"string\",\"enum\":[\"folder\",\"file\",\"registry_key\",\"registry_value\"]},\"path\":{\"type\":\"string\",\"description\":\"文件夹/文件路径，或注册表路径（支持 HKLM\\\\SOFTWARE\\\\...、HKLM32\\\\SOFTWARE\\\\...、HKCU\\\\Software\\\\...）\"},\"value_name\":{\"type\":\"string\",\"description\":\"kind=registry_value 时的值名称\"},\"reason\":{\"type\":\"string\"}},\"required\":[\"app_name\",\"kind\",\"path\"]}"));
            list.Add(Spec("list_folder",
                "列出指定文件夹的内容（子文件夹与文件，含大小与修改时间）。",
                "{\"type\":\"object\",\"properties\":{\"path\":{\"type\":\"string\"}},\"required\":[\"path\"]}"));
            list.Add(Spec("search_files",
                "在指定目录下按名称关键词递归搜索文件与文件夹（最多 4 层）。",
                "{\"type\":\"object\",\"properties\":{\"root\":{\"type\":\"string\"},\"pattern\":{\"type\":\"string\"},\"max_results\":{\"type\":\"integer\"}},\"required\":[\"root\",\"pattern\"]}"));
            list.Add(Spec("get_path_info",
                "查看文件或文件夹是否存在、大小、条目数量、创建/修改时间。",
                "{\"type\":\"object\",\"properties\":{\"path\":{\"type\":\"string\"}},\"required\":[\"path\"]}"));
            list.Add(Spec("read_text_file",
                "读取文本文件（.txt/.log/.ini/.cfg/.json/.xml 等）的前若干字节，用于确认文件内容。",
                "{\"type\":\"object\",\"properties\":{\"path\":{\"type\":\"string\"},\"max_bytes\":{\"type\":\"integer\"}},\"required\":[\"path\"]}"));
            list.Add(Spec("registry_query",
                "读取一个注册表项：列出子键名称与值（只读）。路径格式：HKLM\\\\SOFTWARE\\\\...、HKLM32\\\\SOFTWARE\\\\...（32 位视图）或 HKCU\\\\Software\\\\...。",
                "{\"type\":\"object\",\"properties\":{\"key\":{\"type\":\"string\"}},\"required\":[\"key\"]}"));
            list.Add(Spec("find_registry",
                "按关键词搜索注册表：卸载登记项（DisplayName）与 SOFTWARE 下同名一级子键。",
                "{\"type\":\"object\",\"properties\":{\"keyword\":{\"type\":\"string\"}},\"required\":[\"keyword\"]}"));
            list.Add(Spec("scan_junk",
                "扫描电脑中的系统垃圾与软件缓存（临时文件、浏览器缓存、系统缩略图/着色器缓存、错误报告、开发工具缓存、下载的安装包与大文件、回收站、Windows 更新缓存），按类别返回 id、名称、风险等级（安全/谨慎）、可清理大小与项目数；downloads 类别还会返回检测到的具体文件名与大小。只读，不会删除任何内容。",
                "{\"type\":\"object\",\"properties\":{},\"required\":[]}"));
            list.Add(Spec("clean_junk",
                "清理扫描出的系统垃圾与缓存（不进入回收站，不可恢复）。categories 填 'safe'（只清理全部安全类别，推荐）、'all'（含谨慎类别）或 scan_junk 返回的类别 id（逗号分隔，如 temp,browser）。执行前会弹窗汇总各类别大小（downloads 等类别还会列出检测到的文件名）让用户确认。",
                "{\"type\":\"object\",\"properties\":{\"categories\":{\"type\":\"string\",\"description\":\"'safe' | 'all' | 逗号分隔的类别 id\"},\"reason\":{\"type\":\"string\",\"description\":\"清理理由（显示在确认弹窗里）\"}},\"required\":[\"categories\"]}"));
            list.Add(Spec("delete_path",
                "删除一个文件或文件夹（不可恢复）。只有确认属于待清理软件残留时才调用；执行前会弹窗让用户确认。",
                "{\"type\":\"object\",\"properties\":{\"path\":{\"type\":\"string\"},\"reason\":{\"type\":\"string\",\"description\":\"删除理由（显示在确认弹窗里）\"}},\"required\":[\"path\",\"reason\"]}"));
            list.Add(Spec("delete_registry_key",
                "删除一个注册表项及其子键（不可恢复）。只允许 SOFTWARE 下的软件专属键或卸载登记项；执行前会弹窗让用户确认。",
                "{\"type\":\"object\",\"properties\":{\"key\":{\"type\":\"string\"},\"reason\":{\"type\":\"string\"}},\"required\":[\"key\",\"reason\"]}"));
            list.Add(Spec("delete_registry_value",
                "删除注册表项下的一个值（如开机启动项）。执行前会弹窗让用户确认。",
                "{\"type\":\"object\",\"properties\":{\"key\":{\"type\":\"string\"},\"value_name\":{\"type\":\"string\"},\"reason\":{\"type\":\"string\"}},\"required\":[\"key\",\"value_name\",\"reason\"]}"));
            _specs = list;
            return _specs;
        }

        private static AgentToolSpec Spec(string name, string description, string schema)
        {
            AgentToolSpec s = new AgentToolSpec();
            s.Name = name;
            s.Description = description;
            s.SchemaJson = schema;
            return s;
        }

        public static string Execute(string name, string argumentsJson, AgentContext ctx)
        {
            Dictionary<string, object> args = null;
            try { args = MiniJson.AsObject(MiniJson.Parse(string.IsNullOrEmpty(argumentsJson) ? "{}" : argumentsJson)); }
            catch (Exception) { }
            if (args == null) args = new Dictionary<string, object>();
            switch (name)
            {
                case "list_installed_apps": return DoListApps(args, ctx);
                case "scan_leftovers": return DoScanLeftovers(args, ctx);
                case "add_leftover_candidate": return DoAddCandidate(args, ctx);
                case "list_folder": return DoListFolder(args);
                case "search_files": return DoSearchFiles(args);
                case "get_path_info": return DoPathInfo(args);
                case "read_text_file": return DoReadText(args);
                case "registry_query": return DoRegistryQuery(args);
                case "find_registry": return DoFindRegistry(args);
                case "scan_junk": return DoScanJunk(args, ctx);
                case "clean_junk": return DoCleanJunk(args, ctx);
                case "delete_path": return DoDeletePath(args, ctx);
                case "delete_registry_key": return DoDeleteRegKey(args, ctx);
                case "delete_registry_value": return DoDeleteRegValue(args, ctx);
                default: return "未知工具：" + name;
            }
        }

        private static string Arg(Dictionary<string, object> args, string key)
        {
            object v;
            if (args != null && args.TryGetValue(key, out v) && v != null)
            {
                return Convert.ToString(v, CultureInfo.InvariantCulture).Trim();
            }
            return string.Empty;
        }

        private static string ExpandPath(string raw)
        {
            try
            {
                return Path.GetFullPath(Environment.ExpandEnvironmentVariables((raw ?? string.Empty).Trim().Trim('"')));
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private static string SizeText(long bytes)
        {
            if (bytes >= 1073741824L) return (bytes / 1073741824.0).ToString("0.##") + " GB";
            if (bytes >= 1048576L) return (bytes / 1048576.0).ToString("0.##") + " MB";
            if (bytes >= 1024L) return (bytes / 1024.0).ToString("0.#") + " KB";
            return bytes + " B";
        }

        // ----- 只读工具 -----

        private static string DoListApps(Dictionary<string, object> args, AgentContext ctx)
        {
            string kw = Arg(args, "keyword").ToLowerInvariant();
            List<AppEntry> apps = ctx.Main.SnapshotApps();
            StringBuilder sb = new StringBuilder();
            int shown = 0;
            int total = 0;
            foreach (AppEntry app in apps)
            {
                if (kw.Length > 0)
                {
                    string hay = (app.Name + "\n" + app.OriginalName + "\n" + app.Publisher + "\n" + app.PackageName).ToLowerInvariant();
                    if (hay.IndexOf(kw, StringComparison.Ordinal) < 0) continue;
                }
                total++;
                if (shown >= 60) continue;
                shown++;
                sb.Append("[").Append(app.Kind).Append("] ").Append(app.Name);
                if (app.OriginalName.Length > 0 && app.OriginalName != app.Name) sb.Append("（原名：").Append(app.OriginalName).Append("）");
                if (app.Version.Length > 0) sb.Append(" | 版本 ").Append(app.Version);
                if (app.Publisher.Length > 0) sb.Append(" | 发布者 ").Append(app.Publisher);
                if (app.InstallDir.Length > 0) sb.Append(" | 目录 ").Append(app.InstallDir);
                if (app.Kind != "桌面" && app.PackageName.Length > 0) sb.Append(" | 包名 ").Append(app.PackageName);
                sb.AppendLine();
            }
            if (total == 0) return "未找到匹配的已安装应用。";
            if (total > shown) sb.AppendLine("… 其余 " + (total - shown) + " 项未显示（可加关键词缩小范围）");
            return "共 " + total + " 项，显示 " + shown + " 项：\n" + sb.ToString();
        }

        private static AppEntry FindApp(List<AppEntry> apps, string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            string want = name.Trim();
            foreach (AppEntry app in apps)
            {
                if (string.Equals(app.Name, want, StringComparison.OrdinalIgnoreCase) || string.Equals(app.OriginalName, want, StringComparison.OrdinalIgnoreCase)) return app;
            }
            string norm = MainForm.NormalizeName(want);
            if (norm.Length == 0) return null;
            AppEntry best = null;
            int bestScore = int.MaxValue;
            foreach (AppEntry app in apps)
            {
                string a = MainForm.NormalizeName(app.Name);
                string b = MainForm.NormalizeName(app.OriginalName);
                if (a.Length > 0 && (a.IndexOf(norm, StringComparison.Ordinal) >= 0 || norm.IndexOf(a, StringComparison.Ordinal) >= 0))
                {
                    if (a.Length < bestScore) { best = app; bestScore = a.Length; }
                }
                else if (b.Length > 0 && (b.IndexOf(norm, StringComparison.Ordinal) >= 0 || norm.IndexOf(b, StringComparison.Ordinal) >= 0))
                {
                    if (b.Length < bestScore) { best = app; bestScore = b.Length; }
                }
            }
            return best;
        }

        private static string DoScanLeftovers(Dictionary<string, object> args, AgentContext ctx)
        {
            AppEntry app = FindApp(ctx.Main.SnapshotApps(), Arg(args, "app_name"));
            if (app == null) return "未找到该应用。请先用 list_installed_apps 查看准确名称。";
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("应用：" + app.Name + (app.OriginalName.Length > 0 && app.OriginalName != app.Name ? "（原名：" + app.OriginalName + "）" : string.Empty) + "  [" + app.Kind + "]");
            if (app.Publisher.Length > 0 || app.Version.Length > 0) sb.AppendLine("发布者：" + app.Publisher + "  版本：" + app.Version);
            if (app.InstallDir.Length > 0) sb.AppendLine("推断安装目录：" + app.InstallDir);
            if (app.RegSubKey.Length > 0) sb.AppendLine("卸载登记项：" + MainForm.HiveLabel(app.RegHive, app.RegView) + "\\" + app.RegSubKey);
            if (app.Kind != "桌面")
            {
                sb.AppendLine("这是 " + app.Kind + " 类型应用（Store/系统/框架），由系统包管理器移除，没有传统文件残留扫描结果。");
            }
            else
            {
                List<LeftoverItem> items = MainForm.ScanLeftovers(app);
                sb.AppendLine();
                if (items == null || items.Count == 0)
                {
                    sb.AppendLine("启发式扫描未发现残留。");
                }
                else
                {
                    sb.AppendLine("启发式扫描候选残留（共 " + items.Count + " 项）：");
                    for (int i = 0; i < items.Count; i++)
                    {
                        sb.AppendLine("[" + i + "] [" + items[i].Kind + "] " + items[i].Target);
                    }
                }
            }
            if (app.AiExtras != null && app.AiExtras.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("此前 AI 补充并已加入强制删除的残留（共 " + app.AiExtras.Count + " 项）：");
                foreach (LeftoverItem item in app.AiExtras)
                {
                    sb.AppendLine("  [AI] [" + item.Kind + "] " + item.Target);
                }
            }
            return sb.ToString();
        }

        private static string DoAddCandidate(Dictionary<string, object> args, AgentContext ctx)
        {
            string appName = Arg(args, "app_name");
            string kindRaw = Arg(args, "kind").ToLowerInvariant();
            string pathRaw = Arg(args, "path");
            string valueName = Arg(args, "value_name");
            string reason = Arg(args, "reason");
            AppEntry app = FindApp(ctx.Main.SnapshotApps(), appName);
            if (app == null) return "未找到应用：" + appName + "。请先用 list_installed_apps 查看。";
            if (app.Kind != "桌面") return "拒绝：只有桌面程序支持残留候选补充（" + app.Name + " 是 " + app.Kind + " 类型）。";
            LeftoverItem item = null;
            bool isFolder = kindRaw == "folder" || kindRaw == "文件夹";
            bool isFile = kindRaw == "file" || kindRaw == "文件" || kindRaw == "shortcut" || kindRaw == "快捷方式";
            bool isKey = kindRaw == "registry_key" || kindRaw == "regkey" || kindRaw == "注册表项";
            bool isVal = kindRaw == "registry_value" || kindRaw == "regvalue" || kindRaw == "注册表值";
            if (isFolder || isFile)
            {
                string full = ExpandPath(pathRaw);
                if (full.Length == 0) return "拒绝：路径无效。";
                if (isFolder)
                {
                    if (!Directory.Exists(full)) return "拒绝：文件夹不存在：" + full;
                    if (!MainForm.IsSafeDirectory(full)) return "拒绝：该目录不在安全范围内（系统/用户/程序根目录、通用名或过短路径）。";
                    item = new LeftoverItem();
                    item.Kind = "文件夹";
                    item.FilePath = full;
                    item.Target = full;
                }
                else
                {
                    if (!File.Exists(full)) return "拒绝：文件不存在：" + full;
                    string win = Environment.GetFolderPath(Environment.SpecialFolder.Windows).TrimEnd('\\');
                    if (win.Length > 0 && full.StartsWith(win + "\\", StringComparison.OrdinalIgnoreCase)) return "拒绝：不能操作 Windows 系统目录下的文件。";
                    string parent = Path.GetDirectoryName(full);
                    string root = Path.GetPathRoot(full);
                    if (string.IsNullOrEmpty(parent) || string.IsNullOrEmpty(root) || string.Equals(parent.TrimEnd('\\'), root.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) return "拒绝：文件位于磁盘根目录。";
                    string ext = (Path.GetExtension(full) ?? string.Empty).ToLowerInvariant();
                    if (ext == ".sys" || ext == ".drv" || ext == ".mui" || ext == ".dll" || ext == ".exe") return "拒绝：驱动/程序文件（" + ext + "）不允许单独加入，请用启发式扫描到的目录整体清理。";
                    item = new LeftoverItem();
                    item.Kind = "文件";
                    item.FilePath = full;
                    item.Target = full;
                }
            }
            else if (isKey || isVal)
            {
                RegistryHive hive;
                RegistryView view;
                string subKey;
                string error;
                if (!TryResolveRegistryPath(pathRaw, true, out hive, out view, out subKey, out error)) return "拒绝：" + error;
                if (isKey && IsContainerKey(subKey)) return "拒绝：不能操作共享容器键 " + subKey;
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, view))
                {
                    if (isKey)
                    {
                        using (RegistryKey k = baseKey.OpenSubKey(subKey))
                        {
                            if (k == null) return "拒绝：注册表项不存在：" + pathRaw;
                        }
                        item = new LeftoverItem();
                        item.Kind = "注册表项";
                        item.Hive = hive;
                        item.View = view;
                        item.KeyPath = subKey;
                        item.ValueName = null;
                        item.Target = MainForm.HiveLabel(hive, view) + "\\" + subKey;
                    }
                    else
                    {
                        if (valueName.Length == 0) return "拒绝：缺少 value_name。";
                        using (RegistryKey k = baseKey.OpenSubKey(subKey))
                        {
                            if (k == null) return "拒绝：注册表项不存在：" + pathRaw;
                            bool found = false;
                            foreach (string vn in k.GetValueNames())
                            {
                                if (string.Equals(vn, valueName, StringComparison.OrdinalIgnoreCase)) { found = true; break; }
                            }
                            if (!found) return "拒绝：注册表值不存在：" + valueName;
                        }
                        item = new LeftoverItem();
                        item.Kind = "注册表值";
                        item.Hive = hive;
                        item.View = view;
                        item.KeyPath = subKey;
                        item.ValueName = valueName;
                        item.Target = MainForm.HiveLabel(hive, view) + "\\" + subKey + " → " + valueName;
                    }
                }
            }
            else
            {
                return "拒绝：不支持的 kind（可用 folder / file / registry_key / registry_value）。";
            }
            if (app.AiExtras == null) app.AiExtras = new List<LeftoverItem>();
            string key = item.Kind + "|" + item.Target;
            foreach (LeftoverItem ex in app.AiExtras)
            {
                if (string.Equals(ex.Kind + "|" + ex.Target, key, StringComparison.OrdinalIgnoreCase)) return "该候选已存在，无需重复添加：" + item.Target;
            }
            app.AiExtras.Add(item);
            return "已加入候选残留（" + app.Name + " 当前 AI 补充 " + app.AiExtras.Count + " 项）：[" + item.Kind + "] " + item.Target
                + (reason.Length > 0 ? "（理由：" + reason + "）" : string.Empty)
                + "。用户勾选该应用并点「强制删除」时会一并展示确认并清理。";
        }

        private static string DoListFolder(Dictionary<string, object> args)
        {
            string full = ExpandPath(Arg(args, "path"));
            if (full.Length == 0) return "路径无效。";
            if (!Directory.Exists(full)) return "文件夹不存在：" + full;
            try
            {
                DirectoryInfo di = new DirectoryInfo(full);
                DirectoryInfo[] dirs = di.GetDirectories();
                FileInfo[] files = di.GetFiles();
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("目录：" + full);
                sb.AppendLine("共 " + dirs.Length + " 个文件夹、" + files.Length + " 个文件（最多显示 100 项）：");
                int shown = 0;
                foreach (DirectoryInfo d in dirs)
                {
                    if (shown >= 100) break;
                    sb.AppendLine("[目录] " + d.Name + "   " + d.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                    shown++;
                }
                foreach (FileInfo f in files)
                {
                    if (shown >= 100) break;
                    sb.AppendLine("[文件] " + f.Name + "   " + SizeText(f.Length) + "   " + f.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                    shown++;
                }
                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "读取失败：" + ex.Message;
            }
        }

        private static string DoSearchFiles(Dictionary<string, object> args)
        {
            string root = ExpandPath(Arg(args, "root"));
            string pattern = Arg(args, "pattern");
            int max;
            if (!int.TryParse(Arg(args, "max_results"), out max) || max <= 0) max = 20;
            if (max > 50) max = 50;
            if (root.Length == 0) return "root 无效。";
            if (!Directory.Exists(root)) return "目录不存在：" + root;
            if (pattern.Length == 0 || pattern == "*") return "请提供要搜索的名称关键词（pattern）。";
            string needle = pattern.Trim('*', ' ');
            List<string> hits = new List<string>();
            Queue<string> queue = new Queue<string>();
            Dictionary<string, int> depthOf = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            queue.Enqueue(root);
            depthOf[root] = 0;
            bool truncated = false;
            while (queue.Count > 0 && hits.Count < max)
            {
                string cur = queue.Dequeue();
                int d = depthOf[cur];
                if (d >= 4) continue;
                string[] subDirs;
                string[] files;
                try
                {
                    subDirs = Directory.GetDirectories(cur);
                    files = Directory.GetFiles(cur);
                }
                catch (Exception)
                {
                    continue;
                }
                foreach (string f in files)
                {
                    if (Path.GetFileName(f).IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        if (hits.Count < max) hits.Add(f);
                        else { truncated = true; break; }
                    }
                }
                foreach (string sd in subDirs)
                {
                    if (Path.GetFileName(sd).IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        if (hits.Count < max) hits.Add(sd + "\\");
                        else { truncated = true; break; }
                    }
                    queue.Enqueue(sd);
                    depthOf[sd] = d + 1;
                }
                if (truncated) break;
            }
            if (hits.Count == 0) return "在 " + root + " 下（4 层内）未找到名称包含“" + needle + "”的文件或文件夹。";
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("在 " + root + " 下找到 " + hits.Count + " 项（最多 " + max + " 项）：");
            foreach (string h in hits) sb.AppendLine(h);
            return sb.ToString();
        }

        private static string DoPathInfo(Dictionary<string, object> args)
        {
            string full = ExpandPath(Arg(args, "path"));
            if (full.Length == 0) return "路径无效。";
            bool isDir = Directory.Exists(full);
            bool isFile = File.Exists(full);
            if (!isDir && !isFile) return "路径不存在：" + full;
            try
            {
                if (isFile)
                {
                    FileInfo fi = new FileInfo(full);
                    return "文件：" + full + "\n大小：" + SizeText(fi.Length) + "（" + fi.Length + " 字节）"
                        + "\n创建：" + fi.CreationTime.ToString("yyyy-MM-dd HH:mm:ss")
                        + "\n修改：" + fi.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
                DirectoryInfo di = new DirectoryInfo(full);
                long totalBytes = 0;
                int fileCount = 0;
                int dirCount = 0;
                Stack<string> stack = new Stack<string>();
                stack.Push(full);
                int guard = 0;
                while (stack.Count > 0 && guard < 20000)
                {
                    string cur = stack.Pop();
                    try
                    {
                        foreach (string f in Directory.GetFiles(cur))
                        {
                            guard++;
                            fileCount++;
                            try { totalBytes += new FileInfo(f).Length; } catch (Exception) { }
                            if (guard >= 20000) break;
                        }
                        foreach (string sd in Directory.GetDirectories(cur))
                        {
                            guard++;
                            dirCount++;
                            stack.Push(sd);
                            if (guard >= 20000) break;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }

                return "文件夹：" + full + "\n文件数：" + fileCount + "（含子目录，最多统计 20000 项）\n子目录数：" + dirCount
                    + "\n总大小：" + SizeText(totalBytes)
                    + "\n创建：" + di.CreationTime.ToString("yyyy-MM-dd HH:mm:ss")
                    + "\n修改：" + di.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss");
            }
            catch (Exception ex)
            {
                return "读取失败：" + ex.Message;
            }
        }

        private static string DoReadText(Dictionary<string, object> args)
        {
            string full = ExpandPath(Arg(args, "path"));
            if (full.Length == 0) return "路径无效。";
            if (!File.Exists(full)) return "文件不存在：" + full;
            string ext = (Path.GetExtension(full) ?? string.Empty).ToLowerInvariant();
            string[] allowed = new string[] { ".txt", ".log", ".ini", ".cfg", ".conf", ".json", ".xml", ".md", ".yml", ".yaml", ".bat", ".cmd", ".ps1", ".reg", ".csv", ".toml", ".properties" };
            bool ok = false;
            foreach (string a in allowed) { if (a == ext) { ok = true; break; } }
            if (!ok) return "拒绝：只读取文本类文件（" + string.Join(" ", allowed) + "），当前扩展名：" + (ext.Length > 0 ? ext : "无");
            int maxBytes;
            if (!int.TryParse(Arg(args, "max_bytes"), out maxBytes) || maxBytes <= 0) maxBytes = 8192;
            if (maxBytes > 32768) maxBytes = 32768;
            try
            {
                using (FileStream fs = new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    byte[] buf = new byte[Math.Min(maxBytes, (int)Math.Min(fs.Length, int.MaxValue))];
                    int read = fs.Read(buf, 0, buf.Length);
                    string text = Encoding.UTF8.GetString(buf, 0, read);
                    if (text.Length > 6000) text = text.Substring(0, 6000) + "\n…（已截断）";
                    return "文件：" + full + "\n----- 内容 -----\n" + text;
                }
            }
            catch (Exception ex)
            {
                return "读取失败：" + ex.Message;
            }
        }

        private static string DoRegistryQuery(Dictionary<string, object> args)
        {
            string raw = Arg(args, "key");
            RegistryHive hive;
            RegistryView view;
            string subKey;
            string error;
            if (!TryResolveRegistryPath(raw, false, out hive, out view, out subKey, out error)) return error;
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, view))
                using (RegistryKey k = baseKey.OpenSubKey(subKey))
                {
                    if (k == null) return "注册表项不存在：" + raw;
                    string[] subs = k.GetSubKeyNames();
                    string[] vals = k.GetValueNames();
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("注册表项：" + MainForm.HiveLabel(hive, view) + "\\" + subKey);
                    sb.AppendLine("子键 " + subs.Length + " 个" + (subs.Length > 60 ? "（显示前 60 个）" : string.Empty) + "：");
                    for (int i = 0; i < subs.Length && i < 60; i++) sb.AppendLine("  [子键] " + subs[i]);
                    sb.AppendLine("值 " + vals.Length + " 个" + (vals.Length > 60 ? "（显示前 60 个）" : string.Empty) + "：");
                    for (int i = 0; i < vals.Length && i < 60; i++)
                    {
                        object v = k.GetValue(vals[i]);
                        string text;
                        string[] multi = v as string[];
                        byte[] bin = v as byte[];
                        if (multi != null) text = string.Join("; ", multi);
                        else if (bin != null) text = "二进制(" + bin.Length + " 字节)";
                        else text = v == null ? "(空)" : Convert.ToString(v, CultureInfo.InvariantCulture);
                        if (text.Length > 160) text = text.Substring(0, 160) + "…";
                        sb.AppendLine("  " + (vals[i].Length == 0 ? "(默认)" : vals[i]) + " = " + text);
                    }
                    return sb.ToString();
                }
            }
            catch (Exception ex)
            {
                return "读取失败：" + ex.Message;
            }
        }

        private static string DoFindRegistry(Dictionary<string, object> args)
        {
            string kw = Arg(args, "keyword");
            if (kw.Length == 0) return "缺少 keyword。";
            StringBuilder sb = new StringBuilder();
            int hits = 0;
            RegistryHive[] hives = new RegistryHive[] { RegistryHive.LocalMachine, RegistryHive.LocalMachine, RegistryHive.CurrentUser };
            RegistryView[] views = new RegistryView[] { RegistryView.Registry64, RegistryView.Registry32, RegistryView.Default };
            string[] labels = new string[] { "HKLM", "HKLM32", "HKCU" };
            for (int h = 0; h < hives.Length && hits < 40; h++)
            {
                try
                {
                    using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hives[h], views[h]))
                    {
                        using (RegistryKey root = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"))
                        {
                            if (root != null)
                            {
                                foreach (string sub in root.GetSubKeyNames())
                                {
                                    if (hits >= 40) break;
                                    using (RegistryKey k = root.OpenSubKey(sub))
                                    {
                                        if (k == null) continue;
                                        string dn = MainForm.GetStringValue(k, "DisplayName");
                                        if (dn.Length > 0 && dn.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                                        {
                                            sb.AppendLine("卸载登记项 [" + labels[h] + "\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\" + sub + "] → " + dn);
                                            hits++;
                                        }
                                    }
                                }
                            }
                        }
                        using (RegistryKey sw = baseKey.OpenSubKey("SOFTWARE"))
                        {
                            if (sw != null)
                            {
                                foreach (string sub in sw.GetSubKeyNames())
                                {
                                    if (hits >= 40) break;
                                    if (sub.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                                    {
                                        sb.AppendLine("软件键 [" + labels[h] + "\\SOFTWARE\\" + sub + "]");
                                        hits++;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception)
                {
                }
            }
            if (hits == 0) return "未找到与“" + kw + "”相关的注册表项（已搜索卸载登记项与 SOFTWARE 一级子键）。";
            return "匹配 " + hits + " 项：\n" + sb.ToString();
        }

        // ----- 注册表路径解析与安全校验 -----

        private static bool TryResolveRegistryPath(string rawPath, bool forWrite, out RegistryHive hive, out RegistryView view, out string subKey, out string error)
        {
            hive = RegistryHive.LocalMachine;
            view = RegistryView.Registry64;
            subKey = string.Empty;
            error = null;
            string p = (rawPath ?? string.Empty).Trim().Trim('"').Replace('/', '\\');
            if (p.Length == 0) { error = "注册表路径为空"; return false; }
            string upper = p.ToUpperInvariant();
            if (upper.StartsWith("HKLM32\\") || upper.StartsWith("HKEY_LOCAL_MACHINE32\\"))
            {
                hive = RegistryHive.LocalMachine;
                view = RegistryView.Registry32;
                p = p.Substring(p.IndexOf('\\') + 1);
            }
            else if (upper.StartsWith("HKLM\\") || upper.StartsWith("HKEY_LOCAL_MACHINE\\"))
            {
                hive = RegistryHive.LocalMachine;
                view = RegistryView.Registry64;
                p = p.Substring(p.IndexOf('\\') + 1);
            }
            else if (upper.StartsWith("HKCU\\") || upper.StartsWith("HKEY_CURRENT_USER\\"))
            {
                hive = RegistryHive.CurrentUser;
                view = RegistryView.Default;
                p = p.Substring(p.IndexOf('\\') + 1);
            }
            else
            {
                error = "仅支持 HKLM\\、HKLM32\\、HKCU\\ 开头的注册表路径";
                return false;
            }
            p = p.Trim('\\');
            subKey = p;
            if (forWrite)
            {
                string up = p.ToUpperInvariant();
                if (!up.StartsWith("SOFTWARE\\"))
                {
                    error = "只允许操作 SOFTWARE 下的软件专属键";
                    return false;
                }
                bool uninstall = up.StartsWith("SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\UNINSTALL\\");
                bool runKey = up == "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN" || up == "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUNONCE"
                    || up.StartsWith("SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN\\")
                    || up.StartsWith("SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUNONCE\\");
                if (!uninstall && !runKey)
                {
                    string[] protectedPrefixes = new string[]
                    {
                        "SOFTWARE\\MICROSOFT", "SOFTWARE\\CLASSES", "SOFTWARE\\POLICIES",
                        "SOFTWARE\\WINDOWS", "SOFTWARE\\WOW6432NODE", "SOFTWARE\\CLIENTS", "SOFTWARE\\REGISTEREDAPPLICATIONS"
                    };
                    foreach (string pp in protectedPrefixes)
                    {
                        if (up == pp || up.StartsWith(pp + "\\"))
                        {
                            error = "拒绝操作系统/共享注册表区域：" + pp;
                            return false;
                        }
                    }
                    int depth = 0;
                    foreach (char c in up) { if (c == '\\') depth++; }
                    if (depth < 2)
                    {
                        error = "注册表路径过浅（至少需到 厂商\\产品 层级）";
                        return false;
                    }
                }
            }
            return true;
        }

        private static bool IsContainerKey(string subKey)
        {
            string up = (subKey ?? string.Empty).Trim('\\').ToUpperInvariant();
            return up == "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUN"
                || up == "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\RUNONCE"
                || up == "SOFTWARE\\MICROSOFT\\WINDOWS\\CURRENTVERSION\\UNINSTALL";
        }

        // ----- 垃圾 / 缓存清理工具 -----

        private static string JoinIds(List<JunkCategory> cats)
        {
            StringBuilder sb = new StringBuilder();
            foreach (JunkCategory c in cats)
            {
                if (sb.Length > 0) sb.Append(", ");
                sb.Append(c.Id);
            }
            return sb.ToString();
        }

        private static string JoinNames(List<JunkCategory> cats)
        {
            StringBuilder sb = new StringBuilder();
            foreach (JunkCategory c in cats)
            {
                if (sb.Length > 0) sb.Append("、");
                sb.Append(c.Name);
            }
            return sb.ToString();
        }

        private static string DoScanJunk(Dictionary<string, object> args, AgentContext ctx)
        {
            List<JunkCategory> cats = JunkCleaner.BuildCategories();
            long total = 0;
            int totalFiles = 0;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("垃圾扫描结果：");
            foreach (JunkCategory c in cats)
            {
                try { JunkCleaner.Scan(c); }
                catch (Exception) { c.Scanned = true; }
                total += c.Bytes;
                totalFiles += c.Files;
                sb.Append("  [").Append(c.Id).Append("] ").Append(c.Name)
                  .Append("（").Append(c.Risk).Append("）：")
                  .Append(JunkCleaner.FormatSize(c.Bytes)).Append("，").Append(c.Files).Append(" 项 —— ")
                  .AppendLine(c.Description);
                if (c.Samples.Count > 0)
                {
                    int shown = Math.Min(5, c.Samples.Count);
                    sb.Append("      检测到文件：");
                    for (int i = 0; i < shown; i++)
                    {
                        if (i > 0) sb.Append("、");
                        JunkFileSample s = c.Samples[i];
                        sb.Append(s.Name).Append("（").Append(JunkCleaner.FormatSize(s.Bytes)).Append("）");
                    }
                    if (c.Files > shown) sb.Append(" 等共 ").Append(c.Files).Append(" 个");
                    sb.AppendLine();
                }
            }
            sb.AppendLine();
            sb.AppendLine("合计可清理 " + JunkCleaner.FormatSize(total) + "（" + totalFiles + " 项）。");
            sb.AppendLine("清理请调用 clean_junk：categories 填 'safe' 只清安全类别（推荐），'all' 含谨慎类别，或填上面的类别 id（逗号分隔）。");
            return sb.ToString();
        }

        private static string DoCleanJunk(Dictionary<string, object> args, AgentContext ctx)
        {
            string spec = Arg(args, "categories").ToLowerInvariant();
            string reason = Arg(args, "reason");
            if (spec.Length == 0)
            {
                return "缺少参数 categories（可用 safe / all / 类别 id 逗号分隔）。";
            }
            List<JunkCategory> all = JunkCleaner.BuildCategories();
            List<JunkCategory> picked = new List<JunkCategory>();
            if (spec == "safe" || spec == "all")
            {
                foreach (JunkCategory c in all)
                {
                    if (spec == "all" || c.Risk == "安全") picked.Add(c);
                }
            }
            else
            {
                string[] parts = spec.Split(new char[] { ',', '，', ';', ' ', '、' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string raw in parts)
                {
                    string id = raw.Trim();
                    if (id.Length == 0) continue;
                    JunkCategory match = null;
                    foreach (JunkCategory c in all)
                    {
                        if (string.Equals(c.Id, id, StringComparison.OrdinalIgnoreCase)
                            || string.Equals(c.Name, id, StringComparison.OrdinalIgnoreCase)
                            || c.Name.IndexOf(id, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            match = c;
                            break;
                        }
                    }
                    if (match == null)
                    {
                        return "未知的垃圾类别：" + id + "。可用类别：" + JoinIds(all) + "（或 safe / all）。";
                    }
                    if (!picked.Contains(match)) picked.Add(match);
                }
            }
            if (picked.Count == 0)
            {
                return "没有匹配到可清理的类别。可用类别：" + JoinIds(all);
            }
            foreach (JunkCategory c in picked)
            {
                try { JunkCleaner.Scan(c); }
                catch (Exception) { c.Scanned = true; }
            }
            List<JunkCategory> targets = new List<JunkCategory>();
            long total = 0;
            int files = 0;
            bool caution = false;
            foreach (JunkCategory c in picked)
            {
                if (!c.HasJunk) continue;
                targets.Add(c);
                total += c.Bytes;
                files += c.Files;
                if (c.Risk != "安全") caution = true;
            }
            if (targets.Count == 0)
            {
                return "这些类别当前没有可清理的垃圾（0 项）。";
            }
            if (ctx == null || ctx.Confirm == null)
            {
                return "未提供确认界面，已取消清理。";
            }
            StringBuilder body = new StringBuilder();
            body.AppendLine("AI Agent 请求清理系统垃圾与软件缓存（不进入回收站，清理后无法恢复）：");
            body.AppendLine();
            foreach (JunkCategory c in targets)
            {
                body.AppendLine("  · [" + c.Risk + "] " + c.Name + " —— " + JunkCleaner.FormatSize(c.Bytes) + "（" + c.Files + " 项）");
                if (c.Samples.Count > 0)
                {
                    int shown = Math.Min(6, c.Samples.Count);
                    for (int i = 0; i < shown; i++)
                    {
                        JunkFileSample s = c.Samples[i];
                        body.AppendLine("      - " + s.Name + "（" + JunkCleaner.FormatSize(s.Bytes) + "）");
                    }
                    if (c.Files > shown)
                    {
                        body.AppendLine("      … 其余 " + (c.Files - shown) + " 个文件（按大小排序，仅列出最大的 " + shown + " 个）");
                    }
                }
            }
            body.AppendLine();
            body.AppendLine("理由：" + (reason.Length > 0 ? reason : "清理无用的缓存与临时文件"));
            if (caution)
            {
                body.AppendLine("注意：包含「谨慎」类别，请确认回收站 / Windows 更新缓存 / 下载的安装包与大文件（downloads）中可以清除。");
            }
            body.AppendLine("正在被占用的文件会被自动跳过。");
            if (!ctx.Confirm("AI Agent · 清理垃圾确认", body.ToString(), "允许清理"))
            {
                return "用户拒绝清理垃圾：" + JoinNames(targets);
            }
            StringBuilder sb = new StringBuilder();
            long freed = 0;
            int removed = 0;
            int skipped = 0;
            foreach (JunkCategory c in targets)
            {
                JunkCleanResult r;
                try { r = JunkCleaner.Clean(c); }
                catch (Exception)
                {
                    r = new JunkCleanResult();
                    r.SkippedFiles++;
                }
                freed += r.FreedBytes;
                removed += r.RemovedFiles;
                skipped += r.SkippedFiles;
                sb.AppendLine("  · " + c.Name + "：释放 " + JunkCleaner.FormatSize(r.FreedBytes) + "，删除 " + r.RemovedFiles + " 项"
                    + (r.SkippedFiles > 0 ? "，跳过 " + r.SkippedFiles + " 项" : string.Empty));
            }
            sb.Insert(0, "清理完成：共释放 " + JunkCleaner.FormatSize(freed) + "（删除 " + removed + " 项"
                + (skipped > 0 ? "，跳过 " + skipped + " 项（使用中 / 无权限）" : string.Empty) + "）\n");
            return sb.ToString();
        }

        // ----- 高危工具：删除前必须经过弹窗确认 -----

        private static string DoDeletePath(Dictionary<string, object> args, AgentContext ctx)
        {
            string full = ExpandPath(Arg(args, "path"));
            string reason = Arg(args, "reason");
            if (full.Length == 0) return "拒绝：路径无效。";
            bool isDir = Directory.Exists(full);
            bool isFile = File.Exists(full);
            if (!isDir && !isFile) return "路径不存在：" + full;
            if (isDir)
            {
                if (!MainForm.IsSafeDirectory(full)) return "拒绝：该目录不在安全删除范围内（系统 / 用户 / 程序根目录、通用名目录或过短路径）。";
            }
            else
            {
                string win = Environment.GetFolderPath(Environment.SpecialFolder.Windows).TrimEnd('\\');
                if (win.Length > 0 && full.StartsWith(win + "\\", StringComparison.OrdinalIgnoreCase)) return "拒绝：不能删除 Windows 系统目录下的文件。";
                string parent = Path.GetDirectoryName(full);
                string root = Path.GetPathRoot(full);
                if (string.IsNullOrEmpty(parent) || string.IsNullOrEmpty(root) || string.Equals(parent.TrimEnd('\\'), root.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) return "拒绝：文件位于磁盘根目录。";
                string ext = (Path.GetExtension(full) ?? string.Empty).ToLowerInvariant();
                if (ext == ".sys" || ext == ".drv") return "拒绝：驱动文件禁止删除。";
            }
            if (ctx.Confirm == null) return "未提供确认界面，已取消。";
            StringBuilder body = new StringBuilder();
            body.AppendLine("AI Agent 请求删除" + (isDir ? "文件夹（含全部内容）" : "文件") + "：");
            body.AppendLine();
            body.AppendLine("  " + full);
            body.AppendLine();
            body.AppendLine("理由：" + (reason.Length > 0 ? reason : "（未提供）"));
            body.AppendLine();
            body.AppendLine("删除后不会进入回收站，无法恢复。");
            if (!ctx.Confirm("AI Agent · 删除确认", body.ToString(), "允许删除"))
            {
                return "用户拒绝删除：" + full;
            }
            try
            {
                if (isDir) Directory.Delete(full, true);
                else
                {
                    File.SetAttributes(full, FileAttributes.Normal);
                    File.Delete(full);
                }
                return "已删除：" + full;
            }
            catch (Exception ex)
            {
                return "删除失败：" + ex.Message;
            }
        }

        private static string DoDeleteRegKey(Dictionary<string, object> args, AgentContext ctx)
        {
            string keyRaw = Arg(args, "key");
            string reason = Arg(args, "reason");
            RegistryHive hive;
            RegistryView view;
            string subKey;
            string error;
            if (!TryResolveRegistryPath(keyRaw, true, out hive, out view, out subKey, out error)) return "拒绝：" + error;
            if (IsContainerKey(subKey)) return "拒绝：不能删除共享容器键 " + subKey;
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, view))
                using (RegistryKey k = baseKey.OpenSubKey(subKey))
                {
                    if (k == null) return "注册表项不存在：" + keyRaw;
                }
            }
            catch (Exception ex)
            {
                return "读取注册表失败：" + ex.Message;
            }
            if (ctx.Confirm == null) return "未提供确认界面，已取消。";
            string display = MainForm.HiveLabel(hive, view) + "\\" + subKey;
            StringBuilder body = new StringBuilder();
            body.AppendLine("AI Agent 请求删除注册表项（含全部子键）：");
            body.AppendLine();
            body.AppendLine("  " + display);
            body.AppendLine();
            body.AppendLine("理由：" + (reason.Length > 0 ? reason : "（未提供）"));
            body.AppendLine();
            body.AppendLine("删除后无法恢复。");
            if (!ctx.Confirm("AI Agent · 删除注册表确认", body.ToString(), "允许删除"))
            {
                return "用户拒绝删除注册表项：" + display;
            }
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, view))
                {
                    int idx = subKey.LastIndexOf('\\');
                    if (idx <= 0) return "注册表路径无效";
                    string parentPath = subKey.Substring(0, idx);
                    string leaf = subKey.Substring(idx + 1);
                    using (RegistryKey parent = baseKey.OpenSubKey(parentPath, true))
                    {
                        if (parent == null) return "注册表父项不存在：" + display;
                        parent.DeleteSubKeyTree(leaf, false);
                    }
                }
                return "已删除注册表项：" + display;
            }
            catch (Exception ex)
            {
                return "删除失败：" + ex.Message;
            }
        }

        private static string DoDeleteRegValue(Dictionary<string, object> args, AgentContext ctx)
        {
            string keyRaw = Arg(args, "key");
            string valueName = Arg(args, "value_name");
            string reason = Arg(args, "reason");
            if (valueName.Length == 0) return "拒绝：缺少 value_name。";
            RegistryHive hive;
            RegistryView view;
            string subKey;
            string error;
            if (!TryResolveRegistryPath(keyRaw, true, out hive, out view, out subKey, out error)) return "拒绝：" + error;
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, view))
                using (RegistryKey k = baseKey.OpenSubKey(subKey))
                {
                    if (k == null) return "注册表项不存在：" + keyRaw;
                    bool found = false;
                    foreach (string vn in k.GetValueNames())
                    {
                        if (string.Equals(vn, valueName, StringComparison.OrdinalIgnoreCase)) { found = true; break; }
                    }
                    if (!found) return "注册表值不存在：" + valueName;
                }
            }
            catch (Exception ex)
            {
                return "读取注册表失败：" + ex.Message;
            }
            if (ctx.Confirm == null) return "未提供确认界面，已取消。";
            string display = MainForm.HiveLabel(hive, view) + "\\" + subKey + " → " + valueName;
            StringBuilder body = new StringBuilder();
            body.AppendLine("AI Agent 请求删除注册表值：");
            body.AppendLine();
            body.AppendLine("  " + display);
            body.AppendLine();
            body.AppendLine("理由：" + (reason.Length > 0 ? reason : "（未提供）"));
            body.AppendLine();
            body.AppendLine("删除后无法恢复。");
            if (!ctx.Confirm("AI Agent · 删除注册表确认", body.ToString(), "允许删除"))
            {
                return "用户拒绝删除注册表值：" + display;
            }
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, view))
                using (RegistryKey k = baseKey.OpenSubKey(subKey, true))
                {
                    if (k == null) return "注册表项不存在：" + keyRaw;
                    k.DeleteValue(valueName, false);
                }
                return "已删除注册表值：" + display;
            }
            catch (Exception ex)
            {
                return "删除失败：" + ex.Message;
            }
        }
    }

    // ---------- Agent 运行器（思考 → 调用工具 → 观察 → 再思考） ----------

    internal sealed class AgentRunner
    {
        private readonly AiConfig _cfg;
        private readonly AgentContext _ctx;
        private readonly AppEntry _focusApp;
        public readonly List<AgentMessage> History = new List<AgentMessage>();
        public Action<string, Color> Log;
        public volatile bool Cancelled;

        public AgentRunner(AiConfig cfg, MainForm main, AppEntry focusApp, AgentConfirmHandler confirm)
        {
            _cfg = cfg;
            _focusApp = focusApp;
            _ctx = new AgentContext();
            _ctx.Main = main;
            _ctx.Confirm = confirm;
        }

        private void Say(string text, Color color)
        {
            Action<string, Color> log = Log;
            if (log != null) log(text, color);
        }

        private static string Clip(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            s = s.Replace("\r\n", "\n").Replace("\r", "\n").Trim();
            if (s.Length <= max) return s;
            return s.Substring(0, max) + "…";
        }

        private string BuildSystemPrompt()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("你是小轩清理大师（一款 Windows 应用卸载与清理工具）内置的 AI Agent 清理助手，运行在用户的 Windows 电脑上。");
            sb.AppendLine("你可以调用本地工具读取已安装应用、扫描残留、扫描并清理系统垃圾缓存（scan_junk / clean_junk）、浏览文件与注册表，并在用户确认后删除残留文件 / 注册表项或清理垃圾。");
            sb.AppendLine();
            sb.AppendLine("工作原则：");
            sb.AppendLine("1. 先用工具调查再下结论：list_installed_apps 找应用 → scan_leftovers 看启发式扫描结果 → 对可疑路径用 list_folder / get_path_info / read_text_file / registry_query 确认。");
            sb.AppendLine("2. 只处理「待清理软件」自己的残留；绝不动 Windows 系统目录、驱动(.sys/.drv)、Program Files 根目录、用户目录根、公共运行库 / 框架（Microsoft Visual C++、.NET、WebView2 等）以及其他软件的文件。");
            sb.AppendLine("3. 删除工具（delete_path / delete_registry_key / delete_registry_value）每次都会弹出确认框并显示你的 reason；reason 要用一句中文说清「这是什么、为什么属于残留」。用户拒绝后不要重试同一目标，改向用户说明并询问。");
            sb.AppendLine("4. 如果发现 scan_leftovers 没列出的可疑残留，先用 add_leftover_candidate 加入该应用的强制删除候选（不会立即删除），再向用户汇报。");
            sb.AppendLine("5. 修改注册表只允许 SOFTWARE 下的软件专属键、卸载登记项（...\\CurrentVersion\\Uninstall\\<项>）或开机启动项（...\\CurrentVersion\\Run 下的值）。");
            sb.AppendLine("6. 回复用简洁中文，用短列表列出：发现了什么、做了什么、结果、建议下一步。不要编造工具没返回的信息。");
            sb.AppendLine("7. 一次可以调用多个工具；不需要工具时直接回答。");
            sb.AppendLine("8. 用户要清理电脑垃圾 / 缓存 / 释放空间时：先用 scan_junk 查看各类别的大小与风险（安全 / 谨慎）；用户同意清理后调用 clean_junk，一般用 categories=\"safe\"（只清安全类别），只有当用户明确同意清理回收站、Windows 更新缓存或下载的安装包与大文件（downloads）时才用 \"all\" 或对应类别 id；reason 用一句中文说清要清理哪些类别。用户问「有哪些下载的安装包 / 游戏 / 视频软件安装包可以删」时，用 scan_junk 后把 downloads 类别检测到的文件名与大小列给用户看，由用户决定是否清理。普通缓存目录不要用 delete_path 逐个删，统一走 clean_junk（它会按类别清理并在执行前弹窗汇总确认）。");
            if (_focusApp != null)
            {
                sb.AppendLine();
                sb.AppendLine("当前用户在列表中选中的应用是：" + _focusApp.Name
                    + (_focusApp.OriginalName.Length > 0 && _focusApp.OriginalName != _focusApp.Name ? "（原名：" + _focusApp.OriginalName + "）" : string.Empty)
                    + "，类型：" + _focusApp.Kind
                    + (_focusApp.Publisher.Length > 0 ? "，发布者：" + _focusApp.Publisher : string.Empty)
                    + (_focusApp.InstallDir.Length > 0 ? "，安装目录：" + _focusApp.InstallDir : string.Empty)
                    + "。若用户说「这个应用」「它」等，通常指它。");
            }
            return sb.ToString();
        }

        public void RunTurn(string userInput)
        {
            if (History.Count > 80)
            {
                History.RemoveRange(0, 10);
            }
            AgentMessage um = new AgentMessage();
            um.Role = "user";
            um.Text = userInput;
            History.Add(um);

            int maxSteps = _cfg.MaxSteps > 0 ? _cfg.MaxSteps : 12;
            List<AgentToolSpec> specs = AgentTools.GetSpecs();
            for (int step = 1; step <= maxSteps; step++)
            {
                Say("\n… 思考中（第 " + step + "/" + maxSteps + " 步）\n", Theme.TextFaint);
                ChatReply reply = AiClient.Chat(_cfg, BuildSystemPrompt(), History, specs);
                if (reply.Error.Length > 0)
                {
                    Say("✖ 调用失败：" + reply.Error + "\n", Theme.DangerHover);
                    return;
                }
                AgentMessage am = new AgentMessage();
                am.Role = "assistant";
                am.Text = reply.Text ?? string.Empty;
                am.Calls = reply.Calls != null && reply.Calls.Count > 0 ? reply.Calls : null;
                History.Add(am);
                if (am.Text.Trim().Length > 0) Say("\n● 助手 > " + am.Text.Trim() + "\n", Theme.Text);
                if (am.Calls == null || am.Calls.Count == 0) return;

                bool stopped = false;
                for (int ci = 0; ci < am.Calls.Count; ci++)
                {
                    AgentToolCall call = am.Calls[ci];
                    if (stopped || Cancelled)
                    {
                        stopped = true;
                        AddToolResult(call, "（用户取消，未执行）");
                        continue;
                    }
                    Say("  ⚙ 工具 " + call.Name + " " + Clip(call.Arguments, 200) + "\n", Theme.Cyan);
                    string result;
                    try { result = AgentTools.Execute(call.Name, call.Arguments, _ctx); }
                    catch (Exception ex) { result = "工具执行异常：" + ex.Message; }
                    AddToolResult(call, result ?? string.Empty);
                    Say("    ↳ " + Clip(result, 400).Replace("\n", "\n      ") + "\n", Theme.TextMuted);
                }
                if (stopped)
                {
                    Say("\n[已停止]\n", Theme.Warning);
                    return;
                }
            }
            Say("\n⚠ 已达到最大步数（" + maxSteps + "），本轮自动结束；可在设置里调整最大步数，或回复「继续」。\n", Theme.Warning);
        }

        private void AddToolResult(AgentToolCall call, string text)
        {
            AgentMessage tm = new AgentMessage();
            tm.Role = "tool";
            tm.ToolCallId = call.Id;
            tm.ToolName = call.Name;
            tm.Text = text;
            History.Add(tm);
        }
    }

    // ---------- 模型 API 设置窗口 ----------

    internal sealed class AiSettingsForm : Form
    {
        private readonly AiConfig _cfg;
        private readonly ComboBox _presetBox = new ComboBox();
        private readonly ComboBox _protocolBox = new ComboBox();
        private readonly TextBox _urlBox = new TextBox();
        private readonly TextBox _modelBox = new TextBox();
        private readonly TextBox _keyBox = new TextBox();
        private readonly ToggleCheck _showKey = new ToggleCheck("显示密钥");
        private readonly ComboBox _stepsBox = new ComboBox();
        private readonly Label _hint = new Label();
        private readonly FlatButton _testBtn = new FlatButton("测试连接", 108, 32);
        private readonly FlatButton _saveBtn = new FlatButton("保存", 88, 32);
        private readonly FlatButton _cancelBtn = new FlatButton("取消", 88, 32);
        private bool _loading;

        public AiSettingsForm(AiConfig cfg)
        {
            _cfg = cfg;
            Text = "AI Agent 设置 · 小轩清理大师";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            Font = Theme.Ui(9.5F);
            ClientSize = new Size(Theme.S(620), Theme.S(486));
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;

            int labelX = Theme.S(24);
            int ctrlX = Theme.S(152);
            int ctrlW = Theme.S(620 - 152 - 24);

            Label title = new Label();
            title.Text = "AI AGENT // 模型 API 设置";
            title.AutoSize = true;
            title.Font = Theme.MonoBold(11F);
            title.ForeColor = Theme.Cyan;
            title.BackColor = Color.Transparent;
            title.Location = new Point(labelX, Theme.S(18));
            Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "兼容 OpenAI 接口的任意服务商 / 本地 Ollama，以及 Anthropic Claude 原生接口";
            subtitle.AutoSize = true;
            subtitle.Font = Theme.Ui(9F);
            subtitle.ForeColor = Theme.TextMuted;
            subtitle.BackColor = Color.Transparent;
            subtitle.Location = new Point(labelX, Theme.S(44));
            Controls.Add(subtitle);

            // 预设
            Controls.Add(MakeLabel("服务商预设", 78));
            StyleCombo(_presetBox, ctrlX, 78, ctrlW);
            foreach (AiPreset p in AiConfig.GetPresets()) _presetBox.Items.Add(p.Name);
            _presetBox.SelectedIndexChanged += OnPresetChanged;
            Controls.Add(_presetBox);

            // 协议
            Controls.Add(MakeLabel("接口协议", 114));
            StyleCombo(_protocolBox, ctrlX, 114, ctrlW);
            _protocolBox.Items.Add("OpenAI 兼容（DeepSeek / 通义 / Kimi / 智谱 / Ollama 等）");
            _protocolBox.Items.Add("Anthropic 原生（Claude）");
            Controls.Add(_protocolBox);

            // 地址
            Controls.Add(MakeLabel("API 地址", 150));
            Controls.Add(WrapInput(_urlBox, ctrlX, 150, ctrlW, false));

            // 模型
            Controls.Add(MakeLabel("模型名称", 186));
            Controls.Add(WrapInput(_modelBox, ctrlX, 186, ctrlW, false));

            // Key
            Controls.Add(MakeLabel("API Key", 222));
            Controls.Add(WrapInput(_keyBox, ctrlX, 222, ctrlW, true));
            _showKey.Location = new Point(ctrlX, Theme.S(258));
            _showKey.Click += delegate { _keyBox.UseSystemPasswordChar = !_showKey.Checked; };
            Controls.Add(_showKey);

            // 最大步数
            Controls.Add(MakeLabel("最大自动步数", 296));
            StyleCombo(_stepsBox, ctrlX, 296, ctrlW);
            _stepsBox.Items.Add("8 步（保守）");
            _stepsBox.Items.Add("12 步（默认）");
            _stepsBox.Items.Add("20 步（深度）");
            Controls.Add(_stepsBox);

            // 提示
            _hint.AutoSize = false;
            _hint.Location = new Point(labelX, Theme.S(338));
            _hint.Size = new Size(Theme.S(620 - 48), Theme.S(76));
            _hint.Font = Theme.Ui(9F);
            _hint.ForeColor = Theme.TextMuted;
            _hint.BackColor = Color.Transparent;
            _hint.Text = "配置保存在本机 %APPDATA%\\小轩清理大师\\ai.cfg，不会写入程序目录。\n所有请求只发送到你填写的 API 地址；删除类操作执行前都会弹窗请你确认。\n本地 Ollama 可留空 API Key；连接失败时请检查地址、模型名与密钥。";
            Controls.Add(_hint);

            // 按钮
            _testBtn.SetColors(Theme.Panel, Theme.PanelHover, Theme.TabActive, Theme.Cyan, Theme.Border, true);
            _testBtn.Font = Theme.UiBold(9F);
            _testBtn.Location = new Point(labelX, Theme.S(432));
            _testBtn.Click += OnTestClick;
            Controls.Add(_testBtn);

            _saveBtn.SetColors(Theme.AccentPressed, Theme.Accent, Theme.AccentPressed, Color.White, Theme.Accent, false);
            _saveBtn.Font = Theme.UiBold(9F);
            _saveBtn.Location = new Point(Theme.S(620 - 24 - 88 - 10 - 88), Theme.S(432));
            _saveBtn.Click += OnSaveClick;
            Controls.Add(_saveBtn);

            _cancelBtn.Font = Theme.UiBold(9F);
            _cancelBtn.Location = new Point(Theme.S(620 - 24 - 88), Theme.S(432));
            _cancelBtn.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(_cancelBtn);
            CancelButton = _cancelBtn;
            AcceptButton = _saveBtn;

            LoadFromConfig();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.UseDarkTitleBar(Handle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen p = new Pen(Theme.Border))
            {
                e.Graphics.DrawRectangle(p, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            }
            using (SolidBrush b = new SolidBrush(Theme.Accent))
            {
                e.Graphics.FillRectangle(b, 0, 0, ClientSize.Width, Math.Max(2, Theme.S(2)));
            }
        }

        private Label MakeLabel(string text, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.ForeColor = Theme.TextMuted;
            l.Font = Theme.Ui(9.5F);
            l.BackColor = Color.Transparent;
            l.Location = new Point(Theme.S(24), Theme.S(y + 6));
            return l;
        }

        private void StyleCombo(ComboBox box, int x, int y, int w)
        {
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.FlatStyle = FlatStyle.Flat;
            box.BackColor = Theme.Panel;
            box.ForeColor = Theme.Text;
            box.Font = Theme.Ui(9.5F);
            box.Location = new Point(x, Theme.S(y));
            box.Width = w;
        }

        private Panel WrapInput(TextBox tb, int x, int y, int w, bool password)
        {
            Panel p = new Panel();
            p.Location = new Point(x, Theme.S(y));
            p.Size = new Size(w, Theme.S(28));
            p.BackColor = Theme.BgInset;
            p.Paint += delegate(object s, PaintEventArgs pe)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    pe.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                }
            };
            tb.BorderStyle = BorderStyle.None;
            tb.BackColor = Theme.BgInset;
            tb.ForeColor = Theme.Text;
            tb.Font = Theme.Mono(10F);
            tb.UseSystemPasswordChar = password;
            tb.Location = new Point(Theme.S(8), Theme.S(5));
            tb.Width = w - Theme.S(16);
            p.Controls.Add(tb);
            return p;
        }

        private void LoadFromConfig()
        {
            _loading = true;
            int presetIndex = -1;
            List<AiPreset> presets = AiConfig.GetPresets();
            for (int i = 0; i < presets.Count; i++)
            {
                if (string.Equals(presets[i].Name, _cfg.PresetName, StringComparison.OrdinalIgnoreCase)) { presetIndex = i; break; }
            }
            if (presetIndex < 0) presetIndex = presets.Count - 1;
            _presetBox.SelectedIndex = presetIndex;
            _protocolBox.SelectedIndex = string.Equals(_cfg.Protocol, "anthropic", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            _urlBox.Text = _cfg.BaseUrl;
            _modelBox.Text = _cfg.Model;
            _keyBox.Text = _cfg.ApiKey;
            _stepsBox.SelectedIndex = _cfg.MaxSteps >= 20 ? 2 : (_cfg.MaxSteps >= 12 ? 1 : 0);
            _loading = false;
        }

        private void OnPresetChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            string name = _presetBox.SelectedItem as string;
            if (string.IsNullOrEmpty(name)) return;
            foreach (AiPreset p in AiConfig.GetPresets())
            {
                if (p.Name != name) continue;
                if (p.Name == "自定义") return;
                _protocolBox.SelectedIndex = string.Equals(p.Protocol, "anthropic", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                _urlBox.Text = p.BaseUrl;
                _modelBox.Text = p.Model;
                return;
            }
        }

        private AiConfig CollectConfig(out string error)
        {
            error = null;
            string url = _urlBox.Text.Trim();
            string model = _modelBox.Text.Trim();
            string key = _keyBox.Text.Trim();
            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                error = "API 地址必须以 http:// 或 https:// 开头";
                return null;
            }
            if (model.Length == 0) { error = "请填写模型名称"; return null; }
            if (key.Length == 0 && !AiConfig.IsLocalUrl(url)) { error = "请填写 API Key（本地 Ollama 地址可留空）"; return null; }
            AiConfig c = new AiConfig();
            c.PresetName = _presetBox.SelectedItem as string ?? "自定义";
            c.Protocol = _protocolBox.SelectedIndex == 1 ? "anthropic" : "openai";
            c.BaseUrl = url;
            c.Model = model;
            c.ApiKey = key;
            c.MaxSteps = _stepsBox.SelectedIndex == 2 ? 20 : (_stepsBox.SelectedIndex == 0 ? 8 : 12);
            c.TimeoutSeconds = _cfg.TimeoutSeconds;
            return c;
        }

        private void SetHint(string text, Color color)
        {
            _hint.ForeColor = color;
            _hint.Text = text;
        }

        private void OnTestClick(object sender, EventArgs e)
        {
            string error;
            AiConfig temp = CollectConfig(out error);
            if (temp == null)
            {
                SetHint("✖ " + error, Theme.DangerHover);
                return;
            }
            _testBtn.Enabled = false;
            SetHint("… 正在连接 " + temp.BaseUrl + " ，请稍候…", Theme.TextMuted);
            Task.Run(delegate
            {
                string result = AiClient.Ping(temp);
                try
                {
                    if (!IsDisposed && IsHandleCreated)
                    {
                        BeginInvoke(new Action(delegate
                        {
                            SetHint(result, result.StartsWith("✔") ? Theme.Green : Theme.DangerHover);
                            _testBtn.Enabled = true;
                        }));
                    }
                }
                catch (Exception)
                {
                }
            });
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            string error;
            AiConfig temp = CollectConfig(out error);
            if (temp == null)
            {
                SetHint("✖ " + error, Theme.DangerHover);
                return;
            }
            _cfg.PresetName = temp.PresetName;
            _cfg.Protocol = temp.Protocol;
            _cfg.BaseUrl = temp.BaseUrl;
            _cfg.Model = temp.Model;
            _cfg.ApiKey = temp.ApiKey;
            _cfg.MaxSteps = temp.MaxSteps;
            _cfg.Save();
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    // ---------- AI Agent 聊天窗口 ----------

    internal sealed class AgentForm : Form
    {
        private readonly MainForm _main;
        private readonly AppEntry _focusApp;
        private readonly AiConfig _cfg;
        private readonly AgentRunner _runner;
        private readonly RichTextBox _chat = new RichTextBox();
        private readonly TextBox _input = new TextBox();
        private readonly Label _modelInfo = new Label();
        private readonly FlatButton _settingsBtn = new FlatButton("设置", 72, 30);
        private readonly FlatButton _clearBtn = new FlatButton("清空", 72, 30);
        private readonly FlatButton _sendBtn = new FlatButton("发送", 84, 34);
        private readonly FlatButton _stopBtn = new FlatButton("停止", 72, 34);
        private readonly string _initialPrompt;
        private bool _running;

        public AgentForm(MainForm main, AppEntry focusApp) : this(main, focusApp, null)
        {
        }

        public AgentForm(MainForm main, AppEntry focusApp, string initialPrompt)
        {
            _main = main;
            _focusApp = focusApp;
            _initialPrompt = initialPrompt;
            _cfg = AiConfig.Load();
            _runner = new AgentRunner(_cfg, main, focusApp, ConfirmOnUi);
            _runner.Log = delegate(string text, Color color) { AppendLog(text, color); };

            Text = "AI Agent 清理助手 · 小轩清理大师";
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            Font = Theme.Ui(9.5F);
            ClientSize = new Size(Theme.S(820), Theme.S(600));
            MinimumSize = new Size(Theme.S(660), Theme.S(460));
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;

            int cw = ClientSize.Width;

            // 顶部栏
            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = Theme.S(58);
            top.Width = cw;
            top.BackColor = Theme.Bg;
            top.Paint += delegate(object s, PaintEventArgs pe)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    pe.Graphics.DrawLine(pen, 0, top.Height - 1, top.Width, top.Height - 1);
                }
            };
            Label title = new Label();
            title.Text = "AI AGENT // 清理助手";
            title.AutoSize = true;
            title.Font = Theme.MonoBold(11F);
            title.ForeColor = Theme.Cyan;
            title.BackColor = Color.Transparent;
            title.Location = new Point(Theme.S(18), Theme.S(9));
            top.Controls.Add(title);
            _modelInfo.AutoSize = false;
            _modelInfo.AutoEllipsis = true;
            _modelInfo.Location = new Point(Theme.S(20), Theme.S(33));
            _modelInfo.Size = new Size(cw - Theme.S(190), Theme.S(20));
            _modelInfo.Font = Theme.Ui(9F);
            _modelInfo.ForeColor = Theme.TextMuted;
            _modelInfo.BackColor = Color.Transparent;
            _modelInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            top.Controls.Add(_modelInfo);

            _settingsBtn.SetColors(Theme.Panel, Theme.TabActive, Theme.AccentPressed, Theme.Cyan, Theme.Accent, true);
            _settingsBtn.Font = Theme.UiBold(9F);
            _settingsBtn.Location = new Point(cw - Theme.S(18) - Theme.S(72), Theme.S(14));
            _settingsBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _settingsBtn.Click += delegate { OpenSettings(); };
            top.Controls.Add(_settingsBtn);

            _clearBtn.Font = Theme.UiBold(9F);
            _clearBtn.Location = new Point(cw - Theme.S(18) - Theme.S(72) - Theme.S(8) - Theme.S(72), Theme.S(14));
            _clearBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _clearBtn.Click += delegate { ClearChat(); };
            top.Controls.Add(_clearBtn);

            // 底部输入栏
            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = Theme.S(62);
            bottom.Width = cw;
            bottom.BackColor = Theme.Bg;
            bottom.Paint += delegate(object s, PaintEventArgs pe)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    pe.Graphics.DrawLine(pen, 0, 0, bottom.Width, 0);
                }
            };

            int sendX = cw - Theme.S(16) - Theme.S(84);
            int stopX = sendX - Theme.S(8) - Theme.S(72);
            int inputW = stopX - Theme.S(12) - Theme.S(16);
            Panel inputWrap = new Panel();
            inputWrap.Location = new Point(Theme.S(16), Theme.S(14));
            inputWrap.Size = new Size(Math.Max(Theme.S(120), inputW), Theme.S(34));
            inputWrap.BackColor = Theme.BgInset;
            inputWrap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            inputWrap.Paint += delegate(object s, PaintEventArgs pe)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    pe.Graphics.DrawRectangle(pen, 0, 0, inputWrap.Width - 1, inputWrap.Height - 1);
                }
            };
            _input.BorderStyle = BorderStyle.None;
            _input.BackColor = Theme.BgInset;
            _input.ForeColor = Theme.Text;
            _input.Font = Theme.Ui(10F);
            _input.Location = new Point(Theme.S(10), Theme.S(7));
            _input.Width = Math.Max(Theme.S(80), inputWrap.Width - Theme.S(20));
            _input.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _input.KeyDown += delegate(object s, KeyEventArgs ke)
            {
                if (ke.KeyCode == Keys.Enter)
                {
                    ke.SuppressKeyPress = true;
                    SendCurrent();
                }
            };
            inputWrap.Controls.Add(_input);
            bottom.Controls.Add(inputWrap);

            _stopBtn.Font = Theme.UiBold(9F);
            _stopBtn.Location = new Point(stopX, Theme.S(14));
            _stopBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _stopBtn.Click += delegate { StopRun(); };
            bottom.Controls.Add(_stopBtn);

            _sendBtn.SetColors(Theme.AccentPressed, Theme.Accent, Theme.AccentPressed, Color.White, Theme.Accent, false);
            _sendBtn.Font = Theme.UiBold(9F);
            _sendBtn.Location = new Point(sendX, Theme.S(14));
            _sendBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _sendBtn.Click += delegate { SendCurrent(); };
            bottom.Controls.Add(_sendBtn);

            // 对话区
            Panel chatHost = new Panel();
            chatHost.Dock = DockStyle.Fill;
            chatHost.BackColor = Theme.Bg;
            chatHost.Padding = new Padding(Theme.S(14), Theme.S(10), Theme.S(14), Theme.S(10));
            chatHost.Paint += delegate(object s, PaintEventArgs pe)
            {
                Rectangle r = new Rectangle(Theme.S(10), Theme.S(6), chatHost.Width - Theme.S(20) - 1, chatHost.Height - Theme.S(12) - 1);
                using (Pen pen = new Pen(Theme.Border))
                {
                    pe.Graphics.DrawRectangle(pen, r);
                }
            };
            _chat.Dock = DockStyle.Fill;
            _chat.BorderStyle = BorderStyle.None;
            _chat.BackColor = Theme.BgInset;
            _chat.ForeColor = Theme.Text;
            _chat.Font = Theme.Ui(9.5F);
            _chat.ReadOnly = true;
            _chat.DetectUrls = false;
            _chat.WordWrap = true;
            chatHost.Controls.Add(_chat);

            // 停靠顺序：先 Fill 再边缘
            Controls.Add(chatHost);
            Controls.Add(bottom);
            Controls.Add(top);

            FormClosing += delegate { _runner.Cancelled = true; };
            Shown += delegate
            {
                UpdateModelInfo();
                UpdateButtons();
                AppendWelcome();
                if (!string.IsNullOrEmpty(_initialPrompt))
                {
                    _input.Text = _initialPrompt;
                }
                if (!_cfg.IsConfigured)
                {
                    AppendLog("\n[!] 尚未配置 AI API，先打开设置窗口。\n", Theme.Warning);
                    BeginInvoke(new Action(delegate { OpenSettings(); }));
                }
                else if (!string.IsNullOrEmpty(_initialPrompt))
                {
                    BeginInvoke(new Action(delegate { SendCurrent(); }));
                }
                _input.Focus();
            };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.UseDarkTitleBar(Handle);
        }

        private void UpdateModelInfo()
        {
            if (_cfg.IsConfigured)
            {
                _modelInfo.Text = "模型：" + _cfg.Model + "  ·  " + _cfg.BaseUrl + (_cfg.ApiKey.Length > 0 ? "  ·  Key 已配置" : "  ·  本地无 Key");
                _modelInfo.ForeColor = Theme.TextMuted;
            }
            else
            {
                _modelInfo.Text = "未配置 API —— 点右侧「设置」选择服务商并填写 API Key";
                _modelInfo.ForeColor = Theme.Warning;
            }
        }

        private void UpdateButtons()
        {
            _sendBtn.Enabled = !_running && _cfg.IsConfigured;
            _stopBtn.Enabled = _running;
            _input.Enabled = !_running;
        }

        private void AppendLog(string text, Color color)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string, Color>(AppendLog), text, color); }
                catch (Exception) { }
                return;
            }
            if (_chat.IsDisposed) return;
            _chat.SelectionStart = _chat.TextLength;
            _chat.SelectionLength = 0;
            _chat.SelectionColor = color;
            _chat.AppendText(text);
            _chat.SelectionColor = _chat.ForeColor;
            _chat.ScrollToCaret();
        }

        private void AppendWelcome()
        {
            AppendLog("欢迎使用 AI Agent 清理助手。\n", Theme.Text);
            AppendLog("我可以调用本地工具：列出已安装应用、扫描残留、扫描并清理系统垃圾缓存、检测下载的安装包与大文件、浏览文件夹、查看/搜索注册表、读取文本文件；删除文件、注册表项或清理垃圾之前都会弹窗让你确认。\n\n", Theme.TextMuted);
            if (_focusApp != null && _focusApp.Kind == "桌面")
            {
                AppendLog("当前焦点应用（列表中选中行）：" + _focusApp.Name + "\n", Theme.Cyan);
                AppendLog("试试：帮我扫描「" + _focusApp.Name + "」卸载后有哪些残留，先只列出，不要删除。\n\n", Theme.TextMuted);
            }
            else if (_focusApp != null)
            {
                AppendLog("当前焦点应用（列表中选中行）：" + _focusApp.Name + "（" + _focusApp.Kind + "，非桌面程序，一般没有传统残留）\n\n", Theme.Cyan);
            }
            AppendLog("示例：\n", Theme.TextMuted);
            AppendLog("  · 扫描一下电脑里的垃圾和缓存，安全的直接帮我清掉\n", Theme.TextMuted);
            AppendLog("  · 看看下载文件夹里有哪些安装包、游戏和视频软件安装程序可以删\n", Theme.TextMuted);
            AppendLog("  · 列出已安装的桌面程序，帮我找找占空间大的\n", Theme.TextMuted);
            AppendLog("  · 检查 C:\\Users\\Public\\Documents 下有没有某个软件留下的配置文件夹\n", Theme.TextMuted);
            AppendLog("  · 帮我清理刚扫描出的残留（每次删除 / 清理都会弹窗确认，可以拒绝）\n\n", Theme.TextMuted);
        }

        private void ClearChat()
        {
            if (_running) return;
            _runner.History.Clear();
            _chat.Clear();
            AppendWelcome();
        }

        private void OpenSettings()
        {
            if (_running) return;
            using (AiSettingsForm f = new AiSettingsForm(_cfg))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    UpdateModelInfo();
                    UpdateButtons();
                    AppendLog("\n[设置已保存] 当前模型：" + _cfg.Model + " @ " + _cfg.BaseUrl + "\n", Theme.Green);
                }
            }
        }

        private void SendCurrent()
        {
            if (_running) return;
            string text = _input.Text.Trim();
            if (text.Length == 0) return;
            if (!_cfg.IsConfigured)
            {
                AppendLog("\n[!] 尚未配置 AI API，请先点右上角「设置」。\n", Theme.Warning);
                OpenSettings();
                return;
            }
            _input.Text = string.Empty;
            AppendLog("\n你 > " + text + "\n", Theme.Text);
            _running = true;
            UpdateButtons();
            Task.Run(new Action(delegate { RunTurnSafe(text); }));
        }

        private void RunTurnSafe(string text)
        {
            try
            {
                _runner.RunTurn(text);
            }
            catch (Exception ex)
            {
                AppendLog("✖ 运行异常：" + ex.Message + "\n", Theme.DangerHover);
            }
            if (IsDisposed) return;
            try
            {
                BeginInvoke(new Action(delegate
                {
                    _running = false;
                    _runner.Cancelled = false;
                    UpdateButtons();
                    _input.Focus();
                }));
            }
            catch (Exception)
            {
            }
        }

        private void StopRun()
        {
            if (!_running) return;
            _runner.Cancelled = true;
            AppendLog("… 正在停止（当前 API 请求返回后结束本轮）\n", Theme.Warning);
            _stopBtn.Enabled = false;
        }

        private bool ConfirmOnUi(string title, string body, string okText)
        {
            if (IsDisposed || !IsHandleCreated) return false;
            try
            {
                if (InvokeRequired)
                {
                    return (bool)Invoke(new AgentConfirmHandler(ConfirmOnUi), title, body, okText);
                }
                return GeekDialog.Confirm(this, title, body, okText, true);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    // ---------- 数据模型 ----------

    internal sealed class AppEntry
    {
        public string Name = string.Empty;
        public string OriginalName = string.Empty; // 系统原始名称，供搜索 / 悬停提示 / 残留匹配使用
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
        // 强制删除用：来源注册表位置与推断的安装目录
        public RegistryHive RegHive;
        public RegistryView RegView;
        public string RegSubKey = string.Empty;
        public string InstallDir = string.Empty;
        // AI Agent 补充的残留候选（与启发式扫描结果合并到强制删除）
        public List<LeftoverItem> AiExtras;
    }

    // 强制删除的残留项
    internal sealed class LeftoverItem
    {
        public string Kind = string.Empty;      // 注册表项 / 注册表值 / 文件夹 / 快捷方式
        public string Target = string.Empty;    // 展示用路径
        public RegistryHive Hive;
        public RegistryView View;
        public string KeyPath = string.Empty;
        public string ValueName;                // null 表示删除整个子键
        public string FilePath = string.Empty;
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
        private const string AppVersion = "v2.7";

        private readonly List<AppEntry> _all = new List<AppEntry>();
        private readonly Timer _searchTimer = new Timer();
        private readonly Timer _cursorTimer = new Timer();

        private int _filter;      // 0=全部 1=桌面 2=Store 3=系统组件（框架+系统）
        private int _shown;
        private int _loadGeneration;
        private int _loadingParts;
        private bool _loading;
        private bool _busy;
        private bool _scanning;
        private bool _suppressCheckEvents;
        private bool _emptyBlink = true;
        private bool _searchFocused;
        private int _hoverRow = -1;
        private int _uninstallTotal;
        private int _uninstallDone;
        private string _uninstallCurrent = string.Empty;

        private readonly Font _titleFont = Theme.UiBold(15F);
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
        private readonly FlatButton _filterSpecial = new FlatButton("系统组件", 104, 30);
        private readonly FlatButton _selectAll = new FlatButton("全选", 56, 30);
        private readonly FlatButton _clearSelection = new FlatButton("清空", 56, 30);
        private readonly ToggleCheck _silent = new ToggleCheck("静默卸载");
        private readonly ToggleCheck _provisioned = new ToggleCheck("移除预装包");
        private readonly FlatButton _refresh = new FlatButton("刷新", 76, 30);
        private readonly FlatButton _forceDelete = new FlatButton("强制删除", 104, 30);
        private readonly FlatButton _junkButton = new FlatButton("垃圾清理", 96, 30);
        private readonly FlatButton _aiButton = new FlatButton("AI 助手", 96, 30);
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
            Text = "小轩清理大师 " + AppVersion + " // 应用卸载与清理工具";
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
            try
            {
                using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("app.ico"))
                {
                    if (stream != null)
                    {
                        return new Icon(stream);
                    }
                }
            }
            catch (Exception)
            {
            }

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

            _aiButton.Font = Theme.UiBold(9.5F);
            _aiButton.SetColors(Theme.Panel, Theme.TabActive, Theme.AccentPressed, Theme.Cyan, Theme.Accent, true);
            _aiButton.Click += delegate { OpenAgentDialog(); };
            _tip.SetToolTip(_aiButton, "打开 AI Agent 智能清理助手（可配置大模型 API，自动调用本地工具检查 / 清理，删除前会弹窗确认）");
            _header.Controls.Add(_aiButton);

            _junkButton.Font = Theme.UiBold(9.5F);
            _junkButton.SetColors(Theme.Panel, Theme.PanelHover, Theme.Border, Theme.Green, Theme.GreenDim, true);
            _junkButton.Click += delegate { OpenJunkCleanerDialog(); };
            _tip.SetToolTip(_junkButton, "垃圾清理：扫描并清理临时文件、浏览器缓存、系统缩略图 / 着色器缓存、错误报告、开发工具缓存、回收站与 Windows 更新缓存（清理前弹窗确认）");
            _header.Controls.Add(_junkButton);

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
            _filterSpecial.Margin = new Padding(Theme.S(6), 0, 0, 0);
            _selectAll.Margin = new Padding(0);
            _clearSelection.Margin = new Padding(Theme.S(6), 0, 0, 0);
            _silent.Margin = new Padding(0, Theme.S(3), 0, 0);
            _provisioned.Margin = new Padding(Theme.S(12), Theme.S(3), 0, 0);

            _filterAll.Click += delegate { SetFilter(0); };
            _filterDesktop.Click += delegate { SetFilter(1); };
            _filterStore.Click += delegate { SetFilter(2); };
            _filterSpecial.Click += delegate { SetFilter(3); };
            _selectAll.Click += delegate { SetAllChecked(true); };
            _clearSelection.Click += delegate { SetAllChecked(false); };

            _leftTools.Controls.Add(_filterAll);
            _leftTools.Controls.Add(_filterDesktop);
            _leftTools.Controls.Add(_filterStore);
            _leftTools.Controls.Add(_filterSpecial);
            _leftTools.Controls.Add(NewSeparator());
            _leftTools.Controls.Add(_selectAll);
            _leftTools.Controls.Add(_clearSelection);
            _leftTools.Controls.Add(NewSeparator());
            _leftTools.Controls.Add(_silent);
            _leftTools.Controls.Add(_provisioned);

            _tip.BackColor = Theme.Panel;
            _tip.ForeColor = Theme.Text;
            _tip.SetToolTip(_filterDesktop, "只看桌面程序");
            _tip.SetToolTip(_filterStore, "只看普通 Microsoft Store 应用");
            _tip.SetToolTip(_filterSpecial, "把受保护的特殊类型分在一起：Windows 系统组件 + 运行库框架");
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

            _forceDelete.Font = Theme.UiBold(9.5F);
            _forceDelete.Margin = new Padding(0, 0, Theme.S(8), 0);
            _forceDelete.SetColors(Theme.Panel, Color.FromArgb(58, 22, 22), Theme.DangerPressed, Theme.DangerHover, Theme.Danger, true);
            _forceDelete.Enabled = false;
            _forceDelete.Click += OnForceDeleteClick;

            _selectAll.SetColors(Theme.Panel, Theme.PanelHover, Theme.Border, Theme.TextMuted, Theme.Border, true);
            _clearSelection.SetColors(Theme.Panel, Theme.PanelHover, Theme.Border, Theme.TextMuted, Theme.Border, true);

            _tip.SetToolTip(_forceDelete, "强制删除：先尝试卸载，再清扫注册表残留、安装目录、启动项与快捷方式");

            _rightTools.Controls.Add(_uninstall);
            _rightTools.Controls.Add(_refresh);
            _rightTools.Controls.Add(_forceDelete);

            _toolbar.Controls.Add(_rightTools);
            _toolbar.Controls.Add(_leftTools);
            _root.Controls.Add(_toolbar, 0, 1);
        }

        private static Panel NewSeparator()
        {
            Panel sep = new Panel();
            sep.Size = new Size(Math.Max(1, Theme.S(1)), Theme.S(16));
            sep.Margin = new Padding(Theme.S(8), Theme.S(7), Theme.S(8), Theme.S(7));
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
                    StringBuilder tip = new StringBuilder();
                    if (app.OriginalName.Length > 0 && app.OriginalName != app.Name)
                    {
                        tip.AppendLine("原名：" + app.OriginalName);
                    }
                    if (app.Publisher.Length > 0)
                    {
                        tip.AppendLine("发布者：" + app.Publisher);
                    }
                    if (app.InstallDir.Length > 0)
                    {
                        tip.AppendLine("安装位置：" + app.InstallDir);
                    }
                    if (app.Kind != "桌面" && app.PackageName.Length > 0 && app.PackageName != app.Name && app.PackageName != app.OriginalName)
                    {
                        tip.AppendLine("包名：" + app.PackageName);
                    }
                    if (app.PackageFullName.Length > 0 && app.PackageFullName != app.Name)
                    {
                        tip.AppendLine("包全名：" + app.PackageFullName);
                    }
                    e.ToolTipText = tip.Length > 0 ? tip.ToString().TrimEnd() : app.Name;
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

            string title = "小轩清理大师";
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

            int subtitleRight = _searchBox.Left - _aiButton.Width - _junkButton.Width - Theme.S(60);
            TextRenderer.DrawText(g, "小轩清理大师 · 批量卸载桌面程序与 Store 应用、清扫残留、垃圾缓存与下载安装包检测", _subFont,
                new Rectangle(titleX, Theme.S(44), Math.Max(0, subtitleRight - titleX), Theme.S(22)), Theme.TextMuted,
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
            int searchLeft = Math.Max(edge, left);
            _searchBox.Location = new Point(searchLeft, top);
            int aiLeft = Math.Max(edge, searchLeft - _aiButton.Width - Theme.S(10));
            _aiButton.Location = new Point(aiLeft, Math.Max(0, (_header.Height - _aiButton.Height) / 2));
            _junkButton.Location = new Point(Math.Max(edge, aiLeft - _junkButton.Width - Theme.S(8)), Math.Max(0, (_header.Height - _junkButton.Height) / 2));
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
                        entry.OriginalName = displayName;
                        entry.Name = FriendlyCatalog.Resolve(displayName, string.Empty, "桌面");
                        entry.Version = GetStringValue(key, "DisplayVersion");
                        entry.Publisher = GetStringValue(key, "Publisher");
                        entry.Kind = "桌面";
                        entry.Scope = scope;
                        entry.MsiGuid = msiGuid;
                        entry.Uninstall = uninstall;
                        entry.QuietUninstall = quiet;
                        entry.PackageName = entry.Name;
                        entry.RegHive = hive;
                        entry.RegView = view;
                        entry.RegSubKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\" + subName;
                        string installDir = GetStringValue(key, "InstallLocation").Trim().Trim('"');
                        if (installDir.Length == 0)
                        {
                            installDir = GuessDirFromPath(GetStringValue(key, "DisplayIcon"));
                        }
                        if (installDir.Length == 0)
                        {
                            installDir = GuessDirFromPath(uninstall.Length > 0 ? uninstall : quiet);
                        }
                        entry.InstallDir = installDir;
                        entry.SearchKey = entry.Name + "\n" + entry.OriginalName + "\n" + entry.Publisher;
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
                entry.OriginalName = entry.Name;
                entry.Name = FriendlyCatalog.Resolve(entry.Name, entry.PackageName, entry.Kind);
                entry.SearchKey = entry.Name + "\n" + entry.OriginalName + "\n" + entry.PackageName + "\n" + entry.Publisher;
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
            int special = 0;
            foreach (AppEntry app in _all)
            {
                if (app.Kind == "桌面")
                {
                    desktop++;
                }
                else if (app.Kind == "Store")
                {
                    store++;
                }
                else
                {
                    special++;
                }
            }

            _filterAll.Text = "全部 " + _all.Count;
            _filterDesktop.Text = "桌面程序 " + desktop;
            _filterStore.Text = "Store 应用 " + store;
            _filterSpecial.Text = "系统组件 " + special;
            FitButton(_filterAll, 84);
            FitButton(_filterDesktop, 104);
            FitButton(_filterStore, 104);
            FitButton(_filterSpecial, 104);

            StyleToggle(_filterAll, _filter == 0);
            StyleToggle(_filterDesktop, _filter == 1);
            StyleToggle(_filterStore, _filter == 2);
            StyleToggle(_filterSpecial, _filter == 3);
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
                    if (_filter == 2 && app.Kind != "Store")
                    {
                        continue;
                    }
                    if (_filter == 3 && app.Kind != "框架" && app.Kind != "系统")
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
            bool locked = _busy || _loading || _scanning;
            int selected = CountSelected();

            _refresh.Enabled = !locked;
            _aiButton.Enabled = !_busy && !_scanning;
            _junkButton.Enabled = !_busy && !_scanning;
            _selectAll.Enabled = !locked;
            _clearSelection.Enabled = !locked;
            _filterAll.Enabled = !_busy && !_scanning;
            _filterDesktop.Enabled = !_busy && !_scanning;
            _filterStore.Enabled = !_busy && !_scanning;
            _filterSpecial.Enabled = !_busy && !_scanning;

            _uninstall.Text = selected > 0 ? "卸载选中 (" + selected + ")" : "卸载选中";
            _uninstall.Enabled = selected > 0 && !locked;
            _forceDelete.Enabled = selected > 0 && !locked;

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
            else if (_scanning)
            {
                status = "正在扫描残留（注册表 / 文件 / 快捷方式）…";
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
            if (app.OriginalName.Length > 0 && app.OriginalName != app.Name)
            {
                body.AppendLine("    原名：" + app.OriginalName);
            }
            if (app.PackageName.Length > 0 && app.PackageName != app.Name && app.PackageName != app.OriginalName)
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

        // ---------- 垃圾清理 / AI Agent 清理助手 ----------

        private void OpenJunkCleanerDialog()
        {
            if (_busy || _scanning)
            {
                return;
            }
            using (JunkCleanerForm form = new JunkCleanerForm(this))
            {
                form.ShowDialog(this);
            }
        }

        private void OpenAgentDialog()
        {
            if (_busy || _scanning)
            {
                return;
            }
            AppEntry focus = null;
            if (_grid.CurrentRow != null)
            {
                focus = _grid.CurrentRow.Tag as AppEntry;
            }
            using (AgentForm form = new AgentForm(this, focus))
            {
                form.ShowDialog(this);
            }
            LoadApps();
        }

        internal List<AppEntry> SnapshotApps()
        {
            if (InvokeRequired)
            {
                return (List<AppEntry>)Invoke(new Func<List<AppEntry>>(SnapshotApps));
            }
            lock (_all)
            {
                return new List<AppEntry>(_all);
            }
        }

        // ---------- 强制删除（卸载 + 清扫残留） ----------

        private async void OnForceDeleteClick(object sender, EventArgs e)
        {
            if (_busy || _loading || _scanning)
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

            _scanning = true;
            UpdateUiState();

            List<LeftoverItem> items = new List<LeftoverItem>();
            try
            {
                items = await Task.Run(delegate
                {
                    List<LeftoverItem> all = new List<LeftoverItem>();
                    HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (AppEntry app in selected)
                    {
                        foreach (LeftoverItem item in ScanLeftovers(app))
                        {
                            string key = item.Kind + "|" + item.Target + "|" + item.Hive + "|" + item.View;
                            if (seen.Add(key))
                            {
                                all.Add(item);
                            }
                        }
                        List<LeftoverItem> extras = app.AiExtras;
                        if (extras != null)
                        {
                            foreach (LeftoverItem item in extras)
                            {
                                string key = item.Kind + "|" + item.Target + "|" + item.Hive + "|" + item.View;
                                if (seen.Add(key))
                                {
                                    all.Add(item);
                                }
                            }
                        }
                    }
                    return all;
                });
            }
            catch (Exception ex)
            {
                _scanning = false;
                UpdateUiState();
                GeekDialog.Info(this, "扫描失败", "扫描残留时出错：" + ex.Message, true);
                return;
            }

            _scanning = false;
            UpdateUiState();

            if (IsDisposed || _busy)
            {
                return;
            }

            StringBuilder preview = new StringBuilder();
            preview.AppendLine("强制删除将执行：");
            preview.AppendLine();
            preview.AppendLine("① 先尝试调用原卸载程序 / 移除 Store 包（失败也不影响后续清理）");
            foreach (AppEntry app in selected)
            {
                preview.AppendLine("   ▸ " + app.Name + "  [" + app.Kind + "]");
            }
            preview.AppendLine();
            if (items.Count == 0)
            {
                preview.AppendLine("② 未扫描到注册表 / 文件夹 / 快捷方式残留。");
            }
            else
            {
                preview.AppendLine("② 清扫以下残留（共 " + items.Count + " 项）：");
                preview.AppendLine();
                int shown = 0;
                foreach (LeftoverItem item in items)
                {
                    if (shown >= 70)
                    {
                        preview.AppendLine("   … 其余 " + (items.Count - shown) + " 项");
                        break;
                    }
                    preview.AppendLine("   [" + item.Kind + "] " + item.Target);
                    shown++;
                }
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
                preview.AppendLine();
                preview.AppendLine("！所选包含 " + protectedCount + " 个受保护组件：");
                foreach (AppEntry app in selected)
                {
                    if (IsProtected(app))
                    {
                        preview.AppendLine("   ▸ " + app.Name + "（" + app.Kind + "）— " + ProtectionReason(app));
                    }
                }
            }
            preview.AppendLine();
            preview.AppendLine("删除后不可恢复，确定继续？");

            if (!GeekDialog.Confirm(this, "强制删除确认", preview.ToString(), "确认强制删除", true))
            {
                return;
            }

            List<AppEntry> apps = selected;
            List<LeftoverItem> cleanItems = items;
            _busy = true;
            _uninstallTotal = apps.Count;
            _uninstallDone = 0;
            _uninstallCurrent = string.Empty;
            UpdateUiState();

            int removed = 0;
            int failed = 0;
            StringBuilder failures = new StringBuilder();

            try
            {
                await Task.Run(delegate
                {
                    for (int i = 0; i < apps.Count; i++)
                    {
                        AppEntry app = apps[i];
                        string appName = app.Name;
                        int order = i + 1;
                        PostToUi(delegate
                        {
                            _uninstallCurrent = appName;
                            _uninstallDone = order;
                            UpdateUiState();
                        });

                        // 先尝试常规卸载，失败也没关系，后续残留清扫兜底
                        try
                        {
                            if (app.Kind == "桌面")
                            {
                                UninstallDesktopApp(app, true);
                            }
                            else
                            {
                                RemoveStoreApp(app, true);
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }

                    foreach (LeftoverItem item in cleanItems)
                    {
                        string error;
                        if (DeleteLeftover(item, out error))
                        {
                            removed++;
                        }
                        else
                        {
                            failed++;
                            failures.AppendLine("   ▸ [" + item.Kind + "] " + item.Target
                                + (error != null && error.Length > 0 ? " → " + error : string.Empty));
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                failures.AppendLine("   ▸ 内部错误：" + ex.Message);
            }

            if (IsDisposed)
            {
                return;
            }

            _busy = false;
            _uninstallCurrent = string.Empty;
            UpdateUiState();

            StringBuilder result = new StringBuilder();
            result.AppendFormat("已尝试卸载 {0} 个应用；清扫残留：成功 {1} 项，失败 {2} 项。", selected.Count, removed, failed);
            if (failures.Length > 0)
            {
                result.AppendLine();
                result.AppendLine();
                result.Append(failures.ToString().TrimEnd());
            }
            result.AppendLine();
            result.AppendLine();
            result.Append("被占用的文件（如正在运行的进程）可能无法删除，建议关闭相关程序或重启后再刷新确认。");

            GeekDialog.Info(this, "强制删除结果", result.ToString(), failed > 0);
            LoadApps();
        }

        internal static List<LeftoverItem> ScanLeftovers(AppEntry app)
        {
            List<LeftoverItem> items = new List<LeftoverItem>();
            if (app.Kind != "桌面")
            {
                // Store 应用由 Remove-AppxPackage 统一移除，不直接翻文件系统
                return items;
            }

            // 1) 卸载登记项本身
            if (app.RegSubKey.Length > 0)
            {
                AddRegKey(items, app.RegHive, app.RegView, app.RegSubKey);
            }

            // 2) SOFTWARE\<名称> 同名软件键（HKLM / HKCU）
            string sourceName = app.OriginalName.Length > 0 ? app.OriginalName : app.Name;
            HashSet<string> names = BuildNameSet(sourceName);
            if (names.Count > 0)
            {
                ScanSoftwareByName(items, RegistryHive.LocalMachine, RegistryView.Registry64, names);
                ScanSoftwareByName(items, RegistryHive.LocalMachine, RegistryView.Registry32, names);
                ScanSoftwareByName(items, RegistryHive.CurrentUser, RegistryView.Default, names);
            }

            // 3) App Paths 中指向安装目录的项
            string installDir = app.InstallDir;
            bool safeDir = IsSafeDirectory(installDir);
            if (safeDir)
            {
                ScanAppPaths(items, RegistryHive.LocalMachine, RegistryView.Registry64, installDir);
                ScanAppPaths(items, RegistryHive.LocalMachine, RegistryView.Registry32, installDir);
                ScanAppPaths(items, RegistryHive.CurrentUser, RegistryView.Default, installDir);
            }

            // 4) 开机启动项 Run / RunOnce
            string norm = NormalizeName(sourceName);
            if (norm.Length >= 3 || safeDir)
            {
                ScanRunEntries(items, RegistryHive.LocalMachine, RegistryView.Registry64, norm, safeDir ? installDir : string.Empty);
                ScanRunEntries(items, RegistryHive.LocalMachine, RegistryView.Registry32, norm, safeDir ? installDir : string.Empty);
                ScanRunEntries(items, RegistryHive.CurrentUser, RegistryView.Default, norm, safeDir ? installDir : string.Empty);
            }

            // 5) 安装目录 + 常见目录中的同名文件夹
            if (safeDir && Directory.Exists(installDir))
            {
                AddFolder(items, installDir);
            }
            if (norm.Length >= 3 && !IsGenericName(norm))
            {
                string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string[] parents = new string[]
                {
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    localApp,
                    Path.Combine(localApp, "Programs"),
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
                };
                foreach (string parent in parents)
                {
                    try
                    {
                        if (string.IsNullOrEmpty(parent) || !Directory.Exists(parent))
                        {
                            continue;
                        }
                        foreach (string dir in Directory.GetDirectories(parent))
                        {
                            if (NormalizeName(Path.GetFileName(dir)) == norm && IsSafeDirectory(dir))
                            {
                                AddFolder(items, dir);
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }

            // 6) 桌面 / 开始菜单快捷方式
            if (norm.Length >= 3 && !IsGenericName(norm))
            {
                string[] roots = new string[]
                {
                    Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
                    Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms)
                };
                foreach (string root in roots)
                {
                    try
                    {
                        if (string.IsNullOrEmpty(root) || !Directory.Exists(root))
                        {
                            continue;
                        }
                        foreach (string file in Directory.GetFiles(root, "*.lnk", SearchOption.AllDirectories))
                        {
                            if (NormalizeName(Path.GetFileNameWithoutExtension(file)) == norm)
                            {
                                LeftoverItem item = new LeftoverItem();
                                item.Kind = "快捷方式";
                                item.Target = file;
                                item.FilePath = file;
                                items.Add(item);
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }

            return items;
        }

        private static void AddRegKey(List<LeftoverItem> items, RegistryHive hive, RegistryView view, string keyPath)
        {
            LeftoverItem item = new LeftoverItem();
            item.Kind = "注册表项";
            item.Hive = hive;
            item.View = view;
            item.KeyPath = keyPath;
            item.ValueName = null;
            item.Target = HiveName(hive) + "\\" + keyPath;
            items.Add(item);
        }

        private static void AddRegValue(List<LeftoverItem> items, string kind, RegistryHive hive, RegistryView view, string keyPath, string valueName)
        {
            LeftoverItem item = new LeftoverItem();
            item.Kind = kind;
            item.Hive = hive;
            item.View = view;
            item.KeyPath = keyPath;
            item.ValueName = valueName;
            item.Target = HiveName(hive) + "\\" + keyPath + "\\" + valueName;
            items.Add(item);
        }

        private static string HiveName(RegistryHive hive)
        {
            if (hive == RegistryHive.CurrentUser) return "HKCU";
            if (hive == RegistryHive.LocalMachine) return "HKLM";
            return hive.ToString();
        }

        internal static string HiveLabel(RegistryHive hive, RegistryView view)
        {
            if (hive == RegistryHive.CurrentUser) return "HKCU";
            if (hive == RegistryHive.LocalMachine && view == RegistryView.Registry32) return "HKLM32";
            if (hive == RegistryHive.LocalMachine) return "HKLM";
            return hive.ToString();
        }

        private static void AddFolder(List<LeftoverItem> items, string dir)
        {
            string final = dir;
            try
            {
                final = Path.GetFullPath(dir).TrimEnd('\\');
            }
            catch (Exception)
            {
            }
            LeftoverItem item = new LeftoverItem();
            item.Kind = "文件夹";
            item.FilePath = final;
            item.Target = final;
            items.Add(item);
        }

        private static HashSet<string> BuildNameSet(string appName)
        {
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string norm = NormalizeName(appName);
            if (norm.Length >= 4 && !IsGenericName(norm))
            {
                set.Add(norm);
            }
            string normTrim = NormalizeName(StripTrailingVersion(appName));
            if (normTrim.Length >= 4 && normTrim != norm && !IsGenericName(normTrim))
            {
                set.Add(normTrim);
            }
            return set;
        }

        // 去掉尾部纯版本号片段："Foo 12.3" -> "Foo"
        private static string StripTrailingVersion(string name)
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;
            string s = name.Trim();
            while (true)
            {
                int sp = s.LastIndexOf(' ');
                if (sp <= 0) break;
                string tail = s.Substring(sp + 1);
                bool hasDigit = false;
                bool hasLetter = false;
                foreach (char c in tail)
                {
                    if (char.IsDigit(c)) hasDigit = true;
                    if (char.IsLetter(c)) hasLetter = true;
                }
                if (!hasDigit || hasLetter) break;
                s = s.Substring(0, sp).Trim();
            }
            return s;
        }

        private static void ScanSoftwareByName(List<LeftoverItem> items, RegistryHive hive, RegistryView view, HashSet<string> names)
        {
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, view))
                using (RegistryKey software = baseKey.OpenSubKey("SOFTWARE"))
                {
                    if (software == null) return;
                    foreach (string sub in software.GetSubKeyNames())
                    {
                        if (names.Contains(NormalizeName(sub)))
                        {
                            AddRegKey(items, hive, view, "SOFTWARE\\" + sub);
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private static void ScanAppPaths(List<LeftoverItem> items, RegistryHive hive, RegistryView view, string installDir)
        {
            string prefix = installDir.TrimEnd('\\') + "\\";
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, view))
                using (RegistryKey ap = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths"))
                {
                    if (ap == null) return;
                    foreach (string sub in ap.GetSubKeyNames())
                    {
                        using (RegistryKey k = ap.OpenSubKey(sub))
                        {
                            if (k == null) continue;
                            string target = GetStringValue(k, string.Empty);
                            if (target.Length == 0) continue;
                            try
                            {
                                string normTarget = Path.GetFullPath(Environment.ExpandEnvironmentVariables(target.Trim().Trim('"')));
                                if (normTarget.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                                    || string.Equals(normTarget, installDir.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
                                {
                                    AddRegKey(items, hive, view, @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\" + sub);
                                }
                            }
                            catch (Exception)
                            {
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private static void ScanRunEntries(List<LeftoverItem> items, RegistryHive hive, RegistryView view, string normName, string installDir)
        {
            string[] paths = new string[]
            {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run",
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\RunOnce"
            };
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, view))
                {
                    foreach (string path in paths)
                    {
                        using (RegistryKey run = baseKey.OpenSubKey(path))
                        {
                            if (run == null) continue;
                            foreach (string valueName in run.GetValueNames())
                            {
                                string data = string.Empty;
                                try
                                {
                                    data = Convert.ToString(run.GetValue(valueName)) ?? string.Empty;
                                }
                                catch (Exception)
                                {
                                }
                                bool byName = normName.Length >= 3 && !IsGenericName(normName)
                                    && NormalizeName(valueName) == normName;
                                bool byPath = installDir.Length > 0
                                    && data.IndexOf(installDir, StringComparison.OrdinalIgnoreCase) >= 0;
                                if (byName || byPath)
                                {
                                    AddRegValue(items, "启动项", hive, view, path, valueName);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        internal static string NormalizeName(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            StringBuilder sb = new StringBuilder(text.Length);
            foreach (char c in text)
            {
                if (char.IsLetterOrDigit(c))
                {
                    sb.Append(char.ToLowerInvariant(c));
                }
            }
            return sb.ToString();
        }

        private static readonly string[] GenericNames = new string[]
        {
            "microsoft", "windows", "system", "system32", "syswow64", "program", "programs", "programfiles", "programfilesx86",
            "programdata", "common", "commonfiles", "temp", "tmp", "users", "user", "public", "default", "app", "apps",
            "application", "applications", "update", "updater", "updates", "setup", "installer", "uninstall", "service",
            "services", "driver", "drivers", "runtime", "runtimes", "shared", "cache", "packages", "data", "config",
            "settings", "tools", "game", "games", "intel", "amd", "nvidia", "realtek", "google", "chrome", "edge",
            "firefox", "tencent", "baidu", "alibaba", "asus", "lenovo", "dell", "hp", "acer", "samsung", "logitech",
            "razer", "steam", "discord", "python", "java", "node", "nodejs", "desktop", "downloads", "documents",
            "start", "menu", "startup", "bin", "lib", "library", "framework", "frameworks", "redistributable",
            "visual", "studio", "code", "office", "onedrive", "xbox", "store", "microsoftstore"
        };

        private static bool IsGenericName(string normalized)
        {
            if (normalized.Length == 0) return true;
            foreach (string g in GenericNames)
            {
                if (g == normalized) return true;
            }
            return false;
        }

        // 删除前的安全边界：禁止删系统目录、盘符根、用户 / 公共目录等
        internal static bool IsSafeDirectory(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            string full;
            try
            {
                full = Path.GetFullPath(Environment.ExpandEnvironmentVariables(path.Trim().Trim('"'))).TrimEnd('\\');
            }
            catch (Exception)
            {
                return false;
            }
            if (full.Length < 8) return false;
            string root = Path.GetPathRoot(full);
            if (string.IsNullOrEmpty(root)) return false;
            if (string.Equals(full, root.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase)) return false;

            string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows).TrimEnd('\\');
            if (windows.Length > 0 && full.StartsWith(windows + "\\", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            string[] reserved = new string[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
                Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms)
            };
            foreach (string r in reserved)
            {
                if (r.Length > 0 && string.Equals(full, r.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            string leaf = NormalizeName(Path.GetFileName(full));
            if (leaf.Length == 0 || IsGenericName(leaf))
            {
                return false;
            }
            return true;
        }

        private static bool DeleteLeftover(LeftoverItem item, out string error)
        {
            error = null;
            if (item.Kind == "文件夹")
            {
                return DeleteFolder(item.FilePath, out error);
            }
            if (item.Kind == "快捷方式" || item.Kind == "文件")
            {
                return DeleteFile(item.FilePath, out error);
            }
            return DeleteRegistryItem(item, out error);
        }

        private static bool DeleteFolder(string path, out string error)
        {
            error = null;
            try
            {
                if (!IsSafeDirectory(path))
                {
                    error = "目录不在允许删除范围内，已跳过";
                    return false;
                }
                if (!Directory.Exists(path))
                {
                    return true;
                }
                Directory.Delete(path, true);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static bool DeleteFile(string path, out string error)
        {
            error = null;
            try
            {
                if (!File.Exists(path)) return true;
                File.SetAttributes(path, FileAttributes.Normal);
                File.Delete(path);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static bool DeleteRegistryItem(LeftoverItem item, out string error)
        {
            error = null;
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(item.Hive, item.View))
                {
                    if (item.ValueName != null)
                    {
                        using (RegistryKey key = baseKey.OpenSubKey(item.KeyPath, true))
                        {
                            if (key == null) return true;
                            key.DeleteValue(item.ValueName, false);
                        }
                        return true;
                    }
                    int idx = item.KeyPath.LastIndexOf('\\');
                    if (idx <= 0)
                    {
                        error = "无效的注册表路径";
                        return false;
                    }
                    string parentPath = item.KeyPath.Substring(0, idx);
                    string leaf = item.KeyPath.Substring(idx + 1);
                    using (RegistryKey parent = baseKey.OpenSubKey(parentPath, true))
                    {
                        if (parent == null) return true;
                        parent.DeleteSubKeyTree(leaf, false);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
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

        // 从 DisplayIcon / UninstallString 这类路径字段推断安装目录
        private static string GuessDirFromPath(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return string.Empty;
            }
            string s = raw.Trim();
            if (s.Length > 0 && s[0] == '"')
            {
                s = s.Substring(1);
            }
            int exeIdx = s.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
            if (exeIdx > 0)
            {
                s = s.Substring(0, exeIdx + 4);
            }
            else
            {
                int comma = s.LastIndexOf(',');
                if (comma > 0 && comma > s.Length - 6)
                {
                    s = s.Substring(0, comma);
                }
            }
            s = s.Trim().Trim('"');
            if (s.Length == 0 || s.IndexOf(' ') == 0)
            {
                return string.Empty;
            }
            try
            {
                s = Path.GetFullPath(Environment.ExpandEnvironmentVariables(s));
                if (Directory.Exists(s))
                {
                    return s;
                }
                string dir = Path.GetDirectoryName(s);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                {
                    return dir;
                }
            }
            catch (Exception)
            {
            }
            return string.Empty;
        }

        internal static string GetStringValue(RegistryKey key, string name)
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
