// Newcomer content for AuroraSkin: window help (content\help\<Window>.md), glossary
// (content\glossary.json) and control captions (lang\aurora.pot references), plus a small
// Markdown reader for the subset the help uses (see docs\content-tz\README.md §4, §6).
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace AuroraSkin
{
    enum RunKind { Text, Code, Link, Term, Url, Mark }

    sealed class Run
    {
        public RunKind Kind;
        public string Text;     // what is shown
        public string Target;   // Link: "Window" or "Window/control"; Term: glossary term; Url: address
        public bool Bold;
    }

    enum BlockKind { Title, H2, H3, Para, Bullet, Number }

    sealed class Block
    {
        public BlockKind Kind;
        public int Number;                      // for numbered list items
        public List<Run> Runs = new List<Run>();
        public string Anchor;                   // H2: heading text; H3: "Window/tab" when the heading starts with a link
        public string PlainText { get { return string.Concat(Runs.Select(r => r.Text)); } }
    }

    sealed class HelpDoc
    {
        public string Window, Title, OpenedFrom, Level;
        public List<string> Related = new List<string>();
        public List<Block> Blocks = new List<Block>();
    }

    sealed class GlossaryEntry
    {
        public string Term, Definition;
        public List<string> See = new List<string>();
    }

    static class Content
    {
        public static string Dir { get { return Path.Combine(Localization.BaseDir, "content"); } }

        static readonly Dictionary<string, HelpDoc> _help = new Dictionary<string, HelpDoc>(StringComparer.OrdinalIgnoreCase);
        static Dictionary<string, GlossaryEntry> _glossary;   // term and aliases, lower case
        static Dictionary<string, string> _captions;          // "Window/control" -> English caption

        // ---------- translation (lang\<lang>\help.po, template lang\templates\help.pot) ----------

        static Dictionary<string, string> _tr;
        static DateTime _trTime;

        /// <summary>
        /// Translation of one paragraph / list item / heading / window string, or the text itself.
        /// The file is re-read when it changes, so a translator sees edits on the next opening.
        /// </summary>
        public static string T(string text)
        {
            if (string.IsNullOrEmpty(text) || Localization.Language == "en") return text;
            EnsureTranslation();
            string s;
            return _tr.TryGetValue(text.Trim(), out s) ? s : text;
        }

        static void EnsureTranslation()
        {
            if (Localization.Language == "en") return;
            string file = Localization.LangFile(Localization.Language, "help");
            // local.po: texts of the local add-ons (AddOns.cs), if a local build has them
            string local = Localization.LangFile(Localization.Language, "local");
            try
            {
                DateTime t = File.Exists(file) ? File.GetLastWriteTimeUtc(file) : DateTime.MinValue;
                if (File.Exists(local)) { DateTime tl = File.GetLastWriteTimeUtc(local); if (tl > t) t = tl; }
                if (_tr == null || t != _trTime)
                {
                    var map = new Dictionary<string, string>(StringComparer.Ordinal);
                    foreach (string f in new[] { file, local })
                        if (File.Exists(f))
                            foreach (PoEntry e in PoFile.Parse(f))
                                if (e.Id.Length > 0 && !e.Fuzzy && !string.IsNullOrEmpty(e.Str)) map[e.Id] = e.Str;
                    _tr = map;
                    _trTime = t;
                    _help.Clear();   // parsed help holds translated text
                }
            }
            catch (Exception ex) { Skin.Log("content translation: " + ex.Message); _tr = _tr ?? new Dictionary<string, string>(); }
        }

        public static string T(string format, params object[] args) { return string.Format(T(format), args); }

        /// <summary>
        /// The newcomer path (content\newcomer-path.md). The help shows it like a window's help, but
        /// there is no game window behind it (the "*" keeps it apart from every form name).
        /// </summary>
        public const string Guide = "*NewcomerPath";

        /// <summary>The file of a help page: content\help\Window.md, or the newcomer path.</summary>
        public static string HelpFile(string window)
        {
            return window == Guide ? Path.Combine(Dir, "newcomer-path.md") : Path.Combine(Dir, "help", window + ".md");
        }

        public static bool HasHelp(string window)
        {
            return window != null && File.Exists(HelpFile(window));
        }

        /// <summary>Parsed help of a window, or null. Re-read when the file changes on disk.</summary>
        public static HelpDoc Help(string window)
        {
            string file = HelpFile(window);
            if (!File.Exists(file)) return null;
            EnsureTranslation();
            HelpDoc d;
            if (_help.TryGetValue(window, out d) && d != null && _helpTime.ContainsKey(window) && _helpTime[window] == File.GetLastWriteTimeUtc(file)) return d;
            try { d = ParseHelp(File.ReadAllLines(file, Encoding.UTF8)); }
            catch (Exception ex) { Skin.Log("help " + window + ": " + ex.Message); return null; }
            if (d.Window == null) d.Window = window;
            _help[window] = d;
            _helpTime[window] = File.GetLastWriteTimeUtc(file);
            return d;
        }
        static readonly Dictionary<string, DateTime> _helpTime = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        public static GlossaryEntry Term(string term)
        {
            if (_glossary == null) LoadGlossary();
            GlossaryEntry g;
            return term != null && _glossary.TryGetValue(term.ToLowerInvariant(), out g) ? g : null;
        }

        public static IEnumerable<string> HelpWindows()
        {
            string dir = Path.Combine(Dir, "help");
            if (!Directory.Exists(dir)) return new string[0];
            return Directory.GetFiles(dir, "*.md").Select(f => Path.GetFileNameWithoutExtension(f)).OrderBy(s => s);
        }

        // ---------- captions ----------

        /// <summary>
        /// Text to show for a link target: the control's caption (translated when a language is
        /// active), the window's help title, or a readable form of the control name.
        /// </summary>
        public static string Caption(string target)
        {
            if (string.IsNullOrEmpty(target)) return "";
            if (target == Guide) return Content.T("Newcomer path");
            int slash = target.IndexOf('/');
            if (slash < 0)
            {
                // window titles: the interface translation if it has one, else the help's
                string title = WindowTitle(target), shown = Localization.Translate(target, title);
                return shown != title ? shown : T(title);
            }
            string window = target.Substring(0, slash), control = target.Substring(slash + 1);
            if (_captions == null) LoadCaptions();
            string en;
            if (_captions.TryGetValue(target, out en)) return Localization.Translate(window, en);
            // lists, tables, drop-downs and fields have no caption: in a translated help an English
            // name in the middle of the text reads badly, so the link just says "show"
            if (Localization.Language != "en" && NoCaption.IsMatch("/" + control)) return Content.T("show");
            return Readable(control);
        }

        static readonly Dictionary<string, string> _titles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// "title:" from the help file's front matter only. Parsing the whole help here would recurse:
        /// help files link to each other, and every link asks for its window's title.
        /// </summary>
        static string WindowTitle(string window)
        {
            string t;
            if (_titles.TryGetValue(window, out t)) return t;
            t = window;
            string file = Path.Combine(Dir, "help", window + ".md");
            try
            {
                if (File.Exists(file))
                {
                    int dashes = 0;
                    foreach (string l in File.ReadLines(file, Encoding.UTF8))
                    {
                        if (l.Trim() == "---" && ++dashes == 2) break;
                        if (dashes == 1 && l.StartsWith("title:")) { t = l.Substring(6).Trim().Trim('"'); break; }
                    }
                }
            }
            catch (Exception ex) { Skin.Log("help title " + window + ": " + ex.Message); }
            if (window == "Minerals" && t == window) t = "Mineral Search";
            _titles[window] = t;
            return t;
        }

        /// <summary>"cboResearchFields" -> "Research Fields", "lstvSB" -> "SB".</summary>
        internal static string Readable(string name)
        {
            string s = Regex.Replace(name, "^(cmd|chk|cbo|lstv|lst|tv|txt|lbl|tab|opt|rdo|num|grp|pnl|flp)(?=[A-Z0-9])", "");
            s = Regex.Replace(s, "(?<=[a-z0-9])(?=[A-Z])", " ");
            return s.Length > 0 ? s : name;
        }

        // lists, tables, trees, drop-downs and text fields: their strings in the .pot are items or column headers, not captions
        static readonly Regex NoCaption = new Regex("/(lstv|lst|tv|cbo|txt|flp|d_)", RegexOptions.Compiled);

        static void LoadCaptions()
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string pot = Localization.TemplateFile("interface");
            try
            {
                if (File.Exists(pot))
                    foreach (PoEntry e in PoFile.Parse(pot))
                    {
                        if (e.Id.Length == 0) continue;
                        foreach (string refs in e.References)
                            foreach (string r in refs.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                                if (r.IndexOf('/') > 0 && !map.ContainsKey(r) && !NoCaption.IsMatch(r)) map[r] = e.Id.Trim();
                    }
            }
            catch (Exception ex) { Skin.Log("captions: " + ex.Message); }
            _captions = map;
        }

        // ---------- glossary ----------

        static void LoadGlossary()
        {
            var map = new Dictionary<string, GlossaryEntry>(StringComparer.OrdinalIgnoreCase);
            string file = Path.Combine(Dir, "glossary.json");
            try
            {
                if (File.Exists(file))
                {
                    var list = (IEnumerable)Json().DeserializeObject(File.ReadAllText(file, Encoding.UTF8));
                    foreach (Dictionary<string, object> o in list)
                    {
                        var g = new GlossaryEntry { Term = Str(o, "term"), Definition = Str(o, "definition") };
                        g.See.AddRange(Strs(o, "see"));
                        map[g.Term] = g;
                        foreach (string a in Strs(o, "aliases")) if (!map.ContainsKey(a)) map[a] = g;
                    }
                }
            }
            catch (Exception ex) { Skin.Log("glossary: " + ex.Message); }
            _glossary = map;
        }

        // ---------- JSON helpers ----------

        public static JavaScriptSerializer Json() { return new JavaScriptSerializer { MaxJsonLength = 64 << 20 }; }

        public static string Str(Dictionary<string, object> o, string key)
        {
            object v;
            return o != null && o.TryGetValue(key, out v) && v != null ? Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture) : null;
        }

        public static List<string> Strs(Dictionary<string, object> o, string key)
        {
            object v;
            var list = new List<string>();
            if (o != null && o.TryGetValue(key, out v))
            {
                if (v is string) { if (((string)v).Length > 0) list.Add((string)v); }
                else if (v is IEnumerable) foreach (object x in (IEnumerable)v) { if (x != null) list.Add(x.ToString()); }
            }
            return list;
        }

        // ---------- Markdown ----------

        internal static HelpDoc ParseHelp(string[] lines)
        {
            var d = new HelpDoc();
            int i = 0;
            if (lines.Length > 0 && lines[0].Trim() == "---")
            {
                for (i = 1; i < lines.Length && lines[i].Trim() != "---"; i++)
                {
                    string l = lines[i];
                    int c = l.IndexOf(':');
                    if (c <= 0) continue;
                    string k = l.Substring(0, c).Trim(), v = l.Substring(c + 1).Trim();
                    int hash = v.IndexOf(" #");
                    if (hash >= 0 && !v.StartsWith("\"")) v = v.Substring(0, hash).Trim();
                    if (v.Length >= 2 && v[0] == '"' && v[v.Length - 1] == '"') v = v.Substring(1, v.Length - 2);
                    if (k == "window") d.Window = v;
                    else if (k == "title") d.Title = v;
                    else if (k == "opened_from") d.OpenedFrom = T(v);
                    else if (k == "level") d.Level = v;
                    else if (k == "related") d.Related.AddRange(v.Trim('[', ']').Split(',').Select(s => s.Trim()).Where(s => s.Length > 0));
                }
                i++;
            }
            d.Blocks.AddRange(ParseBlocks(lines.Skip(i)));
            return d;
        }

        static readonly Regex NumberItem = new Regex(@"^(\d+)\.\s+(.*)$");

        internal static List<Block> ParseBlocks(IEnumerable<string> lines)
        {
            var blocks = new List<Block>();
            foreach (string raw in lines)
            {
                string l = raw.TrimEnd();
                if (l.Trim().Length == 0) continue;
                Block b;
                Match m;
                // every unit is looked up whole (as lang\content.pot lists it), then parsed
                if (l.StartsWith("### ")) b = Heading(BlockKind.H3, l.Substring(4));
                else if (l.StartsWith("## ")) b = Heading(BlockKind.H2, l.Substring(3));
                else if (l.StartsWith("# ")) b = Heading(BlockKind.Title, l.Substring(2));
                else if (l.TrimStart().StartsWith("- ") || l.TrimStart().StartsWith("* ")) b = new Block { Kind = BlockKind.Bullet, Runs = Inline(T(l.TrimStart().Substring(2))) };
                else if ((m = NumberItem.Match(l.TrimStart())).Success) b = new Block { Kind = BlockKind.Number, Number = int.Parse(m.Groups[1].Value), Runs = Inline(T(m.Groups[2].Value)) };
                else b = new Block { Kind = BlockKind.Para, Runs = Inline(T(l.Trim())) };
                blocks.Add(b);
            }
            return blocks;
        }

        static Block Heading(BlockKind kind, string text)
        {
            var b = new Block { Kind = kind };
            text = text.Trim();
            Match m = Regex.Match(text, @"^\[\[([^\]]+)\]\]\s*(.*)$");
            if (m.Success)
            {
                // "### [[Economics/tabMining]] Mining": the tab's own (translated) caption is the heading.
                b.Anchor = m.Groups[1].Value;
                string cap = Caption(b.Anchor);
                if (cap == Readable(b.Anchor.Substring(b.Anchor.IndexOf('/') + 1)) && m.Groups[2].Value.Length > 0) cap = m.Groups[2].Value;
                b.Runs.Add(new Run { Kind = RunKind.Link, Text = cap, Target = b.Anchor, Bold = true });
            }
            else
            {
                b.Anchor = text;   // the English heading
                b.Runs = Inline(T(text));
            }
            return b;
        }

        static readonly Regex InlineToken = new Regex(@"\*\*|\[\[([^\]]+)\]\]|\{\{([^}]+)\}\}|\[([^\]]+)\]\((https?://[^)\s]+)\)|`([^`]+)`|\[(UNVERIFIED[^\]]*|OLD VERSION\?|NOT IN INVENTORY[^\]]*)\]");

        internal static List<Run> Inline(string s)
        {
            var runs = new List<Run>();
            bool bold = false;
            int pos = 0;
            foreach (Match m in InlineToken.Matches(s))
            {
                if (m.Index > pos) runs.Add(new Run { Kind = RunKind.Text, Text = s.Substring(pos, m.Index - pos), Bold = bold });
                pos = m.Index + m.Length;
                if (m.Value == "**") { bold = !bold; continue; }
                if (m.Groups[1].Success)
                {
                    // [[Window/control]] or, in a translation, [[Window/control|shown words]]
                    string target = m.Groups[1].Value, shown = null;
                    int bar = target.IndexOf('|');
                    if (bar >= 0) { shown = target.Substring(bar + 1).Trim(); target = target.Substring(0, bar).Trim(); }
                    runs.Add(new Run { Kind = RunKind.Link, Target = target, Text = string.IsNullOrEmpty(shown) ? Caption(target) : shown, Bold = bold });
                }
                else if (m.Groups[2].Success)
                {
                    // {{Term}} or, in a translation, {{Term|shown words}}
                    string term = m.Groups[2].Value, shown = term;
                    int bar = term.IndexOf('|');
                    if (bar >= 0) { shown = term.Substring(bar + 1).Trim(); term = term.Substring(0, bar).Trim(); }
                    GlossaryEntry g = Term(term);
                    runs.Add(new Run { Kind = g != null ? RunKind.Term : RunKind.Text, Target = term, Text = shown, Bold = bold });
                }
                else if (m.Groups[3].Success) runs.Add(new Run { Kind = RunKind.Url, Text = m.Groups[3].Value, Target = m.Groups[4].Value, Bold = bold });
                else if (m.Groups[5].Success) runs.Add(new Run { Kind = RunKind.Code, Text = m.Groups[5].Value, Bold = bold });
                else if (m.Groups[6].Success) runs.Add(new Run { Kind = RunKind.Mark, Text = "[" + m.Groups[6].Value + "]", Bold = false });
            }
            if (pos < s.Length) runs.Add(new Run { Kind = RunKind.Text, Text = s.Substring(pos), Bold = bold });
            return runs;
        }
    }
}
