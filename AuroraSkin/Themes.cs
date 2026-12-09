// Colour themes: themes\<id>.ini with [Theme] (Name, Description), [Skin] (the skin's own colours,
// see Palette) and [Game] (colours of AuroraConfig.xml <Colours>). Format: themes\README.md.
//
// The skin colours are applied in the game process (--theme=<id>) before any window is styled.
// The game colours are written into AuroraConfig.xml by the launcher before the game starts: the
// game's original colours (kept in _backup\AuroraConfig.xml.orig) first, then the theme's.
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

namespace AuroraSkin
{
    sealed class ThemeInfo
    {
        public string Id, Name, Description, File;
        public override string ToString() { return Name; }
    }

    static class Themes
    {
        public const string Default = "graphite";
        public static string Dir { get { return Path.Combine(Localization.BaseDir, "themes"); } }
        static string ConfigFile { get { return Path.Combine(Localization.BaseDir, "AuroraConfig.xml"); } }
        static string ConfigOriginal { get { return Path.Combine(Localization.BaseDir, "_backup", "AuroraConfig.xml.orig"); } }

        /// <summary>Theme files, the default one first. Without any file: the built-in Graphite.</summary>
        public static List<ThemeInfo> List()
        {
            var list = new List<ThemeInfo>();
            if (Directory.Exists(Dir))
                foreach (string f in Directory.GetFiles(Dir, "*.ini"))
                {
                    try
                    {
                        Dictionary<string, Dictionary<string, string>> ini = Read(f);
                        string id = Path.GetFileNameWithoutExtension(f).ToLowerInvariant();
                        list.Add(new ThemeInfo { Id = id, File = f, Name = Value(ini, "Theme", "Name") ?? id, Description = Value(ini, "Theme", "Description") ?? "" });
                    }
                    catch (Exception ex) { Skin.Log("theme " + f + ": " + ex.Message); }
                }
            if (!list.Any(t => t.Id == Default)) list.Add(new ThemeInfo { Id = Default, Name = "Graphite", Description = "Neutral dark grey with a blue accent." });
            return list.OrderBy(t => t.Id == Default ? 0 : 1).ThenBy(t => t.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        static string PathOf(string id) { return Path.Combine(Dir, id + ".ini"); }

        /// <summary>The default theme is always there (built in); others need their file.</summary>
        public static bool Exists(string id) { return id == Default || (id != null && File.Exists(PathOf(id))); }

        /// <summary>Sets the skin colours ([Skin]) of a theme. Unknown keys are logged and ignored.</summary>
        public static void ApplySkin(string id)
        {
            string f = PathOf(id);
            if (!File.Exists(f)) { if (id != Default) Skin.Log("theme '" + id + "' not found: " + f); return; }
            try
            {
                Dictionary<string, string> skin;
                if (!Read(f).TryGetValue("Skin", out skin)) return;
                foreach (var kv in skin)
                {
                    Color c;
                    if (!TryColor(kv.Value, out c)) { Skin.Log("theme " + id + ": bad colour " + kv.Key + "=" + kv.Value); continue; }
                    if (!SetPalette(kv.Key, c)) Skin.Log("theme " + id + ": unknown key [Skin] " + kv.Key);
                }
                Skin.Log("theme '" + id + "' applied");
            }
            catch (Exception ex) { Skin.Log("theme " + id + ": " + ex.Message); }
        }

        internal static bool SetPalette(string key, Color c)
        {
            switch (key.ToLowerInvariant())
            {
                case "background": Palette.Bg = c; return true;
                case "panel": Palette.Panel = c; return true;
                case "hover": Palette.Hover = c; return true;
                case "border": Palette.Border = c; return true;
                case "text": Palette.Text = c; return true;
                case "muted": Palette.Muted = c; return true;
                case "accent": Palette.Accent = c; return true;
                case "pressed": Palette.Pressed = c; return true;
                case "rowalt": Palette.RowAlt = c; return true;
                case "rowsel": Palette.RowSel = c; return true;
                case "rowhover": Palette.RowHover = c; return true;
                case "link": Palette.Link = c; return true;
                case "term": Palette.Term = c; return true;
                case "flash": Palette.Flash = c; return true;
            }
            return false;
        }

        /// <summary>
        /// Writes the game colours of a theme into AuroraConfig.xml (null = the game's original
        /// colours only). The original is saved first to _backup\AuroraConfig.xml.orig if it is not
        /// there yet. Returns an error or null.
        /// </summary>
        public static string ApplyGame(string id)
        {
            if (!File.Exists(ConfigFile)) return "AuroraConfig.xml not found";
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigOriginal));
            if (!File.Exists(ConfigOriginal)) File.Copy(ConfigFile, ConfigOriginal);

            var doc = new XmlDocument { PreserveWhitespace = true };
            doc.Load(ConfigFile);
            var orig = new XmlDocument();
            orig.Load(ConfigOriginal);
            XmlNode colours = doc.SelectSingleNode("/AuroraConfig/Colours");
            XmlNode origColours = orig.SelectSingleNode("/AuroraConfig/Colours");
            if (colours == null || origColours == null) return "AuroraConfig.xml has no <Colours>";

            // 1. the game's own colours
            foreach (XmlNode o in origColours.ChildNodes)
            {
                var src = o as XmlElement;
                if (src == null) continue;
                var dst = colours.SelectSingleNode(src.Name) as XmlElement;
                if (dst == null) continue;
                foreach (string a in new[] { "R", "G", "B", "A" })
                    if (src.HasAttribute(a)) dst.SetAttribute(a, src.GetAttribute(a)); else dst.RemoveAttribute(a);
            }
            // 2. the theme's
            int set = 0;
            Dictionary<string, string> game = null;
            if (id != null && File.Exists(PathOf(id))) Read(PathOf(id)).TryGetValue("Game", out game);
            if (game != null)
                foreach (var kv in game)
                {
                    var el = colours.SelectSingleNode(kv.Key) as XmlElement;
                    Color c;
                    if (el == null) { Skin.Log("theme " + id + ": AuroraConfig.xml has no colour " + kv.Key); continue; }
                    if (!TryColor(kv.Value, out c)) { Skin.Log("theme " + id + ": bad colour " + kv.Key + "=" + kv.Value); continue; }
                    SetColour(el, c);
                    set++;
                }
            Save(doc, ConfigFile);
            Skin.Log("game colours: " + (id ?? "original") + ", " + set + " set by the theme");
            return null;
        }

