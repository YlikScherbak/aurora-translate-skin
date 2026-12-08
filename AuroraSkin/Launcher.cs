// Launcher window (AuroraSkin.exe started without arguments): language, theme, help and
// achievements, database translation. Settings are kept in AuroraSkin.ini next to the game.
// Runs in the launcher process, before the game starts; the game's database is changed only
// here (never while the game runs), with a backup.
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace AuroraSkin
{
    // ---------- AuroraSkin.ini ----------

    static class Settings
    {
        public static string File { get { return Path.Combine(Localization.BaseDir, "AuroraSkin.ini"); } }

        public static Dictionary<string, string> Load()
        {
            var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (System.IO.File.Exists(File))
                    foreach (string raw in System.IO.File.ReadAllLines(File, Encoding.UTF8))
                    {
                        string l = raw.Trim();
                        if (l.Length == 0 || l[0] == ';' || l[0] == '#' || l[0] == '[') continue;
                        int eq = l.IndexOf('=');
                        if (eq > 0) d[l.Substring(0, eq).Trim()] = l.Substring(eq + 1).Trim();
                    }
            }
            catch (Exception ex) { Skin.Log("ini: " + ex.Message); }
            return d;
        }

        public static void Save(Dictionary<string, string> d)
        {
            var sb = new StringBuilder();
            sb.AppendLine("; Aurora Translate Skin settings (written by the launcher; hold Shift when starting to see it again)");
            foreach (var kv in d.OrderBy(k => k.Key)) sb.AppendLine(kv.Key + "=" + kv.Value);
            System.IO.File.WriteAllText(File, sb.ToString(), new UTF8Encoding(false));
        }

        public static string Get(Dictionary<string, string> d, string key, string def)
        {
            string v;
            return d.TryGetValue(key, out v) && v.Length > 0 ? v : def;
        }
    }

    // ---------- languages ----------

    sealed class LanguageInfo
    {
        public string Code, Name;
        public int Percent;
        public bool Draft, HasDatabase;
        public override string ToString()
        {
            if (Code == "en") return Name;
            return Name + "  (" + Percent + "%" + (Draft ? ", draft" : "") + ")";
        }
    }

    static class Languages
    {
        static readonly Dictionary<string, string> Names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "en", "English" }, { "ru", "Русский" }, { "pt-br", "Português (Brasil)" }, { "es", "Español" }, { "de", "Deutsch" },
            { "fr", "Français" }, { "it", "Italiano" }, { "pl", "Polski" }, { "uk", "Українська" }, { "cs", "Čeština" },
            { "tr", "Türkçe" }, { "zh-cn", "中文 (简体)" }, { "ja", "日本語" }, { "ko", "한국어" },
        };

        /// <summary>English plus every language folder that has any translation.</summary>
        public static List<LanguageInfo> Discover()
        {
            var list = new List<LanguageInfo> { new LanguageInfo { Code = "en", Name = "English", Percent = 100 } };
            if (!Directory.Exists(Localization.LangDir)) return list;
            foreach (string dir in Directory.GetDirectories(Localization.LangDir))
            {
                string code = Path.GetFileName(dir).ToLowerInvariant();
                if (code == "templates") continue;
                int total = 0, done = 0;
                bool draft = false, db = false;
                foreach (string kind in new[] { "interface", "database", "events", "help" })
                {
                    string f = Path.Combine(dir, kind + ".po");
                    if (!System.IO.File.Exists(f)) continue;
                    try
                    {
                        string first = System.IO.File.ReadLines(f, Encoding.UTF8).FirstOrDefault() ?? "";
                        if (first.IndexOf("DRAFT", StringComparison.OrdinalIgnoreCase) >= 0) draft = true;
                        foreach (PoEntry e in PoFile.Parse(f))
                        {
                            if (e.Id.Length == 0) continue;
                            total++;
                            if (!string.IsNullOrEmpty(e.Str) && !e.Fuzzy) { done++; if (kind == "database") db = true; }
                        }
                    }
                    catch (Exception ex) { Skin.Log("language " + code + ": " + ex.Message); }
                }
                if (done == 0) continue;   // an empty folder waiting for a translator
                string name;
                list.Add(new LanguageInfo
                {
                    Code = code, Name = Names.TryGetValue(code, out name) ? name : code,
                    Percent = total > 0 ? (int)Math.Round(100.0 * done / total) : 0, Draft = draft, HasDatabase = db
                });
            }
            return list;
        }
    }

    // ---------- database texts ----------

    /// <summary>
    /// Writes the database texts of one language into AuroraDB.db (or English with "en"). Texts of
    /// every other language are put back to English first, so any language can follow any other.
    /// The language now in the database is remembered in AuroraSkin.ini (DatabaseLanguage).
    /// </summary>
    static class DatabaseLanguage
    {
        sealed class Entry { public string Table, Column, En, Tr; }

        static List<Entry> Read(string file)
        {
            var list = new List<Entry>();
            foreach (PoEntry e in PoFile.Parse(file))
            {
                if (e.Id.Length == 0 || e.Fuzzy || string.IsNullOrEmpty(e.Str) || string.IsNullOrEmpty(e.Context)) continue;
                string[] p = e.Context.Split('.');
                if (p.Length != 2) continue;
                List<string> v = Localization.Variants(e.Str);
                if (v.Count == 0 || v[0] == e.Id) continue;
                list.Add(new Entry { Table = p[0], Column = p[1], En = e.Id, Tr = v[0] });
            }
            return list;
        }

        static string FileOf(string code) { return Localization.LangFile(code, "database"); }

        /// <summary>Returns a message for the player; throws on failure (the database is then unchanged).</summary>
        public static string Switch(string target, Action<string> progress)
        {
            string db = Path.Combine(Localization.BaseDir, "AuroraDB.db");
            if (!System.IO.File.Exists(db)) return "AuroraDB.db not found";

            var undo = new List<Entry>();
            foreach (string dir in Directory.Exists(Localization.LangDir) ? Directory.GetDirectories(Localization.LangDir) : new string[0])
            {
                string code = Path.GetFileName(dir).ToLowerInvariant();
                if (code == "templates" || code == target) continue;
                string f = Path.Combine(dir, "database.po");
                if (System.IO.File.Exists(f)) undo.AddRange(Read(f));
            }
            foreach (string f in Directory.Exists(Localization.LangDir) ? Directory.GetFiles(Localization.LangDir, "db.*.po") : new string[0])
                if (!string.Equals(Path.GetFileName(f), "db." + target + ".po", StringComparison.OrdinalIgnoreCase)) undo.AddRange(Read(f));
            List<Entry> apply = target != "en" && System.IO.File.Exists(FileOf(target)) ? Read(FileOf(target)) : new List<Entry>();

            progress("Backing up the database…");
            string backups = Path.Combine(Localization.BaseDir, "_backup");
            Directory.CreateDirectory(backups);
            System.IO.File.Copy(db, Path.Combine(backups, "AuroraDB." + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".db"), true);
            // keep the last five backups made here
            foreach (string old in Directory.GetFiles(backups, "AuroraDB.2*.db").OrderByDescending(f => f).Skip(5))
                try { System.IO.File.Delete(old); } catch { }

            int changed = 0;
            using (var cn = new SQLiteConnection("Data Source=" + db + ";"))
            {
                cn.Open();
                string orig = Path.Combine(backups, "AuroraDB.db.orig");
                bool byRow = System.IO.File.Exists(orig);
                if (byRow) using (var a = cn.CreateCommand()) { a.CommandText = "ATTACH DATABASE @p AS orig"; a.Parameters.AddWithValue("@p", orig); a.ExecuteNonQuery(); }
                using (SQLiteTransaction tx = cn.BeginTransaction())
                {
                    int n = 0, all = undo.Count + apply.Count;
                    Action<Entry, bool> run = (e, back) =>
                    {
                        using (SQLiteCommand c = cn.CreateCommand())
                        {
                            c.Transaction = tx;
                            c.CommandText = "UPDATE [" + e.Table + "] SET [" + e.Column + "] = @to WHERE [" + e.Column + "] = @from";
                            c.Parameters.AddWithValue("@to", back ? e.En : e.Tr);
                            c.Parameters.AddWithValue("@from", back ? e.Tr : e.En);
                            changed += c.ExecuteNonQuery();
                        }
                        if (!back && byRow)   // a changed translation replaces the older one (rows of the original database)
                            using (SQLiteCommand c = cn.CreateCommand())
                            {
                                c.Transaction = tx;
                                c.CommandText = "UPDATE [" + e.Table + "] SET [" + e.Column + "] = @to WHERE [" + e.Column + "] <> @to AND rowid IN (SELECT rowid FROM orig.[" + e.Table + "] WHERE [" + e.Column + "] = @en)";
                                c.Parameters.AddWithValue("@to", e.Tr);
                                c.Parameters.AddWithValue("@en", e.En);
                                changed += c.ExecuteNonQuery();
                            }
                        if (++n % 500 == 0) progress("Writing database texts… " + (100 * n / Math.Max(1, all)) + "%");
                    };
                    foreach (Entry e in undo) run(e, true);
                    foreach (Entry e in apply) run(e, false);
                    tx.Commit();
                }
            }
            Skin.Log("database language: " + target + ", " + changed + " rows changed");
            return null;
        }
    }

    // ---------- the window ----------

    static class Launcher
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        /// <summary>
        /// Shows the launcher (unless switched off and Shift is not held) and returns the flags to
        /// start the game with, or null to quit. Without the window the saved settings are used.
        /// </summary>
        public static List<string> Run()
        {
            Dictionary<string, string> ini = Settings.Load();
            bool show = Settings.Get(ini, "ShowLauncher", "1") != "0" || (Control.ModifierKeys & Keys.Shift) != 0;
            if (show)
            {
                try { SetProcessDPIAware(); } catch { }
                Application.EnableVisualStyles();
                var w = new LauncherWindow(ini);
                if (w.ShowDialog() != DialogResult.OK) return null;
                ini = Settings.Load();
            }
            else
            {
                string err = EnsureDatabase(ini, delegate { });
                if (err != null) MessageBox.Show(err, "Aurora Translate Skin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return Flags(ini);
        }

        public static List<string> Flags(Dictionary<string, string> ini)
        {
            var flags = new List<string>();
            if (Settings.Get(ini, "Theme", "dark") == "original") { flags.Add("--no-skin"); return flags; }
            flags.Add("--lang=" + Settings.Get(ini, "Language", "en"));
            if (Settings.Get(ini, "Help", "1") == "0") flags.Add("--no-help");
            if (Settings.Get(ini, "Achievements", "1") == "0") flags.Add("--no-achievements");
            return flags;
        }

        /// <summary>Brings the database to the language the settings ask for. Returns an error or null.</summary>
        public static string EnsureDatabase(Dictionary<string, string> ini, Action<string> progress)
        {
            bool skin = Settings.Get(ini, "Theme", "dark") != "original";
            string lang = Settings.Get(ini, "Language", "en");
            string want = skin && Settings.Get(ini, "TranslateDatabase", "1") == "1" && System.IO.File.Exists(Localization.LangFile(lang, "database")) ? lang : "en";
            // the language now in the database, and when its file was written (an edited
            // translation is written again)
            string stamp = want == "en" ? "" : File.GetLastWriteTimeUtc(Localization.LangFile(want, "database")).Ticks.ToString();
            string now = Settings.Get(ini, "DatabaseLanguage", "");
            if (now == want && Settings.Get(ini, "DatabaseStamp", "") == stamp) return null;
            if (Process.GetProcessesByName("Aurora").Length > 0) return "Aurora is running: the database texts can be changed only when the game is closed.";
            try
            {
                string err = DatabaseLanguage.Switch(want, progress);
                if (err != null) return err;
                ini["DatabaseLanguage"] = want;
                ini["DatabaseStamp"] = stamp;
                Settings.Save(ini);
                return null;
            }
            catch (Exception ex) { Skin.Log("database language: " + ex); return "Could not change the database texts: " + ex.Message; }
        }
    }

    sealed class LauncherWindow : Form
    {
        readonly Dictionary<string, string> _ini;
        readonly ComboBox _lang = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        readonly ComboBox _theme = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        readonly CheckBox _help = new CheckBox { Text = "\"?\" buttons and help (F1)", AutoSize = true };
        readonly CheckBox _ach = new CheckBox { Text = "Achievements (Shift+F1)", AutoSize = true };
        readonly CheckBox _db = new CheckBox { Text = "Translate database texts (technologies, orders…)", AutoSize = true };
        readonly CheckBox _hide = new CheckBox { Text = "Don't show this window (hold Shift when starting to see it)", AutoSize = true };
        readonly Label _note = new Label { AutoSize = false };
        readonly Button _play = new Button { Text = "Play" };
        readonly Button _quit = new Button { Text = "Quit" };

        public LauncherWindow(Dictionary<string, string> ini)
        {
            _ini = ini;
            Text = "Aurora Translate Skin";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            // layout below is in 96-dpi units; scaled to the screen at the end of the constructor
            AutoScaleMode = AutoScaleMode.None;
            Font = new Font("Segoe UI", 9.5f);
            BackColor = Palette.Bg;
            ForeColor = Palette.Text;
            ClientSize = new Size(470, 300);
            try { Icon = Icon.ExtractAssociatedIcon(Path.Combine(Localization.BaseDir, "Aurora.exe")); } catch { }

            var lblLang = new Label { Text = "Language", AutoSize = true, Location = new Point(20, 24) };
            var lblTheme = new Label { Text = "Theme", AutoSize = true, Location = new Point(20, 62) };
            _lang.SetBounds(120, 20, 330, 26);
            _theme.SetBounds(120, 58, 330, 26);
            _help.Location = new Point(120, 100);
            _ach.Location = new Point(120, 126);
            _db.Location = new Point(120, 152);
            _hide.Location = new Point(20, 196);
            _note.SetBounds(20, 222, 430, 36);
            _note.ForeColor = Palette.Muted;
            _play.SetBounds(256, 262, 94, 28);
            _quit.SetBounds(356, 262, 94, 28);
            foreach (ComboBox c in new[] { _lang, _theme })
            {
                c.BackColor = Palette.Panel; c.ForeColor = Palette.Text; c.FlatStyle = FlatStyle.Flat;
                c.DrawMode = DrawMode.OwnerDrawFixed; c.ItemHeight = 20;
                ComboBox cb = c;
                cb.DrawItem += delegate(object s, DrawItemEventArgs e)
                {
                    bool sel = (e.State & DrawItemState.Selected) != 0 && (e.State & DrawItemState.ComboBoxEdit) == 0;
                    using (var b = new SolidBrush(sel ? Palette.RowSel : Palette.Panel)) e.Graphics.FillRectangle(b, e.Bounds);
                    if (e.Index >= 0)
                        TextRenderer.DrawText(e.Graphics, cb.Items[e.Index].ToString(), cb.Font, Rectangle.Inflate(e.Bounds, -4, 0), cb.Enabled ? Palette.Text : Palette.Muted,
                            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                };
            }
            HandleCreated += delegate { Skin.DarkTitleBarOf(this); };
            foreach (Button b in new[] { _play, _quit })
            {
                b.FlatStyle = FlatStyle.Flat; b.BackColor = Palette.Panel; b.ForeColor = Palette.Text;
                b.FlatAppearance.BorderColor = Palette.Border; b.FlatAppearance.MouseOverBackColor = Palette.Hover;
            }
            _play.BackColor = Palette.Accent; _play.FlatAppearance.BorderColor = Palette.Accent;
            Controls.AddRange(new Control[] { lblLang, lblTheme, _lang, _theme, _help, _ach, _db, _hide, _note, _play, _quit });
            AcceptButton = _play;
            CancelButton = _quit;

            List<LanguageInfo> langs = Languages.Discover();
            Skin.Log("launcher: languages " + string.Join(", ", langs.Select(l => l.Code + " " + l.Percent + "%" + (l.Draft ? " draft" : ""))));
            foreach (LanguageInfo l in langs) _lang.Items.Add(l);
            string cur = Settings.Get(ini, "Language", "en");
            _lang.SelectedItem = langs.FirstOrDefault(l => l.Code == cur) ?? langs[0];
            _theme.Items.AddRange(new object[] { "Dark (skin)", "Original game (no skin, no translation)" });
            _theme.SelectedIndex = Settings.Get(ini, "Theme", "dark") == "original" ? 1 : 0;
            _help.Checked = Settings.Get(ini, "Help", "1") != "0";
            _ach.Checked = Settings.Get(ini, "Achievements", "1") != "0";
            _db.Checked = Settings.Get(ini, "TranslateDatabase", "1") != "0";
            _hide.Checked = Settings.Get(ini, "ShowLauncher", "1") == "0";

            _lang.SelectedIndexChanged += delegate { UpdateState(); };
            _theme.SelectedIndexChanged += delegate { UpdateState(); };
            _play.Click += delegate { Play(); };
            UpdateState();
            using (Graphics g = CreateGraphics())
            {
                float f = g.DpiX / 96f;
                if (f > 1.01f) Scale(new SizeF(f, f));
            }
        }

        LanguageInfo Lang { get { return (LanguageInfo)_lang.SelectedItem; } }

        void UpdateState()
        {
            bool skin = _theme.SelectedIndex == 0;
            _lang.Enabled = _help.Enabled = _ach.Enabled = skin;
            _db.Enabled = skin && Lang.HasDatabase;
            if (!skin) _note.Text = "The original game: no theme, translation, help or achievements.";
            else if (Lang.Draft) _note.Text = "This translation is a draft (machine translated). Corrections are welcome: see lang\\README.md.";
            else if (Lang.Code != "en" && !Lang.HasDatabase) _note.Text = "This language has no database texts yet: technologies and orders stay in English.";
            else _note.Text = "";
        }

        void Play()
        {
            _ini["Language"] = Lang.Code;
            _ini["Theme"] = _theme.SelectedIndex == 0 ? "dark" : "original";
            _ini["Help"] = _help.Checked ? "1" : "0";
            _ini["Achievements"] = _ach.Checked ? "1" : "0";
            _ini["TranslateDatabase"] = _db.Checked ? "1" : "0";
            _ini["ShowLauncher"] = _hide.Checked ? "0" : "1";
            try { Settings.Save(_ini); }
            catch (Exception ex) { MessageBox.Show(this, "Cannot save the settings: " + ex.Message, Text); return; }

            // the database is changed before the game starts, in the background (a few seconds)
            foreach (Control c in Controls) c.Enabled = false;
            Cursor = Cursors.WaitCursor;
            var t = new Thread(() =>
            {
                string err = Launcher.EnsureDatabase(_ini, msg => BeginInvoke((MethodInvoker)delegate { _note.Text = msg; }));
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
}
