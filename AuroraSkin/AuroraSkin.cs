// AuroraSkin — external dark reskin for Aurora 4X (C#).
// AuroraSkin.exe starts Aurora.exe with this assembly loaded as its AppDomainManager,
// which restyles the standard WinForms controls of every window the game opens.
// Aurora.exe, its config and the DB are not modified; running Aurora.exe directly
// gives the original look.
//
// Flags: --no-font  keep the original fonts
//        --no-tabs  keep native tab rendering
//        --no-tables keep native table (ListView) rendering
//        --dump     log every window's control tree to AuroraSkin.log
//        --no-skin  start the game without the skin
//        --no-dpi-fix  skip GDI-scaled DPI mode (Windows bitmap-stretches: blurry above 100%)
//        --trace    log first-chance exceptions to AuroraSkin.log
//        --lang=xx  interface language (lang/xx.po); default: AuroraSkin.ini, else en
//        --collect  record shown English strings + available width into lang/aurora.pot
//        --api      local HTTP API on 127.0.0.1:47100 (see Api.cs; development builds only, build.ps1 -Dev); --api-port=N
//        --theme=id colour theme themes\<id>.ini (Themes.cs; default graphite)
//        --no-help  no "?" caption buttons or F1 help (HelpWindow.cs); --no-achievements: no achievements (Achievements.cs)
//        --no-event-colours  no category colours in the event log (EventColours.cs)
//        --no-descriptions   class, component and ship descriptions stay English (for copying to the forum)
//        --no-map-events     the game draws the events on the tactical map itself (MapEvents.cs)
//        (no arguments: the launcher window, Launcher.cs; settings in AuroraSkin.ini)
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

[assembly: InternalsVisibleTo("LocTest")] // unit tests (AuroraSkin\tests)

namespace AuroraSkin
{
    // The skin's colours. Defaults = the Graphite theme; a theme file (themes\<id>.ini, [Skin])
    // replaces them before any window is styled (Themes.Apply, see Themes.cs).
    static class Palette
    {
        public static Color Bg       = Color.FromArgb(0x1E, 0x1F, 0x22);
        public static Color Panel    = Color.FromArgb(0x2B, 0x2D, 0x30);
        public static Color Hover    = Color.FromArgb(0x39, 0x3B, 0x40);
        public static Color Border   = Color.FromArgb(0x43, 0x45, 0x4A);
        public static Color Text     = Color.FromArgb(0xDF, 0xE1, 0xE5);
        public static Color Muted    = Color.FromArgb(0x86, 0x8A, 0x91);
        public static Color Accent   = Color.FromArgb(0x35, 0x74, 0xF0);
        public static Color Pressed  = Color.FromArgb(0x24, 0x4F, 0xA8);
        public static Color RowAlt   = Color.FromArgb(0x26, 0x28, 0x2B);
        public static Color RowSel   = Color.FromArgb(0x2E, 0x43, 0x6E);
        public static Color RowHover = Color.FromArgb(0x32, 0x35, 0x3B);
        public static Color Link     = Color.FromArgb(0x7A, 0xA7, 0xFF);
        public static Color Term     = Color.FromArgb(0xE8, 0xC3, 0x6A);
        public static Color Flash    = Color.FromArgb(0xFF, 0xB0, 0x20);

        public static int ToColorRef(Color c) { return c.R | (c.G << 8) | (c.B << 16); }
    }