        // ---------- import / export (AuroraConfig.xml, the format themes are shared in on the forum) ----------

        const string Marker = "Aurora Translate Skin theme";
        static readonly string[] SkinKeys = { "Background", "Panel", "Hover", "Border", "Text", "Muted", "Accent", "Pressed", "RowAlt", "RowSel", "RowHover", "Link", "Term", "Flash" };

        public sealed class ImportResult { public string Id, Name, Error, Warning; }

        /// <summary>
        /// Makes themes\&lt;id&gt;.ini from an AuroraConfig.xml. [Game] gets the colours that differ from
        /// the game's original ones; [Skin] comes from the file's own comment (a file exported by the
        /// launcher) or is derived from its background, text, button and highlight colours.
        /// </summary>
        public static ImportResult Import(string xmlFile)
        {
            var r = new ImportResult();
            XmlDocument doc;
            try { doc = new XmlDocument(); doc.Load(xmlFile); }
            catch (Exception ex) { r.Error = "Not an XML file: " + ex.Message; return r; }
            Dictionary<string, Color> colours = Colours(doc);
            if (colours == null || colours.Count == 0) { r.Error = "The file has no <Colours> of AuroraConfig.xml."; return r; }
            Dictionary<string, Color> orig = null;
            string origFile = File.Exists(ConfigOriginal) ? ConfigOriginal : ConfigFile;
            if (File.Exists(origFile)) { var o = new XmlDocument(); o.Load(origFile); orig = Colours(o); }
            if (orig == null) orig = new Dictionary<string, Color>();

            // a theme exported by the launcher carries its own [Theme] and [Skin]
            Dictionary<string, Dictionary<string, string>> own = null;
            foreach (XmlNode n in doc.SelectNodes("//comment()"))
                if (n.Value.TrimStart().StartsWith(Marker, StringComparison.Ordinal)) { own = Parse(n.Value.Split('\n')); break; }

            string baseName = Path.GetFileNameWithoutExtension(xmlFile);
            if (baseName.EndsWith(".AuroraConfig", StringComparison.OrdinalIgnoreCase)) baseName = baseName.Substring(0, baseName.Length - 13);
            if (baseName.Equals("AuroraConfig", StringComparison.OrdinalIgnoreCase)) baseName = "Imported";
            string name = (own != null ? Value(own, "Theme", "Name") : null) ?? baseName;
            string desc = (own != null ? Value(own, "Theme", "Description") : null) ?? "Imported from " + Path.GetFileName(xmlFile) + ".";
            r.Name = name;
            r.Id = FreeId(Slug(name));

            Dictionary<string, Color> skin = null;
            if (own != null && own.ContainsKey("Skin"))
            {
                skin = new Dictionary<string, Color>();
                foreach (var kv in own["Skin"]) { Color c; if (TryColor(kv.Value, out c)) skin[kv.Key] = c; }
            }
            if (skin == null || skin.Count == 0) skin = DeriveSkin(colours, orig);
            if (Lum(skin["Background"]) > 0.4)
                r.Warning = "This is a light theme. The skin is made for dark backgrounds, so some windows may look odd.";

            var sb = new StringBuilder();
            sb.AppendLine("; " + Marker + ". Format: themes\\README.md");
            sb.AppendLine("; Imported from " + Path.GetFileName(xmlFile) + " on " + DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".");
            string extra = Extra(doc);
            if (extra != "") sb.AppendLine("; Other settings of the file (not part of this format): " + extra);
            sb.AppendLine("[Theme]");
            sb.AppendLine("Name=" + name);
            sb.AppendLine("Description=" + desc);
            sb.AppendLine();
            sb.AppendLine("[Skin]");
            foreach (string k in SkinKeys) { Color c; if (skin.TryGetValue(k, out c)) sb.AppendLine(k + "=" + Hex(c)); }
            sb.AppendLine();
            sb.AppendLine("[Game]");
            foreach (var kv in colours)
            {
                Color o;
                if (orig.TryGetValue(kv.Key, out o) && o.ToArgb() == kv.Value.ToArgb()) continue;
                sb.AppendLine(kv.Key + "=" + Hex(kv.Value));
            }
            Directory.CreateDirectory(Dir);
            File.WriteAllText(PathOf(r.Id), sb.ToString(), new UTF8Encoding(false));
            Skin.Log("theme imported: " + xmlFile + " -> " + r.Id);
            return r;
        }

