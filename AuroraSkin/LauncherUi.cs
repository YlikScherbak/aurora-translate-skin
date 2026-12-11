// The launcher window: a banner, two pickers (language, theme), three toggles, Play / Quit and
// links. Colours follow the Aurora forum (aurora4x.com). Everything is painted here, so it looks
// the same on every Windows version. Layout values are 96-dpi units, scaled once at the end.
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace AuroraSkin
{
    static class Brand
    {
        public static readonly Color Bg = Color.FromArgb(0x0E, 0x2A, 0x35);       // forum background
        public static readonly Color Panel = Color.FromArgb(0x16, 0x37, 0x44);    // fields
        public static readonly Color PanelHot = Color.FromArgb(0x2A, 0x44, 0x4D); // forum sidebar
        public static readonly Color Line = Color.FromArgb(0x2E, 0x50, 0x5C);
        public static readonly Color Accent = Color.FromArgb(0x47, 0x95, 0xD0);   // forum buttons
        public static readonly Color AccentHot = Color.FromArgb(0x5C, 0xA8, 0xE0);
        public static readonly Color Text = Color.FromArgb(0xE9, 0xEE, 0xEF);
        public static readonly Color Muted = Color.FromArgb(0x93, 0xA9, 0xB0);
        public static readonly Color Orange = Color.FromArgb(0xED, 0x81, 0x36);   // forum highlights

        public static GraphicsPath Round(RectangleF r, float radius)
        {
            var p = new GraphicsPath();
            float d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    /// <summary>The top picture: AuroraSkin\banner.png if present, else painted (space, planet, title).</summary>
    sealed class Banner : Control
    {
        Image _image;

        public Banner()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            string file = Path.Combine(Localization.BaseDir, "AuroraSkin", "banner.png");
            try { if (File.Exists(file)) _image = Image.FromFile(file); } catch { _image = null; }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            var r = ClientRectangle;
            using (var bg = new LinearGradientBrush(r, Color.FromArgb(3, 6, 12), Brand.Bg, 90f)) g.FillRectangle(bg, r);
            if (_image != null)
            {
                g.Clear(Color.Black);   // the picture has a black background: no visible edges
                // fit the picture in the banner, keeping its proportions
                float k = Math.Min((float)r.Width / _image.Width, (float)r.Height / _image.Height);
                float w = _image.Width * k, h = _image.Height * k;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(_image, (r.Width - w) / 2, (r.Height - h) / 2, w, h);
            }
            else PaintSpace(g, r);
            using (var line = new Pen(Brand.Accent, Math.Max(1f, r.Height / 90f))) g.DrawLine(line, 0, r.Bottom - 1, r.Right, r.Bottom - 1);
        }

        void PaintSpace(Graphics g, Rectangle r)
        {
            float s = r.Height / 150f;   // the drawing is designed for a 150-unit high banner
            var rnd = new Random(42);
            for (int i = 0; i < 90; i++)
            {
                float x = (float)rnd.NextDouble() * r.Width, y = (float)rnd.NextDouble() * r.Height, size = (float)(rnd.NextDouble() * 1.6 + 0.5) * s;
                using (var b = new SolidBrush(Color.FromArgb(90 + rnd.Next(150), 220, 230, 255))) g.FillEllipse(b, x, y, size, size);
            }
            // planet with an atmosphere glow, upper right
            var planet = new RectangleF(r.Width * 0.70f, 18 * s, 62 * s, 62 * s);
            using (var glow = new GraphicsPath())
            {
                glow.AddEllipse(RectangleF.Inflate(planet, 14 * s, 14 * s));
                using (var pb = new PathGradientBrush(glow) { CenterColor = Color.FromArgb(120, 120, 190, 255), SurroundColors = new[] { Color.FromArgb(0, 0, 0, 0) } })
                    g.FillPath(pb, glow);
            }
            using (var pb = new LinearGradientBrush(planet, Color.FromArgb(190, 225, 255), Color.FromArgb(20, 50, 90), 45f)) g.FillEllipse(pb, planet);
            // orbit arc sweeping under the title
            // orbit ring around the title, open at the planet
            var ring = new RectangleF(r.Width * 0.06f, 34 * s, r.Width * 0.84f, 76 * s);
            using (var arc = new Pen(Color.FromArgb(150, 90, 170, 255), 4 * s) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(arc, ring, -20, 300);
            using (var arc = new Pen(Color.FromArgb(230, 235, 245, 255), 1.4f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawArc(arc, RectangleF.Inflate(ring, -6 * s, -4 * s), -10, 285);
            // title
            using (var f = new Font("Segoe UI", 44 * s, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                SizeF a = g.MeasureString("AURORA", f);
                SizeF b = g.MeasureString("4X", f);
                float x = (r.Width - a.Width - b.Width + 10 * s) / 2, y = 52 * s;
                using (var silver = new LinearGradientBrush(new RectangleF(x, y, a.Width, a.Height), Color.FromArgb(250, 252, 255), Color.FromArgb(150, 160, 175), 90f))
                    g.DrawString("AURORA", f, silver, x, y);
                using (var blue = new LinearGradientBrush(new RectangleF(x, y, b.Width, b.Height), Color.FromArgb(110, 190, 255), Color.FromArgb(20, 90, 200), 90f))
                    g.DrawString("4X", f, blue, x + a.Width - 10 * s, y);
            }
            using (var f = new Font("Segoe UI", 12 * s, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var b = new SolidBrush(Brand.Muted))
            {
                string sub = "T R A N S L A T E   S K I N";
                SizeF z = g.MeasureString(sub, f);
                g.DrawString(sub, f, b, (r.Width - z.Width) / 2, 120 * s);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _image != null) _image.Dispose();
            base.Dispose(disposing);
        }
    }

    /// <summary>A flat drop-down: shows the chosen item, opens a styled menu.</summary>
    sealed class Picker : Control
    {
        readonly List<object> _items = new List<object>();
        int _index = -1;
        bool _hot;
        public event EventHandler Changed;

        public Picker()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        public void SetItems(IEnumerable<object> items, int index) { _items.Clear(); _items.AddRange(items); _index = index; Invalidate(); }
        public object Selected { get { return _index >= 0 && _index < _items.Count ? _items[_index] : null; } }
        public int SelectedIndex
        {
            get { return _index; }
            set { if (value == _index) return; _index = value; Invalidate(); if (Changed != null) Changed(this, EventArgs.Empty); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hot = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hot = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && _index < _items.Count - 1) SelectedIndex = _index + 1;
            else if (e.KeyCode == Keys.Up && _index > 0) SelectedIndex = _index - 1;
            else if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter && e.Alt) Open();
            base.OnKeyDown(e);
        }
        protected override void OnMouseClick(MouseEventArgs e) { Focus(); Open(); base.OnMouseClick(e); }

        void Open()
        {
            if (!Enabled || _items.Count == 0) return;
            var menu = new ContextMenuStrip { Renderer = new MenuRenderer(), ShowImageMargin = false, Font = Font, BackColor = Brand.Panel, ForeColor = Brand.Text };
            for (int i = 0; i < _items.Count; i++)
            {
                int k = i;
                var item = new ToolStripMenuItem(_items[i].ToString()) { ForeColor = Brand.Text, AutoSize = false, Width = Width - 2, Height = Height };
                if (i == _index) item.Font = new Font(Font, FontStyle.Bold);
                item.Click += delegate { SelectedIndex = k; };
                menu.Items.Add(item);
            }
            menu.Closed += delegate { BeginInvoke((MethodInvoker)menu.Dispose); };
            menu.Show(this, new Point(0, Height));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = Brand.Round(r, Height / 6f))
            {
                using (var b = new SolidBrush(_hot && Enabled ? Brand.PanelHot : Brand.Panel)) g.FillPath(b, path);
                using (var p = new Pen(Focused ? Brand.Accent : Brand.Line)) g.DrawPath(p, path);
            }
            object sel = Selected;
            TextRenderer.DrawText(g, sel != null ? sel.ToString() : "", Font, new Rectangle(Height / 3, 0, Width - Height - Height / 3, Height),
                Enabled ? Brand.Text : Brand.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            float cx = Width - Height / 2f, cy = Height / 2f, a = Height / 9f;
            using (var p = new Pen(Enabled ? Brand.Accent : Brand.Muted, Math.Max(1.5f, Height / 16f)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLines(p, new[] { new PointF(cx - a, cy - a / 2), new PointF(cx, cy + a / 2), new PointF(cx + a, cy - a / 2) });
        }

        sealed class MenuRenderer : ToolStripProfessionalRenderer
        {
            public MenuRenderer() : base(new Colors()) { RoundedEdges = false; }
            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e) { e.TextColor = Brand.Text; base.OnRenderItemText(e); }
        }

        sealed class Colors : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground { get { return Brand.Panel; } }
            public override Color MenuItemSelected { get { return Brand.PanelHot; } }
            public override Color MenuItemBorder { get { return Brand.Accent; } }
            public override Color MenuBorder { get { return Brand.Line; } }
            public override Color MenuItemSelectedGradientBegin { get { return Brand.PanelHot; } }
            public override Color MenuItemSelectedGradientEnd { get { return Brand.PanelHot; } }
            public override Color ImageMarginGradientBegin { get { return Brand.Panel; } }
            public override Color ImageMarginGradientMiddle { get { return Brand.Panel; } }
            public override Color ImageMarginGradientEnd { get { return Brand.Panel; } }
        }
    }

    /// <summary>A switch with a caption: click anywhere on it to toggle.</summary>
    sealed class Toggle : Control
    {
        bool _on, _hot;
        public bool Checked { get { return _on; } set { _on = value; Invalidate(); } }

        public Toggle()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        protected override void OnMouseEnter(EventArgs e) { _hot = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hot = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
        protected override void OnMouseClick(MouseEventArgs e) { if (Enabled) { Focus(); Checked = !Checked; } base.OnMouseClick(e); }
        protected override void OnKeyDown(KeyEventArgs e) { if (Enabled && e.KeyCode == Keys.Space) Checked = !Checked; base.OnKeyDown(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float h = Height * 0.62f, w = h * 1.8f, y = (Height - h) / 2;
            var track = new RectangleF(1, y, w, h);
            Color on = Enabled ? Brand.Accent : Color.FromArgb(0x3A, 0x5C, 0x6E);
            using (var path = Brand.Round(track, h / 2))
            {
                using (var b = new SolidBrush(_on ? on : (_hot && Enabled ? Brand.PanelHot : Brand.Panel))) g.FillPath(b, path);
                using (var p = new Pen(Focused ? Brand.AccentHot : (_on ? on : Brand.Line))) g.DrawPath(p, path);
            }
            float k = h - 6, kx = _on ? track.Right - k - 3 : track.X + 3;
            using (var b = new SolidBrush(Enabled ? Color.White : Brand.Muted)) g.FillEllipse(b, kx, y + 3, k, k);
            TextRenderer.DrawText(g, Text, Font, new Rectangle((int)(w + h * 0.6f), 0, Width - (int)(w + h * 0.6f), Height),
                Enabled ? Brand.Text : Brand.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>A rounded button; Primary = filled with the accent colour.</summary>
    sealed class FlatButton : Control
    {
        bool _hot, _down;
        public bool Primary;
        public event EventHandler Pressed;

        public FlatButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        protected override void OnMouseEnter(EventArgs e) { _hot = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hot = _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnMouseClick(MouseEventArgs e) { if (Enabled && Pressed != null) Pressed(this, EventArgs.Empty); base.OnMouseClick(e); }
        protected override void OnKeyDown(KeyEventArgs e) { if (Enabled && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) && Pressed != null) Pressed(this, EventArgs.Empty); base.OnKeyDown(e); }
        public void Press() { if (Enabled && Pressed != null) Pressed(this, EventArgs.Empty); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            Color fill = Primary ? (_down ? Brand.Accent : _hot ? Brand.AccentHot : Brand.Accent) : (_hot ? Brand.PanelHot : Brand.Bg);
            if (!Enabled) fill = Primary ? Color.FromArgb(0x2E, 0x55, 0x6E) : Brand.Bg;
            using (var path = Brand.Round(r, Height / 6f))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, path);
                using (var p = new Pen(Primary ? fill : (Focused ? Brand.Accent : Brand.Line))) g.DrawPath(p, path);
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, Enabled ? (Primary ? Color.White : Brand.Text) : Brand.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }

    sealed class LauncherWindow : Form
    {
        readonly Dictionary<string, string> _ini;
        readonly Banner _banner = new Banner();
        readonly Picker _lang = new Picker();
        readonly Picker _theme = new Picker();
        readonly Label _note = new Label { AutoSize = false, BackColor = Color.Transparent };
        readonly FlatButton _play = new FlatButton { Text = "PLAY", Primary = true };
        readonly FlatButton _quit = new FlatButton { Text = "Quit" };
        readonly FlatButton _settings = new FlatButton { Text = "\u2699" };
        readonly LinkLabel _github = new LinkLabel { Text = "GitHub", AutoSize = true };
        readonly LinkLabel _forum = new LinkLabel { Text = "Aurora forum", AutoSize = true };
        readonly LinkLabel _import = new LinkLabel { Text = "Import…", AutoSize = true };
        readonly LinkLabel _export = new LinkLabel { Text = "Export…", AutoSize = true };
        readonly Label _version = new Label { AutoSize = true };
        List<LanguageInfo> _langs;
        List<ThemeInfo> _themes;
        ThemeInfo Theme { get { return _theme.Selected as ThemeInfo; } }

        public LauncherWindow(Dictionary<string, string> ini)
        {
            _ini = ini;
            Text = "Aurora Translate Skin";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10f);
            BackColor = Brand.Bg;
            ForeColor = Brand.Text;
            ClientSize = new Size(560, 436);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            HandleCreated += delegate { Skin.DarkTitleBarOf(this); };

            _banner.SetBounds(0, 0, 560, 160);
            Label lang = Caption("LANGUAGE", 32, 180), theme = Caption("THEME", 32, 246);
            _lang.SetBounds(32, 202, 496, 34);
            _theme.SetBounds(32, 268, 496, 34);
            _note.SetBounds(32, 314, 496, 42);
            _play.SetBounds(368, 376, 160, 40);
            _play.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            _quit.SetBounds(268, 376, 90, 40);
            _settings.SetBounds(218, 376, 40, 40);
            _settings.Font = new Font("Segoe UI Symbol", 15f);
            _github.Location = new Point(32, 386);
            _forum.Location = new Point(100, 386);
            _version.Location = new Point(32, 406);
            _version.ForeColor = Brand.Muted;
            _version.Font = new Font("Segoe UI", 8f);
            foreach (LinkLabel l in new[] { _github, _forum, _import, _export })
            {
                l.LinkColor = l.ActiveLinkColor = Brand.Accent; l.VisitedLinkColor = Brand.Accent; l.LinkBehavior = LinkBehavior.HoverUnderline;
                l.DisabledLinkColor = Brand.Muted; l.BackColor = Color.Transparent;
                l.Font = new Font("Segoe UI", 9f);
            }
            // theme import / export, right-aligned on the THEME caption line
            _export.Location = new Point(528 - _export.PreferredWidth, 244);
            _import.Location = new Point(_export.Left - 12 - _import.PreferredWidth, 244);
            _import.LinkClicked += delegate { ImportTheme(); };
            _export.LinkClicked += delegate { ExportTheme(); };

            _github.LinkClicked += delegate { Open("https://github.com/YlikScherbak/aurora-translate-skin"); };
            _forum.LinkClicked += delegate { Open("https://aurora4x.com"); };
            Controls.AddRange(new Control[] { _banner, lang, theme, _import, _export, _lang, _theme, _note, _settings, _play, _quit, _github, _forum, _version });

            _langs = Languages.Discover();
            string cur = Settings.Get(ini, "Language", "en");
            int li = Math.Max(0, _langs.FindIndex(l => l.Code == cur));
            _lang.SetItems(_langs.Cast<object>(), li);
            FillThemes(Launcher.ThemeId(ini));

            _version.Text = VersionText();
            Skin.Log("launcher: languages " + string.Join(", ", _langs.Select(l => l.Code + " " + l.Percent + "%" + (l.Draft ? " draft" : ""))));

            _lang.Changed += delegate { UpdateState(); };
            _theme.Changed += delegate { UpdateState(); };
            _play.Pressed += delegate { Play(); };
            _quit.Pressed += delegate { DialogResult = DialogResult.Cancel; };
            _settings.Pressed += delegate { ShowSettings(); };
            var tip = new ToolTip(); tip.SetToolTip(_settings, "Settings");
            KeyPreview = true;
            KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel;
                else if (e.KeyCode == Keys.Enter && !(ActiveControl is Picker)) _play.Press();
            };
            UpdateState();
            using (Graphics g = CreateGraphics())
            {
                float f = g.DpiX / 96f;
                if (f > 1.01f) Scale(new SizeF(f, f));
            }
            // after scaling: the auto-sized links end exactly at the list's right edge
            _export.Left = _theme.Right - _export.Width;
            _import.Left = _export.Left - _export.Height - _import.Width;

            ActiveControl = _play;
        }

        /// <summary>Fills the theme list and selects a theme (null = the original game).</summary>
        void FillThemes(string selectId)
        {
            _themes = Themes.List();
            var themeItems = _themes.Cast<object>().ToList();
            themeItems.Add("Original game (no skin, no translation)");
            int ti = selectId == null ? themeItems.Count - 1 : Math.Max(0, _themes.FindIndex(t => t.Id == selectId));
            _theme.SetItems(themeItems, ti);
        }

        void ImportTheme()
        {
            using (var dlg = new OpenFileDialog { Title = "Import a theme (AuroraConfig.xml)", Filter = "Aurora config (*.xml)|*.xml|All files (*.*)|*.*" })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                Themes.ImportResult r;
                try { r = Themes.Import(dlg.FileName); }
                catch (Exception ex) { r = new Themes.ImportResult { Error = ex.Message }; }
                if (r.Error != null) { MessageBox.Show(this, "Cannot import the theme: " + r.Error, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                FillThemes(r.Id);
                UpdateState();
                _note.Text = r.Warning ?? "Imported \"" + r.Name + "\" as themes\\" + r.Id + ".ini. Press PLAY to see it.";
                _note.ForeColor = r.Warning != null ? Brand.Orange : Brand.Muted;
            }
        }

        void ExportTheme()
        {
            if (Theme == null) return;
            using (var dlg = new SaveFileDialog { Title = "Export the theme as AuroraConfig.xml", Filter = "Aurora config (*.xml)|*.xml", FileName = Theme.Name + ".AuroraConfig.xml", OverwritePrompt = true })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                string err;
                try { err = Themes.Export(Theme.Id, dlg.FileName); }
                catch (Exception ex) { err = ex.Message; }
                if (err != null) { MessageBox.Show(this, "Cannot export the theme: " + err, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                _note.ForeColor = Brand.Muted;
                _note.Text = "Saved " + Path.GetFileName(dlg.FileName) + ". It works in the game as AuroraConfig.xml; the launcher imports it with the skin colours.";
            }
        }

        Label Caption(string text, int x, int y)
        {
            return new Label { Text = text, AutoSize = true, Location = new Point(x - 2, y), ForeColor = Brand.Muted, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), BackColor = Color.Transparent };
        }

        static string VersionText()
        {
            try
            {
                // the version built into the exe (build.ps1), else the changelog next to it
                string v = Application.ProductVersion;
                if (!string.IsNullOrEmpty(v) && !v.StartsWith("0.0.0")) return "v" + v + " · unofficial tool";
                string log = Path.Combine(Localization.BaseDir, "CHANGELOG.md");
                if (File.Exists(log))
                {
                    Match m = Regex.Match(File.ReadAllText(log), @"^## (\S+)", RegexOptions.Multiline);
                    if (m.Success) return "v" + m.Groups[1].Value + " · unofficial tool";
                }
            }
            catch { }
            return "unofficial tool";
        }

        static void Open(string url)
        {
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch (Exception ex) { Skin.Log("launcher link: " + ex.Message); }
        }

        LanguageInfo Lang { get { return (LanguageInfo)_lang.Selected; } }

        void UpdateState()
        {
            bool skin = Theme != null;
            _lang.Enabled = _export.Enabled = skin;
            _note.ForeColor = Brand.Muted;
            if (!skin) _note.Text = "The original game: no theme, translation, help or achievements.";
            else if (Lang.Draft) { _note.Text = "This translation is a draft (machine translated). Corrections are welcome: see lang\\README.md."; _note.ForeColor = Brand.Orange; }
            else if (Lang.Code != "en" && !Lang.HasDatabase) _note.Text = "This language has no database texts yet: technologies and orders stay in English.";
            else _note.Text = Theme.Description;
        }

        void ShowSettings()
        {
            using (var w = new SettingsWindow(_ini, Theme != null, Lang.HasDatabase))
                if (w.ShowDialog(this) == DialogResult.OK)
                {
                    try { Settings.Save(_ini); }
                    catch (Exception ex) { MessageBox.Show(this, "Cannot save the settings: " + ex.Message, Text); }
                }
        }

        void Play()
        {
            _ini["Language"] = Lang.Code;
            _ini["Theme"] = Theme != null ? Theme.Id : "original";

            try { Settings.Save(_ini); }
            catch (Exception ex) { MessageBox.Show(this, "Cannot save the settings: " + ex.Message, Text); return; }

            // the database is changed before the game starts, in the background (about a second)
            foreach (Control c in Controls) c.Enabled = false;
            _banner.Enabled = true;
            Cursor = Cursors.WaitCursor;
            var t = new Thread(() =>
            {
                string err = Launcher.EnsureGameColours(_ini)
                          ?? Launcher.EnsureDatabase(_ini, msg => BeginInvoke((MethodInvoker)delegate { _note.ForeColor = Brand.Muted; _note.Text = msg; }));
                BeginInvoke((MethodInvoker)delegate
                {
                    Cursor = Cursors.Default;
                    if (err != null)
                    {
                        foreach (Control c in Controls) c.Enabled = true;
                        UpdateState();
                        if (MessageBox.Show(this, err + "\n\nStart the game anyway?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                    }
                    DialogResult = DialogResult.OK;
                });
            }) { IsBackground = true };
            t.Start();
        }
    }

    /// <summary>The launcher's settings (the gear button): everything except language and theme.</summary>
    sealed class SettingsWindow : Form
    {
        readonly Dictionary<string, string> _ini;
        readonly Toggle _help = new Toggle { Text = "\"?\" buttons and help (F1)" };
        readonly Toggle _ach = new Toggle { Text = "Achievements for newcomers (Shift+F1)" };
        readonly Toggle _db = new Toggle { Text = "Translate the game database (technologies, orders…)" };
        readonly Toggle _events = new Toggle { Text = "Event log colours by category" };
        readonly LinkLabel _eventsEdit = new LinkLabel { Text = "Edit…", AutoSize = true };
        readonly LinkLabel _eventsCsv = new LinkLabel { Text = "Game CSV…", AutoSize = true };
        readonly LinkLabel _eventsMuted = new LinkLabel { Text = "Muted CSV…", AutoSize = true };
        readonly Toggle _map = new Toggle { Text = "Events on the tactical map: translated, coloured by category" };
        readonly Toggle _desc = new Toggle { Text = "Translate class, component and ship descriptions" };
        readonly Label _tplStatus = new Label { AutoSize = false, BackColor = Color.Transparent, ForeColor = Brand.Text };
        readonly LinkLabel _tplInstall = new LinkLabel { Text = "Install", AutoSize = true };
        readonly LinkLabel _tplRemove = new LinkLabel { Text = "Remove", AutoSize = true };
        readonly LinkLabel _tplImport = new LinkLabel { Text = "Import…", AutoSize = true };
        readonly LinkLabel _tplExport = new LinkLabel { Text = "Export…", AutoSize = true };
        readonly Toggle _hide = new Toggle { Text = "Start the game directly (hold Shift when starting to see the launcher)" };
        readonly Label _note = new Label { AutoSize = false, BackColor = Color.Transparent, ForeColor = Brand.Muted };
        readonly FlatButton _done = new FlatButton { Text = "Done", Primary = true };
        readonly FlatButton _cancel = new FlatButton { Text = "Cancel" };

        public SettingsWindow(Dictionary<string, string> ini, bool skin, bool langHasDatabase)
        {
            _ini = ini;
            Text = "Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10f);
            BackColor = Brand.Bg;
            ForeColor = Brand.Text;
            ClientSize = new Size(560, 474);
            HandleCreated += delegate { Skin.DarkTitleBarOf(this); };

            Label game = Caption("IN THE GAME", 32, 20), launcher = Caption("LAUNCHER", 32, 330), ships = Caption("SHIP TEMPLATES", 32, 268);
            _help.SetBounds(32, 44, 496, 30);
            _ach.SetBounds(32, 76, 496, 30);
            _db.SetBounds(32, 108, 496, 30);
            _events.SetBounds(32, 140, 260, 30);
            _map.SetBounds(32, 172, 496, 30);
            _desc.SetBounds(32, 204, 496, 30);
            _hide.SetBounds(32, 354, 496, 30);
            _tplStatus.SetBounds(32, 292, 280, 22);
            _note.SetBounds(32, 236, 496, 22);
            _note.Font = new Font("Segoe UI", 8.5f);
            _done.SetBounds(408, 414, 120, 40);
            _cancel.SetBounds(298, 414, 100, 40);
            foreach (LinkLabel l in new[] { _eventsEdit, _eventsCsv, _eventsMuted, _tplInstall, _tplRemove, _tplImport, _tplExport })
            {
                l.LinkColor = l.ActiveLinkColor = l.VisitedLinkColor = Brand.Accent; l.LinkBehavior = LinkBehavior.HoverUnderline;
                l.DisabledLinkColor = Brand.Muted; l.BackColor = Color.Transparent; l.Font = new Font("Segoe UI", 9f);
                l.Top = l == _tplInstall || l == _tplRemove || l == _tplImport || l == _tplExport ? 294 : 146;
            }
            _tplInstall.LinkClicked += delegate { InstallStarter(); };
            _tplRemove.LinkClicked += delegate { RemoveStarter(); };
            _tplImport.LinkClicked += delegate { ImportTemplates(); };
            _tplExport.LinkClicked += delegate { ExportTemplates(); };
            _eventsEdit.LinkClicked += delegate { EditEventColours(); };
            _eventsCsv.LinkClicked += delegate { ExportEventCsv(false); };
            _eventsMuted.LinkClicked += delegate { ExportEventCsv(true); };
            Controls.AddRange(new Control[] { game, launcher, _help, _ach, _db, _events, _eventsEdit, _eventsCsv, _eventsMuted, _map, _desc, _note, ships, _tplStatus, _tplInstall, _tplRemove, _tplImport, _tplExport, _hide, _done, _cancel });

            _help.Checked = Settings.Get(ini, "Help", "1") != "0";
            _ach.Checked = Settings.Get(ini, "Achievements", "1") != "0";
            _db.Checked = Settings.Get(ini, "TranslateDatabase", "1") != "0";
            _events.Checked = Settings.Get(ini, "EventColours", "1") != "0";
            _desc.Checked = Settings.Get(ini, "TranslateDescriptions", "1") != "0";
            _map.Checked = Settings.Get(ini, "MapEvents", "1") != "0";
            _hide.Checked = Settings.Get(ini, "ShowLauncher", "1") == "0";
            // the in-game options mean nothing for the original game
            _help.Enabled = _ach.Enabled = _events.Enabled = _eventsEdit.Enabled = _desc.Enabled = _map.Enabled = skin;
            _db.Enabled = skin && langHasDatabase;
            if (!skin) _note.Text = "\"Original game\" is chosen: the in-game options are off.";
            else if (!langHasDatabase) _note.Text = "The chosen language has no database texts.";

            _done.Pressed += delegate { Apply(); DialogResult = DialogResult.OK; };
            _cancel.Pressed += delegate { DialogResult = DialogResult.Cancel; };
            KeyPreview = true;
            KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel;
                else if (e.KeyCode == Keys.Enter) _done.Press();
            };
            using (Graphics g = CreateGraphics())
            {
                float f = g.DpiX / 96f;
                if (f > 1.01f) Scale(new SizeF(f, f));
            }
            // after scaling: the links end at the toggles' right edge
            _eventsMuted.Left = _help.Right - _eventsMuted.Width;
            _eventsCsv.Left = _eventsMuted.Left - _eventsMuted.Height - _eventsCsv.Width;
            _eventsEdit.Left = _eventsCsv.Left - _eventsCsv.Height - _eventsEdit.Width;
            ShowTemplateStatus();
            ActiveControl = _done;
        }

        static Label Caption(string text, int x, int y)
        {
            return new Label { Text = text, AutoSize = true, Location = new Point(x - 2, y), ForeColor = Brand.Muted, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), BackColor = Color.Transparent };
        }

        void Apply()
        {
            _ini["Help"] = _help.Checked ? "1" : "0";
            _ini["Achievements"] = _ach.Checked ? "1" : "0";
            _ini["TranslateDatabase"] = _db.Checked ? "1" : "0";
            _ini["EventColours"] = _events.Checked ? "1" : "0";
            _ini["TranslateDescriptions"] = _desc.Checked ? "1" : "0";
            _ini["MapEvents"] = _map.Checked ? "1" : "0";
            _ini["ShowLauncher"] = _hide.Checked ? "0" : "1";
        }
        // ---------- ship templates (ShipTemplates.cs): act at once, not on Done ----------

        TemplatePack _starter;
        bool _showInstall = true, _showRemove;   // Visible reads false until the window is shown

        void ShowTemplateStatus()
        {
            try
            {
                if (_starter == null && File.Exists(ShipTemplates.StarterFile)) _starter = ShipTemplates.Read(ShipTemplates.StarterFile);
                if (_starter == null) { _tplStatus.Text = "Starter set: not found"; _showInstall = _showRemove = false; LayoutTemplateLinks(); return; }
                int all = _starter.ClassNames().Count, have = ShipTemplates.Installed(_starter);
                _tplStatus.Text = "Starter set (" + all + " classes): " + (have == 0 ? "not installed" : have == all ? "installed" : have + " of " + all + " installed");
                _tplInstall.Text = have == 0 ? "Install" : "Reinstall";
                _showInstall = true;
                _showRemove = have > 0;
            }
            catch (Exception ex) { _tplStatus.Text = "Ship templates: " + ex.Message; }
            LayoutTemplateLinks();
        }

        // the links end at the toggles' right edge, right to left; a hidden one leaves no gap
        void LayoutTemplateLinks()
        {
            _tplInstall.Visible = _showInstall;
            _tplRemove.Visible = _showRemove;
            int right = _help.Right;
            foreach (LinkLabel l in new[] { _tplExport, _tplImport, _tplRemove, _tplInstall })
            {
                if ((l == _tplInstall && !_showInstall) || (l == _tplRemove && !_showRemove)) continue;
                l.Left = right - l.Width;
                right = l.Left - l.Height;
            }
            _tplStatus.Width = Math.Max(40, right - _tplStatus.Left - 8);
        }

        void Note(string text, bool warn)
        {
            _note.ForeColor = warn ? Brand.Orange : Brand.Muted;
            _note.Text = text;
        }

        // The game keeps its own copy of the templates and writes it back when it saves.
        bool GameClosed()
        {
            foreach (Process p in Process.GetProcessesByName("Aurora"))
                try
                {
                    if (string.Equals(Path.GetDirectoryName(p.MainModule.FileName).TrimEnd('\\'), Localization.BaseDir.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
                    { Note("Close the game first: it would overwrite the templates when it saves.", true); return false; }
                }
                catch { }
            return true;
        }

        void InstallStarter()
        {
            if (_starter == null || !GameClosed()) return;
            try
            {
                ShipTemplates.Backup();
                var r = ShipTemplates.Import(_starter, true);
                Note("Installed: " + (r.Added + r.Replaced) + " class templates. In the game: Class Design > Class Templates > Create Class.", false);
            }
            catch (Exception ex) { MessageBox.Show(this, "The starter set does not fit this game:\n\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            ShowTemplateStatus();
        }

        void RemoveStarter()
        {
            if (_starter == null || !GameClosed()) return;
            try
            {
                ShipTemplates.Backup();
                Note("Removed: " + ShipTemplates.Remove(_starter) + " class templates of the starter set. Your own templates stay.", false);
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            ShowTemplateStatus();
        }

        void ImportTemplates()
        {
            if (!GameClosed()) return;
            using (var dlg = new OpenFileDialog { Title = "Import ship class templates", Filter = "Ship templates (*" + ShipTemplates.Extension + ")|*" + ShipTemplates.Extension + "|All files (*.*)|*.*" })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    TemplatePack pack = ShipTemplates.Read(dlg.FileName);
                    List<string> problems = ShipTemplates.Check(pack);
                    if (problems.Count > 0) { MessageBox.Show(this, "These templates do not fit this game:\n\n" + string.Join("\n", problems), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    ShipTemplates.Backup();
                    var r = ShipTemplates.Import(pack, false);
                    Note("Imported " + r.Added + " class templates" + (r.Skipped > 0 ? "; " + r.Skipped + " skipped, the name is already there: " + string.Join(", ", r.SkippedNames) : "") + ".", r.Skipped > 0);
                }
                catch (Exception ex) { MessageBox.Show(this, "Cannot import: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
            ShowTemplateStatus();
        }

        void ExportTemplates()
        {
            List<ShipTemplates.ClassInfo> all;
            try { all = ShipTemplates.List(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (all.Count == 0) { Note("No class templates yet. In the game: Class Design > Create Template.", true); return; }
            using (var pick = new TemplatePickWindow(all))
            {
                if (pick.ShowDialog(this) != DialogResult.OK || pick.Chosen.Count == 0) return;
                using (var dlg = new SaveFileDialog { Title = "Export ship class templates", Filter = "Ship templates (*" + ShipTemplates.Extension + ")|*" + ShipTemplates.Extension, FileName = "My ship templates" + ShipTemplates.Extension, OverwritePrompt = true })
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;
                    try
                    {
                        TemplatePack pack = ShipTemplates.Export(pick.Chosen, Path.GetFileNameWithoutExtension(dlg.FileName));
                        ShipTemplates.Write(pack, dlg.FileName);
                        Note("Exported " + pick.Chosen.Count + " class templates. Others import them in the launcher settings (Import…).", false);
                    }
                    catch (Exception ex) { MessageBox.Show(this, "Cannot export: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                }
            }
        }

        void EditEventColours()
        {
            try
            {
                if (!File.Exists(EventColours.File)) { MessageBox.Show(this, "Not found: " + EventColours.File, Text); return; }
                Process.Start(new ProcessStartInfo("notepad.exe", "\"" + EventColours.File + "\"") { UseShellExecute = true });
                _note.ForeColor = Brand.Muted;
                _note.Text = "Change a colour or move a type to another category, save the file, then press PLAY.";
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, Text); }
        }

        // muted: the quieter colours of the tactical map (dark tint behind a light tint of the hue)
        void ExportEventCsv(bool muted)
        {
            using (var dlg = new SaveFileDialog { Title = "Save event colours for the game's Import Colours button", Filter = "CSV (*.csv)|*.csv", FileName = muted ? "Event colours by category (muted).csv" : "Event colours by category.csv", OverwritePrompt = true })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                string err;
                try { err = EventColours.ExportCsv(dlg.FileName, muted, EventColours.File); }
                catch (Exception ex) { err = ex.Message; }
                if (err != null) { MessageBox.Show(this, "Cannot save: " + err, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                _note.ForeColor = Brand.Muted;
                _note.Text = "Saved. In the game: Events > Import Colours (works without the skin too; the game's own colours then win).";
            }
        }
    }

    /// <summary>Choose the class templates to export (all ticked at first).</summary>
    sealed class TemplatePickWindow : Form
    {
        readonly CheckedListBox _list = new CheckedListBox { CheckOnClick = true, BorderStyle = BorderStyle.None, IntegralHeight = false };
        readonly LinkLabel _all = new LinkLabel { Text = "All", AutoSize = true };
        readonly LinkLabel _none = new LinkLabel { Text = "None", AutoSize = true };
        readonly FlatButton _ok = new FlatButton { Text = "Export…", Primary = true };
        readonly FlatButton _cancel = new FlatButton { Text = "Cancel" };
        readonly List<ShipTemplates.ClassInfo> _items;
        public readonly List<long> Chosen = new List<long>();

        public TemplatePickWindow(List<ShipTemplates.ClassInfo> items)
        {
            _items = items;
            Text = "Export ship templates";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 10f);
            BackColor = Brand.Bg;
            ForeColor = Brand.Text;
            ClientSize = new Size(460, 420);
            HandleCreated += delegate { Skin.DarkTitleBarOf(this); };

            var caption = new Label { Text = "CLASS TEMPLATES TO EXPORT", AutoSize = true, Location = new Point(30, 20), ForeColor = Brand.Muted, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), BackColor = Color.Transparent };
            _list.SetBounds(32, 48, 396, 290);
            _list.BackColor = Brand.Panel;
            _list.ForeColor = Brand.Text;
            foreach (ShipTemplates.ClassInfo c in items) _list.Items.Add(c.Name + (string.IsNullOrEmpty(c.Hull) ? "" : "   (" + c.Hull + ")"), true);
            foreach (LinkLabel l in new[] { _all, _none })
            {
                l.LinkColor = l.ActiveLinkColor = l.VisitedLinkColor = Brand.Accent; l.LinkBehavior = LinkBehavior.HoverUnderline;
                l.BackColor = Color.Transparent; l.Font = new Font("Segoe UI", 9f); l.Top = 22;
            }
            _all.LinkClicked += delegate { for (int i = 0; i < _list.Items.Count; i++) _list.SetItemChecked(i, true); };
            _none.LinkClicked += delegate { for (int i = 0; i < _list.Items.Count; i++) _list.SetItemChecked(i, false); };
            _ok.SetBounds(308, 358, 120, 40);
            _cancel.SetBounds(198, 358, 100, 40);
            _ok.Pressed += delegate
            {
                Chosen.Clear();
                foreach (int i in _list.CheckedIndices) Chosen.Add(_items[i].Id);
                DialogResult = DialogResult.OK;
            };
            _cancel.Pressed += delegate { DialogResult = DialogResult.Cancel; };
            Controls.AddRange(new Control[] { caption, _list, _all, _none, _ok, _cancel });
            KeyPreview = true;
            KeyDown += delegate(object s, KeyEventArgs e) { if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel; };
            using (Graphics g = CreateGraphics())
            {
                float f = g.DpiX / 96f;
                if (f > 1.01f) Scale(new SizeF(f, f));
            }
            _none.Left = _list.Right - _none.Width;
            _all.Left = _none.Left - _none.Height - _all.Width;
            ActiveControl = _list;
        }
    }}
