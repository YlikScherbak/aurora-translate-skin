// Event log colours by category: themes\events\default.ini ([Categories] id = #RRGGBB ; text,
// [Types] event type id = category id). The skin colours only the "Event Type" cell of the event
// lists (lstvEvents); colours the player set in the game itself win (Tables.PaintRow checks that).
//
// The type cell shows DIM_EventType.Description in the database's current language, so the names
// are mapped to ids by reading that table (read only) once.
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;

namespace AuroraSkin
{
    static class EventColours
    {
        public static bool On = true;
        public static string File { get { return Path.Combine(Themes.Dir, "events", "default.ini"); } }
        static string DbFile { get { return Path.Combine(Localization.BaseDir, "AuroraDB.db"); } }

        static Dictionary<int, Color> _byType;              // event type id -> cell colour
        static Dictionary<string, int> _idByName;           // shown type name -> id
        static HashSet<int> _gameColoured = new HashSet<int>(); // types the player coloured in the game itself
        static bool _loaded;
        static DateTime _dbTime, _nextCheck;

        /// <summary>The colour for a type cell text, or Color.Empty.</summary>
        public static Color For(string typeText)
        {
            if (!On || string.IsNullOrEmpty(typeText)) return Color.Empty;
            if (!_loaded) Load();
            else if (DateTime.UtcNow > _nextCheck) Refresh();
            int id;
            Color c;
            if (_idByName != null && _idByName.TryGetValue(typeText.Trim(), out id) && !_gameColoured.Contains(id) && _byType.TryGetValue(id, out c)) return c;
            return Color.Empty;
        }

        /// <summary>
        /// A quieter form of a category colour for dark backgrounds (the tactical map, the muted game
        /// CSV): [0] a dark tint as background, [1] a light tint of the same hue as text.
        /// </summary>
        public static Color[] Muted(Color c)
        {
            Color dark = Color.FromArgb(22, 24, 30), light = Color.FromArgb(236, 238, 242);
            return new[] { Mix(dark, c, 0.38), Mix(light, c, 0.35) };
        }

        /// <summary>Opacity of the category colour behind an event type on the tactical map, 0..255 ([Map] Opacity, %).</summary>
        public static int MapAlpha { get { if (!_loaded) Load(); return _mapAlpha; } }
        static int _mapAlpha = OpacityToAlpha(DefaultOpacity);
        const int DefaultOpacity = 30;

        internal static int OpacityToAlpha(int percent) { return (int)Math.Round(Math.Max(0, Math.Min(100, percent)) * 255 / 100.0); }

        /// <summary>[Map] Opacity of an events ini in % (30 if missing or not a number).</summary>
        internal static int ParseOpacity(string file)
        {
            Dictionary<string, string> sec;
            string v;
            int p;
            if (System.IO.File.Exists(file) && Themes.Read(file).TryGetValue("Map", out sec) && sec.TryGetValue("Opacity", out v) &&
                int.TryParse(v.Trim().TrimEnd('%'), NumberStyles.Integer, CultureInfo.InvariantCulture, out p))
                return Math.Max(0, Math.Min(100, p));
            return DefaultOpacity;
        }

        /// <summary>
        /// Text colour of an event type on the map over the category colour at <paramref name="alpha"/>
        /// on the dark map: the light tint of the hue while it reads well, else black or white.
        /// </summary>
        public static Color MapText(Color c, int alpha)
        {
            Color under = Mix(MapBack, c, alpha / 255.0), tint = Muted(c)[1];
            return Themes.Contrast(under, tint) >= 4.5 ? tint : TextOn(under);
        }

        static readonly Color MapBack = Color.FromArgb(22, 24, 30);