        /// <summary>
        /// Writes a theme as a complete AuroraConfig.xml (the game's original file with the theme's
        /// colours; the skin colours ride along in a comment the game ignores). Returns an error or null.
        /// </summary>
        public static string Export(string id, string xmlFile)
        {
            string origFile = File.Exists(ConfigOriginal) ? ConfigOriginal : ConfigFile;
            if (!File.Exists(origFile)) return "AuroraConfig.xml not found";
            var doc = new XmlDocument { PreserveWhitespace = true };
            doc.Load(origFile);
            XmlNode colours = doc.SelectSingleNode("/AuroraConfig/Colours");
            if (colours == null) return "AuroraConfig.xml has no <Colours>";
            var ini = File.Exists(PathOf(id)) ? Read(PathOf(id)) : new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, string> game;
            if (ini.TryGetValue("Game", out game))
                foreach (var kv in game)
                {
                    var el = colours.SelectSingleNode(kv.Key) as XmlElement;
                    Color c;
                    if (el != null && TryColor(kv.Value, out c)) SetColour(el, c);
                }
            // the theme's own part, as a small ini inside a comment ("--" is not allowed in comments)
            var note = new StringBuilder();
            note.Append(Marker + " (https://github.com/YlikScherbak/aurora-translate-skin).\n");
            note.Append("Import this file in the launcher to get the skin colours too; the game ignores this comment.\n");
            note.Append("[Theme]\nName=" + (Value(ini, "Theme", "Name") ?? id) + "\n");
            string desc = Value(ini, "Theme", "Description");
            if (desc != null) note.Append("Description=" + desc + "\n");
            note.Append("[Skin]\n");
            Dictionary<string, string> skin;
            if (ini.TryGetValue("Skin", out skin)) foreach (var kv in skin) note.Append(kv.Key + "=" + kv.Value + "\n");
            string text = note.ToString().Replace("--", "-");
            XmlElement root = doc.DocumentElement;
            root.InsertBefore(doc.CreateComment("\n" + text), root.FirstChild);
            root.InsertBefore(doc.CreateWhitespace("\n  "), root.FirstChild);
            Save(doc, xmlFile);
            Skin.Log("theme exported: " + id + " -> " + xmlFile);
            return null;
        }

