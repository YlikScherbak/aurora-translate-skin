// Collect mode (--collect): records the English strings the game actually shows, with the
// window/control they appear in and the narrowest space available for them, into the gettext
// template lang/aurora.pot (merged with what the file already holds, so runs accumulate).
//
// Stage-0 filter: only strings with letters and without digits ("Annual Production 8m" and the
// like need templates, a later stage).
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace AuroraSkin
{
    public static class Collector
    {
        public static bool Enabled;
        const int MaxRefs = 6;
        const int NoLimit = 0;

        sealed class Item
        {
            public readonly SortedSet<string> Refs = new SortedSet<string>(StringComparer.Ordinal);
            public int Width = NoLimit;      // narrowest available width seen, logical px (0 = unknown/none)
            public float CharWidth;          // average char width of the font where Width was seen
        }

        static readonly Dictionary<string, Item> _items = new Dictionary<string, Item>(StringComparer.Ordinal);
        static readonly Dictionary<string, float> _charWidth = new Dictionary<string, float>(StringComparer.Ordinal);
        static readonly object _lock = new object();
        static bool _dirty;
        static System.Threading.Timer _timer;

        public static string PotPath { get { return Path.Combine(Localization.LangDir, "templates", "interface.pot"); } }

        public static void Start()
        {
            Enabled = true;
            try { LoadExisting(); }
            catch (Exception ex) { Skin.Log("collect: cannot read " + PotPath + ": " + ex.Message); }
            // Written only when something new was seen; often enough that a crash or a killed
            // process loses at most a few seconds of collecting.
            _timer = new System.Threading.Timer(delegate { Flush(); }, null, 5000, 5000);
            AppDomain.CurrentDomain.ProcessExit += delegate { Flush(); };
            Skin.Log("collect mode: writing " + PotPath);
        }

        /// <summary>Records <paramref name="text"/> shown by <paramref name="control"/> with
        /// <paramref name="width"/> logical pixels available (0 = no limit known).</summary>
        public static void Record(Control control, string text, int width, Font font, bool allowDigits = false)
        {
            if (!Enabled || control == null || !Wanted(text, allowDigits)) return;
            try
            {
                Form form = control as Form ?? control.FindForm();
                string window = form != null && form.Name.Length > 0 ? form.Name : "?";
                string name = control.Name.Length > 0 ? control.Name : control.GetType().Name;
                string reference = control == form ? window : window + "/" + name;
                float cw = font != null ? CharWidth(font) : 0f;

                lock (_lock)
                {
                    Item item;
                    if (!_items.TryGetValue(text, out item)) { item = new Item(); _items[text] = item; _dirty = true; }
                    if (item.Refs.Count < MaxRefs && item.Refs.Add(reference)) _dirty = true;
                    if (width > 0 && (item.Width == NoLimit || width < item.Width))
                    {
                        item.Width = width;
                        if (cw > 0) item.CharWidth = cw;
                        _dirty = true;
                    }
                }
            }
            catch (Exception ex) { Skin.Log("collect: " + ex.Message); }
        }

        /// <summary>Records a text that has no control of its own (a message box line), under a made-up reference.</summary>
        public static void RecordText(string reference, string text)
        {
            if (!Enabled || !Wanted(text, true)) return;
            lock (_lock)
            {
                Item item;
                if (!_items.TryGetValue(text, out item)) { item = new Item(); _items[text] = item; _dirty = true; }
                if (item.Refs.Count < MaxRefs && item.Refs.Add(reference)) _dirty = true;
            }
        }
        /// <summary>
        /// Records a tree node: without a trailing count "(12)" and with its other numbers as {0}, {1}…
        /// ("Admin Rating 6  (1)" is recorded as "Admin Rating {0}"), the forms Localization.TranslateNode looks up.
        /// </summary>
        public static void RecordNode(Control tree, string text, Font font)
        {
            if (!Enabled || string.IsNullOrEmpty(text)) return;
            var m = System.Text.RegularExpressions.Regex.Match(text, @"^(?<head>.*?\S)\s*\(\d[\d,.]*\)\s*$");
            string head = m.Success ? m.Groups["head"].Value : text.Trim();
            Record(tree, Localization.NodeTemplate(head), NoLimit, font, true);
        }

        /// <summary>
        /// Records the groups of a label built in code ("Fuel 0m / 0m litres    MSP 0 / 0") that have
        /// numbers, with the numbers as {0}, {1}… ("Fuel {0}m / {1}m litres"). Groups with names
        /// instead of numbers ("Orbiting Earth") need templates written by hand.
        /// </summary>
        public static void RecordLabelGroups(Control label, string text)
        {
            if (!Enabled || string.IsNullOrEmpty(text)) return;
            foreach (string part in System.Text.RegularExpressions.Regex.Split(text, " {3,}"))
            {
                string g = part.Trim();
                if (g.Length == 0 || !g.Any(char.IsDigit) || !g.Any(char.IsLetter)) continue;
                Record(label, Localization.NodeTemplate(g), NoLimit, label.Font, true);
            }
        }

        /// <summary>
        /// Records the captions of every control of a window, also hidden ones and those on tabs
        /// nobody opened (buttons that appear only after a selection, nested tabs): painting alone
        /// misses them. The width is the control's own; a later paint may narrow it.
        /// </summary>
        public static void Sweep(Control c)
        {
            if (!Enabled || c == null) return;
            try
            {
                bool captioned = c is ButtonBase || c is GroupBox || c is TabPage || (c is Label && !c.Name.StartsWith("lbl"));
                if (captioned && !(c is Form))
                {
                    string text = Skin.OriginalText(c);
                    int width = c is TabPage || (c is Label && ((Label)c).AutoSize) ? NoLimit : c.Width;
                    Record(c, text, width, c.Font, true);   // fixed captions: digits are part of the text ("Research Speed  (100 = Normal)")
                }
                // tooltips of the control (the game's ToolTip components of the window)
                Form form = c.FindForm();
                if (form != null)
                    foreach (ToolTip tip in Skin.ToolTipsOf(form))
                    {
                        string tipText = Skin.OriginalToolTip(tip, c);
                        if (!string.IsNullOrEmpty(tipText)) Record(c, tipText, NoLimit, null, true);
                    }
                // drop-down items (small lists only: long ones are names — naming themes, systems)
                var cb = c as ComboBox;
                if (cb != null && cb.Items.Count <= 80)
                    foreach (object item in cb.Items) Record(cb, cb.GetItemText(item), cb.DropDownWidth - 4, cb.Font);
                foreach (Control child in c.Controls) Sweep(child);
            }
            catch (Exception ex) { Skin.Log("collect sweep: " + ex.Message); }
        }

        // Digits usually mean game data ("8,000 BP", "Earth 1,000m"); fixed captions of buttons,
        // check boxes, tabs and tooltips may have digits ("5 Seconds", "Passive vs Signature 10").
        static bool Wanted(string text, bool allowDigits)
        {
            if (string.IsNullOrEmpty(text) || text.Trim().Length == 0) return false;
            bool letter = false;
            foreach (char c in text)
            {
                if (char.IsDigit(c) && !allowDigits) return false;
                if (c >= 'Ѐ' && c <= 'ӿ') return false;   // already translated (e.g. from the translated database)
                if (char.IsLetter(c)) letter = true;
            }
            return letter;
        }

        static float CharWidth(Font font)
        {
            string key = font.Name + "|" + font.Size + "|" + (int)font.Style;
            lock (_lock)
            {
                float w;
                if (_charWidth.TryGetValue(key, out w)) return w;
                const string sample = "abcdefghijklmnopqrstuvwxyz";
                w = TextRenderer.MeasureText(sample, font, Size.Empty, TextFormatFlags.NoPadding).Width / (float)sample.Length;
                _charWidth[key] = w;
                return w;
            }
        }

        // ---------- .pot file ----------

        static void LoadExisting()
        {
            if (!File.Exists(PotPath)) return;
            foreach (PoEntry e in PoFile.Parse(PotPath))
            {
                if (e.Id.Length == 0) continue;
                var item = new Item();
                foreach (string line in e.References)
                    foreach (string r in line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                        item.Refs.Add(r);
                foreach (string c in e.ExtractedComments)
                {
                    // "max-width: 96px (~14 chars)"
                    if (!c.StartsWith("max-width:")) continue;
                    string px = c.Substring("max-width:".Length).Trim();
                    int end = px.IndexOf("px", StringComparison.Ordinal);
                    int w;
                    if (end > 0 && int.TryParse(px.Substring(0, end), out w)) item.Width = w;
                    int tilde = c.IndexOf('~'), chars = c.IndexOf(" chars", StringComparison.Ordinal);
                    int n;
                    if (tilde > 0 && chars > tilde && int.TryParse(c.Substring(tilde + 1, chars - tilde - 1), out n) && n > 0)
                        item.CharWidth = item.Width / (float)n;
                }
                _items[e.Id] = item;
            }
        }

        public static void Flush()
        {
            List<KeyValuePair<string, Item>> snapshot;
            lock (_lock)
            {
                if (!_dirty) return;
                _dirty = false;
                snapshot = _items.ToList();
            }
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(PotPath));
                // Grouped by window (first reference), then alphabetically: easier to translate.
                snapshot.Sort((a, b) =>
                {
                    int c = string.CompareOrdinal(FirstRef(a.Value), FirstRef(b.Value));
                    return c != 0 ? c : string.CompareOrdinal(a.Key, b.Key);
                });

                var sb = new StringBuilder();
                sb.Append("# Aurora 4X interface strings, collected by AuroraSkin (--collect).\n");
                sb.Append("# Generated file: do not translate here; copy to <language>.po (e.g. with Poedit).\n");
                sb.Append("msgid \"\"\nmsgstr \"\"\n");
                sb.Append("\"Project-Id-Version: Aurora 4X / AuroraSkin\\n\"\n");
                sb.Append("\"POT-Creation-Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mmzz00") + "\\n\"\n");
                sb.Append("\"MIME-Version: 1.0\\n\"\n");
                sb.Append("\"Content-Type: text/plain; charset=UTF-8\\n\"\n");
                sb.Append("\"Content-Transfer-Encoding: 8bit\\n\"\n\n");

                foreach (var kv in snapshot)
                {
                    Item item = kv.Value;
                    if (item.Width > 0)
                    {
                        sb.Append("#. max-width: ").Append(item.Width).Append("px");
                        if (item.CharWidth > 0) sb.Append(" (~").Append((int)(item.Width / item.CharWidth)).Append(" chars)");
                        sb.Append('\n');
                    }
                    if (item.Refs.Count > 0) sb.Append("#: ").Append(string.Join(" ", item.Refs)).Append('\n');
                    sb.Append("msgid ").Append(PoFile.Quote(kv.Key)).Append('\n');
                    sb.Append("msgstr \"\"\n\n");
                }

                string tmp = PotPath + ".tmp";
                File.WriteAllText(tmp, sb.ToString(), new UTF8Encoding(false));
                if (File.Exists(PotPath)) File.Replace(tmp, PotPath, null);
                else File.Move(tmp, PotPath);
            }
            catch (Exception ex)
            {
                lock (_lock) _dirty = true; // retry on the next tick
                Skin.Log("collect: cannot write " + PotPath + ": " + ex.Message);
            }
        }

        static string FirstRef(Item item)
        {
            return item.Refs.Count > 0 ? item.Refs.Min : "~";
        }
    }
}