        static Color Mix(Color a, Color b, double t)
        {
            return Color.FromArgb((int)Math.Round(a.R + (b.R - a.R) * t), (int)Math.Round(a.G + (b.G - a.G) * t), (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        /// <summary>Black or white, whichever reads better on the colour.</summary>
        public static Color TextOn(Color back) { return Themes.Contrast(back, Color.Black) >= Themes.Contrast(back, Color.White) ? Color.Black : Color.White; }

        static void Load()
        {
            _loaded = true;
            try
            {
                _byType = Parse(File);
                _mapAlpha = OpacityToAlpha(ParseOpacity(File));
                _idByName = new Dictionary<string, int>(StringComparer.Ordinal);
                if (_byType.Count == 0 || !System.IO.File.Exists(DbFile)) return;
                using (var cn = new SQLiteConnection("Data Source=" + DbFile + ";Read Only=True;FailIfMissing=True;"))
                {
                    cn.Open();
                    using (var cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT EventTypeID, Description FROM DIM_EventType";
                        using (var rd = cmd.ExecuteReader())
                            while (rd.Read())
                            {
                                if (rd.IsDBNull(1)) continue;
                                string name = rd.GetString(1).Trim();
                                if (name.Length > 0 && !_idByName.ContainsKey(name)) _idByName[name] = Convert.ToInt32(rd.GetValue(0), CultureInfo.InvariantCulture);
                            }
                    }
                }
                Skin.Log("event colours: " + _byType.Count + " types coloured, " + _idByName.Count + " type names");
                Refresh();
            }
            catch (Exception ex) { Skin.Log("event colours: " + ex.Message); _idByName = null; }
        }

        /// <summary>
        /// Re-reads which event types have colours of the player's own (FCT_EventColour, written by the
        /// game on save) when the database file changed; checked at most every few seconds.
        /// </summary>
        static void Refresh()
        {
            _nextCheck = DateTime.UtcNow.AddSeconds(5);
            try
            {
                DateTime t = System.IO.File.GetLastWriteTimeUtc(DbFile);
                if (t == _dbTime) return;
                _dbTime = t;
                var set = new HashSet<int>();
                using (var cn = new SQLiteConnection("Data Source=" + DbFile + ";Read Only=True;FailIfMissing=True;"))
                {
                    cn.Open();
                    using (var cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT DISTINCT EventTypeID FROM FCT_EventColour";
                        using (var rd = cmd.ExecuteReader()) while (rd.Read()) set.Add(Convert.ToInt32(rd.GetValue(0), CultureInfo.InvariantCulture));
                    }
                }
                _gameColoured = set;
                if (set.Count > 0) Skin.Log("event colours: " + set.Count + " types have the player's own colours");
            }
            catch (Exception ex) { Skin.Log("event colours (own colours): " + ex.Message); }
        }

        /// <summary>Event type id -> colour from an events ini (unknown categories and bad colours are logged).</summary>
        internal static Dictionary<int, Color> Parse(string file)
        {
            var result = new Dictionary<int, Color>();
            if (!System.IO.File.Exists(file)) return result;
            var ini = Themes.Read(file);
            var cats = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, string> sec;
            if (ini.TryGetValue("Categories", out sec))
                foreach (var kv in sec)
                {
                    Color c;
                    if (Themes.TryColor(kv.Value, out c)) cats[kv.Key] = c; else Skin.Log("event colours: bad colour " + kv.Key + "=" + kv.Value);
                }
            if (ini.TryGetValue("Types", out sec))
                foreach (var kv in sec)
                {
                    int id;
                    Color c;
                    if (kv.Value.Length == 0 || !int.TryParse(kv.Key, out id)) continue;
                    if (cats.TryGetValue(kv.Value, out c)) result[id] = c;
                    else Skin.Log("event colours: unknown category '" + kv.Value + "' for type " + kv.Key);
                }
            return result;
        }

        /// <summary>
        /// Writes the colours as the game's own event colours CSV ("EventTypeID,AlertColour,TextColour":
        /// background and text as .NET ARGB ints), for the game's Import Colours button.
        /// </summary>
        public static string ExportCsv(string csvFile) { return ExportCsv(csvFile, false, File); }

        /// <summary>The same, with <paramref name="muted"/> the quieter colours (Muted) of <paramref name="iniFile"/>.</summary>
        public static string ExportCsv(string csvFile, bool muted, string iniFile)
        {
            var colours = Parse(iniFile);
            if (colours.Count == 0) return "No event colours in " + iniFile;
            var sb = new StringBuilder();
            var ids = new List<int>(colours.Keys);
            ids.Sort();
            foreach (int id in ids)
            {
                Color back = colours[id], text = TextOn(back);
                if (muted) { Color[] m = Muted(back); back = m[0]; text = m[1]; }
                sb.Append(id.ToString(CultureInfo.InvariantCulture)).Append(',')
                  .Append(back.ToArgb().ToString(CultureInfo.InvariantCulture)).Append(',')
                  .Append(text.ToArgb().ToString(CultureInfo.InvariantCulture)).Append("\r\n");
            }
            System.IO.File.WriteAllText(csvFile, sb.ToString(), new UTF8Encoding(false));
            return null;
        }
    }
}