        static Dictionary<string, Color> Colours(XmlDocument doc)
        {
            XmlNode node = doc.SelectSingleNode("/AuroraConfig/Colours");
            if (node == null) return null;
            var d = new Dictionary<string, Color>();
            foreach (XmlNode n in node.ChildNodes)
            {
                var e = n as XmlElement;
                int r, g, b, a = 255;
                if (e == null || !int.TryParse(e.GetAttribute("R"), out r) || !int.TryParse(e.GetAttribute("G"), out g) || !int.TryParse(e.GetAttribute("B"), out b)) continue;
                if (e.HasAttribute("A")) int.TryParse(e.GetAttribute("A"), out a);
                d[e.Name] = Color.FromArgb(Clamp(a), Clamp(r), Clamp(g), Clamp(b));
            }
            return d;
        }

        static string Extra(XmlDocument doc)
        {
            var parts = new List<string>();
            Action<string, string> add = delegate(string label, string path)
            {
                XmlNode n = doc.SelectSingleNode(path);
                if (n != null && n.InnerText.Trim() != "") parts.Add(label + " " + n.InnerText.Trim());
            };
            add("buttons", "/AuroraConfig/ButtonStyle/FlatStyle");
            add("toolbar", "/AuroraConfig/ToolbarButtonStyle/FlatStyle");
            add("map font", "/AuroraConfig/MapDisplay/FontFamily");
            return string.Join(", ", parts.ToArray());
        }

        /// <summary>
        /// The skin palette from four game colours (background, text, buttons, highlight), keeping
        /// the contrast rules of themes\README.md where a derived colour can move.
        /// </summary>
        internal static Dictionary<string, Color> DeriveSkin(Dictionary<string, Color> g, Dictionary<string, Color> o)
        {
            Func<string, Color> get = delegate(string k)
            {
                Color c;
                if (g.TryGetValue(k, out c) || o.TryGetValue(k, out c)) return Color.FromArgb(255, c);
                return Color.Gray;
            };
            Color bg = get("Background"), text = get("StandardTextColour"), btn = get("ButtonColour"), acc = get("TextHighlightColour"), warn = get("WarningColour");
            Color panel = btn;
            if (Contrast(panel, bg) < 1.08) panel = Blend(bg, text, 0.08);
            double t = 0.30; Color rowSel = Blend(bg, acc, t);
            while (Contrast(text, rowSel) < 7 && t > 0.04) { t -= 0.02; rowSel = Blend(bg, acc, t); }
            double m = 0.45; Color muted = Blend(text, bg, m);
            while (Contrast(muted, bg) < 4.5 && m > 0.05) { m -= 0.03; muted = Blend(text, bg, m); }
            double p = 0.40; Color pressed = Blend(acc, bg, p);
            while (Contrast(text, pressed) < 4.5 && p < 0.85) { p += 0.05; pressed = Blend(acc, bg, p); }
            return new Dictionary<string, Color>
            {
                { "Background", bg }, { "Panel", panel }, { "Hover", Blend(panel, text, 0.10) }, { "Border", Blend(panel, text, 0.20) },
                { "Text", text }, { "Muted", muted }, { "Accent", acc }, { "Pressed", pressed },
                { "RowAlt", Blend(bg, text, 0.04) }, { "RowSel", rowSel }, { "RowHover", Blend(bg, text, 0.09) },
                { "Link", Blend(acc, text, 0.30) }, { "Term", warn }, { "Flash", warn },
            };
        }

        internal static Color Blend(Color a, Color b, double t)
        {
            return Color.FromArgb(255, Clamp((int)Math.Round(a.R + (b.R - a.R) * t)), Clamp((int)Math.Round(a.G + (b.G - a.G) * t)), Clamp((int)Math.Round(a.B + (b.B - a.B) * t)));
        }

        internal static double Lum(Color c)
        {
            Func<int, double> ch = delegate(int v) { double s = v / 255.0; return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4); };
            return 0.2126 * ch(c.R) + 0.7152 * ch(c.G) + 0.0722 * ch(c.B);
        }

        internal static double Contrast(Color a, Color b)
        {
            double l1 = Lum(a), l2 = Lum(b);
            if (l1 < l2) { double x = l1; l1 = l2; l2 = x; }
            return (l1 + 0.05) / (l2 + 0.05);
        }

