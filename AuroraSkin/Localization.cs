// Localization core for AuroraSkin: gettext .po files, context-aware lookup and
// length-aware choice between translation variants.
//
// Files (next to the game):  lang/<code>.po   e.g. lang/ru.po, lang/fr.po
// Language selection:        --lang=<code> flag, else "Language=<code>" in AuroraSkin.ini,
//                            else "en" (= original English, no translation).
//
// Translation variants: a msgstr may hold several variants separated by '|', longest first,
// e.g.  msgstr "Переименовать верфь|Переим. верфь"  — the first one that fits the available
// space is shown. A literal '|' is written as "||".
//
// Context: an entry with msgctxt "<WindowName>" applies only in that window and wins over the
// context-free entry with the same msgid. Fuzzy entries and empty msgstr are ignored (gettext
// convention), so the English text is shown for them.
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AuroraSkin
{
    public sealed class PoEntry
    {
        public string Context;            // msgctxt, null if none
        public string Id;                 // msgid
        public string Str;                // msgstr ("" = untranslated)
        public bool Fuzzy;                // "#, fuzzy"
        public readonly List<string> TranslatorComments = new List<string>(); // "# ..."
        public readonly List<string> ExtractedComments = new List<string>();  // "#. ..."
        public readonly List<string> References = new List<string>();         // "#: ..."
    }

    public static class PoFile
    {
        public static List<PoEntry> Parse(string path)
        {
            return Parse(File.ReadAllLines(path, Encoding.UTF8));
        }

        public static List<PoEntry> Parse(string[] lines)
        {
            var entries = new List<PoEntry>();
            PoEntry cur = null;
            string field = null; // which keyword the following "..." continuation lines belong to
            var sb = new StringBuilder();

            Action flushField = delegate
            {
                if (cur == null || field == null) return;
                string v = sb.ToString();
                if (field == "msgctxt") cur.Context = v;
                else if (field == "msgid") cur.Id = v;
                else if (field == "msgstr") cur.Str = v;
                field = null;
                sb.Length = 0;
            };
            Action flushEntry = delegate
            {
                flushField();
                if (cur != null && cur.Id != null) entries.Add(cur);
                cur = null;
            };

            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (line.Length == 0) { flushEntry(); continue; }

                if (line.StartsWith("#"))
                {
                    // A comment after a complete entry starts the next one.
                    if (cur != null && cur.Str != null || field == "msgstr") flushEntry();
                    if (cur == null) cur = new PoEntry();
                    if (line.StartsWith("#,")) { if (line.Contains("fuzzy")) cur.Fuzzy = true; }
                    else if (line.StartsWith("#.")) cur.ExtractedComments.Add(line.Substring(2).Trim());
                    else if (line.StartsWith("#:")) cur.References.Add(line.Substring(2).Trim());
                    else if (line.StartsWith("#~")) { } // obsolete entry: ignored
                    else cur.TranslatorComments.Add(line.Substring(1).Trim());
                    continue;
                }

                if (line.StartsWith("\""))
                {
                    if (field != null) sb.Append(Unquote(line));
                    continue;
                }

                string keyword = line.Split(new[] { ' ', '\t' }, 2)[0];
                if (keyword == "msgctxt" || keyword == "msgid" || keyword == "msgstr" || keyword.StartsWith("msgstr["))
                {
                    // A new msgctxt/msgid after a msgstr means a new entry without a blank line.
                    if ((keyword == "msgctxt" || keyword == "msgid") && cur != null && (cur.Str != null || field == "msgstr"))
                        flushEntry();
                    flushField();
                    if (cur == null) cur = new PoEntry();
                    // Plural forms are not used by the game: msgstr[0] is taken as msgstr and
                    // the other forms are skipped.
                    if (keyword.StartsWith("msgstr[")) field = keyword == "msgstr[0]" ? "msgstr" : "skip";
                    else field = keyword;
                    int q = line.IndexOf('"');
                    if (q >= 0) sb.Append(Unquote(line.Substring(q)));
                }
                // msgid_plural and unknown keywords are ignored.
            }
            flushEntry();
            return entries;
        }

        // "text with \"escapes\"" -> text with "escapes"
        public static string Unquote(string s)
        {
            s = s.Trim();
            if (s.Length >= 2 && s[0] == '"' && s[s.Length - 1] == '"') s = s.Substring(1, s.Length - 2);
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c != '\\' || i + 1 >= s.Length) { sb.Append(c); continue; }
                char n = s[++i];
                switch (n)
                {
                    case 'n': sb.Append('\n'); break;
                    case 't': sb.Append('\t'); break;
                    case 'r': sb.Append('\r'); break;
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    default: sb.Append('\\').Append(n); break;
                }
            }
            return sb.ToString();
        }

        public static string Quote(string s)
        {
            var sb = new StringBuilder(s.Length + 2);
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\t': sb.Append("\\t"); break;
                    case '\r': sb.Append("\\r"); break;
                    default: sb.Append(c); break;
                }
            }
            sb.Append('"');
            return sb.ToString();
        }
    }

    public static class Localization
    {
        const char ContextSeparator = '\u0004'; // gettext's own msgctxt/msgid separator

        static Dictionary<string, string> _map = new Dictionary<string, string>(StringComparer.Ordinal);
        static readonly HashSet<string> _warned = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>Active language code ("en" = original, no translation).</summary>
        public static string Language = "en";

        public static bool Active { get { return Language != "en" && _map.Count > 0; } }

        public static string BaseDir { get { return AppDomain.CurrentDomain.BaseDirectory; } }
        public static string LangDir { get { return Path.Combine(BaseDir, "lang"); } }

        // Layout: lang\<code>\interface.po, database.po, events.po, help.po; templates in
        // lang\templates\<kind>.pot. Version 1.0.1 and earlier used flat names (lang\ru.po,
        // db.ru.po, events.ru.po, content.ru.po; aurora.pot, db.pot…), still read when present.
        static readonly Dictionary<string, string[]> Legacy = new Dictionary<string, string[]>
        {
            { "interface", new[] { "{0}.po", "aurora.pot" } },
            { "database",  new[] { "db.{0}.po", "db.pot" } },
            { "events",    new[] { "events.{0}.po", "events.pot" } },
            { "help",      new[] { "content.{0}.po", "content.pot" } },
        };

        /// <summary>The translation file of one kind (interface, database, events, help) for a language.</summary>
        public static string LangFile(string lang, string kind)
        {
            string file = Path.Combine(LangDir, lang, kind + ".po");
            if (File.Exists(file) || !Legacy.ContainsKey(kind)) return file;   // local.po has no old layout
            string old = Path.Combine(LangDir, string.Format(Legacy[kind][0], lang));
            return File.Exists(old) ? old : file;
        }

        /// <summary>The template (.pot) of one kind.</summary>
        public static string TemplateFile(string kind)
        {
            string file = Path.Combine(LangDir, "templates", kind + ".pot");
            if (File.Exists(file)) return file;
            string old = Path.Combine(LangDir, Legacy[kind][1]);
            return File.Exists(old) ? old : file;
        }

        /// <summary>Picks the language (flag, then AuroraSkin.ini, then "en") and loads its .po file.</summary>
        public static void Init(string flagLanguage)
        {
            string lang = flagLanguage;
            if (string.IsNullOrEmpty(lang)) lang = ReadIni(Path.Combine(BaseDir, "AuroraSkin.ini"), "Language");
            if (string.IsNullOrEmpty(lang)) lang = "en";
            lang = lang.Trim().ToLowerInvariant();
            Language = lang;
            _map = new Dictionary<string, string>(StringComparer.Ordinal);
            if (lang == "en") return;

            string file = LangFile(lang, "interface");
            if (!File.Exists(file))
            {
                // a language may be started with any of its files (help or database first)
                bool any = new[] { "database", "events", "help" }.Any(k => File.Exists(LangFile(lang, k)));
                if (!any) { Skin.Log("language '" + lang + "': no translation files in " + Path.Combine(LangDir, lang) + ", using English"); Language = "en"; return; }
                Skin.Log("language '" + lang + "': no interface translation (" + file + ")");
            }
            if (File.Exists(file))
            {
                int n = Load(file);
                Skin.Log("language '" + lang + "': " + n + " translations from " + file);
            }
            string events = LangFile(lang, "events");
            if (File.Exists(events)) Skin.Log("event messages: " + LoadEvents(events) + " templates and fragments from " + events);
            string names = LangFile(lang, "database");
            if (File.Exists(names)) Skin.Log("event messages: " + LoadNames(names) + " names from " + names);
        }

        /// <summary>Loads translations from a .po file, replacing the current ones. Returns the count.</summary>
        public static int Load(string poFile)
        {
            var map = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (PoEntry e in PoFile.Parse(poFile))
            {
                if (e.Id.Length == 0 || e.Fuzzy || string.IsNullOrEmpty(e.Str)) continue; // header / untranslated
                map[Key(e.Context, e.Id)] = e.Str;
            }
            _map = map;
            _labelTemplates = LabelTemplates(PoFile.Parse(poFile)); lock (_builtCache) _builtCache.Clear();
            return map.Count;
        }

        // ---------- labels built in code ----------
        // The game builds some labels from pieces, groups separated by runs of spaces:
        // "Sol System     Orbiting Earth     No Orders". A label without a whole translation is
        // translated group by group: a group as a whole, with its numbers as {0}… (as tree nodes),
        // or by a template whose {0}, {1}… stand for any text ("Orbiting {0}", "{0} System").

        sealed class LabelTemplate
        {
            public string Context;
            public System.Text.RegularExpressions.Regex Pattern;
            public string Str;
            public int Literal;   // characters outside the placeholders: more specific templates first
        }

        static List<LabelTemplate> _labelTemplates = new List<LabelTemplate>();
        static readonly System.Text.RegularExpressions.Regex Placeholder = new System.Text.RegularExpressions.Regex(@"\{(\d)\}");
        static readonly System.Text.RegularExpressions.Regex GroupSeparator = new System.Text.RegularExpressions.Regex(@"( {3,})");

        static List<LabelTemplate> LabelTemplates(IEnumerable<PoEntry> entries)
        {
            var list = new List<LabelTemplate>();
            foreach (PoEntry e in entries)
            {
                if (e.Id.Length == 0 || e.Fuzzy || string.IsNullOrEmpty(e.Str) || !Placeholder.IsMatch(e.Id)) continue;
                string literal = Placeholder.Replace(e.Id, "");
                if (literal.Trim().Length == 0) continue;   // "{0}" alone would match everything
                string pattern = "^" + Placeholder.Replace(System.Text.RegularExpressions.Regex.Escape(e.Id).Replace(@"\{", "{"),
                    m => "(?<p" + m.Groups[1].Value + ">.+?)") + "$";
                list.Add(new LabelTemplate
                {
                    Context = string.IsNullOrEmpty(e.Context) ? null : e.Context,
                    Pattern = new System.Text.RegularExpressions.Regex(pattern, System.Text.RegularExpressions.RegexOptions.Singleline),
                    Str = Variants(e.Str).FirstOrDefault() ?? e.Str,
                    Literal = literal.Length
                });
            }
            // window-specific first, then the longest literal text
            list.Sort((a, b) => a.Context == null && b.Context != null ? 1 : a.Context != null && b.Context == null ? -1 : b.Literal.CompareTo(a.Literal));
            return list;
        }

        /// <summary>
        /// Text to show for a label the game built in code; the original text if no group of it
        /// has a translation. Call only when the whole text has no translation.
        /// </summary>
        public static string TranslateLabel(string context, string text)
        {
            if (string.IsNullOrEmpty(text) || _map.Count == 0) return text;
            string[] parts = GroupSeparator.Split(text);   // groups and, between them, the separators
            bool changed = false;
            for (int i = 0; i < parts.Length; i += 2)
            {
                string part = parts[i];
                if (part.Trim().Length == 0) continue;
                string lead = part.Substring(0, part.Length - part.TrimStart().Length);
                string trail = part.Substring(part.TrimEnd().Length);
                string core = part.Trim();
                string s = TranslatePart(context, core) ?? MatchLabelTemplate(context, core);
                if (s == null || s == core) continue;
                parts[i] = lead + s + trail;
                changed = true;
            }
            return changed ? string.Concat(parts) : text;
        }

        static string MatchLabelTemplate(string context, string text)
        {
            foreach (LabelTemplate t in _labelTemplates)
            {
                if (t.Context != null && t.Context != context) continue;
                var m = t.Pattern.Match(text);
                if (!m.Success) continue;
                return Placeholder.Replace(t.Str, p =>
                {
                    var g = m.Groups["p" + p.Groups[1].Value];
                    return g.Success ? g.Value : p.Value;
                });
            }
            return null;
        }

        static string Key(string context, string id)
        {
            return string.IsNullOrEmpty(context) ? id : context + ContextSeparator + id;
        }

        /// <summary>Raw msgstr for the text (context-specific first), or null if untranslated.</summary>
        public static string Lookup(string context, string text)
        {
            if (string.IsNullOrEmpty(text) || _map.Count == 0) return null;
            string s = LookupExact(context, text);
            if (s != null) return s;
            // The game pads some strings with spaces for alignment ("Enter Ship Names      "):
            // fall back to the trimmed text so one translation covers every padding.
            string trimmed = text.Trim();
            return trimmed.Length > 0 && trimmed.Length != text.Length ? LookupExact(context, trimmed) : null;
        }

        static string LookupExact(string context, string text)
        {
            string s;
            if (!string.IsNullOrEmpty(context) && _map.TryGetValue(Key(context, text), out s)) return s;
            return _map.TryGetValue(text, out s) ? s : null;
        }

        /// <summary>Splits a msgstr into its variants ('|' separates, "||" is a literal '|').</summary>
        public static List<string> Variants(string msgstr)
        {
            var list = new List<string>();
            var sb = new StringBuilder();
            for (int i = 0; i < msgstr.Length; i++)
            {
                char c = msgstr[i];
                if (c == '|')
                {
                    if (i + 1 < msgstr.Length && msgstr[i + 1] == '|') { sb.Append('|'); i++; continue; }
                    list.Add(sb.ToString()); sb.Length = 0; continue;
                }
                sb.Append(c);
            }
            list.Add(sb.ToString());
            list.RemoveAll(v => v.Length == 0);
            return list;
        }

        /// <summary>
        /// Text to show instead of <paramref name="text"/>: the first translation variant for which
        /// <paramref name="fits"/> returns true; if none fits, the last (shortest) variant, with a
        /// one-time warning in the log; without <paramref name="fits"/>, the first (full) variant;
        /// the original text if there is no translation.
        /// </summary>
        public static string Translate(string context, string text, Func<string, bool> fits)
        {
            if (_map.Count == 0) return text; // English / no language file: the fast path
            string msgstr = Lookup(context, text);
            if (msgstr == null) return text;
            List<string> variants = Variants(msgstr);
            if (variants.Count == 0) return text;
            // The game indents sub-rows with leading spaces ("   Construction Workers"); a translation
            // written without them keeps the original indent.
            int indent = 0;
            while (indent < text.Length && text[indent] == ' ') indent++;
            if (indent > 0)
                for (int i = 0; i < variants.Count; i++)
                    if (variants[i].Length > 0 && variants[i][0] != ' ') variants[i] = text.Substring(0, indent) + variants[i];
            if (fits == null) return variants[0]; // no space limit: the full variant
            {
                foreach (string v in variants) if (fits(v)) return v;
                string key = Key(context, text);
                lock (_warned)
                    if (_warned.Add(key))
                        Skin.Log("translation does not fit: [" + (context ?? "") + "] \"" + text + "\" -> \"" + variants[variants.Count - 1] + "\"");
            }
            return variants[variants.Count - 1];
        }

        public static string Translate(string context, string text)
        {
            return Translate(context, text, null);
        }

        static readonly Dictionary<string, string> _builtCache = new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>
        /// Translate for text the game builds in code (table cells, list and drop-down items, window
        /// titles): the whole text if it has a translation, else group by group with number and
        /// label templates (TranslateLabel), and dates ("01 January 2050") in any case.
        /// </summary>
        public static string TranslateBuilt(string context, string text, Func<string, bool> fits)
        {
            if (string.IsNullOrEmpty(text) || _map.Count == 0) return text;
            string shown = Translate(context, text, fits);
            if (shown != text) return Dates(shown);
            string key = Key(context, text), done;
            lock (_builtCache)
            {
                if (_builtCache.TryGetValue(key, out done)) return done;
                done = Dates(TranslateLabel(context, text));
                if (_builtCache.Count > 20000) _builtCache.Clear();
                _builtCache[key] = done;
                return done;
            }
        }

        public static string TranslateBuilt(string context, string text) { return TranslateBuilt(context, text, null); }

        /// <summary>
        /// A description the game builds line by line (class, component, ship): the whole text if it
        /// has a translation, else every line with TranslateBuilt. Line breaks are kept as they are.
        /// </summary>
        public static string TranslateLines(string context, string text)
        {
            if (string.IsNullOrEmpty(text) || _map.Count == 0) return text;
            string whole = Translate(context, text);
            if (whole != text) return whole;
            string[] lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i], cr = line.EndsWith("\r") ? "\r" : "";
                string body = cr.Length > 0 ? line.Substring(0, line.Length - 1) : line;
                if (body.Trim().Length == 0) continue;
                lines[i] = TranslateBuilt(context, body) + cr;
            }
            return string.Join("\n", lines);
        }

        static readonly System.Text.RegularExpressions.Regex DateRx = new System.Text.RegularExpressions.Regex(
            @"\b(\d{1,2}) (January|February|March|April|May|June|July|August|September|October|November|December) (\d{4})\b");

        /// <summary>
        /// "01 January 2050" -> "01 января 2050": the month as msgctxt "date" (the form a date needs,
        /// which is not always the month's name on its own). Unchanged without such entries.
        /// </summary>
        public static string Dates(string text)
        {
            if (string.IsNullOrEmpty(text) || _map.Count == 0 || text.IndexOf(' ') < 0) return text;
            return DateRx.Replace(text, m =>
            {
                string month;
                return _map.TryGetValue(Key("date", m.Groups[2].Value), out month) && month.Length > 0
                    ? m.Groups[1].Value + " " + Variants(month)[0] + " " + m.Groups[3].Value : m.Value;
            });
        }

        // ---------- tree nodes ----------
        // Tree nodes are built in code: "Scientists (12)", "Admin Rating 6  (1)". A node is translated
        // as a whole; else without a trailing count "(12)", which is put back; and both ways numbers
        // may be written as {0}, {1}… in the msgid ("Admin Rating {0}").
        static readonly System.Text.RegularExpressions.Regex NodeCount =
            new System.Text.RegularExpressions.Regex(@"^(?<head>.*?\S)(?<tail>\s*\(\d[\d,.]*\)\s*)$");
        static readonly System.Text.RegularExpressions.Regex Number =
            new System.Text.RegularExpressions.Regex(@"\d[\d,.]*");

        /// <summary>Text to show for a tree node; the original text if there is no translation.</summary>
        public static string TranslateNode(string context, string text)
        {
            if (string.IsNullOrEmpty(text) || _map.Count == 0) return text;
            string s = TranslatePart(context, text);
            if (s != null) return s;
            var m = NodeCount.Match(text);
            if (m.Success)
            {
                s = TranslatePart(context, m.Groups["head"].Value);
                if (s != null) return s + m.Groups["tail"].Value;
            }
            return text;
        }

        /// <summary>The node text with its numbers as {0}, {1}… (the msgid of a node template).</summary>
        public static string NodeTemplate(string text)
        {
            int n = 0;
            return Number.Replace(text, delegate { return "{" + (n++) + "}"; });
        }

        static string TranslatePart(string context, string text)
        {
            if (Lookup(context, text) != null) return Translate(context, text);
            if (!Number.IsMatch(text)) return null;
            string template = NodeTemplate(text);
            string msgstr = Lookup(context, template);
            if (msgstr == null) return null;
            List<string> variants = Variants(msgstr);
            if (variants.Count == 0) return null;
            var numbers = Number.Matches(text);
            string r = variants[0];
            for (int i = 0; i < numbers.Count; i++) r = r.Replace("{" + i + "}", numbers[i].Value);
            return r;
        }

        // ---------- event messages (lang/events.<lang>.po) ----------
        // The game builds event texts in code from pieces: "Research into " + name + " completed".
        // Entries with msgctxt "template" are whole messages with {0}, {1}… for the variable parts
        // ("Research into {0} completed"); entries with msgctxt "fragment" are the pieces themselves,
        // spaces included (" has completed an orbital survey of "). A message is translated by its
        // exact entry, else by the first template that matches (the parts filled in are translated
        // by fragments too), else piece by piece, longest pieces first.

        sealed class EventTemplate { public Regex Pattern; public string Result; public int[] Order; }
        static List<EventTemplate> _templates = new List<EventTemplate>();
        static List<KeyValuePair<string, string>> _fragments = new List<KeyValuePair<string, string>>();
        static Dictionary<char, List<KeyValuePair<string, string>>> _fragIndex = new Dictionary<char, List<KeyValuePair<string, string>>>();
        static readonly Dictionary<string, string> _eventCache = new Dictionary<string, string>(StringComparer.Ordinal);
        static Dictionary<string, string> _names = new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>
        /// Names from the database translation (lang/db.&lt;lang&gt;.po: technologies, installations…):
        /// a template part that is such a name is shown translated, also in messages written before
        /// the database was translated.
        /// </summary>
        public static int LoadNames(string poFile)
        {
            var names = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (PoEntry e in PoFile.Parse(poFile))
                if (e.Id.Length > 0 && !e.Fuzzy && !string.IsNullOrEmpty(e.Str) && !e.Id.Contains("\n") && e.Id.Length < 80)
                    names[e.Id.Trim()] = Variants(e.Str)[0];
            lock (_eventCache) { _names = names; _eventCache.Clear(); }
            return names.Count;
        }

        static string Part(string text)
        {
            string n;
            return _names.TryGetValue(text.Trim(), out n) ? n : Fragments(text);
        }

        /// <summary>Loads lang/events.&lt;lang&gt;.po (templates and fragments). Returns the entry count.</summary>
        public static int LoadEvents(string poFile)
        {
            var templates = new List<EventTemplate>();
            var fragments = new List<KeyValuePair<string, string>>();
            foreach (PoEntry e in PoFile.Parse(poFile))
            {
                if (e.Id.Length == 0 || e.Fuzzy || string.IsNullOrEmpty(e.Str)) continue;
                if (e.Context == "template")
                {
                    var order = new List<int>();
                    string re = "^" + Regex.Replace(Regex.Escape(e.Id), @"\\\{(\d+)}", m => { order.Add(int.Parse(m.Groups[1].Value)); return "(.+?)"; }) + "$";
                    templates.Add(new EventTemplate { Pattern = new Regex(re, RegexOptions.Singleline), Result = e.Str, Order = order.ToArray() });
                }
                else if (e.Context == "fragment" && e.Id.Trim().Length > 0 && !BareWordFragment(e.Id)) fragments.Add(new KeyValuePair<string, string>(e.Id, e.Str));
            }
            fragments.Sort((a, b) => b.Key.Length.CompareTo(a.Key.Length));
            var index = new Dictionary<char, List<KeyValuePair<string, string>>>();
            foreach (var f in fragments)
            {
                List<KeyValuePair<string, string>> l;
                if (!index.TryGetValue(f.Key[0], out l)) index[f.Key[0]] = l = new List<KeyValuePair<string, string>>();
                l.Add(f);   // longest first, as sorted above
            }
            lock (_eventCache) { _templates = templates; _fragments = fragments; _fragIndex = index; _eventCache.Clear(); }
            return templates.Count + fragments.Count;
        }

        static readonly Regex OneWord = new Regex(@"^\s?[A-Za-z]+\s?$");
        static readonly HashSet<string> Units = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "tons", "ton", "km", "atm", "days", "hours", "seconds", "litres", "months", "years", "kg", "mm" };

        /// <summary>
        /// A fragment that is one bare word with at most a single space around it (" of ", " Engine",
        /// "New "). Such a word also turns up inside names the game puts into messages ("Imperium of
        /// Man", "Conventional Engine EP20.00"), so it is not used. A word with report layout around
        /// it ("   Shields ", "Terraformer: ") or a unit (" tons") is safe and kept.
        /// </summary>
        internal static bool BareWordFragment(string id)
        {
            return OneWord.IsMatch(id) && !Units.Contains(id.Trim());
        }

        /// <summary>An event message in the active language (see LoadEvents).</summary>
        public static string TranslateEvent(string text)
        {
            if (string.IsNullOrEmpty(text) || (_templates.Count == 0 && _fragments.Count == 0)) return Translate(null, text);
            lock (_eventCache)
            {
                string done;
                if (_eventCache.TryGetValue(text, out done)) return done;
                string exact = Lookup(null, text);
                string result = exact != null ? Variants(exact)[0] : null;
                if (result == null)
                    foreach (EventTemplate t in _templates)
                    {
                        Match m = t.Pattern.Match(text);
                        if (!m.Success) continue;
                        var parts = new string[t.Order.Length == 0 ? 0 : t.Order.Max() + 1];
                        for (int i = 0; i < t.Order.Length; i++) parts[t.Order[i]] = Part(m.Groups[i + 1].Value);
                        result = Regex.Replace(t.Result, @"\{(\d+)}", x => { int k = int.Parse(x.Groups[1].Value); return k < parts.Length ? parts[k] : x.Value; });
                        break;
                    }
                if (result == null) result = Fragments(text);
                result = Dates(result);
                if (_eventCache.Count > 20000) _eventCache.Clear();
                _eventCache[text] = result;
                return result;
            }
        }

        static string Fragments(string text)
        {
            if (_fragments.Count == 0) return text;
            var sb = new StringBuilder(text.Length + 16);
            int i = 0;
            while (i < text.Length)
            {
                KeyValuePair<string, string> hit = default(KeyValuePair<string, string>);
                List<KeyValuePair<string, string>> candidates;
                if (_fragIndex.TryGetValue(text[i], out candidates))
                    foreach (var f in candidates)
                        if (f.Key.Length <= text.Length - i && string.CompareOrdinal(text, i, f.Key, 0, f.Key.Length) == 0) { hit = f; break; }
                if (hit.Key == null) { sb.Append(text[i]); i++; continue; }
                sb.Append(hit.Value);
                i += hit.Key.Length;
            }
            return sb.ToString();
        }

        // Minimal INI reader: "key=value" lines, sections ignored, ';' / '#' comments.
        static string ReadIni(string path, string key)
        {
            try
            {
                if (!File.Exists(path)) return null;
                foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line[0] == ';' || line[0] == '#' || line[0] == '[') continue;
                    int eq = line.IndexOf('=');
                    if (eq > 0 && string.Equals(line.Substring(0, eq).Trim(), key, StringComparison.OrdinalIgnoreCase))
                        return line.Substring(eq + 1).Trim();
                }
            }
            catch (Exception ex) { Skin.Log("ini: " + ex.Message); }
            return null;
        }
    }
}