    // Launcher: starts the real Aurora.exe process and asks the CLR (via its documented
    // APPDOMAIN_MANAGER_* environment variables) to load SkinDomainManager from this assembly
    // into it. Hosting Aurora.exe in-process was tried first and broke the game (the Economics
    // window stayed empty even with skinning disabled), so the game must own its process.
    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            string game = Path.Combine(dir, "Aurora.exe");
            if (!File.Exists(game))
            {
                MessageBox.Show("AuroraSkin: Aurora.exe not found in " + dir, "AuroraSkin",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }

            // No arguments: the launcher window (or the saved settings) decides how to start.
            if (args.Length == 0)
            {
                List<string> chosen = Launcher.Run();
                if (chosen == null) return 0;
                args = chosen.ToArray();
            }

            var psi = new ProcessStartInfo(game) { UseShellExecute = false, WorkingDirectory = dir };
            var flags = new List<string>();
            var gameArgs = new List<string>();
            foreach (string a in args)
            {
                if (a == "--no-skin" || a == "--no-dpi-fix") { } // handled separately
                else if (a.StartsWith("--")) flags.Add(a);
                else gameArgs.Add(a);
            }
            if (Array.IndexOf(args, "--no-skin") < 0)
            {
                psi.EnvironmentVariables["APPDOMAIN_MANAGER_ASM"] = typeof(Program).Assembly.FullName;
                psi.EnvironmentVariables["APPDOMAIN_MANAGER_TYPE"] = typeof(SkinDomainManager).FullName;
                psi.EnvironmentVariables["AURORASKIN_FLAGS"] = string.Join(" ", flags);
            }
            if (Array.IndexOf(args, "--no-dpi-fix") >= 0) flags.Add("--no-dpi-fix");
            psi.Arguments = string.Join(" ", gameArgs);
            Process.Start(psi);
            return 0;
        }
    }

    // Runs inside Aurora.exe on its main thread, before the game's Main.
    public sealed class SkinDomainManager : AppDomainManager
    {
        public override void InitializeNewDomain(AppDomainSetup appDomainInfo)
        {
            base.InitializeNewDomain(appDomainInfo);
            if (!AppDomain.CurrentDomain.IsDefaultAppDomain()) return;
            try
            {
                string flags = " " + (Environment.GetEnvironmentVariable("AURORASKIN_FLAGS") ?? "") + " ";
                // Don't leak the variables into processes the game might start.
                Environment.SetEnvironmentVariable("APPDOMAIN_MANAGER_ASM", null);
                Environment.SetEnvironmentVariable("APPDOMAIN_MANAGER_TYPE", null);
                Environment.SetEnvironmentVariable("AURORASKIN_FLAGS", null);

                string lang = null, theme = Themes.Default;
                foreach (string f in flags.Split(' '))
                {
                    if (f.StartsWith("--lang=")) lang = f.Substring("--lang=".Length);
                    if (f.StartsWith("--theme=")) theme = f.Substring("--theme=".Length);
                }
                Themes.ApplySkin(theme);   // colours first: nothing is styled yet
                Localization.Init(lang);
                if (flags.Contains(" --collect ")) Collector.Start();
#if API
                // Testing interface: only in development builds (build.ps1 -Dev), never in releases.
                foreach (string f in flags.Split(' '))
                {
                    int port;
                    if (f.StartsWith("--api-port=") && int.TryParse(f.Substring("--api-port=".Length), out port)) Api.Port = port;
                }
                if (flags.Contains(" --api ")) Api.Start();
#endif

                if (!flags.Contains(" --no-dpi-fix ")) Skin.EnableGdiScaling();
                if (flags.Contains(" --no-font ")) Skin.ReplaceFonts = false;
                if (flags.Contains(" --no-tabs ")) Skin.CustomTabs = false;
                if (flags.Contains(" --no-tables ")) Skin.CustomTables = false;
                if (flags.Contains(" --no-help ")) Skin.HelpOn = false;
                if (flags.Contains(" --no-achievements ")) Skin.AchievementsOn = false;
                if (flags.Contains(" --no-event-colours ")) EventColours.On = false;
                if (flags.Contains(" --no-descriptions ")) Skin.DescriptionsOn = false;
                if (flags.Contains(" --no-map-events ")) MapEvents.On = false;
                if (flags.Contains(" --dump ")) Skin.Dump = true;                if (flags.Contains(" --trace "))
                    AppDomain.CurrentDomain.FirstChanceException += (s, e) =>
                        Skin.Log("first-chance " + e.Exception.GetType().Name + ": " + e.Exception.Message +
                                 Environment.NewLine + Environment.StackTrace);
                // A hook creates no window, so the game's Main may still call
                // Application.SetCompatibleTextRenderingDefault.
                Skin.Install();
            }
            catch (Exception ex) { Skin.Log("init: " + ex); }
        }
    }

    static class Skin
    {
        public static bool ReplaceFonts = true;
        public static bool CustomTabs = true;
        public static bool CustomTables = true;
        public static string ListViewTheme = "DarkMode_Explorer";
        public static bool HelpOn = true;           // "?" buttons, F1 help
        public static bool AchievementsOn = true;   // achievements tracker
        public static bool Newcomer { get { return HelpOn || AchievementsOn; } }

        // ---------- WinAPI ----------
        delegate IntPtr HookProc(int code, IntPtr wParam, IntPtr lParam);
        const int WH_CBT = 5;
        const int HCBT_ACTIVATE = 5;

        [DllImport("user32.dll")] static extern IntPtr SetWindowsHookEx(int idHook, HookProc fn, IntPtr hMod, uint threadId);
        [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hook);
        [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);

        const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        const int DWMWA_BORDER_COLOR = 34;
        const int DWMWA_CAPTION_COLOR = 35;
        const int DWMWA_TEXT_COLOR = 36;

        static HookProc _proc; // keep the delegate alive while the hook is installed
        static IntPtr _hook;

        static readonly ConditionalWeakTable<Control, object> Done = new ConditionalWeakTable<Control, object>();
        static readonly object Mark = new object();
        static readonly Dictionary<string, Font> FontCache = new Dictionary<string, Font>();
        static readonly MethodInfo SetStyleMethod =
            typeof(Control).GetMethod("SetStyle", BindingFlags.NonPublic | BindingFlags.Instance);

        [DllImport("user32.dll", SetLastError = true)] static extern bool SetProcessDpiAwarenessContext(IntPtr context);
        static readonly IntPtr DPI_AWARENESS_CONTEXT_UNAWARE_GDISCALED = new IntPtr(-5);

        // Aurora.exe is not DPI-aware, so above 100% scaling Windows stretches its bitmap and all
        // text blurs. GDI-scaled mode ("System (Enhanced)" in exe properties) keeps the layout but
        // renders GDI text at the real DPI. Must run before the game creates any window.
        static bool GdiScaling;

        public static void EnableGdiScaling()
        {
            try
            {
                GdiScaling = SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_UNAWARE_GDISCALED);
                if (!GdiScaling) Log("SetProcessDpiAwarenessContext failed, error " + Marshal.GetLastWin32Error());
            }
            catch (EntryPointNotFoundException) { Log("GDI scaling needs Windows 10 1809+"); }
        }

        public static void Install()
        {
            _proc = HookCallback;
            _hook = SetWindowsHookEx(WH_CBT, _proc, IntPtr.Zero, GetCurrentThreadId());
            if (_hook == IntPtr.Zero) Log("SetWindowsHookEx failed, error " + Marshal.GetLastWin32Error());
        }

        public static void Uninstall()
        {
            if (_hook != IntPtr.Zero) UnhookWindowsHookEx(_hook);
            _hook = IntPtr.Zero;
        }

        static IntPtr HookCallback(int code, IntPtr wParam, IntPtr lParam)
        {
            if (code == HCBT_ACTIVATE)
            {
                try
                {
                    Form form = Control.FromHandle(wParam) as Form;
                    if (form != null)
                    {
                        StyleForm(form);
                        if (Newcomer && form.IsHandleCreated) form.BeginInvoke((MethodInvoker)Help.Restack);
                    }
                    else MessageBoxes.OnActivate(wParam);   // the game's message boxes: native dialogs
                }
                catch (Exception ex) { Log(ex.ToString()); }
            }
            return CallNextHookEx(_hook, code, wParam, lParam);
        }

        // ---------- tree walking ----------
        static bool MarkDone(Control c)
        {
            object o;
            if (Done.TryGetValue(c, out o)) return false;
            Done.Add(c, Mark);
            return true;
        }

        static void StyleForm(Form form)
        {
            if (!MarkDone(form)) return;
#if API
            Api.NoteForm(form);
#endif
            if (Newcomer && !Help.IsOwn(form))
            {
                try { if (HelpOn) Help.Attach(form); if (AchievementsOn) Achievements.Attach(form); }
                catch (Exception ex) { Log("newcomer: " + ex); }
            }
            DarkTitleBar(form);
            FitToScreen(form);
            MapEvents.Attach(form);
            // Every game window shows "(Aurora Translate Skin)" in its title (asked by the game's
            // author, so screenshots and bug reports show the skin was running); the game's own
            // title text stays unchanged underneath (ShownText).
            if (!Help.IsOwn(form))
            {
                OnText(form);
                form.TextChanged += delegate { OnText(form); };
            }
            form.SuspendLayout();
            try
            {
                foreach (Control child in form.Controls) StyleTree(child);
                form.ControlAdded += OnControlAdded;
            }
            finally { form.ResumeLayout(); }
            if (Localization.Active)
            {
                // tooltips: after the window's own setup code ran, and once more later (set at run time)
                form.BeginInvoke((MethodInvoker)delegate { TranslateToolTips(form); });
                var tips = new Timer { Interval = 5000 };
                tips.Tick += delegate { tips.Stop(); tips.Dispose(); if (!form.IsDisposed) TranslateToolTips(form); };
                tips.Start();
            }
            if (Collector.Enabled)
            {
                // every caption of the window, also hidden ones; again later for controls the game adds at run time
                form.BeginInvoke((MethodInvoker)delegate { Collector.Sweep(form); });
                var sweep = new Timer { Interval = 6000 };
                sweep.Tick += delegate { sweep.Stop(); sweep.Dispose(); if (!form.IsDisposed) Collector.Sweep(form); };
                sweep.Start();
            }
            if (Dump)
            {
                form.BeginInvoke((MethodInvoker)delegate { DumpTree(form, 0); });
                // Second dump of the runtime layout, after the game (or a test) has used the window.
                var timer = new Timer { Interval = 9000 };
                timer.Tick += delegate { timer.Stop(); timer.Dispose(); if (!form.IsDisposed) { Log("--- runtime dump"); DumpTree(form, 0); } };
                timer.Start();
            }
        }

        public static bool Dump;

        // Aurora restores windows at fixed positions sized for large screens; at 150% scaling a
        // 2560x1440 screen is only 1706x960 logical pixels, so e.g. Economics (901 high at y=200)
        // opens partly below the taskbar. Move (never resize) a window into the work area.
        static void FitToScreen(Form f)
        {
            if (f.WindowState != FormWindowState.Normal || f.IsMdiChild || f.Parent != null) return;
            Rectangle wa = Screen.FromControl(f).WorkingArea;
            Rectangle b = f.Bounds;
            int x = Math.Max(wa.Left, Math.Min(b.Left, wa.Right - b.Width));
            int y = Math.Max(wa.Top, Math.Min(b.Top, wa.Bottom - b.Height));
            if (x != b.Left || y != b.Top) f.Location = new Point(x, y);
        }

        // Diagnostics (--dump): writes the control tree of each window to AuroraSkin.log.
        static void DumpTree(Control c, int depth)
        {
            string info = new string(' ', depth * 2) + c.GetType().FullName + " '" + c.Name + "' " +
                          c.Bounds + " text='" + (c.Text.Length > 40 ? c.Text.Substring(0, 40) : c.Text) + "'" +
                          (OwnVisible(c) ? "" : " HIDDEN") + (c.Enabled ? "" : " DISABLED") +
                          " font=" + c.Font.Name + " " + c.Font.Size;
            var lv = c as ListView;
            if (lv != null)
                info += " [LV view=" + lv.View + " ownerDraw=" + lv.OwnerDraw + " header=" + lv.HeaderStyle +
                        " grid=" + lv.GridLines + " fullRow=" + lv.FullRowSelect + " cols=" + lv.Columns.Count +
                        " items=" + lv.Items.Count + " back=" + lv.BackColor.Name + " fore=" + lv.ForeColor.Name +
                        " border=" + lv.BorderStyle + "]";
            var cbo = c as ComboBox;
            if (cbo != null) info += " [CBO style=" + cbo.DropDownStyle + " flat=" + cbo.FlatStyle + " draw=" + cbo.DrawMode + "]";
            var tb = c as TextBoxBase;
            if (tb != null) info += " [TXT border=" + tb.BorderStyle + "]";
            var chk = c as CheckBox;
            if (chk != null) info += " [CHK textAlign=" + chk.TextAlign + " checkAlign=" + chk.CheckAlign + " auto=" + chk.AutoSize +
                                     " pad=" + chk.Padding + " flat=" + chk.FlatStyle + " rtl=" + chk.RightToLeft + "]";
            var btn = c as Button;
            if (btn != null)
                info += " [BTN flat=" + btn.FlatStyle + " border=" + btn.FlatAppearance.BorderSize +
                        " borderColor=" + btn.FlatAppearance.BorderColor.Name + " back=" + btn.BackColor.Name + "]";
            var dgv = c as DataGridView;
            if (dgv != null) info += " [DGV cols=" + dgv.ColumnCount + " rows=" + dgv.RowCount + "]";
            Log(info);
            foreach (Control child in c.Controls) DumpTree(child, depth + 1);
        }

        static void StyleTree(Control c)
        {
            if (!MarkDone(c)) return;
            try { StyleControl(c); }
            catch (Exception ex) { Log(c.GetType().Name + " '" + c.Name + "': " + ex.Message); }
            c.ControlAdded += OnControlAdded;
            foreach (Control child in c.Controls) StyleTree(child);
        }

        static void OnControlAdded(object sender, ControlEventArgs e)
        {
            try { StyleTree(e.Control); }
            catch (Exception ex) { Log(ex.ToString()); }
        }

        // ---------- per-control styling ----------
        static void StyleControl(Control c)
        {
            if (ReplaceFonts) ReplaceFont(c);
            if (AchievementsOn && (c is TabControl || c is Button)) Achievements.AttachControl(c);
            // Buttons are excluded: unbuffered in GDI-scaled mode, WinForms' flat button renderer
            // mis-measures text, wraps it and paints the extra lines outside the button. Text
            // buttons are painted by ButtonPainter instead (see StyleButton).
            // Check boxes / radio buttons are excluded for the same reason as buttons (unbuffered,
            // WinForms mis-measures their text in GDI-scaled mode: uneven gaps, clipped captions);
            // CheckPainter draws them instead.
            if (c is Label) NoDoubleBuffer(c);
            if ((c is CheckBox || c is RadioButton) && GdiScaling) CheckPainter.Attach((ButtonBase)c);
            if ((Collector.Enabled || Localization.Active) && (c is Label || c is CheckBox || c is RadioButton || c is GroupBox || c is TabPage))
            {
                OnText(c);
                c.TextChanged += delegate { OnText(c); }; // the game rewrites labels as data changes
            }

            var ro = c as TextBoxBase;
            if (ro != null && ro.ReadOnly && !(ro.Multiline && DescriptionBoxes.Contains(ro.Name)) && (Collector.Enabled || Localization.Active))
            {
                // read-only boxes the game fills with fixed texts (e.g. the description of a game
                // option shown on hover): translated only when the whole text has a translation
                ReadOnlyText(ro);
                ro.TextChanged += delegate { ReadOnlyText(ro); };
            }
            else if (ro != null && ro.Multiline && DescriptionBoxes.Contains(ro.Name) && (Collector.Enabled || Localization.Active))
            {
                DescriptionText(ro);
                ro.TextChanged += delegate { DescriptionText(ro); };
            }

            if (c is Button) StyleButton((Button)c);
            else if (c is TabControl) { if (CustomTabs) StyleTabs((TabControl)c); }
            else if (c is TabPage) StyleTabPage((TabPage)c);
            else if (c is ComboBox) StyleCombo((ComboBox)c);
            else if (c is TreeView) StyleTreeView((TreeView)c);
            else if (c is ListView) { FixLight(c); Theme(c, ListViewTheme); if (CustomTables) Tables.Style((ListView)c); }
            else if (c is ListBox) StyleListBox((ListBox)c);
            else if (c is TextBoxBase)
            {
                var tb = (TextBoxBase)c;
                FixLight(tb);
                // The 3D (2 px) border can't be reliably repainted (the edit draws it outside
                // WM_NCPAINT); a single-line border can, and looks flatter anyway.
                if (tb.BorderStyle == BorderStyle.Fixed3D) tb.BorderStyle = BorderStyle.FixedSingle;
                if (tb.Multiline) Theme(tb, "DarkMode_Explorer"); // dark scrollbars
                BorderPainter.Attach(tb);
            }
            else if (c is DataGridView) { FixLight(c); Theme(c, "DarkMode_Explorer"); }
            else if (c is ScrollableControl && ((ScrollableControl)c).AutoScroll) { FixLight(c); Theme(c, "DarkMode_Explorer"); }
            else if (!(c is PictureBox)) FixLight(c);
        }

        static void StyleButton(Button b)
        {
            if (b.FlatStyle != FlatStyle.Flat) b.FlatStyle = FlatStyle.Flat;
            if (b.FlatAppearance.BorderColor.IsEmpty) b.FlatAppearance.BorderColor = Palette.Border; // keep a colour the game set (selection marker)
            b.FlatAppearance.MouseOverBackColor = Palette.Hover;
            b.FlatAppearance.MouseDownBackColor = Palette.Pressed;
            b.UseVisualStyleBackColor = false;
            FixLight(b);
            if (GdiScaling && b.Image == null && b.BackgroundImage == null && !string.IsNullOrEmpty(b.Text))
                ButtonPainter.Attach(b);
        }

        // In GDI-scaled DPI mode only drawing straight to the window is rendered at the real DPI;
        // a double buffer is a 1x bitmap that Windows stretches, so its text stays blurry.
        public static void NoDoubleBuffer(Control c)
        {
            if (!GdiScaling) return;
            SetStyleMethod.Invoke(c, new object[] {
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.DoubleBuffer, false });
        }

        static void StyleTabPage(TabPage p)
        {
            if (p.UseVisualStyleBackColor || IsLight(p.BackColor))
            {
                p.UseVisualStyleBackColor = false;
                p.BackColor = Palette.Bg;
            }
            if (IsDark(p.ForeColor)) p.ForeColor = Palette.Text;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct COMBOBOXINFO
        {
            public int cbSize; public int il, it, ir, ib; public int bl, bt, br, bb;
            public int stateButton; public IntPtr hwndCombo; public IntPtr hwndItem; public IntPtr hwndList;
        }
        [DllImport("user32.dll")] static extern bool GetComboBoxInfo(IntPtr hwnd, ref COMBOBOXINFO info);

        static void StyleCombo(ComboBox cb)
        {
            if (cb.FlatStyle != FlatStyle.Flat) cb.FlatStyle = FlatStyle.Flat;
            FixLight(cb);
            // The dark theme goes on the drop-down list only: themed, an editable combo keeps its
            // text selected (blue) even when not focused.
            if (cb.IsHandleCreated) ThemeComboList(cb);
            cb.HandleCreated += delegate { ThemeComboList(cb); };
            ComboPainter.Attach(cb); // frame + arrow button (WinForms paints the button light)
            if (Localization.Active || Collector.Enabled) TranslateComboItems(cb);
        }

        // The items of a drop-down list are the game's own objects (it reads SelectedItem/Text), so
        // they are never changed: the list is owner-drawn and shows each item translated. The list
        // is widened when a translation needs more room.
        static void TranslateComboItems(ComboBox cb)
        {
            if (cb.DrawMode != DrawMode.Normal) return; // the game draws it itself
            cb.DrawMode = DrawMode.OwnerDrawFixed;
            cb.DrawItem += delegate(object s, DrawItemEventArgs e)
            {
                bool selected = (e.State & DrawItemState.Selected) != 0 && (e.State & DrawItemState.ComboBoxEdit) == 0;
                using (var b = new SolidBrush(selected ? Palette.RowSel : cb.BackColor)) e.Graphics.FillRectangle(b, e.Bounds);
                if (e.Index < 0 || e.Index >= cb.Items.Count) return;
                string item = cb.GetItemText(cb.Items[e.Index]);
                Collector.Record(cb, item, e.Bounds.Width - 4, cb.Font);
                string shown = Localization.TranslateBuilt(Context(cb), item);
                TextRenderer.DrawText(e.Graphics, shown, cb.Font, Rectangle.Inflate(e.Bounds, -2, 0), cb.Enabled ? cb.ForeColor : Palette.Muted,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            };
            if (cb.DropDownStyle == ComboBoxStyle.DropDown && Localization.Active)
            {
                if (cb.IsHandleCreated) ComboEditPainter.Attach(cb);
                cb.HandleCreated += delegate { ComboEditPainter.Attach(cb); };
            }
            cb.DropDown += delegate
            {
                try
                {
                    int need = cb.Width;
                    int n = Math.Min(cb.Items.Count, 300);
                    for (int i = 0; i < n; i++)
                        need = Math.Max(need, TextRenderer.MeasureText(Localization.TranslateBuilt(Context(cb), cb.GetItemText(cb.Items[i])), cb.Font).Width
                                              + SystemInformation.VerticalScrollBarWidth + 8);
                    int max = Screen.FromControl(cb).WorkingArea.Width / 2;
                    cb.DropDownWidth = Math.Min(need, Math.Max(cb.Width, max));
                }
                catch (Exception ex) { Log("combo width: " + ex.Message); }
            };
        }

        // The text box inside an editable drop-down holds the game's real text (it reads it back), so
        // it is not changed: while the drop-down is not being edited, its text box is painted here
        // with the translation; on focus the real text box takes over again.
        sealed class ComboEditPainter : NativeWindow
        {
            const int WM_PAINT = 0x000F, WM_NCDESTROY = 0x0082;
            [DllImport("user32.dll")] static extern bool InvalidateRect(IntPtr hwnd, IntPtr rect, bool erase);
            [StructLayout(LayoutKind.Sequential)]
            struct PAINTSTRUCT
            {
                public IntPtr hdc; public bool fErase; public int left, top, right, bottom;
                public bool fRestore; public bool fIncUpdate;
                [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] rgbReserved;
            }
            [DllImport("user32.dll")] static extern IntPtr BeginPaint(IntPtr hwnd, out PAINTSTRUCT ps);
            [DllImport("user32.dll")] static extern bool EndPaint(IntPtr hwnd, ref PAINTSTRUCT ps);
            [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr hwnd, out RECT r);
            [StructLayout(LayoutKind.Sequential)] struct RECT { public int L, T, R, B; }

            readonly ComboBox _c;
            bool _typing;   // the player types into the box: the real text box takes over until focus leaves
            ComboEditPainter(ComboBox c) { _c = c; }

            public static void Attach(ComboBox c)
            {
                var info = new COMBOBOXINFO { cbSize = Marshal.SizeOf(typeof(COMBOBOXINFO)) };
                if (!GetComboBoxInfo(c.Handle, ref info) || info.hwndItem == IntPtr.Zero) return;
                var p = new ComboEditPainter(c);
                p.AssignHandle(info.hwndItem);
                EventHandler repaint = delegate { if (p.Handle != IntPtr.Zero) InvalidateRect(p.Handle, IntPtr.Zero, true); };
                c.TextChanged += repaint;
                c.GotFocus += repaint;
                c.LostFocus += delegate { p._typing = false; repaint(null, EventArgs.Empty); };
                c.SelectedIndexChanged += repaint;
            }

            protected override void WndProc(ref Message m)
            {
                const int WM_KEYDOWN = 0x0100, WM_CHAR = 0x0102, WM_PASTE = 0x0302;
                if (m.Msg == WM_CHAR || m.Msg == WM_PASTE || (m.Msg == WM_KEYDOWN && (m.WParam.ToInt32() == 0x08 || m.WParam.ToInt32() == 0x2E)))
                {
                    if (!_typing) { _typing = true; InvalidateRect(m.HWnd, IntPtr.Zero, true); }
                }
                if (m.Msg == WM_PAINT && !_typing)
                {
                    string text = _c.Text, shown = Localization.Translate(Skin.Context(_c), text);
                    if (shown != text)
                    {
                        PAINTSTRUCT ps;
                        IntPtr hdc = BeginPaint(m.HWnd, out ps);
                        try
                        {
                            RECT r; GetClientRect(m.HWnd, out r);
                            var rect = new Rectangle(0, 0, r.R, r.B);
                            using (Graphics g = Graphics.FromHdc(hdc))
                            {
                                using (var b = new SolidBrush(_c.BackColor)) g.FillRectangle(b, rect);
                                if (_c.ContainsFocus && !_c.DroppedDown)
                                {
                                    // focused: the text looks selected, as the real box shows it
                                    int w = Math.Min(rect.Width, TextRenderer.MeasureText(g, shown, _c.Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width);
                                    using (var b = new SolidBrush(Palette.Accent)) g.FillRectangle(b, 0, 0, w, rect.Height);
                                }
                                TextRenderer.DrawText(g, shown, _c.Font, rect, _c.Enabled ? (_c.ContainsFocus && !_c.DroppedDown ? Color.White : _c.ForeColor) : Palette.Muted,
                                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                            }
                        }
                        catch (Exception ex) { Skin.Log("combo edit paint: " + ex.Message); }
                        finally { EndPaint(m.HWnd, ref ps); }
                        m.Result = IntPtr.Zero;
                        return;
                    }
                }
                base.WndProc(ref m);
                if (m.Msg == WM_NCDESTROY) ReleaseHandle();
            }
        }

        static void ThemeComboList(ComboBox cb)
        {
            var info = new COMBOBOXINFO { cbSize = Marshal.SizeOf(typeof(COMBOBOXINFO)) };
            if (GetComboBoxInfo(cb.Handle, ref info) && info.hwndList != IntPtr.Zero)
                SetWindowTheme(info.hwndList, "DarkMode_Explorer", null);
        }

        static void StyleListBox(ListBox lb)
        {
            FixLight(lb);
            if (lb.BorderStyle == BorderStyle.Fixed3D) lb.BorderStyle = BorderStyle.FixedSingle; // see TextBoxBase
            Theme(lb, "DarkMode_Explorer");
            BorderPainter.Attach(lb);
            // Owner-draw for a muted selection colour; leave lists the game draws itself alone.
            if (lb is CheckedListBox || lb.DrawMode != DrawMode.Normal) return;
            int itemHeight = lb.ItemHeight; // keep the native row height
            lb.DrawMode = DrawMode.OwnerDrawFixed;
            lb.ItemHeight = itemHeight;
            lb.DrawItem += DrawListBoxItem;
        }

        static void DrawListBoxItem(object sender, DrawItemEventArgs e)
        {
            var lb = (ListBox)sender;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            Color bg = selected ? Palette.RowSel : lb.BackColor;
            using (var b = new SolidBrush(bg)) e.Graphics.FillRectangle(b, e.Bounds);
            if (e.Index < 0 || e.Index >= lb.Items.Count) return;
            string item = lb.GetItemText(lb.Items[e.Index]);
            Collector.Record(lb, item, e.Bounds.Width - 4, lb.Font);
            string shown = Localization.TranslateBuilt(Context(lb), item, v => FitsLine(v, lb.Font, e.Bounds.Width - 4));
            TextRenderer.DrawText(e.Graphics, shown, lb.Font,
                Rectangle.Inflate(e.Bounds, -2, 0), lb.ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        static void StyleTreeView(TreeView tv)
        {
            FixLight(tv);
            tv.LineColor = Palette.Muted;
            Theme(tv, "DarkMode_Explorer");
            // Node texts are translated when drawn (the nodes keep the game's English text, which the
            // game's own code reads). Not our own trees (already translated) nor trees the game draws.
            if (tv.Name == "tvAchievements" || tv.DrawMode != TreeViewDrawMode.Normal) return;
            tv.DrawMode = TreeViewDrawMode.OwnerDrawText;
            tv.DrawNode += DrawTreeNode;
            // A translation may be wider than the node's own bounds, which the control repaints on
            // selection changes: repaint the whole tree so no old highlight stays beside a node.
            tv.AfterSelect += delegate { tv.Invalidate(); };
            tv.GotFocus += delegate { tv.Invalidate(); };
            tv.LostFocus += delegate { tv.Invalidate(); };
        }

        static void DrawTreeNode(object sender, DrawTreeNodeEventArgs e)
        {
            var tv = (TreeView)sender;
            TreeNode node = e.Node;
            if (node == null || e.Bounds.Width <= 0 || e.Bounds.Height <= 0) { e.DrawDefault = true; return; }
            try
            {
                Font font = node.NodeFont ?? tv.Font;
                if (Collector.Enabled && (node.Level == 0 || node.Nodes.Count > 0))
                    Collector.RecordNode(tv, node.Text, font);   // group nodes; leaves are mostly names
                string shown = Localization.TranslateNode(Context(tv), node.Text);
                bool selected = (e.State & TreeNodeStates.Selected) != 0 && (tv.Focused || !tv.HideSelection);
                int width = Math.Max(e.Bounds.Width,
                    TextRenderer.MeasureText(e.Graphics, shown, font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width + 4);
                var r = new Rectangle(e.Bounds.X, e.Bounds.Y, width, e.Bounds.Height);
                Color back = selected ? Palette.RowSel : (node.BackColor.IsEmpty ? tv.BackColor : node.BackColor);
                Color fore = selected ? Palette.Text : (node.ForeColor.IsEmpty ? tv.ForeColor : node.ForeColor);
                using (var brush = new SolidBrush(back)) e.Graphics.FillRectangle(brush, r);
                TextRenderer.DrawText(e.Graphics, shown, font, new Rectangle(r.X + 2, r.Y, r.Width - 2, r.Height), fore,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            }
            catch (Exception ex) { e.DrawDefault = true; Log("tree node: " + ex.Message); }
        }

        // Light (system default) backgrounds become dark; colours the game chose stay.
        static void FixLight(Control c)
        {
            if (IsLight(c.BackColor))
            {
                c.BackColor = c is Button || c is ComboBox ? Palette.Panel : Palette.Bg;
                if (IsDark(c.ForeColor)) c.ForeColor = Palette.Text;
            }
        }

        static bool IsLight(Color c) { return c.A > 0 && c.GetBrightness() > 0.6f; }
        static bool IsDark(Color c) { return c.GetBrightness() < 0.4f; }

        // ---------- fonts ----------
        // Segoe UI is ~5% wider than Microsoft Sans Serif and the game lays text out tightly,
        // so text controls get it only where the text still fits (widening into free space
        // or stepping 0.75pt down); otherwise the original font stays. Fonts are set on leaf
        // controls only, so containers never pass an unchecked ambient font to children.
        const string OrigFamily = "Microsoft Sans Serif";
        // Only the same size: a smaller fallback looked worse than the original font.
        static readonly float[] SizeSteps = { 0f };

        static Font Segoe(Font orig, float size)
        {
            string key = size + "|" + (int)orig.Style + "|" + (int)orig.Unit;
            Font f;
            if (!FontCache.TryGetValue(key, out f))
            {
                f = new Font("Segoe UI", size, orig.Style, orig.Unit);
                FontCache[key] = f;
            }
            return f;
        }

        static void ReplaceFont(Control c)
        {
            Font orig = c.Font;
            if (orig == null || orig.Name != OrigFamily) return;

            // ComboBox is skipped: a font change recreates an editable combo's handle and its
            // text then stays selected (blue) even when the combo is not focused.
            if (c is TextBoxBase || c is ListView || c is TreeView || c is ListBox || c is DataGridView)
            {
                c.Font = Segoe(orig, orig.Size); // same line height, row/item sizes unchanged
                return;
            }
            if (!(c is Label || c is ButtonBase) || string.IsNullOrEmpty(c.Text)) return;

            int limit = RightLimit(c);
            Size origSize = c.Size;
            foreach (float step in SizeSteps)
            {
                c.Font = Segoe(orig, orig.Size + step);
                if (Fits(c, limit)) return;
            }
            c.Font = orig;
            if (!c.AutoSize) c.Size = origSize;
        }

        static readonly MethodInfo GetStateMethod =
            typeof(Control).GetMethod("GetState", BindingFlags.NonPublic | BindingFlags.Instance, null, new[] { typeof(int) }, null);

        // Own Visible flag, independent of whether the parent (e.g. an inactive tab page) is shown.
        internal static bool OwnVisible(Control c)
        {
            return GetStateMethod == null ? c.Visible : (bool)GetStateMethod.Invoke(c, new object[] { 0x2 });
        }

        // ---------- translation of text controls ----------
        // Labels, check boxes, group captions and window titles are drawn by Windows, so their Text
        // itself is replaced. [original, shown] is kept per control so the skin's own change is not
        // taken for a new text from the game.
        static readonly ConditionalWeakTable<Control, string[]> ShownText = new ConditionalWeakTable<Control, string[]>();

        // The game's own (English) text of a control whose Text the skin replaced.
        public static string OriginalText(Control c)
        {
            string[] st;
            return ShownText.TryGetValue(c, out st) && c.Text == st[1] ? st[0] : c.Text;
        }

        public static string Context(Control c)
        {
            Form f = c as Form ?? c.FindForm();
            return f != null && f.Name.Length > 0 ? f.Name : null;
        }

        public static bool FitsLine(string s, Font font, int width)
        {
            return TextRenderer.MeasureText(s, font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width <= width;
        }

        static void ReadOnlyText(TextBoxBase tb)
        {
            string[] st;
            if (ShownText.TryGetValue(tb, out st) && tb.Text == st[1]) return; // our own change
            string original = tb.Text;
            ShownText.Remove(tb);
            // a description box holds fixed sentences, digits included ("100% is for normal settings");
            // other read-only boxes with digits hold game data and are not collected
            Collector.Record(tb, original, 0, null, tb.Name.IndexOf("Description", StringComparison.OrdinalIgnoreCase) >= 0);
            if (!Localization.Active || original.Length == 0) return;
            string shown = Localization.Translate(Context(tb), original);
            if (shown == original) return;
            ShownText.Add(tb, new[] { original, shown });
            tb.Text = shown;
        }

        // Descriptions the game builds line by line: the class summary and component details in the
        // class design window, the details in Create Research Project, the ship and class summaries
        // in the fleet window. Players copy them to the forum, so they can stay English
        // (--no-descriptions, "Translate descriptions" in the launcher settings).
        public static bool DescriptionsOn = true;
        static readonly HashSet<string> DescriptionBoxes = new HashSet<string>
            { "txtSummary", "txtComponentDetail", "txtDetails", "txtShipSummary", "txtClassDisplay", "txtDesignErrors" };

        static void DescriptionText(TextBoxBase tb)
        {
            string[] st;
            if (ShownText.TryGetValue(tb, out st) && tb.Text == st[1]) return; // our own change
            string original = tb.Text;
            ShownText.Remove(tb);
            if (Collector.Enabled)
                foreach (string line in original.Split('\n'))
                    if (line.Trim().Length > 0) Collector.RecordLabelGroups(tb, line.TrimEnd('\r'));
            // the design errors are always translated: hints for the player, not text for the forum
            if (!Localization.Active || (!DescriptionsOn && tb.Name != "txtDesignErrors") || original.Length == 0) return;
            string shown = Localization.TranslateLines(Context(tb), original);
            if (shown == original) return;
            ShownText.Add(tb, new[] { original, shown });
            int start = tb.SelectionStart;
            tb.Text = shown;
            tb.SelectionStart = Math.Min(start, shown.Length);
        }

        public const string TitleMark = "   (Aurora Translate Skin)";

        static void OnText(Control c)
        {
            string[] st;
            if (ShownText.TryGetValue(c, out st) && c.Text == st[1]) return; // our own change
            if (c is TabPage)
            {
                // Tab captions get the full translation in their Text, so Windows sizes the tabs
                // for it (wrapping to more rows if needed). Collected when drawn (DrawTabItems).
                if (!Localization.Active) return;
                string orig = c.Text, tr = Localization.Translate(Context(c), orig);
                ShownText.Remove(c);
                if (tr == orig) return;
                ShownText.Add(c, new[] { orig, tr });
                c.Text = tr;
                return;
            }
            if (c is Form) Collector.Record(c, c.Text, 0, null);
            else Collector.Record(c, c.Text, TextWidth(c), c.Font);
            if (!Localization.Active && !(c is Form)) return;

            string original = c.Text;
            string shown;
            if (c is Form) shown = (Localization.Active ? Localization.TranslateBuilt(Context(c), original) : original) + TitleMark;
            else
            {
                int width = TextWidth(c);
                bool multiLine = !c.AutoSize && !(c is GroupBox) &&
                                 c.Height >= 2 * TextRenderer.MeasureText("Ag", c.Font).Height;
                shown = Localization.Translate(Context(c), original, v => multiLine
                    ? TextRenderer.MeasureText(v, c.Font, new Size(width, int.MaxValue),
                          TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height <= c.Height
                    : FitsLine(v, c.Font, width));
                // labels built in code ("Sol System     Orbiting Earth"): group by group
                if (shown == original && c is Label)
                {
                    Collector.RecordLabelGroups(c, original);
                    shown = Localization.TranslateLabel(Context(c), original);
                }
                if (c is Label) shown = Localization.Dates(shown);
            }
            ShownText.Remove(c);
            if (shown == original) return;
            ShownText.Add(c, new[] { original, shown });
            c.Text = shown;
        }

        // Space a label / check box / group caption has for its text.
        static int TextWidth(Control c)
        {
            int width;
            if (c is GroupBox) width = c.Width - 16;
            else if (c.AutoSize && c.Parent is FlowLayoutPanel) width = FlowCellWidth(c);
            else if (c.AutoSize) width = RightLimit(c) - c.Left;
            else width = c.Width;
            if (c is CheckBox || c is RadioButton) width -= 18; // glyph + gap
            return Math.Max(width, 1);
        }

        static bool Fits(Control c, int limit)
        {
            if (c.AutoSize)
                return c.Left + c.GetPreferredSize(Size.Empty).Width <= limit;

            Size pref = c.GetPreferredSize(new Size(c.Width, 0));
            if (pref.Height > c.Height + 1) return false; // label had to wrap
            if (pref.Width <= c.Width) return true;
            if (!(c is Button) && c.Left + pref.Width <= limit)
            {
                c.Width = pref.Width; // grow into free space on the right
                return true;
            }
            return false;
        }

        // In a flow layout a wider caption pushes the following columns/items (the tactical map's
        // check-box columns slid out of the sidebar): a translation must keep the current cell,
        // i.e. for top-down flows the width of the widest item in the same column.
        // The cell may still grow by the free space between the rightmost item (of the flow for
        // columns, of the row for rows) and the visible edge.
        // The free space is shared equally between the columns / the items of the row: whether or not
        // the layout is redone between translations, their growth together stays within the edge
        // (giving every column the whole free space pushed the last one out again).
        static int FlowCellWidth(Control c)
        {
            var flow = (FlowLayoutPanel)c.Parent;
            bool columns = flow.FlowDirection == FlowDirection.TopDown || flow.FlowDirection == FlowDirection.BottomUp;
            List<Control> items = flow.Controls.Cast<Control>()
                .Where(s => s.Visible && (columns || (s.Top < c.Bottom && s.Bottom > c.Top))).ToList();
            if (!items.Contains(c)) items.Add(c);
            int edge = VisibleWidth(flow) - flow.Padding.Right;
            int right = items.Max(s => s.Right + s.Margin.Right);
            int free = Math.Max(0, edge - right);
            int width;
            if (!columns) width = c.Width + free / items.Count;
            else
            {
                int groups = items.Select(s => s.Left).Distinct().Count();
                int cell = items.Where(s => Math.Abs(s.Left - c.Left) <= 2).Max(s => s.Width);
                width = cell + free / Math.Max(1, groups);
            }
            // never past the visible edge (an untranslated neighbour may already stick out)
            return Math.Min(width, edge - c.Left);
        }

        // Width of a container's client area that is actually shown: a container may be wider than
        // what its own parents show (the tactical map's sidebar groups are cut by the panel).
        static int VisibleWidth(Control parent)
        {
            int limit = parent.ClientSize.Width, offset = 0;
            for (Control p = parent; p.Parent != null && !(p is Form); p = p.Parent)
            {
                offset += p.Left;
                limit = Math.Min(limit, p.Parent.ClientSize.Width - offset);
            }
            return limit;
        }

        // Right edge a control may grow to: the parent's visible edge or the nearest sibling on its row.
        static int RightLimit(Control c)
        {
            Control parent = c.Parent;
            if (parent == null) return int.MaxValue;
            int limit = VisibleWidth(parent);
            foreach (Control s in parent.Controls)
            {
                if (s == c) continue;
                bool sameRow = s.Top < c.Bottom && s.Bottom > c.Top;
                if (sameRow && s.Left >= c.Left + 4) limit = Math.Min(limit, s.Left - 2);
            }
            return limit;
        }

        static Font TabFont(TabControl t, Graphics g, string text, Rectangle r)
        {
            if (!ReplaceFonts || t.Font.Name != OrigFamily) return t.Font;
            foreach (float step in SizeSteps)
            {
                Font f = Segoe(t.Font, t.Font.Size + step);
                if (TextRenderer.MeasureText(g, text, f, r.Size, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width <= r.Width - 4) return f;
            }
            return t.Font;
        }

        static void Theme(Control c, string theme)
        {
            if (c.IsHandleCreated) SetWindowTheme(c.Handle, theme, null);
            c.HandleCreated += delegate { SetWindowTheme(c.Handle, theme, null); };
        }

        public static void DarkScrollBars(Control c) { Theme(c, "DarkMode_Explorer"); }

        // ---------- tooltips ----------
        // The game's hints live in ToolTip components held in fields of the window's class (not in
        // the controls). Their text is only shown, never read by the game, so it is replaced with
        // the translation; the English original is kept for collecting and for later passes.

        static readonly ConditionalWeakTable<ToolTip, Dictionary<Control, string>> TipOriginals =
            new ConditionalWeakTable<ToolTip, Dictionary<Control, string>>();

        static readonly ConditionalWeakTable<Form, List<ToolTip>> FormTips = new ConditionalWeakTable<Form, List<ToolTip>>();
        static readonly PropertyInfo EventsProperty = typeof(System.ComponentModel.Component).GetProperty("Events", BindingFlags.Instance | BindingFlags.NonPublic);

        /// <summary>The ToolTip components of a window: in its fields, in its components container,
        /// or (created without either) found through the events they hook on the controls.</summary>
        public static List<ToolTip> ToolTipsOf(Form f)
        {
            List<ToolTip> cached;
            if (FormTips.TryGetValue(f, out cached)) return cached;
            var list = new List<ToolTip>();
            Action<object> add = o => { var tip = o as ToolTip; if (tip != null && !list.Contains(tip)) list.Add(tip); };
            for (Type t = f.GetType(); t != null && t != typeof(Form); t = t.BaseType)
                foreach (FieldInfo fi in t.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly))
                {
                    object v = fi.GetValue(f);
                    add(v);
                    var container = v as System.ComponentModel.IContainer;
                    if (container != null) foreach (System.ComponentModel.IComponent comp in container.Components) add(comp);
                }
            FindTipsInEvents(f, add);
            if (list.Count > 0) FormTips.Add(f, list);   // not cached while empty: tooltips may be created later
            return list;
        }

        static void FindTipsInEvents(Control c, Action<object> add)
        {
            try
            {
                var events = EventsProperty.GetValue(c, null) as System.ComponentModel.EventHandlerList;
                if (events != null)
                {
                    // EventHandlerList is a linked list of entries (key, handler, next)
                    FieldInfo head = typeof(System.ComponentModel.EventHandlerList).GetField("head", BindingFlags.Instance | BindingFlags.NonPublic);
                    object entry = head != null ? head.GetValue(events) : null;
                    while (entry != null)
                    {
                        Type et = entry.GetType();
                        var handler = et.GetField("handler", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(entry) as Delegate;
                        if (handler != null) foreach (Delegate d in handler.GetInvocationList()) add(d.Target);
                        entry = et.GetField("next", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(entry);
                    }
                }
            }
            catch (Exception ex) { Log("tooltip search: " + ex.Message); }
            foreach (Control child in c.Controls) FindTipsInEvents(child, add);
        }

        public static string OriginalToolTip(ToolTip tip, Control c)
        {
            Dictionary<Control, string> orig;
            string s;
            if (TipOriginals.TryGetValue(tip, out orig) && orig.TryGetValue(c, out s)) return s;
            return tip.GetToolTip(c);
        }

        static void TranslateToolTips(Form f)
        {
            try
            {
                List<ToolTip> tips = ToolTipsOf(f);
                if (tips.Count > 0) Log("tooltips: " + f.Name + " has " + tips.Count);
                foreach (ToolTip tip in tips)
                {
                    Dictionary<Control, string> orig = TipOriginals.GetOrCreateValue(tip);
                    TranslateToolTips(f, tip, orig);
                }
            }
            catch (Exception ex) { Log("tooltips: " + ex.Message); }
        }

        static void TranslateToolTips(Control c, ToolTip tip, Dictionary<Control, string> orig)
        {
            string current = tip.GetToolTip(c);
            if (!string.IsNullOrEmpty(current))
            {
                string en;
                // keep the English: a text the game set again (or a new one) replaces the stored original
                if (!orig.TryGetValue(c, out en) || (current != en && current != Localization.Translate(Context(c), en))) { en = current; orig[c] = en; }
                string tr = Localization.Translate(Context(c), en);
                if (tr != current) tip.SetToolTip(c, tr);
            }
            foreach (Control child in c.Controls) TranslateToolTips(child, tip, orig);
        }

        public static void DarkTitleBarOf(Form f) { DarkTitleBar(f); }

        static void DarkTitleBar(Form f)
        {
            IntPtr h = f.Handle;
            int on = 1;
            DwmSetWindowAttribute(h, DWMWA_USE_IMMERSIVE_DARK_MODE, ref on, 4);
            int caption = Palette.ToColorRef(Palette.Panel);
            int text = Palette.ToColorRef(Palette.Text);
            int border = Palette.ToColorRef(Palette.Border);
            DwmSetWindowAttribute(h, DWMWA_CAPTION_COLOR, ref caption, 4);
            DwmSetWindowAttribute(h, DWMWA_TEXT_COLOR, ref text, 4);
            DwmSetWindowAttribute(h, DWMWA_BORDER_COLOR, ref border, 4);
        }

        // ---------- tabs ----------
        static readonly ConditionalWeakTable<TabControl, int[]> HotTab = new ConditionalWeakTable<TabControl, int[]>();

        static void StyleTabs(TabControl t)
        {
            // The original layout, before anything below changes it (switching to multi-row
            // recreates the window, and the captions get translated right after).
            int origRows = !t.Multiline ? 1 : t.IsHandleCreated ? TabRows(t) : 1;
            int origTop = t.IsHandleCreated ? t.DisplayRectangle.Top : 0;

            SetStyleMethod.Invoke(t, new object[] {
                ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true });
            NoDoubleBuffer(t);
            // The themed control paints its own (light) hover tab straight to the screen, bypassing
            // WM_PAINT: a white flash plus a strip above the tab. The skin paints the tabs fully,
            // so the theme is switched off for the tab control.
            if (t.IsHandleCreated) SetWindowTheme(t.Handle, "", "");
            t.HandleCreated += delegate { SetWindowTheme(t.Handle, "", ""); };
            HotTab.Add(t, new[] { -1 });
            t.Paint += PaintTabs;
            // Translated captions are wider; a single-row control would then show scroll arrows,
            // which the overlay below covers. Multi-row wraps instead (one row looks the same).
            if (Localization.Active && ReplaceFonts && t.Font.Name == OrigFamily && HasTranslatedTab(t))
            {
                // Windows sizes tabs with the control's font (MS Sans Serif, whose Cyrillic is much
                // wider) while the skin draws Segoe UI: tabs would get wide gaps around the text.
                // Give the native control the drawing font, for tab sizing only (WM_SETFONT does not
                // touch WinForms' ambient font of the pages).
                if (t.IsHandleCreated) SetNativeFont(t);
                t.HandleCreated += delegate { SetNativeFont(t); };
            }
            if (Localization.Active && !t.Multiline)
            {
                SwitchedToMultiline.Add(t, Mark);
                t.Multiline = true;
                // Multi-row tab controls stretch tabs to fill each row; the game's single-row
                // control did not, so keep them at their natural width.
                if (t.IsHandleCreated) RaggedRight(t);
                t.HandleCreated += delegate { RaggedRight(t); };
            }
            if (Localization.Active)
            {
                // The tab pages (children) are translated right after this; then make the strip
                // fit the original number of rows again (see FitTabRows).
                MethodInvoker fit = delegate { FitTabRows(t, origRows, origTop); };
                if (t.IsHandleCreated) t.BeginInvoke(fit);
                else t.HandleCreated += delegate { t.BeginInvoke(fit); };
            }
            if (t.Alignment == TabAlignment.Top)
            {
                // Even unthemed, the native control still paints classic (white) tab frames
                // straight to the screen on hover, click and tab switch. A child window over the
                // tab strip takes over painting and input there; the native strip under it is
                // clipped away and can never show.
                // The same happens to the classic frame around the page when part of the window
                // is exposed (e.g. dragged back on screen), so all four sides are covered.
                foreach (TabOverlay.Edge edge in new[] { TabOverlay.Edge.Top, TabOverlay.Edge.Left,
                                                         TabOverlay.Edge.Right, TabOverlay.Edge.Bottom })
                {
                    var overlay = new TabOverlay(t, edge);
                    if (t.IsHandleCreated) overlay.Attach();
                    t.HandleCreated += delegate { overlay.Attach(); };
                }
            }
            else
            {
                t.MouseMove += delegate(object s, MouseEventArgs e) { SetHot(t, TabAt(t, e.Location)); };
                t.MouseLeave += delegate { SetHot(t, -1); };
            }
            t.Invalidate();
        }

        // The game lays tab pages out for their original height, so extra tab rows from longer
        // translated captions cut off the bottom of the pages. In order:
        //  1. shorter translation variants, widest tab first, until the rows are back to the original;
        //  2. a taller window by the lost height, if the tab control grows with it and it still fits
        //     the screen;
        //  3. otherwise leave it and log which window's tabs need shorter variants.
        static void FitTabRows(TabControl t, int origRows, int origTop)
        {
            try
            {
                if (Dump) Log("tab fit " + t.Name + ": rows " + origRows + " -> " + TabRows(t) + ", style=0x" + GetWindowLong32(t.Handle, GWL_STYLE).ToString("X"));
                if (t.IsDisposed || TabRows(t) <= origRows) return;
                string ctx = Context(t);

                // 1. Shorter variants.
                var level = new Dictionary<TabPage, int>();
                while (TabRows(t) > origRows)
                {
                    TabPage widest = null;
                    int widestWidth = -1;
                    foreach (TabPage p in t.TabPages)
                    {
                        string orig = OriginalText(p);
                        string msgstr = Localization.Lookup(ctx, orig);
                        if (msgstr == null) continue;
                        int lv; level.TryGetValue(p, out lv);
                        if (lv + 1 >= Localization.Variants(msgstr).Count) continue; // already the shortest
                        int w = TextRenderer.MeasureText(p.Text, t.Font).Width;
                        if (w > widestWidth) { widestWidth = w; widest = p; }
                    }
                    if (widest == null) break;
                    int next; level.TryGetValue(widest, out next); next++;
                    level[widest] = next;
                    string original = OriginalText(widest);
                    SetShownText(widest, original, Localization.Variants(Localization.Lookup(ctx, original))[next]);
                }
                if (Dump) Log("tab fit " + t.Name + ": after shorter variants rows=" + TabRows(t));
                if (TabRows(t) <= origRows)
                {
                    // Multi-row mode was only a safety net (and it stretches tabs to the full row
                    // width): back to single-row if that is what the game had.
                    if (origRows == 1 && SwitchedToMultiline.TryGetValue(t, out _dummy)) t.Multiline = false;
                    return;
                }

                // 2. Taller window.
                int lost = t.DisplayRectangle.Top - origTop;
                Form form = t.FindForm();
                bool growsWithForm = t.Dock == DockStyle.Fill || t.Dock == DockStyle.Bottom || t.Dock == DockStyle.Left ||
                                     t.Dock == DockStyle.Right || (t.Anchor & AnchorStyles.Bottom) != 0;
                if (lost > 0 && form != null && growsWithForm && form.WindowState == FormWindowState.Normal &&
                    form.Height + lost <= Screen.FromControl(form).WorkingArea.Height)
                {
                    form.Height += lost;
                    FitToScreen(form);
                    return;
                }

                // 3. Give up, tell the translator.
                Log("tabs need shorter translations: [" + ctx + "] " + t.Name + " has " + TabRows(t) +
                    " rows instead of " + origRows + " (page bottom cut by " + lost + "px)");
            }
            catch (Exception ex) { Log("tab fit: " + ex.Message); }
        }

        [DllImport("user32.dll", EntryPoint = "GetWindowLong")] static extern int GetWindowLong32(IntPtr h, int index);
        [DllImport("user32.dll", EntryPoint = "SetWindowLong")] static extern int SetWindowLong32(IntPtr h, int index, int value);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint flags);
        const int GWL_STYLE = -16, TCS_RAGGEDRIGHT = 0x0800;

        static void RaggedRight(TabControl t)
        {
            int style = GetWindowLong32(t.Handle, GWL_STYLE);
            if (Dump) Log("ragged " + t.Name + ": style=0x" + style.ToString("X"));
            if ((style & TCS_RAGGEDRIGHT) != 0) return;
            SetWindowLong32(t.Handle, GWL_STYLE, style | TCS_RAGGEDRIGHT);
            // SWP_NOSIZE | SWP_NOMOVE | SWP_NOZORDER | SWP_FRAMECHANGED: re-lay out the tabs.
            SetWindowPos(t.Handle, IntPtr.Zero, 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0004 | 0x0020);
            t.Invalidate(true);
        }

        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
        static readonly Dictionary<string, IntPtr> NativeFonts = new Dictionary<string, IntPtr>(); // HFONTs live for the process

        // Only tab controls that actually show translated captions get the drawing font for sizing;
        // with English captions only, the wider Segoe UI would just add rows.
        static bool HasTranslatedTab(TabControl t)
        {
            string ctx = Context(t);
            foreach (TabPage p in t.TabPages)
                if (Localization.Lookup(ctx, OriginalText(p)) != null) return true;
            return false;
        }

        static void SetNativeFont(TabControl t)
        {
            Font f = Segoe(t.Font, t.Font.Size);
            string key = f.Size + "|" + (int)f.Style;
            IntPtr hfont;
            if (!NativeFonts.TryGetValue(key, out hfont)) { hfont = f.ToHfont(); NativeFonts[key] = hfont; }
            SendMessage(t.Handle, 0x0030 /* WM_SETFONT */, hfont, (IntPtr)1);
        }

        static readonly ConditionalWeakTable<TabControl, object> SwitchedToMultiline = new ConditionalWeakTable<TabControl, object>();
        static object _dummy;

        // Rows of tabs, from the tab rectangles themselves (asking for an item rectangle makes the
        // native control re-lay out first; RowCount can be stale right after a caption change).
        static int TabRows(TabControl t)
        {
            var tops = new HashSet<int>();
            for (int i = 0; i < t.TabCount; i++) tops.Add(t.GetTabRect(i).Top);
            return Math.Max(tops.Count, 1);
        }

        static void SetShownText(Control c, string original, string shown)
        {
            ShownText.Remove(c);
            ShownText.Add(c, new[] { original, shown });
            c.Text = shown;
        }

        public static int TabAt(TabControl t, Point p)
        {
            for (int i = 0; i < t.TabCount; i++)
                if (t.GetTabRect(i).Contains(p)) return i;
            return -1;
        }

        static void SetHot(TabControl t, int index)
        {
            int[] hot = HotTab.GetOrCreateValue(t);
            if (hot.Length == 0) hot = new[] { -1 };
            if (hot[0] == index) return;
            int old = hot[0];
            hot[0] = index;
            // Repaint only the two tabs involved: without a double buffer (needed for crisp text
            // at high DPI) a full repaint on every hover change flickers.
            InvalidateTab(t, old);
            InvalidateTab(t, index);
        }

        static void InvalidateTab(TabControl t, int index)
        {
            if (index < 0 || index >= t.TabCount) return;
            Rectangle r = t.GetTabRect(index);
            r.Inflate(2, 3); // native selected/hot tabs extend past GetTabRect
            t.Invalidate(r);
        }

        static void PaintTabs(object sender, PaintEventArgs e)
        {
            var t = (TabControl)sender;
            Graphics g = e.Graphics;

            int[] hotArr;
            int hot = HotTab.TryGetValue(t, out hotArr) && hotArr.Length > 0 ? hotArr[0] : -1;

            // Fill everything except the page area (the TabPage paints that itself), so a repaint
            // never flashes the page content.
            Rectangle page = t.DisplayRectangle;
            using (var bg = new Region(e.ClipRectangle))
            using (var brush = new SolidBrush(Palette.Bg))
            {
                bg.Exclude(page);
                g.FillRegion(brush, bg);
            }
            page.Inflate(1, 1);
            using (var pen = new Pen(Palette.Border)) g.DrawRectangle(pen, page);
            DrawTabItems(g, t, hot);
        }

        public static void DrawTabItems(Graphics g, TabControl t, int hot)
        {
            const TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                                          TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix |
                                          TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
            for (int i = 0; i < t.TabCount; i++)
            {
                Rectangle r = t.GetTabRect(i);
                bool selected = i == t.SelectedIndex;
                Color fill = selected ? Palette.Panel : (i == hot ? Palette.Hover : Palette.Bg);
                using (var b = new SolidBrush(fill)) g.FillRectangle(b, r);
                if (selected)
                    using (var b = new SolidBrush(Palette.Accent))
                        g.FillRectangle(b, r.Left, r.Bottom - 2, r.Width, 2);
                TabPage page = t.TabPages[i];
                string text = page.Text, original = OriginalText(page);
                Font font = TabFont(t, g, text, r);
                // Translated captions are already in page.Text and Windows sized the tab for them, so
                // only the English width is a real limit worth collecting.
                Collector.Record(page, original, text == original ? r.Width - 4 : 0, font);
                // Tab captions are translated in page.Text (OnText / FitTabRows); draw what is there.
                string shown = text;
                TextRenderer.DrawText(g, shown, font, r, selected ? Palette.Text : Palette.Muted, flags);
            }
        }

        // ---------- log ----------
        static int _logCount;
        public static void Log(string msg)
        {
            if (_logCount++ > (Dump ? 200000 : 3000)) return; // a full --dump of many windows is large
            try
            {
                File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AuroraSkin.log"),
                    DateTime.Now.ToString("s") + " " + msg + Environment.NewLine);
            }
            catch { }
        }
    }

    // Paints a combo box's frame and drop-down button (WinForms' flat combo paints the button with
    // light system colours). The edit part of an editable combo is a child window and paints itself.
    sealed class ComboPainter : NativeWindow
    {
        const int WM_PAINT = 0x000F, WM_NCDESTROY = 0x0082;

        [StructLayout(LayoutKind.Sequential)]
        struct PAINTSTRUCT
        {
            public IntPtr hdc; public bool fErase; public int left, top, right, bottom;
            public bool fRestore; public bool fIncUpdate;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] rgbReserved;
        }
        [DllImport("user32.dll")] static extern IntPtr BeginPaint(IntPtr hwnd, out PAINTSTRUCT ps);
        [DllImport("user32.dll")] static extern bool EndPaint(IntPtr hwnd, ref PAINTSTRUCT ps);

        readonly ComboBox _c;
        bool _hot;

        ComboPainter(ComboBox c) { _c = c; }

        public static void Attach(ComboBox c)
        {
            if (c.DrawMode != DrawMode.Normal) return; // the game draws it itself (the skin's own owner-draw is set after this)
            var p = new ComboPainter(c);
            if (c.IsHandleCreated) p.AssignHandle(c.Handle);
            c.HandleCreated += delegate { if (p.Handle != IntPtr.Zero) p.ReleaseHandle(); p.AssignHandle(c.Handle); };
            c.MouseEnter += delegate { p._hot = true; c.Invalidate(); };
            c.MouseLeave += delegate { p._hot = false; c.Invalidate(); };
            c.EnabledChanged += delegate { c.Invalidate(); };
            c.Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_PAINT)
            {
                PAINTSTRUCT ps;
                IntPtr hdc = BeginPaint(m.HWnd, out ps);
                try { using (Graphics g = Graphics.FromHdc(hdc)) Paint(g); }
                catch (Exception ex) { Skin.Log("combo paint: " + ex.Message); }
                finally { EndPaint(m.HWnd, ref ps); }
                m.Result = IntPtr.Zero;
                return;
            }
            base.WndProc(ref m);
            if (m.Msg == WM_NCDESTROY) ReleaseHandle();
        }

        void Paint(Graphics g)
        {
            Rectangle r = new Rectangle(Point.Empty, _c.ClientSize);
            int bw = SystemInformation.VerticalScrollBarWidth;
            var button = new Rectangle(r.Right - bw - 1, 1, bw, r.Height - 2);

            using (var b = new SolidBrush(_c.BackColor)) g.FillRectangle(b, r);
            using (var b = new SolidBrush(_hot && _c.Enabled ? Palette.Hover : Palette.Panel)) g.FillRectangle(b, button);
            using (var pen = new Pen(_c.Focused ? Palette.Accent : Palette.Border))
                g.DrawRectangle(pen, 0, 0, r.Width - 1, r.Height - 1);

            // Chevron.
            int cx = button.Left + button.Width / 2, cy = button.Top + button.Height / 2;
            using (var pen = new Pen(_c.Enabled ? Palette.Text : Palette.Muted, 1.5f))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.DrawLines(pen, new[] { new PointF(cx - 3.5f, cy - 1.5f), new PointF(cx, cy + 2f), new PointF(cx + 3.5f, cy - 1.5f) });
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.Default;
            }

            if (_c.DropDownStyle == ComboBoxStyle.DropDownList)
            {
                var text = new Rectangle(3, 1, button.Left - 4, r.Height - 2);
                bool focus = _c.Focused && !_c.DroppedDown;
                if (focus) using (var b = new SolidBrush(Palette.RowSel)) g.FillRectangle(b, text);
                string shown = _c.SelectedIndex >= 0 ? Localization.TranslateBuilt(Skin.Context(_c), _c.GetItemText(_c.SelectedItem), v => Skin.FitsLine(v, _c.Font, text.Width)) : _c.Text;
                TextRenderer.DrawText(g, shown, _c.Font, text, _c.Enabled ? _c.ForeColor : Palette.Muted,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix |
                    TextFormatFlags.EndEllipsis);
            }
        }
    }

    // Repaints the 1-2 px non-client border of text boxes and lists (drawn white by the system).
    sealed class BorderPainter : NativeWindow
    {
        const int WM_NCPAINT = 0x0085, WM_NCDESTROY = 0x0082;
        [DllImport("user32.dll")] static extern IntPtr GetWindowDC(IntPtr hwnd);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hwnd, out RECT r);
        [StructLayout(LayoutKind.Sequential)] struct RECT { public int L, T, R, B; }

        readonly Control _c;
        bool _logged;
        BorderPainter(Control c) { _c = c; }

        public static void Attach(Control c)
        {
            var p = new BorderPainter(c);
            if (c.IsHandleCreated) p.AssignHandle(c.Handle);
            c.HandleCreated += delegate { if (p.Handle != IntPtr.Zero) p.ReleaseHandle(); p.AssignHandle(c.Handle); };
        }

        int BorderWidth()
        {
            var tb = _c as TextBoxBase;
            if (tb != null) return tb.BorderStyle == BorderStyle.Fixed3D ? 2 : tb.BorderStyle == BorderStyle.FixedSingle ? 1 : 0;
            var lb = _c as ListBox;
            if (lb != null) return lb.BorderStyle == BorderStyle.Fixed3D ? 2 : lb.BorderStyle == BorderStyle.FixedSingle ? 1 : 0;
            return 0;
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_NCPAINT)
            {
                int w = BorderWidth();
                if (Skin.Dump && !_logged) { _logged = true; Skin.Log("ncpaint " + _c.Name + " width=" + w); }
                if (w > 0)
                {
                    IntPtr hdc = GetWindowDC(m.HWnd);
                    try
                    {
                        RECT wr; GetWindowRect(m.HWnd, out wr);
                        using (Graphics g = Graphics.FromHdc(hdc))
                        {
                            int width = wr.R - wr.L, height = wr.B - wr.T;
                            using (var pen = new Pen(Palette.Border)) g.DrawRectangle(pen, 0, 0, width - 1, height - 1);
                            if (w > 1) using (var pen = new Pen(_c.BackColor)) g.DrawRectangle(pen, 1, 1, width - 3, height - 3);
                        }
                    }
                    catch (Exception ex) { Skin.Log("border paint: " + ex.Message); }
                    finally { ReleaseDC(m.HWnd, hdc); }
                }
            }
            else if (m.Msg == WM_NCDESTROY) ReleaseHandle();
        }
    }

    // Paints check boxes and radio buttons (box/circle + caption) straight to the window DC, bypassing
    // WinForms' renderer: unbuffered in GDI-scaled mode it mis-measures the caption (uneven gaps,
    // clipped text), buffered the text is blurry. Input and state changes stay with WinForms/the game.
    sealed class CheckPainter : NativeWindow
    {
        const int WM_PAINT = 0x000F, WM_ERASEBKGND = 0x0014, WM_NCDESTROY = 0x0082;
        const int Box = 13, Gap = 4;

        [StructLayout(LayoutKind.Sequential)]
        struct PAINTSTRUCT
        {
            public IntPtr hdc; public bool fErase; public int left, top, right, bottom;
            public bool fRestore; public bool fIncUpdate;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] rgbReserved;
        }
        [DllImport("user32.dll")] static extern IntPtr BeginPaint(IntPtr hwnd, out PAINTSTRUCT ps);
        [DllImport("user32.dll")] static extern bool EndPaint(IntPtr hwnd, ref PAINTSTRUCT ps);

        static readonly Color BoxBorder = Color.FromArgb(0x6B, 0x6F, 0x76);

        readonly ButtonBase _c;
        bool _hot, _down;

        CheckPainter(ButtonBase c) { _c = c; }

        public static void Attach(ButtonBase c)
        {
            var cb = c as CheckBox;
            var rb = c as RadioButton;
            if (c.Image != null || c.BackgroundImage != null) return;
            if ((cb != null && cb.Appearance != Appearance.Normal) || (rb != null && rb.Appearance != Appearance.Normal)) return;

            var p = new CheckPainter(c);
            if (c.IsHandleCreated) p.AssignHandle(c.Handle);
            c.HandleCreated += delegate { if (p.Handle != IntPtr.Zero) p.ReleaseHandle(); p.AssignHandle(c.Handle); };
            c.MouseEnter += delegate { p._hot = true; c.Invalidate(); };
            c.MouseLeave += delegate { p._hot = false; p._down = false; c.Invalidate(); };
            c.MouseDown += delegate(object s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) { p._down = true; c.Invalidate(); } };
            c.MouseUp += delegate { p._down = false; c.Invalidate(); };
            c.EnabledChanged += delegate { c.Invalidate(); };
            c.TextChanged += delegate { c.Invalidate(); };
            if (cb != null) cb.CheckStateChanged += delegate { c.Invalidate(); };
            if (rb != null) rb.CheckedChanged += delegate { c.Invalidate(); };
            c.Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_ERASEBKGND) { m.Result = (IntPtr)1; return; }
            if (m.Msg == WM_PAINT)
            {
                PAINTSTRUCT ps;
                IntPtr hdc = BeginPaint(m.HWnd, out ps);
                try { using (Graphics g = Graphics.FromHdc(hdc)) Paint(g); }
                catch (Exception ex) { Skin.Log("check paint: " + ex.Message); }
                finally { EndPaint(m.HWnd, ref ps); }
                m.Result = IntPtr.Zero;
                return;
            }
            base.WndProc(ref m);
            if (m.Msg == WM_NCDESTROY) ReleaseHandle();
        }

        void Paint(Graphics g)
        {
            Rectangle client = new Rectangle(Point.Empty, _c.ClientSize);
            Color back = _c.BackColor.A == 0 && _c.Parent != null ? _c.Parent.BackColor : _c.BackColor;
            using (var b = new SolidBrush(back)) g.FillRectangle(b, client);

            Rectangle inner = new Rectangle(client.X + _c.Padding.Left, client.Y + _c.Padding.Top,
                                            client.Width - _c.Padding.Horizontal, client.Height - _c.Padding.Vertical);
            var cb = _c as CheckBox;
            ContentAlignment checkAlign = cb != null ? cb.CheckAlign : ((RadioButton)_c).CheckAlign;

            // Box position from CheckAlign.
            int bx, by;
            if (IsRight(checkAlign)) bx = inner.Right - Box;
            else if (IsCenter(checkAlign)) bx = inner.Left + (inner.Width - Box) / 2;
            else bx = inner.Left;
            if (IsTop(checkAlign)) by = inner.Top + 1;
            else if (IsBottom(checkAlign)) by = inner.Bottom - Box - 1;
            else by = inner.Top + (inner.Height - Box) / 2;
            var box = new Rectangle(bx, by, Box, Box);

            bool on = cb != null ? cb.CheckState != CheckState.Unchecked : ((RadioButton)_c).Checked;
            bool indeterminate = cb != null && cb.CheckState == CheckState.Indeterminate;
            DrawBox(g, box, on, indeterminate, cb == null);

            // Caption next to the box (or the whole area when the box is centred).
            Rectangle text;
            if (IsCenter(checkAlign)) text = inner;
            else if (IsRight(checkAlign)) text = new Rectangle(inner.Left, inner.Top, bx - Gap - inner.Left, inner.Height);
            else text = new Rectangle(bx + Box + Gap, inner.Top, inner.Right - (bx + Box + Gap), inner.Height);
            if (text.Width <= 0 || string.IsNullOrEmpty(_c.Text)) return;

            // An auto-sized control is as wide as box + caption by design, so its horizontal text
            // alignment (often MiddleRight in Aurora) only means "next to the box". In GDI-scaled mode
            // WinForms measures it wider, and honouring Right would push the caption away from the box.
            ContentAlignment textAlign = _c.AutoSize ? VerticalOnly(_c.TextAlign) : _c.TextAlign;
            TextFormatFlags flags = Align(textAlign) | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            int line = TextRenderer.MeasureText("Ag", _c.Font).Height;
            flags |= text.Height >= 2 * line ? TextFormatFlags.WordBreak : TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            TextRenderer.DrawText(g, _c.Text, _c.Font, text, _c.Enabled ? _c.ForeColor : Palette.Muted, flags);
        }

        void DrawBox(Graphics g, Rectangle box, bool on, bool indeterminate, bool radio)
        {
            bool enabled = _c.Enabled;
            Color fill = !enabled ? (on ? Palette.Hover : Palette.Bg)
                       : on ? (_down ? Palette.Pressed : Palette.Accent)
                       : (_down ? Palette.Hover : Palette.Panel);
            Color border = !enabled ? Palette.Border
                         : on ? (_down ? Palette.Pressed : Palette.Accent)
                         : (_hot ? Palette.Text : BoxBorder);
            Color mark = enabled ? Color.White : Palette.Muted;

            var oldMode = g.SmoothingMode;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (radio)
            {
                using (var b = new SolidBrush(fill)) g.FillEllipse(b, box.X, box.Y, Box - 1, Box - 1);
                using (var p = new Pen(border)) g.DrawEllipse(p, box.X, box.Y, Box - 1, Box - 1);
                if (on) using (var b = new SolidBrush(mark)) g.FillEllipse(b, box.X + 3.5f, box.Y + 3.5f, Box - 8, Box - 8);
            }
            else
            {
                g.SmoothingMode = oldMode; // crisp square
                using (var b = new SolidBrush(fill)) g.FillRectangle(b, box.X, box.Y, Box - 1, Box - 1);
                using (var p = new Pen(border)) g.DrawRectangle(p, box.X, box.Y, Box - 2, Box - 2);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                if (indeterminate)
                    using (var b = new SolidBrush(mark)) g.FillRectangle(b, box.X + 3, box.Y + 5, Box - 7, 2);
                else if (on)
                    using (var p = new Pen(mark, 1.6f))
                        g.DrawLines(p, new[] { new PointF(box.X + 2.6f, box.Y + 6.2f), new PointF(box.X + 5.1f, box.Y + 8.7f),
                                               new PointF(box.X + 9.6f, box.Y + 3.4f) });
            }
            g.SmoothingMode = oldMode;
        }

        // Same vertical position, left-aligned.
        static ContentAlignment VerticalOnly(ContentAlignment a)
        {
            if (IsTop(a)) return ContentAlignment.TopLeft;
            if (IsBottom(a)) return ContentAlignment.BottomLeft;
            return ContentAlignment.MiddleLeft;
        }

        static bool IsRight(ContentAlignment a) { return (a & (ContentAlignment.TopRight | ContentAlignment.MiddleRight | ContentAlignment.BottomRight)) != 0; }
        static bool IsCenter(ContentAlignment a) { return (a & (ContentAlignment.TopCenter | ContentAlignment.MiddleCenter | ContentAlignment.BottomCenter)) != 0; }
        static bool IsTop(ContentAlignment a) { return (a & (ContentAlignment.TopLeft | ContentAlignment.TopCenter | ContentAlignment.TopRight)) != 0; }
        static bool IsBottom(ContentAlignment a) { return (a & (ContentAlignment.BottomLeft | ContentAlignment.BottomCenter | ContentAlignment.BottomRight)) != 0; }

        static TextFormatFlags Align(ContentAlignment a)
        {
            TextFormatFlags f = 0;
            if (IsCenter(a)) f |= TextFormatFlags.HorizontalCenter;
            else if (IsRight(a)) f |= TextFormatFlags.Right;
            if (IsTop(a)) f |= TextFormatFlags.Top;
            else if (IsBottom(a)) f |= TextFormatFlags.Bottom;
            else f |= TextFormatFlags.VerticalCenter;
            return f;
        }
    }

    // Paints a text button straight to the window DC with GDI, bypassing WinForms' button renderer.
    // Needed in GDI-scaled DPI mode: buffered painting blurs the text (a 1x bitmap is stretched),
    // and unbuffered WinForms flat buttons mis-measure and wrap text, spilling it outside.
    sealed class ButtonPainter : NativeWindow
    {
        const int WM_PAINT = 0x000F, WM_ERASEBKGND = 0x0014, WM_NCDESTROY = 0x0082;

        [StructLayout(LayoutKind.Sequential)]
        struct PAINTSTRUCT
        {
            public IntPtr hdc; public bool fErase; public int left, top, right, bottom;
            public bool fRestore; public bool fIncUpdate;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] rgbReserved;
        }
        [DllImport("user32.dll")] static extern IntPtr BeginPaint(IntPtr hwnd, out PAINTSTRUCT ps);
        [DllImport("user32.dll")] static extern bool EndPaint(IntPtr hwnd, ref PAINTSTRUCT ps);

        readonly Button _b;
        bool _hot, _down;

        ButtonPainter(Button b) { _b = b; }

        public static void Attach(Button b)
        {
            var p = new ButtonPainter(b);
            if (b.IsHandleCreated) p.AssignHandle(b.Handle);
            b.HandleCreated += delegate { if (p.Handle != IntPtr.Zero) p.ReleaseHandle(); p.AssignHandle(b.Handle); };
            b.MouseEnter += delegate { p._hot = true; b.Invalidate(); };
            b.MouseLeave += delegate { p._hot = false; p._down = false; b.Invalidate(); };
            b.MouseDown += delegate(object s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) { p._down = true; b.Invalidate(); } };
            b.MouseUp += delegate { p._down = false; b.Invalidate(); };
            b.EnabledChanged += delegate { b.Invalidate(); };
            b.TextChanged += delegate { b.Invalidate(); };
            b.Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_ERASEBKGND) { m.Result = (IntPtr)1; return; }
            if (m.Msg == WM_PAINT)
            {
                PAINTSTRUCT ps;
                IntPtr hdc = BeginPaint(m.HWnd, out ps);
                try { using (Graphics g = Graphics.FromHdc(hdc)) Paint(g); }
                catch (Exception ex) { Skin.Log("button paint: " + ex.Message); }
                finally { EndPaint(m.HWnd, ref ps); }
                m.Result = IntPtr.Zero;
                return;
            }
            base.WndProc(ref m);
            if (m.Msg == WM_NCDESTROY) ReleaseHandle();
        }

        void Paint(Graphics g)
        {
            Rectangle r = new Rectangle(Point.Empty, _b.ClientSize);
            Color bg = !_b.Enabled ? _b.BackColor
                     : _down && _hot ? _b.FlatAppearance.MouseDownBackColor
                     : _hot ? _b.FlatAppearance.MouseOverBackColor
                     : _b.BackColor;
            if (bg.IsEmpty || bg.A == 0) bg = _b.BackColor;
            using (var brush = new SolidBrush(bg)) g.FillRectangle(brush, r);

            int border = _b.FlatStyle == FlatStyle.Flat ? _b.FlatAppearance.BorderSize : 1;
            if (border > 0)
            {
                // The game marks a selected button (e.g. the current time increment / sub-pulse)
                // with a lighter border and sets the others to the background colour. Selected ->
                // accent; anything else -> the standard border, so unselected buttons stay uniform.
                Color gameColor = _b.FlatAppearance.BorderColor;
                bool selected = !gameColor.IsEmpty && gameColor.GetBrightness() > Palette.Border.GetBrightness() + 0.05f;
                Color bc = selected ? Palette.Accent : Palette.Border;
                using (var pen = new Pen(bc, border) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset })
                    g.DrawRectangle(pen, 0, 0, r.Width - 1, r.Height - 1);
            }

            Rectangle text = Rectangle.Inflate(r, -(border + 2), -(border + 1));
            text = new Rectangle(text.X + _b.Padding.Left, text.Y + _b.Padding.Top,
                                 text.Width - _b.Padding.Horizontal, text.Height - _b.Padding.Vertical);
            Color fore = _b.Enabled ? _b.ForeColor : Palette.Muted;
            Collector.Record(_b, _b.Text, text.Width, _b.Font);
            Rectangle area = text;
            // Two lines only where the button is really two lines high (measured line heights
            // understate the drawn ones in GDI-scaled mode); otherwise a variant must fit one line.
            int line = TextRenderer.MeasureText("Ag", _b.Font, Size.Empty, TextFormatFlags.NoPadding).Height;
            bool twoLines = area.Height >= 2 * line + 2;
            const TextFormatFlags wrap = TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            string shown = Localization.Translate(Skin.Context(_b), _b.Text, v =>
            {
                if (!twoLines) return Skin.FitsLine(v, _b.Font, area.Width);
                Size s = TextRenderer.MeasureText(v, _b.Font, new Size(area.Width, int.MaxValue), wrap);
                return s.Width <= area.Width && s.Height <= area.Height;
            });
            if (twoLines || Skin.FitsLine(shown, _b.Font, area.Width))
            {
                // VerticalCenter does not apply to wrapped text: centre the measured block by hand.
                int h = TextRenderer.MeasureText(shown, _b.Font, new Size(text.Width, int.MaxValue), wrap).Height;
                Rectangle block = h < text.Height ? new Rectangle(text.X, text.Y + (text.Height - h) / 2, text.Width, h) : text;
                TextRenderer.DrawText(g, shown, _b.Font, block, fore, (Flags(_b.TextAlign) & ~(TextFormatFlags.VerticalCenter | TextFormatFlags.Bottom)) | wrap);
            }
            else
                TextRenderer.DrawText(g, shown, _b.Font, text, fore, Flags(_b.TextAlign) | TextFormatFlags.SingleLine |
                                      TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }

        static TextFormatFlags Flags(ContentAlignment a)
        {
            TextFormatFlags f = 0;
            if ((a & (ContentAlignment.TopCenter | ContentAlignment.MiddleCenter | ContentAlignment.BottomCenter)) != 0) f |= TextFormatFlags.HorizontalCenter;
            else if ((a & (ContentAlignment.TopRight | ContentAlignment.MiddleRight | ContentAlignment.BottomRight)) != 0) f |= TextFormatFlags.Right;
            if ((a & (ContentAlignment.MiddleLeft | ContentAlignment.MiddleCenter | ContentAlignment.MiddleRight)) != 0) f |= TextFormatFlags.VerticalCenter;
            else if ((a & (ContentAlignment.BottomLeft | ContentAlignment.BottomCenter | ContentAlignment.BottomRight)) != 0) f |= TextFormatFlags.Bottom;
            return f;
        }
    }

    // Child windows covering everything of a top-aligned TabControl outside its page: the tab
    // strip (Top, which also handles hover and clicks) and the frame (Left, Right, Bottom), border
    // line included. They are native children of the TabControl itself, so they move with it and
    // are independent of the parent's layout engine.
    sealed class TabOverlay : Control
    {
        public enum Edge { Top, Left, Right, Bottom }
        const int WS_CHILD = 0x40000000, WS_VISIBLE = 0x10000000, WS_CLIPSIBLINGS = 0x04000000;

        readonly TabControl _t;
        readonly Edge _edge;
        int _hot = -1;
        bool _wired;

        public TabOverlay(TabControl t, Edge edge)
        {
            _t = t;
            _edge = edge;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque, true);
            // No double buffer: in GDI-scaled DPI mode it would blur the text.
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.DoubleBuffer | ControlStyles.Selectable, false);
            TabStop = false;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.Style = WS_CHILD | WS_VISIBLE | WS_CLIPSIBLINGS;
                cp.ExStyle = 0;
                cp.Parent = _t.Handle;
                return cp;
            }
        }

        public void Attach()
        {
            if (IsHandleCreated) DestroyHandle(); // the old one died with the TabControl's handle
            CreateHandle();
            if (!_wired)
            {
                _wired = true;
                _t.SizeChanged += delegate { Sync(); };
                _t.FontChanged += delegate { Sync(); };
                _t.ControlAdded += delegate { Sync(); };
                _t.ControlRemoved += delegate { Sync(); };
                _t.SelectedIndexChanged += delegate { Sync(); }; // multi-row strips reorder rows
                // A translated caption can change the tab sizes and the number of rows.
                foreach (TabPage p in _t.TabPages) p.TextChanged += delegate { SyncLater(); };
                _t.ControlAdded += delegate(object s, ControlEventArgs e) { e.Control.TextChanged += delegate { SyncLater(); }; };
            }
            Sync();
        }

        // After the native control has re-laid out the tabs.
        void SyncLater()
        {
            if (_t.IsHandleCreated) _t.BeginInvoke((MethodInvoker)Sync);
        }

        void Sync()
        {
            if (!IsHandleCreated || !_t.IsHandleCreated) return;
            Size c = _t.ClientSize;
            Rectangle page = _t.DisplayRectangle;
            Rectangle r;
            if (_t.TabCount == 0) r = Rectangle.Empty;
            else if (_edge == Edge.Top) r = new Rectangle(0, 0, c.Width, page.Top);
            else if (_edge == Edge.Left) r = new Rectangle(0, page.Top, page.Left, c.Height - page.Top);
            else if (_edge == Edge.Right) r = new Rectangle(page.Right, page.Top, c.Width - page.Right, c.Height - page.Top);
            else r = new Rectangle(page.Left, page.Bottom, page.Width, c.Height - page.Bottom);
            SetBounds(r.X, r.Y, Math.Max(0, r.Width), Math.Max(0, r.Height));
            Invalidate();
            if (Skin.Dump) Skin.Log("overlay " + _edge + " " + _t.Name + " bounds=" + Bounds);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (var b = new SolidBrush(Palette.Bg)) g.FillRectangle(b, e.ClipRectangle);
            Rectangle page = _t.DisplayRectangle;
            using (var pen = new Pen(Palette.Border))
            {
                // The page border sits one pixel outside the page, i.e. on this overlay's inner edge.
                if (_edge == Edge.Top) g.DrawLine(pen, page.Left - 1, Height - 1, page.Right, Height - 1);
                else if (_edge == Edge.Left) g.DrawLine(pen, Width - 1, 0, Width - 1, page.Height);
                else if (_edge == Edge.Right) g.DrawLine(pen, 0, 0, 0, page.Height);
                else g.DrawLine(pen, -1, 0, Width, 0);
            }
            if (_edge == Edge.Top) Skin.DrawTabItems(g, _t, _hot);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_edge == Edge.Top) SetHot(Skin.TabAt(_t, e.Location));
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            SetHot(-1);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || _edge != Edge.Top) return;
            int i = Skin.TabAt(_t, e.Location);
            if (i >= 0 && i != _t.SelectedIndex) _t.SelectedIndex = i; // raises Selecting/Selected as a click would
            _t.Focus(); // keep keyboard tab switching working
        }

        void SetHot(int index)
        {
            if (index == _hot) return;
            InvalidateTab(_hot);
            _hot = index;
            InvalidateTab(_hot);
        }

        void InvalidateTab(int index)
        {
            if (index < 0 || index >= _t.TabCount) return;
            Rectangle r = _t.GetTabRect(index);
            r.Inflate(1, 1);
            Invalidate(r);
        }
    }

    // Custom-drawn tables. Aurora's ListViews use HeaderStyle=None and put the column titles in
    // the first row, with blank rows separating sections ("Total" etc.), so:
    //  - the title row is detected (first row, 3+ columns, all cells non-numeric text) and muted
    //    with a separator line under it;
    //  - stripes restart after each blank row or title row, blank rows stay unstriped;
    //  - "0" / "-" cells in the standard text colour are muted; colours set by the game are kept.
    // Rows are painted from the native NM_CUSTOMDRAW notification with CDRF_SKIPDEFAULT, so the
    // control draws nothing of its own for a row. WinForms' OwnerDraw was tried first: the themed
    // hover highlight then wiped the text of the row under the mouse.
    static class Tables
    {
        static readonly System.Text.RegularExpressions.Regex Numeric = new System.Text.RegularExpressions.Regex(
            @"^[-+]?[\d][\d,.\s]*\s*(%|[a-zA-Z]{1,4})?$|^-$|^N/A$");
        static readonly System.Text.RegularExpressions.Regex Zero = new System.Text.RegularExpressions.Regex(
            @"^(-|0([.,]0+)?(%|m|k)?)$");

        public static void Style(ListView lv)
        {
            if (lv.View != View.Details || lv.OwnerDraw || lv.VirtualMode || lv.CheckBoxes ||
                lv.SmallImageList != null || lv.StateImageList != null || lv.Groups.Count > 0)
                return; // leave anything unusual (incl. the one table the game draws itself) native

            var hook = new CustomDrawHook(lv);
            if (lv.IsHandleCreated) { hook.Attach(); DoubleBuffer(lv); }
            lv.HandleCreated += delegate { hook.Attach(); DoubleBuffer(lv); };
            // Hover highlight, painted by PaintRow: only the old and the new row are repainted.
            Hot.Add(lv, new[] { -1 });
            lv.MouseMove += delegate(object s, MouseEventArgs e)
            {
                ListViewItem it = lv.GetItemAt(5, e.Y);   // any column: the row under the mouse
                SetHot(lv, it != null && !IsBlank(it) ? it.Index : -1);
            };
            lv.MouseLeave += delegate { SetHot(lv, -1); };
            lv.Invalidate();
        }

        static readonly ConditionalWeakTable<ListView, int[]> Hot = new ConditionalWeakTable<ListView, int[]>();


        static int HotIndex(ListView lv)
        {
            int[] h;
            return Hot.TryGetValue(lv, out h) ? h[0] : -1;
        }

        static void SetHot(ListView lv, int index)
        {
            int[] h;
            if (!Hot.TryGetValue(lv, out h) || h[0] == index) return;
            int old = h[0];
            h[0] = index;
            foreach (int i in new[] { old, index })
                if (i >= 0 && i < lv.Items.Count)
                {
                    Rectangle r = lv.Items[i].Bounds;
                    lv.Invalidate(new Rectangle(0, r.Top, lv.ClientSize.Width, r.Height));
                }
        }

        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);
        [DllImport("gdi32.dll")] static extern IntPtr CreateSolidBrush(int color);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr o);
        [DllImport("user32.dll")] static extern int FillRect(IntPtr hdc, ref FillRc r, IntPtr brush);
        [StructLayout(LayoutKind.Sequential)] struct FillRc { public int Left, Top, Right, Bottom; }

        // Row backgrounds are filled with GDI, like the text (TextRenderer). The list view paints a
        // row under a moving mouse into its own animation buffer; GDI+ fills were lost there while
        // the GDI text stayed, leaving the plain background with its column lines (player report).
        static void Fill(Graphics g, Color c, Rectangle r)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            IntPtr hdc = g.GetHdc();
            IntPtr brush = CreateSolidBrush(ColorTranslator.ToWin32(c));
            try
            {
                var rc = new FillRc { Left = r.Left, Top = r.Top, Right = r.Right, Bottom = r.Bottom };
                FillRect(hdc, ref rc, brush);
            }
            finally { DeleteObject(brush); g.ReleaseHdc(hdc); }
        }

        // The dark theme highlights the row under the mouse, so every move to another row repaints
        // two rows; painted straight to the screen (background, then text) they flicker. The list
        // view's own double buffering composes the rows off screen first.
        static void DoubleBuffer(ListView lv)
        {
            const int LVM_SETEXTENDEDLISTVIEWSTYLE = 0x1036, LVS_EX_DOUBLEBUFFER = 0x10000;
            SendMessage(lv.Handle, LVM_SETEXTENDEDLISTVIEWSTYLE, (IntPtr)LVS_EX_DOUBLEBUFFER, (IntPtr)LVS_EX_DOUBLEBUFFER);
        }

        sealed class CustomDrawHook : NativeWindow
        {
            const int WM_REFLECT_NOTIFY = 0x2000 + 0x004E;
            const int WM_NCDESTROY = 0x0082;
            const int NM_CUSTOMDRAW = -12;
            const int CDDS_PREPAINT = 0x1;
            const int CDDS_POSTPAINT = 0x2;
            const int CDDS_ITEMPREPAINT = 0x10001;
            const int CDRF_DODEFAULT = 0x0;
            const int CDRF_SKIPDEFAULT = 0x4;
            const int CDRF_NOTIFYPOSTPAINT = 0x10;
            const int CDRF_NOTIFYITEMDRAW = 0x20;

            [StructLayout(LayoutKind.Sequential)]
            struct NMHDR { public IntPtr hwndFrom; public IntPtr idFrom; public int code; }

            [StructLayout(LayoutKind.Sequential)]
            struct NMCUSTOMDRAW
            {
                public NMHDR hdr; public int dwDrawStage; public IntPtr hdc;
                public int left, top, right, bottom;
                public IntPtr dwItemSpec; public int uItemState; public IntPtr lItemlParam;
            }

            readonly ListView _lv;
            public CustomDrawHook(ListView lv) { _lv = lv; }

            public void Attach()
            {
                if (Handle != IntPtr.Zero) ReleaseHandle();
                AssignHandle(_lv.Handle);
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_REFLECT_NOTIFY)
                {
                    var hdr = (NMHDR)Marshal.PtrToStructure(m.LParam, typeof(NMHDR));
                    if (hdr.code == NM_CUSTOMDRAW && hdr.hwndFrom == _lv.Handle)
                    {
                        var cd = (NMCUSTOMDRAW)Marshal.PtrToStructure(m.LParam, typeof(NMCUSTOMDRAW));
                        if (cd.dwDrawStage == CDDS_PREPAINT)
                        {
                            m.Result = (IntPtr)(CDRF_NOTIFYITEMDRAW | CDRF_NOTIFYPOSTPAINT);
                            return;
                        }
                        if (cd.dwDrawStage == CDDS_POSTPAINT)
                        {
                            // The dark theme draws column divider lines in the empty area below
                            // the rows; paint that area plain.
                            try
                            {
                                int count = _lv.Items.Count;
                                int top = count > 0 ? _lv.Items[count - 1].Bounds.Bottom : 0;
                                int h = _lv.ClientSize.Height - top;
                                if (h > 0)
                                    using (Graphics g = Graphics.FromHdc(cd.hdc))
                                        Fill(g, _lv.BackColor, new Rectangle(0, top, _lv.ClientSize.Width, h));
                            }
                            catch (Exception ex) { Skin.Log("table postpaint: " + ex.Message); }
                            m.Result = (IntPtr)CDRF_DODEFAULT;
                            return;
                        }
                        if (cd.dwDrawStage == CDDS_ITEMPREPAINT)
                        {
                            int index = (int)cd.dwItemSpec.ToInt64();
                            m.Result = (IntPtr)CDRF_DODEFAULT;
                            try
                            {
                                if (index >= 0 && index < _lv.Items.Count)
                                {
                                    using (Graphics g = Graphics.FromHdc(cd.hdc)) PaintRow(g, _lv, index);
                                    m.Result = (IntPtr)CDRF_SKIPDEFAULT;
                                }
                            }
                            catch (Exception ex) { Skin.Log("table paint: " + ex.Message); }
                            return;
                        }
                    }
                }
                base.WndProc(ref m);
                if (m.Msg == WM_NCDESTROY) ReleaseHandle();
            }
        }

        static void PaintRow(Graphics g, ListView lv, int index)
        {
            ListViewItem item = lv.Items[index];
            Rectangle b = item.Bounds; // whole row, all columns; Left < 0 when scrolled horizontally
            var row = new Rectangle(b.Left, b.Top, Math.Max(lv.ClientSize.Width - b.Left, b.Width), b.Height);
            bool title = IsTitleRow(lv, item);

            // The game's own row colours (event log etc.) are adapted to the dark theme: a near-black
            // "no background" becomes the normal striped background; a bright highlight background
            // becomes a dark tint of the row's text hue.
            Color gameBack = IsCustom(item.BackColor, lv.BackColor) ? item.BackColor : Color.Empty;
            bool highlighted = !gameBack.IsEmpty && gameBack.GetBrightness() >= 0.12f;
            Color bg;
            if (ShowsSelection(lv, item)) bg = Palette.RowSel;
            else if (index == HotIndex(lv) && !title) bg = Palette.RowHover;
            else if (highlighted) bg = DarkTint(gameBack, item.ForeColor);
            else if (title || IsBlank(item)) bg = lv.BackColor;
            else bg = StripeIndex(lv, index) % 2 == 1 ? Palette.RowAlt : lv.BackColor;
            Fill(g, bg, row);
            if (title) Fill(g, Palette.Border, new Rectangle(row.Left, row.Bottom - 1, row.Width, 1));

            // Columns in display order.
            var order = new ColumnHeader[lv.Columns.Count];
            foreach (ColumnHeader col in lv.Columns)
                if (col.DisplayIndex >= 0 && col.DisplayIndex < order.Length) order[col.DisplayIndex] = col;
            int x = b.Left;
            foreach (ColumnHeader col in order)
            {
                if (col == null) continue;
                int i = col.Index;
                var cell = new Rectangle(x, b.Top, col.Width, b.Height);
                x += col.Width;
                if (i >= item.SubItems.Count || cell.Right < 0 || cell.Left > lv.ClientSize.Width) continue;
                ListViewItem.ListViewSubItem sub = item.SubItems[i];
                if (string.IsNullOrEmpty(sub.Text)) continue;

                bool itemStyle = item.UseItemStyleForSubItems || i == 0;
                Color fore = itemStyle ? item.ForeColor : sub.ForeColor;
                Font font = itemStyle ? item.Font : sub.Font;
                if (title) fore = Palette.Muted;
                else if (fore.ToArgb() == lv.ForeColor.ToArgb() && Zero.IsMatch(sub.Text.Trim())) fore = Palette.Muted;
                else if (fore.ToArgb() != lv.ForeColor.ToArgb()) fore = AdaptFore(fore);

                // Event log: the type cell gets its category colour (themes\events\default.ini) unless
                // the player coloured that type in the game itself (EventColours checks FCT_EventColour).
                if (lv.Name == "lstvEvents" && !title && i == EventTypeColumn(lv))
                {
                    Color evc = EventColours.For(sub.Text);
                    if (!evc.IsEmpty)
                    {
                        Fill(g, evc, Rectangle.Inflate(cell, -1, -1));
                        fore = EventColours.TextOn(evc);
                    }
                }

                // The native control always left-aligns column 0.
                HorizontalAlignment align = i == 0 ? HorizontalAlignment.Left : col.TextAlign;
                Collector.Record(lv, sub.Text, cell.Width - 8, font);
                // the game log's message column is built from pieces in code; race and system are names
                string shown = lv.Name == "lstvEvents" && i == lv.Columns.Count - 1 ? Localization.TranslateEvent(sub.Text)
                             : Localization.TranslateBuilt(Skin.Context(lv), sub.Text, v => Skin.FitsLine(v, font, cell.Width - 8));
                TextRenderer.DrawText(g, shown, font, Rectangle.Inflate(cell, -4, 0), fore, Align(align));
            }
        }

        /// <summary>
        /// The column of the event type in an event list: the game shows its column titles as the
        /// first row ("Race | Event Type | System | Event"); the real headers are empty. -1 if none.
        /// </summary>
        static int EventTypeColumn(ListView lv)
        {
            if (lv.Items.Count == 0) return -1;
            ListViewItem first = lv.Items[0];
            for (int k = 0; k < first.SubItems.Count; k++)
                if (first.SubItems[k].Text == "Event Type") return k;
            return -1;
        }
        static bool IsBlank(ListViewItem item)
        {
            foreach (ListViewItem.ListViewSubItem s in item.SubItems)
                if (!string.IsNullOrWhiteSpace(s.Text)) return false;
            return true;
        }

        static bool IsTitleRow(ListView lv, ListViewItem item)
        {
            if (item.Index != 0 || lv.HeaderStyle != ColumnHeaderStyle.None || lv.Columns.Count < 3) return false;
            int filled = 0;
            foreach (ListViewItem.ListViewSubItem s in item.SubItems)
            {
                string t = s.Text.Trim();
                if (t.Length == 0) continue;
                if (Numeric.IsMatch(t)) return false;
                filled++;
            }
            return filled >= 3;
        }

        // Position inside the current block of rows (blocks are split by blank and title rows).
        static int StripeIndex(ListView lv, int index)
        {
            if (lv.Items.Count > 400) return index; // keep painting cheap on huge lists
            int n = 0;
            for (int j = index - 1; j >= 0; j--)
            {
                ListViewItem prev = lv.Items[j];
                if (IsBlank(prev) || IsTitleRow(lv, prev)) break;
                n++;
            }
            return n;
        }

        static bool ShowsSelection(ListView lv, ListViewItem item)
        {
            return item.Selected && (lv.Focused || !lv.HideSelection);
        }

        // ---------- the game's row colours on the dark theme ----------
        // Only extreme colours are changed (pure saturated, too dark or too light); moderate ones,
        // like the palette colours set in AuroraConfig.xml, stay as they are. The hue is kept, so
        // the game's colour coding (red = danger, green = good news...) still reads.
        public static Color AdaptFore(Color c)
        {
            float h = c.GetHue(), s = c.GetSaturation(), l = c.GetBrightness();
            if (l >= 0.45f && l <= 0.88f && s <= 0.85f) return c;
            if (s < 0.15f) return FromHsl(h, s, l < 0.5f ? 0.86f : Math.Min(l, 0.88f)); // grey/black text → light grey
            bool blueish = h >= 200f && h <= 270f;                                     // blue reads darker
            float nl = Math.Max(Math.Min(l, 0.80f), blueish ? 0.72f : 0.64f);
            return FromHsl(h, Math.Min(s, 0.72f), nl);
        }

        internal static Color DarkTint(Color back, Color fore)
        {
            // Tint with the text's hue (a white/yellow highlight carries no meaning of its own),
            // else the background's own hue, else a neutral panel colour.
            Color source = fore.GetSaturation() >= 0.15f ? fore : back;
            if (source.GetSaturation() < 0.15f) return Palette.Panel;
            return FromHsl(source.GetHue(), 0.42f, 0.19f);
        }

        internal static Color FromHsl(float h, float s, float l)
        {
            float c = (1 - Math.Abs(2 * l - 1)) * s;
            float hp = h / 60f;
            float x = c * (1 - Math.Abs(hp % 2 - 1));
            float r = 0, g = 0, b = 0;
            if (hp < 1) { r = c; g = x; }
            else if (hp < 2) { r = x; g = c; }
            else if (hp < 3) { g = c; b = x; }
            else if (hp < 4) { g = x; b = c; }
            else if (hp < 5) { r = x; b = c; }
            else { r = c; b = x; }
            float m = l - c / 2;
            return Color.FromArgb(Clamp255(r + m), Clamp255(g + m), Clamp255(b + m));
        }

        static int Clamp255(float v) { return Math.Max(0, Math.Min(255, (int)Math.Round(v * 255))); }

        static bool IsCustom(Color c, Color listBack)
        {
            return !c.IsEmpty && c.ToArgb() != listBack.ToArgb() && c.ToArgb() != SystemColors.Window.ToArgb();
        }

        static TextFormatFlags Align(HorizontalAlignment a)
        {
            TextFormatFlags f = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
            if (a == HorizontalAlignment.Center) f |= TextFormatFlags.HorizontalCenter;
            else if (a == HorizontalAlignment.Right) f |= TextFormatFlags.Right;
            return f;
        }
    }
}
