// In-game help for AuroraSkin: a "?" button on the caption of every game window (and F1) opens
// the window's help (content\help\<Window>.md) at the section of the active tab. Links to windows
// and controls open the window and flash the control; glossary terms show their definition.
//
// The "?" button is a small owned window over the caption, not a control inside the game's
// form, so the game's own control tree stays untouched.
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AuroraSkin
{
    static class Help
    {
        public const string OwnPrefix = "AuroraSkin";   // Name prefix of the skin's own windows
        static bool _filterAdded;
        static readonly List<CaptionButton> _buttons = new List<CaptionButton>();
        static HelpWindow _window;

        public static bool IsOwn(Form f) { return f != null && f.Name.StartsWith(OwnPrefix, StringComparison.Ordinal); }

        /// <summary>Called on the UI thread for every styled game window.</summary>
        public static void Attach(Form f)
        {
            if (IsOwn(f)) return;
            if (!_filterAdded) { Application.AddMessageFilter(new Keys()); _filterAdded = true; }
            if (f.FormBorderStyle == FormBorderStyle.None || f.Name.Length == 0) return;
            if (!Content.HasHelp(f.Name) && f.Name != "TacticalMap") { /* still offer the index */ }
            var b = new CaptionButton(f);
            _buttons.Add(b);
            b.FormClosed += delegate { _buttons.Remove(b); };
        }

        /// <summary>Keeps every "?" button directly above its own window (after another window was activated).</summary>
        public static void Restack()
        {
            foreach (CaptionButton b in _buttons.ToList()) b.Restack();
        }

        public static void Show(string window, string anchor)
        {
            if (_window == null || _window.IsDisposed) _window = new HelpWindow();
            _window.Open(window, anchor, true);
            if (!_window.Visible) _window.Show();
            if (_window.WindowState == FormWindowState.Minimized) _window.WindowState = FormWindowState.Normal;
            _window.Activate();
        }

        /// <summary>Help for a game window, scrolled to the section of its active tab.</summary>
        public static void ShowFor(Form f)
        {
            if (f == null) return;
            HelpDoc doc = Content.Help(f.Name);
            // no help for this window yet: the newcomer path is the better start than an empty page
            if (doc == null && Content.HasHelp(Content.Guide)) { Show(Content.Guide, null); return; }
            Show(f.Name, doc != null ? ActiveTabAnchor(f, doc) : null);
        }

        /// <summary>
        /// Section of a window's help for a link to one of its controls: the tab heading when the
        /// link is to a tab, else the tab the control is on in the open window, else null (top).
        /// </summary>
        public static string AnchorFor(string window, string target)
        {
            HelpDoc doc = Content.Help(window);
            if (doc == null) return null;
            if (doc.Blocks.Any(b => b.Kind == BlockKind.H3 && string.Equals(b.Anchor, target, StringComparison.OrdinalIgnoreCase))) return target;
            Form f = OpenForm(window);
            return f != null ? ActiveTabAnchor(f, doc) : null;
        }

        static string ActiveTabAnchor(Form f, HelpDoc doc)
        {
            var anchors = new HashSet<string>(doc.Blocks.Where(b => b.Kind == BlockKind.H3 && b.Anchor != null).Select(b => b.Anchor), StringComparer.OrdinalIgnoreCase);
            string best = null;
            Visit(f, f.Name, anchors, ref best);
            return best;
        }

        static void Visit(Control c, string window, HashSet<string> anchors, ref string best)
        {
            var tabs = c as TabControl;
            if (tabs != null)
            {
                if (!tabs.Visible || tabs.SelectedTab == null) return;
                string a = window + "/" + tabs.SelectedTab.Name;
                if (anchors.Contains(a)) best = a;   // deeper tabs are visited later and win
                Visit(tabs.SelectedTab, window, anchors, ref best);
                return;
            }
            foreach (Control child in c.Controls) if (child.Visible) Visit(child, window, anchors, ref best);
        }

        // F1: help of the window under the keyboard focus; Shift+F1: achievements.
        sealed class Keys : IMessageFilter
        {
            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg != 0x0100 || m.WParam.ToInt32() != 0x70) return false;   // WM_KEYDOWN, VK_F1
                try
                {
                    Control c = Control.FromChildHandle(m.HWnd);
                    Form f = c != null ? c.FindForm() : Form.ActiveForm;
                    if ((Control.ModifierKeys & System.Windows.Forms.Keys.Shift) != 0) { Achievements.ShowWindow(); return true; }
                    if (f == null || IsOwn(f)) return false;
                    ShowFor(f);
                    return true;
                }
                catch (Exception ex) { Skin.Log("help key: " + ex.Message); return false; }
            }
        }

        // ---------- going to a window or control ----------

        static readonly Dictionary<string, string> ToolbarButton = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Economics", "cmdToolbarColony" }, { "ClassDesign", "cmdToolbarClass" }, { "CreateProject", "cmdToolbarProject" },
            { "FleetWindow", "cmdToolbarFleet" }, { "MissileDesign", "cmdToolbarMissileDesign" }, { "TurretDesign", "cmdToolbarTurret" },
            { "GroundUnitDesign", "cmdToolbarGroundForces" }, { "CommandersWindow", "cmdToolbarCommanders" }, { "frmMedals", "cmdToolbarMedals" },
            { "RaceWindow", "cmdToolbarRace" }, { "SystemView", "cmdToolbarSystem" }, { "GalacticMap", "cmdToolbarGalactic" },
            { "RaceComparison", "cmdToolbarComparison" }, { "Diplomacy", "cmdToolbarIntelligence" }, { "TechnologyView", "cmdToolbarTechnology" },
            { "Minerals", "cmdToolbarSurvey" }, { "frmSectors", "cmdToolbarSector" }, { "Events", "cmdToolbarEvents" }, { "GameDetails", "cmdToolbarGame" }
        };

        public static Form OpenForm(string name)
        {
            return Application.OpenForms.Cast<Form>().FirstOrDefault(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase) && !f.IsDisposed);
        }

        /// <summary>
        /// Brings a game window up, opening it with its toolbar button when it is closed (as the
        /// player would). Returns null when the window cannot be opened from the toolbar.
        /// </summary>
        public static Form Reveal(string window)
        {
            Form f = OpenForm(window);
            if (f == null)
            {
                string button;
                Form main = OpenForm("TacticalMap");
                if (main == null || !ToolbarButton.TryGetValue(window, out button)) return null;
                Button b = Find(main, button) as Button;
                if (b == null || !b.Enabled) return null;
                b.PerformClick();
                f = OpenForm(window);
                if (f == null) return null;
            }
            if (f.WindowState == FormWindowState.Minimized) f.WindowState = FormWindowState.Normal;
            f.Activate();
            return f;
        }

        public static Control Find(Control root, string name)
        {
            Control hidden = null;
            foreach (Control c in root.Controls)
            {
                if (string.Equals(c.Name, name, StringComparison.Ordinal))
                {
                    if (Skin.OwnVisible(c)) return c;
                    if (hidden == null) hidden = c;
                }
                Control d = Find(c, name);
                if (d != null && Skin.OwnVisible(d)) return d;
                if (d != null && hidden == null) hidden = d;
            }
            return hidden;
        }

        /// <summary>Opens the window of the target, switches to the tab the control is on and flashes it. Returns a message for the player or null.</summary>
        public static string GoTo(string target)
        {
            int slash = target.IndexOf('/');
            string window = slash < 0 ? target : target.Substring(0, slash);
            Form f = Reveal(window);
            if (f == null) return Content.T("Open the {0} window first: it is not opened from the toolbar.", Content.Caption(window));
            if (slash < 0) { Flash.Show(f, null); return null; }
            Control c = Find(f, target.Substring(slash + 1));
            if (c == null) return Content.T("This control is not in the window right now.");
            // select every tab on the way to the control (and the tab itself, for tab links)
            for (Control p = c; p != null && p != f; p = p.Parent)
            {
                var page = p as TabPage;
                var tabs = page != null ? page.Parent as TabControl : null;
                if (tabs != null && tabs.SelectedTab != page) tabs.SelectedTab = page;
            }
            if (!c.Visible) { Flash.Show(f, c.Parent); return Content.T("This control appears only when something is selected or the right option is set."); }
            Flash.Show(f, c);
            return null;
        }
    }

    // ---------- the "?" on the caption ----------

    sealed class CaptionButton : Form
    {
        readonly Form _owner;
        bool _hot, _logged;

        [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out RECT value, int size);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hwnd, out RECT r);
        [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr hwnd, uint cmd);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
        [StructLayout(LayoutKind.Sequential)] struct RECT { public int L, T, R, B; }
        const int DWMWA_CAPTION_BUTTON_BOUNDS = 5;

        public CaptionButton(Form owner)
        {
            _owner = owner;
            Name = Help.OwnPrefix + "HelpButton";
            Text = "";
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Palette.Panel;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            Owner = owner;
            owner.LocationChanged += delegate { Place(); };
            owner.SizeChanged += delegate { Place(); };
            owner.VisibleChanged += delegate { Place(); };
            owner.TextChanged += delegate { Invalidate(); };
            owner.HandleCreated += delegate { Place(); };
            if (owner.IsHandleCreated) owner.BeginInvoke((MethodInvoker)Place);
            MouseEnter += delegate { _hot = true; Invalidate(); };
            MouseLeave += delegate { _hot = false; Invalidate(); };
            MouseClick += delegate(object s, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left) Help.ShowFor(_owner);
                else if (e.Button == MouseButtons.Right) Achievements.ShowWindow();
            };
            var tip = new ToolTip();
            tip.SetToolTip(this, Skin.AchievementsOn ? Content.T("Help for this window (F1). Right-click: achievements (Shift+F1).") : Content.T("Help for this window (F1)."));
            FormClosed += delegate { tip.Dispose(); };
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams p = base.CreateParams;
                p.ExStyle |= 0x08000000 | 0x00000080;   // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW
                return p;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0021) { m.Result = (IntPtr)3; return; }   // WM_MOUSEACTIVATE -> MA_NOACTIVATE
            base.WndProc(ref m);
        }

        void Place()
        {
            if (IsDisposed || _owner.IsDisposed) return;
            if (!_owner.Visible || _owner.WindowState == FormWindowState.Minimized || !_owner.IsHandleCreated) { if (Visible) Hide(); return; }
            RECT win, buttons;
            GetWindowRect(_owner.Handle, out win);
            int caption = SystemInformation.CaptionHeight;
            int size = Math.Max(16, caption - 6);
            int right;
            if (DwmGetWindowAttribute(_owner.Handle, DWMWA_CAPTION_BUTTON_BOUNDS, out buttons, 16) == 0 && buttons.R > buttons.L)
            {
                // window-relative; in this DPI-unaware process DWM may answer in physical pixels
                int ww = win.R - win.L;
                float scale = buttons.R > ww + 2 ? (float)buttons.R / ww : 1f;
                right = win.L + (int)(buttons.L / scale) - 6;
            }
            else
            {
                int n = 1 + (_owner.MinimizeBox || _owner.MaximizeBox ? 2 : 0) + (_owner.HelpButton ? 1 : 0);
                right = win.R - n * 46 - 6;
            }
            int top = _owner.WindowState == FormWindowState.Maximized ? Math.Max(win.T, Screen.FromHandle(_owner.Handle).WorkingArea.Top) + 3 : win.T + (caption - size) / 2 + 4;
            Bounds = new Rectangle(right - size, top, size, size);
            if (!_logged) { _logged = true; Skin.Log("help button " + _owner.Name + " at " + Bounds + ", window " + win.L + "," + win.T + "-" + win.R + "," + win.B + ", caption " + caption); }
            if (!Visible) Show(_owner);
            Restack();
        }

        public void Restack()
        {
            if (IsDisposed || !Visible || _owner.IsDisposed || !_owner.IsHandleCreated) return;
            IntPtr above = GetWindow(_owner.Handle, 3);   // GW_HWNDPREV: the window just above the owner
            if (above == Handle) return;
            const uint flags = 0x0001 | 0x0002 | 0x0010;     // SWP_NOSIZE | SWP_NOMOVE | SWP_NOACTIVATE
            if (above == IntPtr.Zero) SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, flags);   // owner is topmost in z-order
            else SetWindowPos(Handle, above, 0, 0, 0, 0, flags);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = ClientRectangle;
            using (var b = new SolidBrush(_hot ? Palette.Accent : Palette.Panel)) g.FillRectangle(b, r);
            using (var p = new Pen(_hot ? Palette.Accent : Palette.Border)) g.DrawRectangle(p, 0, 0, r.Width - 1, r.Height - 1);
            using (var f = new Font("Segoe UI", 9f, FontStyle.Bold))
                TextRenderer.DrawText(g, "?", f, r, Palette.Text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    // ---------- flashing a control ----------

    sealed class Flash : Form
    {
        int _ticks;
        readonly Timer _timer = new Timer { Interval = 250 };

        public static void Show(Form owner, Control target)
        {
            Rectangle r = target != null && target != owner
                ? target.RectangleToScreen(target.ClientRectangle)
                : owner.RectangleToScreen(owner.ClientRectangle);
            if (target is TabPage)
            {
                // the tab caption: the strip above the page
                var tabs = (TabControl)target.Parent;
                Rectangle tr = tabs.GetTabRect(tabs.TabPages.IndexOf((TabPage)target));
                r = tabs.RectangleToScreen(tr);
            }
            r.Inflate(5, 5);
            var f = new Flash { Bounds = r };
            f.Show(owner);
        }

        Flash()
        {
            Name = Help.OwnPrefix + "Flash";
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.Magenta;
            TransparencyKey = Color.Magenta;
            _timer.Tick += delegate
            {
                _ticks++;
                Invalidate();
                if (_ticks >= 12) { _timer.Stop(); Close(); }
            };
            _timer.Start();
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams p = base.CreateParams;
                p.ExStyle |= 0x08000000 | 0x00000080 | 0x00000020;   // NOACTIVATE | TOOLWINDOW | TRANSPARENT (clicks go through)
                return p;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color c = _ticks % 2 == 0 ? Palette.Flash : Palette.Accent;
            using (var p = new Pen(c, 4)) e.Graphics.DrawRectangle(p, 2, 2, Width - 5, Height - 5);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }

    // ---------- rich text view ----------

    /// <summary>Draws parsed Markdown blocks: wrapping, bold, links, glossary terms, scrolling.</summary>
    sealed class DocView : ScrollableControl
    {
        sealed class Piece { public Rectangle Box; public string Text; public Font Font; public Color Color; public Run Run; public bool Underline, Dotted; public int LineWidth; }

        List<Block> _blocks = new List<Block>();
        readonly List<Piece> _pieces = new List<Piece>();
        readonly List<int> _blockTop = new List<int>();
        int _layoutWidth = -1;
        Piece _hot;
        readonly ToolTip _tip = new ToolTip { AutoPopDelay = 30000, InitialDelay = 300, ReshowDelay = 100 };

        public readonly Font Body = new Font("Segoe UI", 9.75f);
        readonly Font _bold = new Font("Segoe UI", 9.75f, FontStyle.Bold);
        readonly Font _title = new Font("Segoe UI", 15f, FontStyle.Bold);
        readonly Font _h2 = new Font("Segoe UI", 12.5f, FontStyle.Bold);
        readonly Font _h3 = new Font("Segoe UI", 10.75f, FontStyle.Bold);
        readonly Font _code = new Font("Consolas", 9.5f);
        static Color LinkColor { get { return Palette.Link; } }
        static Color TermColor { get { return Palette.Term; } }

        public event Action<Run> LinkClicked;

        public DocView()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Palette.Bg;
            ForeColor = Palette.Text;
            AutoScroll = true;
            Padding = new Padding(16, 10, 16, 16);
            Skin.DarkScrollBars(this);
        }

        public void SetBlocks(List<Block> blocks)
        {
            _blocks = blocks ?? new List<Block>();
            _layoutWidth = -1;
            AutoScrollPosition = Point.Empty;
            Relayout();
            Invalidate();
        }

        public void ScrollToBlock(int index)
        {
            _pendingBlock = index;
            Relayout();
            ApplyPendingScroll();   // or later, once the view has a size
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible) BeginInvoke((MethodInvoker)ApplyPendingScroll);
        }

        public int TopBlock()
        {
            int y = -AutoScrollPosition.Y;
            int best = 0;
            for (int i = 0; i < _blockTop.Count; i++) if (_blockTop[i] <= y + 8) best = i;
            return best;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Relayout();
            Invalidate();
        }

        // Scrolling: the control moves the drawn picture itself and asks to paint only the strip
        // that became visible; painting everything again (unbuffered) made the text blink.

        /// <summary>Repaints only the pieces of one link or term (hover changes).</summary>
        void InvalidateRun(Run r)
        {
            if (r == null) return;
            int dy = AutoScrollPosition.Y;
            foreach (Piece p in _pieces)
                if (p.Run == r) { Rectangle box = p.Box; box.Offset(0, dy); box.Inflate(1, 2); Invalidate(box); }
        }

        void Relayout()
        {
            int width = ClientSize.Width;
            if (width <= 0 || width == _layoutWidth) return;
            _layoutWidth = width;
            _pieces.Clear();
            _blockTop.Clear();
            // Measure with this window's own device context: in GDI-scaled mode it is the one the
            // text is drawn on (a screen-compatible measure comes out wider: gaps between words).
            using (Graphics mg = IsHandleCreated ? CreateGraphics() : null)
                LayoutDoc(mg, width);
            ApplyPendingScroll();
        }

        int _pendingBlock = -1;

        void ApplyPendingScroll()
        {
            if (_pendingBlock < 0 || _pendingBlock >= _blockTop.Count || !IsHandleCreated || ClientSize.Height <= 0) return;
            int b = _pendingBlock;
            _pendingBlock = -1;
            AutoScrollPosition = new Point(0, Math.Max(0, _blockTop[b] - 6));
            Invalidate();
        }

        Size Measure(Graphics g, string s, Font f)
        {
            const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            return g != null ? TextRenderer.MeasureText(g, s, f, Size.Empty, flags) : TextRenderer.MeasureText(s, f, Size.Empty, flags);
        }

        void LayoutDoc(Graphics mg, int width)
        {
            int left = Padding.Left, right = width - Padding.Right;
            int y = Padding.Top;
            BlockKind prev = BlockKind.Para;
            for (int bi = 0; bi < _blocks.Count; bi++)
            {
                Block b = _blocks[bi];
                Font font = b.Kind == BlockKind.Title ? _title : b.Kind == BlockKind.H2 ? _h2 : b.Kind == BlockKind.H3 ? _h3 : Body;
                bool heading = b.Kind == BlockKind.Title || b.Kind == BlockKind.H2 || b.Kind == BlockKind.H3;
                if (bi > 0) y += heading ? (b.Kind == BlockKind.H2 ? 16 : 12) : (prev == BlockKind.Bullet && b.Kind == BlockKind.Bullet) || (prev == BlockKind.Number && b.Kind == BlockKind.Number) ? 3 : 7;
                _blockTop.Add(y);
                int x0 = left;
                int lineH = Measure(mg, "Ag", font).Height + 3;
                if (b.Kind == BlockKind.Bullet || b.Kind == BlockKind.Number)
                {
                    string marker = b.Kind == BlockKind.Bullet ? "•" : b.Number + ".";
                    _pieces.Add(new Piece { Box = new Rectangle(left + 4, y, 22, lineH), Text = marker, Font = font, Color = Palette.Muted });
                    x0 = left + 26;
                }
                int x = x0;
                foreach (Run r in b.Runs)
                {
                    Font f = r.Kind == RunKind.Code ? _code : (r.Bold || heading) ? (heading ? font : _bold) : font;
                    Color col = r.Kind == RunKind.Link || r.Kind == RunKind.Url ? LinkColor : r.Kind == RunKind.Term ? TermColor
                              : r.Kind == RunKind.Mark ? Palette.Muted : heading ? Color.White : Palette.Text;
                    foreach (Match m in Regex.Matches(r.Text, @"\S+\s*|\s+"))
                    {
                        string word = m.Value;
                        int w = Measure(mg, word, f).Width;
                        if (x + w > right && x > x0 && word.Trim().Length > 0) { x = x0; y += lineH; }
                        if (x == x0 && word.Trim().Length == 0) continue;
                        Piece last = _pieces.Count > 0 ? _pieces[_pieces.Count - 1] : null;
                        if (last != null && last.Run == r && last.Box.Y == y)
                        {
                            // same run, same line: one piece, drawn in one call (natural spacing)
                            last.Text += word;
                            last.Box.Width = Measure(mg, last.Text, f).Width;
                            x = last.Box.Right;
                        }
                        else
                        {
                            _pieces.Add(new Piece
                            {
                                Box = new Rectangle(x, y, w, lineH), Text = word, Font = f, Color = col, Run = r,
                                Underline = r.Kind == RunKind.Link || r.Kind == RunKind.Url, Dotted = r.Kind == RunKind.Term
                            });
                            x += w;
                        }
                        Piece cur = _pieces[_pieces.Count - 1];
                        if (cur.Underline || cur.Dotted) cur.LineWidth = Measure(mg, cur.Text.TrimEnd(), f).Width;
                    }
                }
                y += lineH;
                if (b.Kind == BlockKind.H2) y += 4;
                prev = b.Kind;
            }
            AutoScrollMinSize = new Size(0, y + Padding.Bottom);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try { PaintDoc(e); }
            catch (Exception ex) { Skin.Log("help paint: " + ex.Message); }
        }

        void PaintDoc(PaintEventArgs e)
        {
            Relayout();
            Graphics g = e.Graphics;
            using (var bg = new SolidBrush(BackColor)) g.FillRectangle(bg, e.ClipRectangle);
            int dy = AutoScrollPosition.Y;
            Rectangle clip = e.ClipRectangle;
            for (int bi = 0; bi < _blocks.Count; bi++)
                if (_blocks[bi].Kind == BlockKind.H2)
                {
                    int ly = _blockTop[bi] + dy + Measure(g, "Ag", _h2).Height + 6;
                    if (ly >= clip.Top - 1 && ly <= clip.Bottom + 1)
                        using (var p = new Pen(Palette.Border)) g.DrawLine(p, Padding.Left, ly, ClientSize.Width - Padding.Right, ly);
                }
            foreach (Piece p in _pieces)
            {
                Rectangle r = p.Box;
                r.Offset(0, dy);
                if (r.Bottom < clip.Top || r.Top > clip.Bottom) continue;
                bool hot = _hot != null && p.Run != null && p.Run == _hot.Run;
                Color c = hot ? Color.White : p.Color;
                TextRenderer.DrawText(g, p.Text, p.Font, r.Location, c, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                if (p.Underline || p.Dotted)
                {
                    int w = p.LineWidth;
                    int ly = r.Top + p.Font.Height;
                    using (var pen = new Pen(Color.FromArgb(hot ? 255 : 140, c)))
                    {
                        if (p.Dotted) pen.DashStyle = DashStyle.Dot;
                        g.DrawLine(pen, r.Left, ly, r.Left + w, ly);
                    }
                }
            }
        }

        Piece HitTest(Point pt)
        {
            pt.Offset(0, -AutoScrollPosition.Y);
            foreach (Piece p in _pieces)
                if (p.Run != null && p.Run.Kind != RunKind.Text && p.Run.Kind != RunKind.Code && p.Run.Kind != RunKind.Mark && p.Box.Contains(pt)) return p;
            return null;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Piece p = HitTest(e.Location);
            bool same = (p == null && _hot == null) || (p != null && _hot != null && p.Run == _hot.Run);
            if (same) return;
            Run old = _hot != null ? _hot.Run : null;
            _hot = p;
            Cursor = p != null ? Cursors.Hand : Cursors.Default;
            InvalidateRun(old);
            InvalidateRun(p != null ? p.Run : null);
            string tip = null;
            if (p != null && p.Run.Kind == RunKind.Term)
            {
                GlossaryEntry g = Content.Term(p.Run.Target);
                if (g != null) tip = g.Term + ": " + Content.T(g.Definition);
            }
            else if (p != null && p.Run.Kind == RunKind.Link)
                tip = p.Run.Target.IndexOf('/') > 0 ? Content.T("Show it in the game window") : Content.T("Open this window and its help");
            else if (p != null && p.Run.Kind == RunKind.Url) tip = p.Run.Target;
            _tip.SetToolTip(this, tip != null ? Wrap(tip, 70) : null);
        }

        static string Wrap(string s, int width)
        {
            var lines = new List<string>();
            string line = "";
            foreach (string w in s.Split(' '))
            {
                if (line.Length + w.Length + 1 > width && line.Length > 0) { lines.Add(line); line = w; }
                else line = line.Length == 0 ? w : line + " " + w;
            }
            if (line.Length > 0) lines.Add(line);
            return string.Join("\n", lines);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hot != null) { Run old = _hot.Run; _hot = null; InvalidateRun(old); }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            Focus();
            Piece p = HitTest(e.Location);
            if (p != null && e.Button == MouseButtons.Left && LinkClicked != null) LinkClicked(p.Run);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _tip.Dispose(); Body.Dispose(); _bold.Dispose(); _title.Dispose(); _h2.Dispose(); _h3.Dispose(); _code.Dispose(); }
            base.Dispose(disposing);
        }
    }

    // ---------- the help window ----------

    sealed class HelpWindow : Form
    {
        readonly ComboBox _pick = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Name = "cboHelpWindow" };
        readonly Button _back = new Button { Text = Content.T("Back"), Name = "cmdHelpBack" };
        readonly Button _open = new Button { Text = Content.T("Open window"), Name = "cmdHelpOpen" };
        readonly Button _ach = new Button { Text = Content.T("Achievements"), Name = "cmdHelpAchievements" };
        readonly CheckBox _top = new CheckBox { Text = Content.T("On top"), Name = "chkHelpOnTop", Checked = true, AutoSize = true };
        readonly ListBox _toc = new ListBox { Name = "lstHelpSections", IntegralHeight = false };
        readonly DocView _doc = new DocView { Name = "docHelp" };
        readonly Label _status = new Label { Name = "lblHelpStatus", AutoSize = false, TextAlign = ContentAlignment.MiddleLeft };
        readonly Stack<KeyValuePair<string, int>> _history = new Stack<KeyValuePair<string, int>>();
        readonly List<int> _tocBlocks = new List<int>();
        string _window;
        bool _filling;

        public HelpWindow()
        {
            Name = Help.OwnPrefix + "Help";
            Text = Content.T("Aurora help");
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = true;
            TopMost = true;
            BackColor = Palette.Bg;
            ForeColor = Palette.Text;
            Font = new Font("Segoe UI", 9f);
            Size = new Size(820, 760);
            MinimumSize = new Size(520, 360);
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(Math.Max(wa.Left, wa.Right - Width - 20), wa.Top + 40);

            var bar = new Panel { Dock = DockStyle.Top, Height = 34, BackColor = Palette.Panel, Padding = new Padding(6, 5, 6, 5) };
            _back.SetBounds(6, 5, 64, 24);
            _pick.SetBounds(76, 6, 230, 24);
            _open.SetBounds(312, 5, 100, 24);
            _ach.SetBounds(418, 5, 110, 24);
            _top.Location = new Point(538, 8);
            _ach.Visible = Skin.AchievementsOn;
            bar.Controls.AddRange(new Control[] { _back, _pick, _open, _ach, _top });

            _toc.Dock = DockStyle.Left;
            _toc.Width = 200;
            _toc.BorderStyle = BorderStyle.None;
            _toc.BackColor = Palette.Panel;
            _toc.ForeColor = Palette.Text;
            // drawn here (not by the skin, which would translate some headings and not others)
            _toc.DrawMode = DrawMode.OwnerDrawFixed;
            _toc.ItemHeight = 20;
            _toc.DrawItem += delegate(object s, DrawItemEventArgs e)
            {
                bool sel = (e.State & DrawItemState.Selected) != 0;
                using (var b = new SolidBrush(sel ? Palette.RowSel : _toc.BackColor)) e.Graphics.FillRectangle(b, e.Bounds);
                if (e.Index < 0 || e.Index >= _toc.Items.Count) return;
                TextRenderer.DrawText(e.Graphics, _toc.Items[e.Index].ToString(), _toc.Font, Rectangle.Inflate(e.Bounds, -6, 0), Palette.Text,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            };
            var split = new Splitter { Dock = DockStyle.Left, Width = 3, BackColor = Palette.Border };
            _doc.Dock = DockStyle.Fill;
            _status.Dock = DockStyle.Bottom;
            _status.Height = 22;
            _status.BackColor = Palette.Panel;
            _status.ForeColor = Palette.Muted;
            _status.Padding = new Padding(6, 0, 6, 0);
            Controls.Add(_doc);
            Controls.Add(split);
            Controls.Add(_toc);
            Controls.Add(_status);
            Controls.Add(bar);

            if (Content.HasHelp(Content.Guide)) _pick.Items.Add(new WindowItem(Content.Guide));
            foreach (string w in Content.HelpWindows()) _pick.Items.Add(new WindowItem(w));
            _pick.SelectedIndexChanged += delegate { if (!_filling && _pick.SelectedItem != null) Open(((WindowItem)_pick.SelectedItem).Window, null, true); };
            _back.Click += delegate { GoBack(); };
            _open.Click += delegate { if (_window != null) Say(Help.GoTo(_window)); };
            _ach.Click += delegate { Achievements.ShowWindow(); };
            _top.CheckedChanged += delegate { TopMost = _top.Checked; };
            _toc.SelectedIndexChanged += delegate { if (!_filling && _toc.SelectedIndex >= 0) _doc.ScrollToBlock(_tocBlocks[_toc.SelectedIndex]); };
            _doc.LinkClicked += OnLink;
            KeyPreview = true;
            KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == System.Windows.Forms.Keys.Escape) Hide();
                else if (e.KeyCode == System.Windows.Forms.Keys.Back || (e.Alt && e.KeyCode == System.Windows.Forms.Keys.Left)) GoBack();
            };
            FormClosing += delegate(object s, FormClosingEventArgs e)
            {
                if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); }
            };
        }

        sealed class WindowItem
        {
            public readonly string Window;
            public WindowItem(string w) { Window = w; }
            public override string ToString() { return Content.Caption(Window); }
        }

        void Say(string msg) { _status.Text = msg ?? ""; }

        public void Open(string window, string anchor, bool remember)
        {
            if (remember && _window != null) _history.Push(new KeyValuePair<string, int>(_window, _doc.TopBlock()));
            _window = window;
            HelpDoc doc = Content.Help(window);
            var blocks = new List<Block>();
            if (doc == null)
            {
                blocks.Add(new Block { Kind = BlockKind.Title, Runs = { new Run { Kind = RunKind.Text, Text = Content.Caption(window) } } });
                blocks.Add(new Block { Kind = BlockKind.Para, Runs = Content.Inline(Content.T("There is no help for this window yet. Choose a window in the list above.")) });
                foreach (string w in Content.HelpWindows())
                    blocks.Add(new Block { Kind = BlockKind.Bullet, Runs = Content.Inline("[[" + w + "]]") });
            }
            else
            {
                // the newcomer path has its own "# title"; window help gets the window's caption
                if (doc.Blocks.Count == 0 || doc.Blocks[0].Kind != BlockKind.Title)
                    blocks.Add(new Block { Kind = BlockKind.Title, Runs = { new Run { Kind = RunKind.Text, Text = Content.Caption(window) } } });
                if (!string.IsNullOrEmpty(doc.OpenedFrom))
                    blocks.Add(new Block { Kind = BlockKind.Para, Runs = { new Run { Kind = RunKind.Mark, Text = Content.T("Opened from: {0}", doc.OpenedFrom) } } });
                blocks.AddRange(doc.Blocks);
                if (doc.Related.Count > 0)
                {
                    blocks.Add(new Block { Kind = BlockKind.H2, Runs = { new Run { Kind = RunKind.Text, Text = Content.T("Related windows") } }, Anchor = "Related windows" });
                    blocks.Add(new Block { Kind = BlockKind.Para, Runs = Content.Inline(string.Join(" · ", doc.Related.Select(r => "[[" + r + "]]"))) });
                }
            }
            Text = Content.T("Aurora help: {0}", Content.Caption(window));
            _doc.SetBlocks(blocks);

            _filling = true;
            _toc.Items.Clear();
            _tocBlocks.Clear();
            int scrollTo = 0;
            for (int i = 0; i < blocks.Count; i++)
            {
                Block b = blocks[i];
                if (b.Kind != BlockKind.H2 && b.Kind != BlockKind.H3) continue;
                _toc.Items.Add((b.Kind == BlockKind.H3 ? "    " : "") + b.PlainText);
                _tocBlocks.Add(i);
                if (anchor != null && string.Equals(b.Anchor, anchor, StringComparison.OrdinalIgnoreCase)) { scrollTo = i; _toc.SelectedIndex = _toc.Items.Count - 1; }
            }
            _pick.SelectedIndex = -1;
            for (int i = 0; i < _pick.Items.Count; i++)
                if (string.Equals(((WindowItem)_pick.Items[i]).Window, window, StringComparison.OrdinalIgnoreCase)) _pick.SelectedIndex = i;
            _filling = false;
            if (scrollTo > 0) _doc.ScrollToBlock(scrollTo);
            _back.Enabled = _history.Count > 0;
            _open.Enabled = window != Content.Guide;
            Say(doc == null ? "" : Content.T("Click a blue name to see it in the game. Hover a yellow word for its meaning. Esc hides this window."));
        }

        void GoBack()
        {
            if (_history.Count == 0) return;
            KeyValuePair<string, int> h = _history.Pop();
            Open(h.Key, null, false);
            _doc.ScrollToBlock(h.Value);
        }

        void OnLink(Run r)
        {
            try
            {
                if (r.Kind == RunKind.Url) { Process.Start(new ProcessStartInfo(r.Target) { UseShellExecute = true }); return; }
                if (r.Kind == RunKind.Term)
                {
                    GlossaryEntry g = Content.Term(r.Target);
                    if (g != null && g.See.Count > 0) Say(Help.GoTo(g.See[0]));
                    return;
                }
                if (r.Kind != RunKind.Link) return;
                int slash = r.Target.IndexOf('/');
                string window = slash < 0 ? r.Target : r.Target.Substring(0, slash);
                if (slash < 0) { Open(window, null, true); Say(Help.GoTo(window)); return; }
                string msg = Help.GoTo(r.Target);
                // a control of another window: show that window's help too, at the tab the control is on
                // (GoTo has just selected it); Back returns here
                if (!string.Equals(window, _window, StringComparison.OrdinalIgnoreCase) && Content.HasHelp(window))
                    Open(window, Help.AnchorFor(window, r.Target), true);
                Say(msg);
            }
            catch (Exception ex) { Skin.Log("help link " + r.Target + ": " + ex.Message); Say(Content.T("Could not show it: {0}", ex.Message)); }
        }
    }
}
