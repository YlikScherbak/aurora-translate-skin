// Achievements for newcomers (content\achievements\achievements.json): interface steps are
// detected live (window opened, tab shown, button pressed); game-state steps are SELECT queries
// on the game database, run read-only after every save (the database changes only on save).
// Progress is kept per game in AuroraSkin.progress.json next to the game.
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace AuroraSkin
{
    sealed class Achievement
    {
        public string Id, Category, Title, Goal, Why, EstTime, Type, Event, Window, Tab, Control, Sql, PassIf;
        public int Order, Difficulty;
        public List<string> How = new List<string>(), HintTargets = new List<string>(), Requires = new List<string>();
    }

    sealed class AchievementCategory { public string Id, Title, Description; public int Order; }

    static class Achievements
    {
        static List<Achievement> _all;
        static List<AchievementCategory> _categories;
        static Dictionary<string, string> _contextSql = new Dictionary<string, string>();
        static readonly Dictionary<string, Dictionary<string, string>> _progress = new Dictionary<string, Dictionary<string, string>>(); // game -> id -> date
        static string _game = "unknown";
        static object _race;
        static AchievementsWindow _window;
        static System.Windows.Forms.Timer _timer;
        static DateTime _dbTime, _dbSeen;
        static int _checking;
        static Form _ui;

        public static string LastCheck = Content.T("not checked yet");

        static string ProgressFile { get { return Path.Combine(Localization.BaseDir, "AuroraSkin.progress.json"); } }
        static string DbFile { get { return Path.Combine(Localization.BaseDir, "AuroraDB.db"); } }

        public static List<Achievement> All { get { Load(); return _all; } }
        public static List<AchievementCategory> Categories { get { Load(); return _categories; } }

        // ---------- loading ----------

        static void Load()
        {
            if (_all != null) return;
            _all = new List<Achievement>();
            _categories = new List<AchievementCategory>();
            string file = Path.Combine(Content.Dir, "achievements", "achievements.json");
            try
            {
                if (File.Exists(file))
                {
                    var root = (Dictionary<string, object>)Content.Json().DeserializeObject(File.ReadAllText(file, Encoding.UTF8));
                    object ctx;
                    if (root.TryGetValue("context_queries", out ctx))
                        foreach (var kv in (Dictionary<string, object>)ctx) _contextSql[kv.Key] = StripComment(Convert.ToString(kv.Value));
                    foreach (Dictionary<string, object> c in (IEnumerable)root["categories"])
                        _categories.Add(new AchievementCategory { Id = Content.Str(c, "id"), Title = Content.Str(c, "title"), Description = Content.Str(c, "description"), Order = Int(Content.Str(c, "order")) });
                    foreach (Dictionary<string, object> a in (IEnumerable)root["achievements"])
                    {
                        var x = new Achievement
                        {
                            Id = Content.Str(a, "id"), Category = Content.Str(a, "category"), Title = Content.Str(a, "title"),
                            Goal = Content.Str(a, "goal"), Why = Content.Str(a, "why"), EstTime = Content.Str(a, "est_game_time"),
                            Order = Int(Content.Str(a, "order")), Difficulty = Int(Content.Str(a, "difficulty"))
                        };
                        x.How = Content.Strs(a, "how"); x.HintTargets = Content.Strs(a, "hint_targets"); x.Requires = Content.Strs(a, "requires");
                        object chk;
                        if (a.TryGetValue("check", out chk))
                        {
                            var c = (Dictionary<string, object>)chk;
                            x.Type = Content.Str(c, "type"); x.Event = Content.Str(c, "event"); x.Window = Content.Str(c, "window");
                            x.Tab = Content.Str(c, "tab"); x.Control = Content.Str(c, "control"); x.Sql = Content.Str(c, "sql"); x.PassIf = Content.Str(c, "pass_if");
                        }
                        _all.Add(x);
                    }
                }
            }
            catch (Exception ex) { Skin.Log("achievements: " + ex.Message); }
            _categories.Sort((p, q) => p.Order.CompareTo(q.Order));
            LoadProgress();
        }

        static int Int(string s) { int n; return int.TryParse(s, out n) ? n : 0; }

        // "SELECT ... LIMIT 1 -- Assumption: ..." -> the query only
        internal static string StripComment(string sql)
        {
            int i = sql.IndexOf("--", StringComparison.Ordinal);
            return (i >= 0 ? sql.Substring(0, i) : sql).Trim();
        }

        static void LoadProgress()
        {
            try
            {
                if (!File.Exists(ProgressFile)) return;
                var root = (Dictionary<string, object>)Content.Json().DeserializeObject(File.ReadAllText(ProgressFile, Encoding.UTF8));
                foreach (var g in (Dictionary<string, object>)root["games"])
                {
                    var done = new Dictionary<string, string>();
                    foreach (var kv in (Dictionary<string, object>)g.Value) done[kv.Key] = Convert.ToString(kv.Value);
                    _progress[g.Key] = done;
                }
                object last;
                if (root.TryGetValue("last_game", out last) && last != null) _game = last.ToString();
            }
            catch (Exception ex) { Skin.Log("progress: " + ex.Message); }
        }

        static void SaveProgress()
        {
            try
            {
                var root = new Dictionary<string, object> { { "last_game", _game }, { "games", _progress } };
                File.WriteAllText(ProgressFile, Content.Json().Serialize(root), new UTF8Encoding(false));
            }
            catch (Exception ex) { Skin.Log("progress save: " + ex.Message); }
        }

        static Dictionary<string, string> Done
        {
            get
            {
                Dictionary<string, string> d;
                if (!_progress.TryGetValue(_game, out d)) { d = new Dictionary<string, string>(); _progress[_game] = d; }
                return d;
            }
        }

        public static bool IsDone(Achievement a) { return Done.ContainsKey(a.Id); }
        public static bool IsLocked(Achievement a) { return a.Requires.Any(r => !Done.ContainsKey(r)); }
        public static string DoneDate(Achievement a) { string s; return Done.TryGetValue(a.Id, out s) ? s : null; }
        public static Achievement ById(string id) { return All.FirstOrDefault(a => a.Id == id); }

        static void Complete(Achievement a)
        {
            if (Done.ContainsKey(a.Id)) return;
            Done[a.Id] = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            SaveProgress();
            Skin.Log("achievement: " + a.Id);
            Toast.Show(a);
            if (_window != null && !_window.IsDisposed) _window.Refresh(a.Id);
        }

        public static void SetManual(Achievement a, bool done)
        {
            if (done) Complete(a);
            else if (Done.Remove(a.Id)) { SaveProgress(); if (_window != null && !_window.IsDisposed) _window.Refresh(a.Id); }
        }

        // ---------- interface events ----------

        /// <summary>Called on the UI thread for every styled game window.</summary>
        public static void Attach(Form f)
        {
            if (Help.IsOwn(f)) return;
            Load();
            if (_ui == null) { _ui = f; StartWatching(); }
            OnEvent("open_window", f.Name, null);
            f.Shown += delegate { ReportTabs(f, f); };
            f.BeginInvoke((MethodInvoker)delegate { ReportTabs(f, f); });
        }

        /// <summary>Called for every styled control: watches tab switches and button presses.</summary>
        public static void AttachControl(Control c)
        {
            var tabs = c as TabControl;
            if (tabs != null) tabs.SelectedIndexChanged += delegate
            {
                try { Form f = tabs.FindForm(); if (f != null) ReportTabs(f, tabs); }
                catch (Exception ex) { Skin.Log("achievement tab: " + ex.Message); }
            };
            var b = c as Button;
            if (b != null && b.Name.Length > 0) b.Click += delegate
            {
                try { Form f = b.FindForm(); if (f != null) OnEvent("click", f.Name, b.Name); }
                catch (Exception ex) { Skin.Log("achievement click: " + ex.Message); }
            };
        }

        static void ReportTabs(Form f, Control root)
        {
            var tabs = root as TabControl;
            if (tabs != null)
            {
                if (!tabs.Visible || tabs.SelectedTab == null) return;
                OnEvent("open_tab", f.Name, tabs.SelectedTab.Name);
                ReportTabs(f, tabs.SelectedTab);
                return;
            }
            foreach (Control c in root.Controls) if (c.Visible) ReportTabs(f, c);
        }

        static void OnEvent(string ev, string window, string name)
        {
            if (_all == null) return;
            foreach (Achievement a in _all)
            {
                if (a.Type != "ui" || a.Event != ev || IsDone(a)) continue;
                if (!string.Equals(a.Window, window, StringComparison.OrdinalIgnoreCase)) continue;
                string want = ev == "open_tab" ? a.Tab : ev == "click" ? a.Control : null;
                if (want != null && !string.Equals(want, name, StringComparison.OrdinalIgnoreCase)) continue;
                Complete(a);
            }
        }

        // ---------- database checks ----------

        static void StartWatching()
        {
            _timer = new System.Windows.Forms.Timer { Interval = 3000 };
            _timer.Tick += delegate
            {
                try
                {
                    if (!File.Exists(DbFile)) return;
                    DateTime t = File.GetLastWriteTimeUtc(DbFile);
                    if (t == _dbTime) return;
                    if (t != _dbSeen) { _dbSeen = t; return; }   // wait one more tick: the save may still be writing
                    _dbTime = t;
                    CheckNow();
                }
                catch (Exception ex) { Skin.Log("achievement watch: " + ex.Message); }
            };
            _timer.Start();
        }

        /// <summary>Runs every database check in the background; results arrive on the UI thread.</summary>
        public static void CheckNow()
        {
            if (Interlocked.Exchange(ref _checking, 1) == 1) return;
            Form ui = _ui;
            List<Achievement> todo = All.Where(a => a.Type == "db" && a.Sql != null).ToList();
            ThreadPool.QueueUserWorkItem(delegate
            {
                string game = null, error = null;
                var passed = new List<string>();
                int failed = 0;
                try
                {
                    using (var cn = new SQLiteConnection("Data Source=" + DbFile + ";Read Only=True;FailIfMissing=True;"))
                    {
                        cn.Open();
                        object gameId = Scalar(cn, ContextSql("@GameID"), null, null);
                        if (gameId == null) throw new InvalidOperationException("no game in the database");
                        object raceId = Scalar(cn, ContextSql("@RaceID"), gameId, null);
                        game = Convert.ToString(gameId, CultureInfo.InvariantCulture);
                        _race = raceId;
                        foreach (Achievement a in todo)
                        {
                            try
                            {
                                object v = Scalar(cn, a.Sql, gameId, raceId);
                                if (Passes(v, a.PassIf)) passed.Add(a.Id);
                            }
                            catch (Exception ex) { failed++; Skin.Log("achievement " + a.Id + ": " + ex.Message); }
                        }
                    }
                }
                catch (Exception ex) { error = ex.Message; Skin.Log("achievement check: " + ex.Message); }
                finally { Interlocked.Exchange(ref _checking, 0); }

                MethodInvoker apply = delegate
                {
                    if (game != null && game != _game)
                    {
                        // steps done before the first check (game not known yet) belong to this game
                        Dictionary<string, string> early;
                        if (_game == "unknown" && _progress.TryGetValue("unknown", out early))
                        {
                            _progress.Remove("unknown");
                            Dictionary<string, string> target;
                            if (!_progress.TryGetValue(game, out target)) { target = new Dictionary<string, string>(); _progress[game] = target; }
                            foreach (var kv in early) if (!target.ContainsKey(kv.Key)) target[kv.Key] = kv.Value;
                        }
                        _game = game;
                        SaveProgress();
                    }
                    LastCheck = error != null ? Content.T("check failed: {0}", error)
                              : Content.T("checked {0} (game {1})", DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture), _game) + (failed > 0 ? ", " + Content.T("{0} queries failed", failed) : "");
                    foreach (string id in passed) { Achievement a = ById(id); if (a != null) Complete(a); }
                    if (_window != null && !_window.IsDisposed) _window.Refresh(null);
                };
                try { if (ui != null && !ui.IsDisposed) ui.BeginInvoke(apply); } catch (Exception ex) { Skin.Log("achievement apply: " + ex.Message); }
            });
        }

        static string ContextSql(string name)
        {
            string s;
            if (_contextSql.TryGetValue(name, out s) && s.Length > 0) return s;
            return name == "@GameID" ? "SELECT GameID FROM FCT_Game ORDER BY LastViewed DESC LIMIT 1"
                                     : "SELECT RaceID FROM FCT_Race WHERE GameID = @GameID AND NPR = 0 ORDER BY RaceID LIMIT 1";
        }

        static object Scalar(SQLiteConnection cn, string sql, object gameId, object raceId)
        {
            string trimmed = sql.TrimStart();
            if (!trimmed.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase) && !trimmed.StartsWith("WITH", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("only SELECT queries are run");
            using (SQLiteCommand cmd = cn.CreateCommand())
            {
                cmd.CommandText = sql;
                if (sql.Contains("@GameID")) cmd.Parameters.AddWithValue("@GameID", gameId);
                if (sql.Contains("@RaceID")) cmd.Parameters.AddWithValue("@RaceID", raceId);
                object v = cmd.ExecuteScalar();
                return v == DBNull.Value ? null : v;
            }
        }

        /// <summary>pass_if: "&gt;= 10", "= 1", "&gt; 0", "&lt; 5000", "!= 0".</summary>
        internal static bool Passes(object value, string passIf)
        {
            if (value == null || string.IsNullOrEmpty(passIf)) return false;
            double v;
            if (!double.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out v)) return false;
            string p = passIf.Trim();
            string op = p.StartsWith(">=") || p.StartsWith("<=") || p.StartsWith("!=") || p.StartsWith("==") ? p.Substring(0, 2) : p.Substring(0, 1);
            double n;
            if (!double.TryParse(p.Substring(op.Length).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out n)) return false;
            switch (op)
            {
                case ">=": return v >= n;
                case "<=": return v <= n;
                case "!=": return v != n;
                case "==": case "=": return v == n;
                case ">": return v > n;
                case "<": return v < n;
            }
            return false;
        }

        // ---------- window ----------

        public static void ShowWindow() { ShowWindow(null); }

        public static void ShowWindow(string select)
        {
            if (!Skin.AchievementsOn) return;
            Load();
            if (_window == null || _window.IsDisposed) _window = new AchievementsWindow();
            if (!_window.Visible) _window.Show();
            if (_window.WindowState == FormWindowState.Minimized) _window.WindowState = FormWindowState.Normal;
            _window.Refresh(select);
            _window.Activate();
        }

        public static string Summary()
        {
            int done = All.Count(IsDone);
            return Content.T("{0} of {1} done", done, All.Count);
        }
    }

    // ---------- toast ----------

    sealed class Toast : Form
    {
        readonly Achievement _a;
        readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer { Interval = 7000 };
        static readonly List<Toast> Open = new List<Toast>();

        public static void Show(Achievement a)
        {
            Form main = Help.OpenForm("TacticalMap");
            Rectangle area = main != null && main.WindowState != FormWindowState.Minimized ? main.RectangleToScreen(main.ClientRectangle) : Screen.PrimaryScreen.WorkingArea;
            var t = new Toast(a);
            int stack = Open.Count;
            t.Bounds = new Rectangle(area.Right - t.Width - 16, area.Bottom - (t.Height + 8) * (stack + 1) - 8, t.Width, t.Height);
            Open.Add(t);
            t.FormClosed += delegate { Open.Remove(t); };
            if (main != null) t.Show(main); else t.Show();
        }

        Toast(Achievement a)
        {
            _a = a;
            Name = Help.OwnPrefix + "Toast";
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Palette.Panel;
            Size = new Size(340, 64);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            Click += delegate { Achievements.ShowWindow(_a.Id); Close(); };
            _timer.Tick += delegate { _timer.Stop(); Close(); };
            _timer.Start();
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get { CreateParams p = base.CreateParams; p.ExStyle |= 0x08000000 | 0x00000080; return p; }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0021) { m.Result = (IntPtr)3; return; }   // WM_MOUSEACTIVATE -> MA_NOACTIVATE
            base.WndProc(ref m);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (var p = new Pen(Palette.Accent, 2)) g.DrawRectangle(p, 1, 1, Width - 3, Height - 3);
            using (var b = new SolidBrush(Palette.Accent)) g.FillRectangle(b, 2, 2, 6, Height - 4);
            using (var small = new Font("Segoe UI", 8.5f))
            using (var big = new Font("Segoe UI", 11f, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, Content.T("Achievement completed"), small, new Point(18, 8), Palette.Muted, TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, Content.T(_a.Title), big, new Rectangle(18, 26, Width - 28, 26), Color.White,
                    TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }

    // ---------- achievements window ----------

    sealed class AchievementsWindow : Form
    {
        readonly TreeView _tree = new TreeView { Name = "tvAchievements", HideSelection = false, FullRowSelect = true, ShowLines = false };
        readonly DocView _doc = new DocView { Name = "docAchievement" };
        readonly Label _summary = new Label { Name = "lblAchSummary", AutoSize = false, TextAlign = ContentAlignment.MiddleLeft };
        readonly Button _check = new Button { Text = Content.T("Check now"), Name = "cmdAchCheck" };
        readonly Button _show = new Button { Text = Content.T("Show me"), Name = "cmdAchShow" };
        readonly Button _manual = new Button { Text = Content.T("Mark done"), Name = "cmdAchManual" };
        readonly Button _help = new Button { Text = Content.T("Help"), Name = "cmdAchHelp" };
        readonly Label _status = new Label { Name = "lblAchStatus", AutoSize = false, TextAlign = ContentAlignment.MiddleLeft };
        Achievement _current;
        int _hint;

        public AchievementsWindow()
        {
            Name = Help.OwnPrefix + "Achievements";
            Text = Content.T("Aurora achievements");
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Palette.Bg;
            ForeColor = Palette.Text;
            Font = new Font("Segoe UI", 9f);
            Size = new Size(900, 720);
            MinimumSize = new Size(600, 400);
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(Math.Max(wa.Left, wa.Right - Width - 40), wa.Top + 60);

            var bar = new Panel { Dock = DockStyle.Top, Height = 34, BackColor = Palette.Panel };
            _check.SetBounds(6, 5, 90, 24);
            _show.SetBounds(102, 5, 80, 24);
            _manual.SetBounds(188, 5, 96, 24);
            _help.SetBounds(290, 5, 60, 24);
            _summary.SetBounds(360, 5, 520, 24);
            _summary.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            bar.Controls.AddRange(new Control[] { _check, _show, _manual, _help, _summary });

            _tree.Dock = DockStyle.Left;
            _tree.Width = 320;
            _tree.BorderStyle = BorderStyle.None;
            _tree.BackColor = Palette.Panel;
            _tree.ForeColor = Palette.Text;
            var split = new Splitter { Dock = DockStyle.Left, Width = 3, BackColor = Palette.Border };
            _doc.Dock = DockStyle.Fill;
            _status.Dock = DockStyle.Bottom;
            _status.Height = 22;
            _status.BackColor = Palette.Panel;
            _status.ForeColor = Palette.Muted;
            _status.Padding = new Padding(6, 0, 6, 0);
            Controls.Add(_doc);
            Controls.Add(split);
            Controls.Add(_tree);
            Controls.Add(_status);
            Controls.Add(bar);

            _tree.AfterSelect += delegate { Select(_tree.SelectedNode != null ? _tree.SelectedNode.Tag as Achievement : null); };
            _check.Click += delegate { _status.Text = Content.T("Checking the last saved game…"); Achievements.CheckNow(); };
            _show.Click += delegate { ShowHint(); };
            _manual.Click += delegate { if (_current != null) Achievements.SetManual(_current, !Achievements.IsDone(_current)); };
            _help.Click += delegate { Help.Show("TacticalMap", null); };
            _doc.LinkClicked += OnLink;
            FormClosing += delegate(object s, FormClosingEventArgs e) { if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); } };
            KeyPreview = true;
            KeyDown += delegate(object s, KeyEventArgs e) { if (e.KeyCode == System.Windows.Forms.Keys.Escape) Hide(); };
            Fill(null);
        }

        static string Mark(Achievement a)
        {
            return Achievements.IsDone(a) ? "✓ " : Achievements.IsLocked(a) ? "· " : "○ ";
        }

        void Fill(string select)
        {
            _tree.BeginUpdate();
            _tree.Nodes.Clear();
            TreeNode pick = null;
            foreach (AchievementCategory c in Achievements.Categories)
            {
                List<Achievement> list = Achievements.All.Where(a => a.Category == c.Id).OrderBy(a => a.Order).ToList();
                if (list.Count == 0) continue;
                int done = list.Count(Achievements.IsDone);
                var cn = new TreeNode(Content.T(c.Title) + "  (" + done + "/" + list.Count + ")") { Tag = c };
                foreach (Achievement a in list)
                {
                    var n = new TreeNode(Mark(a) + Content.T(a.Title)) { Tag = a };
                    if (Achievements.IsDone(a)) n.ForeColor = Palette.Muted;
                    else if (Achievements.IsLocked(a)) n.ForeColor = Color.FromArgb((Palette.Muted.R + Palette.Bg.R) / 2, (Palette.Muted.G + Palette.Bg.G) / 2, (Palette.Muted.B + Palette.Bg.B) / 2);
                    cn.Nodes.Add(n);
                    if (a.Id == select) pick = n;
                }
                if (done < list.Count) cn.Expand();
                _tree.Nodes.Add(cn);
            }
            _tree.EndUpdate();
            if (pick == null)
                foreach (TreeNode cn in _tree.Nodes)
                {
                    foreach (TreeNode n in cn.Nodes)
                    {
                        var a = (Achievement)n.Tag;
                        if (!Achievements.IsDone(a) && !Achievements.IsLocked(a)) { pick = n; break; }
                    }
                    if (pick != null) break;
                }
            if (pick != null) { pick.EnsureVisible(); _tree.SelectedNode = pick; }
            _summary.Text = Achievements.Summary() + "   ·   " + Achievements.LastCheck;
        }

        public void Refresh(string select)
        {
            string keep = select ?? (_current != null ? _current.Id : null);
            Fill(keep);
            if (_current != null) Select(_current);
        }

        void Select(Achievement a)
        {
            _current = a;
            _hint = 0;
            var blocks = new List<Block>();
            if (a == null)
            {
                blocks.Add(new Block { Kind = BlockKind.Title, Runs = { new Run { Text = Content.T("Achievements") } } });
                blocks.AddRange(Content.ParseBlocks(new[] {
                    Content.T("Steps that lead you from the first day to confident play. Each one says what to do, why, and how."),
                    "- " + Content.T("**○** available, **✓** done, **·** do the earlier steps first."),
                    "- " + Content.T("Steps in the interface are noticed at once. Steps about the state of your empire are checked after you **save the game**."),
                    "- " + Content.T("**Show me** points at the window or button you need. Press F1 in any game window for its help.") }));
                _doc.SetBlocks(blocks);
                _show.Enabled = _manual.Enabled = false;
                return;
            }
            bool done = Achievements.IsDone(a), locked = Achievements.IsLocked(a);
            blocks.Add(new Block { Kind = BlockKind.Title, Runs = { new Run { Text = Content.T(a.Title) } } });
            string state = done ? Content.T("Done {0}", Achievements.DoneDate(a)) : locked ? Content.T("Do the earlier steps first") : Content.T("Available");
            string check = a.Type == "db" ? Content.T("checked after you save the game") : a.Type == "ui" ? Content.T("noticed when you do it") : Content.T("mark it yourself when done");
            blocks.Add(new Block { Kind = BlockKind.Para, Runs = { new Run { Kind = RunKind.Mark, Text = state + "  ·  " + check + (string.IsNullOrEmpty(a.EstTime) ? "" : "  ·  " + Content.T("usually: {0}", Content.T(a.EstTime))) + "  ·  " + Content.T("difficulty {0}", a.Difficulty) } } });
            blocks.Add(new Block { Kind = BlockKind.H2, Runs = { new Run { Text = Content.T("Goal") } } });
            blocks.AddRange(Content.ParseBlocks(new[] { a.Goal ?? "" }));
            if (!string.IsNullOrEmpty(a.Why))
            {
                blocks.Add(new Block { Kind = BlockKind.H2, Runs = { new Run { Text = Content.T("Why") } } });
                blocks.AddRange(Content.ParseBlocks(new[] { a.Why }));
            }
            if (a.How.Count > 0)
            {
                blocks.Add(new Block { Kind = BlockKind.H2, Runs = { new Run { Text = Content.T("How") } } });
                blocks.AddRange(Content.ParseBlocks(a.How.Select((h, i) => (i + 1) + ". " + h)));
            }
            if (a.Requires.Count > 0)
            {
                blocks.Add(new Block { Kind = BlockKind.H2, Runs = { new Run { Text = Content.T("Comes after") } } });
                foreach (string r in a.Requires)
                {
                    Achievement q = Achievements.ById(r);
                    var b = new Block { Kind = BlockKind.Bullet };
                    b.Runs.Add(new Run { Kind = RunKind.Link, Target = "ach:" + r, Text = q != null ? Content.T(q.Title) : r });
                    if (q != null && Achievements.IsDone(q)) b.Runs.Add(new Run { Kind = RunKind.Mark, Text = "  ✓" });
                    blocks.Add(b);
                }
            }
            _doc.SetBlocks(blocks);
            _show.Enabled = a.HintTargets.Count > 0;
            _manual.Enabled = a.Type == "manual";
            _manual.Text = done ? Content.T("Not done") : Content.T("Mark done");
            _status.Text = "";
        }

        void ShowHint()
        {
            if (_current == null || _current.HintTargets.Count == 0) return;
            string target = _current.HintTargets[_hint % _current.HintTargets.Count];
            _hint++;
            string msg = Help.GoTo(target);
            _status.Text = msg ?? (_current.HintTargets.Count > 1 ? Content.T("Press Show me again for the next place ({0} of {1}).", _hint % _current.HintTargets.Count + 1, _current.HintTargets.Count) : "");
        }

        void OnLink(Run r)
        {
            if (r.Kind == RunKind.Link && r.Target.StartsWith("ach:")) { Refresh(r.Target.Substring(4)); return; }
            if (r.Kind == RunKind.Url) { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(r.Target) { UseShellExecute = true }); return; }
            if (r.Kind == RunKind.Term)
            {
                GlossaryEntry g = Content.Term(r.Target);
                if (g != null && g.See.Count > 0) _status.Text = Help.GoTo(g.See[0]) ?? "";
                return;
            }
            if (r.Kind == RunKind.Link) _status.Text = Help.GoTo(r.Target) ?? "";
        }
    }
}
