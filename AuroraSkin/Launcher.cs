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

            // The original copy (English texts) that a later switch and db-translate.ps1 compare with.
            // Made once, before the first change: the texts of every language go back to English
            // first, so a database translated by an older version gives an English copy too.
            string orig = Path.Combine(backups, "AuroraDB.db.orig");
            int changed = 0;
            if (!System.IO.File.Exists(orig))
            {
                progress("Keeping a copy of the original database…");
                var back = new List<Entry>(undo);
                if (target != "en") back.AddRange(apply);   // the target language may be in it already
                changed += Write(db, back, new List<Entry>(), null, progress);
                SQLiteConnection.ClearAllPools();
                System.IO.File.Copy(db, orig, true);
                undo = new List<Entry>();
            }
            changed += Write(db, undo, apply, System.IO.File.Exists(orig) ? orig : null, progress);
            Skin.Log("database language: " + target + ", " + changed + " rows changed");
            return null;
        }

        static int Write(string db, List<Entry> undo, List<Entry> apply, string orig, Action<string> progress)
        {
            int changed = 0;
            using (var cn = new SQLiteConnection("Data Source=" + db + ";"))
            {
                cn.Open();
                bool byRow = orig != null;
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
            return changed;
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
                string err = EnsureGameColours(ini) ?? EnsureDatabase(ini, delegate { });
                if (err != null) MessageBox.Show(err, "Aurora Translate Skin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return Flags(ini);
        }

        public static List<string> Flags(Dictionary<string, string> ini)
        {
            var flags = new List<string>();
            string theme = ThemeId(ini);
            if (theme == null) { flags.Add("--no-skin"); return flags; }
            flags.Add("--theme=" + theme);
            flags.Add("--lang=" + Settings.Get(ini, "Language", "en"));
            if (Settings.Get(ini, "Help", "1") == "0") flags.Add("--no-help");
            if (Settings.Get(ini, "Achievements", "1") == "0") flags.Add("--no-achievements");
            if (Settings.Get(ini, "EventColours", "1") == "0") flags.Add("--no-event-colours");
            if (Settings.Get(ini, "TranslateDescriptions", "1") == "0") flags.Add("--no-descriptions");
            AddOns.AddFlags(ini, flags);
            return flags;
        }

        /// <summary>The chosen theme id, or null for the original game (no skin).</summary>
        public static string ThemeId(Dictionary<string, string> ini)
        {
            string t = Settings.Get(ini, "Theme", Themes.Default).ToLowerInvariant();
            if (t == "original") return null;
            // "dark" = version 1.0.2 name of the default; a deleted theme falls back to the default too
            return t == "dark" || !Themes.Exists(t) ? Themes.Default : t;
        }

        /// <summary>Writes the game colours of the chosen theme into AuroraConfig.xml when they changed.</summary>
        public static string EnsureGameColours(Dictionary<string, string> ini)
        {
            string theme = ThemeId(ini);
            string want = theme ?? "original", stamp = Themes.Stamp(theme);
            if (Settings.Get(ini, "ConfigTheme", "") == want && Settings.Get(ini, "ConfigStamp", "") == stamp) return null;
            if (Process.GetProcessesByName("Aurora").Length > 0) return "Aurora is running: the theme colours of the game can be changed only when the game is closed.";
            try
            {
                string err = Themes.ApplyGame(theme);
                if (err != null) return err;
                ini["ConfigTheme"] = want;
                ini["ConfigStamp"] = stamp;
                Settings.Save(ini);
                return null;
            }
            catch (Exception ex) { Skin.Log("game colours: " + ex); return "Could not change the game colours: " + ex.Message; }
        }

        /// <summary>Brings the database to the language the settings ask for. Returns an error or null.</summary>
        public static string EnsureDatabase(Dictionary<string, string> ini, Action<string> progress)
        {
            bool skin = ThemeId(ini) != null;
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

}