        static int Clamp(int v) { return v < 0 ? 0 : v > 255 ? 255 : v; }

        internal static string Hex(Color c)
        {
            return c.A != 255 ? string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}{3:X2}", c.A, c.R, c.G, c.B)
                              : string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
        }

        static string Slug(string name)
        {
            var sb = new StringBuilder();
            foreach (char ch in name.ToLowerInvariant())
                if (ch >= 'a' && ch <= 'z' || ch >= '0' && ch <= '9') sb.Append(ch);
                else if (sb.Length > 0 && sb[sb.Length - 1] != '-') sb.Append('-');
            string s = sb.ToString().Trim('-');
            return s.Length == 0 ? "imported" : s;
        }

        static string FreeId(string id)
        {
            if (id != Default && id != "original" && id != "dark" && !File.Exists(PathOf(id))) return id;
            for (int i = 2; ; i++) if (!File.Exists(PathOf(id + "-" + i))) return id + "-" + i;
        }

        static void SetColour(XmlElement el, Color c)
        {
            el.SetAttribute("R", c.R.ToString(CultureInfo.InvariantCulture));
            el.SetAttribute("G", c.G.ToString(CultureInfo.InvariantCulture));
            el.SetAttribute("B", c.B.ToString(CultureInfo.InvariantCulture));
            if (c.A != 255 || el.HasAttribute("A")) el.SetAttribute("A", c.A.ToString(CultureInfo.InvariantCulture));
        }

        static void Save(XmlDocument doc, string file)
        {
            var sb = new StringBuilder();
            using (var w = new StringWriter(sb)) doc.Save(w);
            // XmlDocument writes "<X ... />"; the game's own file has "<X .../>" — keep its style so diffs stay small.
            string xml = sb.ToString().Replace("\" />", "\"/>").Replace("encoding=\"utf-16\"", "encoding=\"utf-8\"");
            File.WriteAllText(file, xml, new UTF8Encoding(false));
        }

        /// <summary>A stamp of a theme file (to notice edits).</summary>
        public static string Stamp(string id)
        {
            string f = id == null ? null : PathOf(id);
            return f != null && File.Exists(f) ? File.GetLastWriteTimeUtc(f).Ticks.ToString(CultureInfo.InvariantCulture) : "";
        }

        // ---------- file format ----------

        internal static Dictionary<string, Dictionary<string, string>> Read(string file)
        {
            return Parse(File.ReadAllLines(file, Encoding.UTF8));
        }

        internal static Dictionary<string, Dictionary<string, string>> Parse(string[] lines)
        {
            var d = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, string> cur = null;
            foreach (string raw in lines)
            {
                string l = raw.Trim();
                if (l.Length == 0 || l[0] == ';' || l[0] == '#' && !l.Contains("=")) continue;
                if (l[0] == '[' && l.EndsWith("]"))
                {
                    string name = l.Substring(1, l.Length - 2).Trim();
                    if (!d.TryGetValue(name, out cur)) { cur = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); d[name] = cur; }
                    continue;
                }
                int eq = l.IndexOf('=');
                if (eq <= 0 || cur == null) continue;
                string v = l.Substring(eq + 1).Trim();
                int comment = v.IndexOf(" ;", StringComparison.Ordinal);
                if (comment >= 0) v = v.Substring(0, comment).Trim();
                if (v.StartsWith(";", StringComparison.Ordinal)) v = "";   // "key = ; comment": empty value
                cur[l.Substring(0, eq).Trim()] = v;
            }
            return d;
        }

        static string Value(Dictionary<string, Dictionary<string, string>> ini, string section, string key)
        {
            Dictionary<string, string> s;
            string v;
            return ini.TryGetValue(section, out s) && s.TryGetValue(key, out v) ? v : null;
        }

        /// <summary>#RRGGBB or #AARRGGBB.</summary>
        internal static bool TryColor(string s, out Color c)
        {
            c = Color.Empty;
            if (string.IsNullOrEmpty(s)) return false;
            s = s.Trim().TrimStart('#');
            uint v;
            if ((s.Length != 6 && s.Length != 8) || !uint.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out v)) return false;
            if (s.Length == 6) v |= 0xFF000000;
            c = Color.FromArgb(unchecked((int)v));
            return true;
        }
    }
}
