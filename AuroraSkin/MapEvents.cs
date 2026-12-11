// Events on the tactical map, translated and coloured by category.
//
// The game draws the events of the last time increment on the map itself (Graphics.DrawString in
// its paint handler, when the map's "Events" check box is on), so there is no control text the skin
// could translate. The skin wraps the map form's paint handler instead: while the game paints, its
// "Events" box reads as off (so the game draws the map without the events), then the skin draws the
// same events at the same places, with the text translated (TranslateEvent), the date translated,
// and the type cell coloured: the player's own colours from the game first, else the category colour
// (themes\events\default.ini) in a muted form. The skin also stores the row positions in the event
// objects and the drawn list in the form, as the game does, so clicking an event still works.
//
// Aurora 3.3.1 only: the game's code is obfuscated, the names below are of that build. If any of
// them is missing, nothing is wrapped and the game draws its own events (logged once).
// Switch off: --no-map-events ("Events on the map" in the launcher settings).
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace AuroraSkin
{
    static class MapEvents
    {
        public static bool On = true;

        const BindingFlags I = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        const BindingFlags S = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        // form (l3): game, race, "Events" and "All races" boxes, drawn event list
        static FieldInfo _fGame, _fRace, _fEvents, _fAllRaces, _fDrawn;
        // game (a3): increments, "show hidden races"; date, duration and line wrapping helpers
        static FieldInfo _fIncrements, _fShowHidden;
        static MethodInfo _mDate, _mDuration, _mWrap;
        static FieldInfo _fIncDict;                                  // gr.a: Dictionary<int, gq>
        static FieldInfo _fIncEvents, _fIncSeconds, _fIncStart;      // gq: a, c, d
        static FieldInfo _fEvRace, _fEvType, _fEvSystem, _fEvText, _fEvTop, _fEvBottom; // gm: a, b, c, m, j, k
        static FieldInfo _fTypeKey, _fTypeName;                      // gn: a, h
        static FieldInfo _fRaceHidden, _fRaceColours;                // aj: ae, f1
        static MethodInfo _mTypeHidden, _mSystemName;                // aj: cj(fy), cm(int)
        static PropertyInfo _pRaceTitle;
        static FieldInfo _fSystemId;                                 // k5.h
        static FieldInfo _fColType, _fColText, _fColBack;            // gp: a, b, c
        static FieldInfo _fFontName, _fStdColour;                    // l4.ip, l4.fn
        static FieldInfo _fCheckState;                               // CheckBox.checkState
        static bool _resolved, _ok, _failed;

        public static void Attach(Form form)
        {
            if (!On || form.Name != "TacticalMap" || !Resolve(form.GetType())) return;
            try
            {
                FieldInfo key = typeof(Control).GetField("EventPaint", S);
                var events = (EventHandlerList)typeof(Component).GetProperty("Events", I).GetValue(form, null);
                var game = events[key.GetValue(null)] as PaintEventHandler;
                if (game == null) { Skin.Log("map events: no paint handler"); return; }
                events.RemoveHandler(key.GetValue(null), game);
                form.Paint += delegate(object s, PaintEventArgs e) { Paint(form, game, s, e); };
                Skin.Log("map events: drawn by the skin");
            }
            catch (Exception ex) { Skin.Log("map events: " + ex.Message); }
        }

        static void Paint(Form form, PaintEventHandler game, object sender, PaintEventArgs e)
        {
            var box = _failed ? null : _fEvents.GetValue(form) as CheckBox;
            if (box == null || box.CheckState != CheckState.Checked) { game(sender, e); return; }
            _fCheckState.SetValue(box, CheckState.Unchecked);   // no event fires: the field itself
            try { game(sender, e); }
            finally { _fCheckState.SetValue(box, CheckState.Checked); }
            try { Draw(form, e.Graphics); }
            catch (Exception ex)
            {
                // from now on the game draws its own events again
                _failed = true;
                Skin.Log("map events: " + ex);
                form.Invalidate();
            }
        }

        static void Draw(Form form, Graphics g)
        {
            object game = _fGame.GetValue(form), race = _fRace.GetValue(form);
            var allBox = _fAllRaces.GetValue(form) as CheckBox;
            bool all = allBox != null && allBox.CheckState == CheckState.Checked;
            float xType = 345, xRace = 345, xSystem = 495, xText = 615, y = 152;
            if (all) { xType += 150; xSystem += 150; xText += 150; }

            var drawn = (IList)Activator.CreateInstance(_fDrawn.FieldType);
            _fDrawn.SetValue(form, drawn);
            var increments = _fIncDict.GetValue(_fIncrements.GetValue(game)) as IDictionary;
            object last = null;
            decimal lastStart = 0;
            if (increments != null)
                foreach (object inc in increments.Values)
                {
                    decimal start = (decimal)_fIncStart.GetValue(inc);
                    if (last == null || start > lastStart) { last = inc; lastStart = start; }
                }
            if (last == null) return;

            Color std = (Color)_fStdColour.GetValue(null);
            using (var font = new Font((string)_fFontName.GetValue(null), 8.25f))
            using (var stdBrush = new SolidBrush(std))
            using (var cell = new StringFormat(StringFormatFlags.NoWrap) { Trimming = StringTrimming.EllipsisCharacter })
            {
                int seconds = (int)_fIncSeconds.GetValue(last);
                string date = (string)_mDate.Invoke(game, new object[] { (double)(lastStart + seconds), true });
                string length = (string)_mDuration.Invoke(game, new object[] { seconds, true });
                g.DrawString(Localization.Dates(date), font, stdBrush, xRace, y);
                g.DrawString(Localization.TranslateEvent("Last Time Increment " + seconds + " seconds (" + length + ")"), font, stdBrush, xText, y);
                y += 20;

                bool showHidden = (bool)_fShowHidden.GetValue(game);
                string na = Localization.Translate(null, "N/A");
                foreach (object ev in (IList)_fIncEvents.GetValue(last))
                {
                    object evRace = _fEvRace.GetValue(ev);
                    if ((bool)_fRaceHidden.GetValue(evRace) && !showHidden) continue;
                    if (evRace != race && !all) continue;
                    object type = _fEvType.GetValue(ev);
                    if ((bool)_mTypeHidden.Invoke(evRace, new[] { _fTypeKey.GetValue(type) })) continue;

                    object system = _fEvSystem.GetValue(ev);
                    string systemName = system == null ? na : (string)_mSystemName.Invoke(evRace, new object[] { (int)_fSystemId.GetValue(system) });
                    string text = Localization.TranslateEvent((string)_fEvText.GetValue(ev) ?? "");
                    var lines = (IList)_mWrap.Invoke(game, new object[] { text, font, 670 });
                    string typeName = (string)_fTypeName.GetValue(type) ?? "";

                    Color back, fore;
                    TypeColours(evRace, type, typeName, std, out back, out fore);
                    _fEvTop.SetValue(ev, (double)y);
                    drawn.Add(ev);

                    if (!back.IsEmpty)
                        using (var b = new SolidBrush(back)) g.FillRectangle(b, xType, y - 2, 145, 18);
                    using (var b = new SolidBrush(fore))
                        g.DrawString(typeName, font, b, new RectangleF(xType, y, xSystem - xType - 4, 18), cell);
                    if (all && _pRaceTitle != null)
                        g.DrawString((string)_pRaceTitle.GetValue(evRace, null) ?? "", font, stdBrush, new RectangleF(xRace, y, xType - xRace - 4, 18), cell);
                    g.DrawString(systemName ?? "", font, stdBrush, new RectangleF(xSystem, y, xText - xSystem - 4, 18), cell);
                    bool first = true;
                    foreach (object line in lines)
                    {
                        g.DrawString((string)line, font, stdBrush, xText, y);
                        y += 20;
                        first = false;
                    }
                    if (first) y += 20;   // an empty text still takes its row
                    _fEvBottom.SetValue(ev, (double)y);
                }
            }
            if (!_logged && drawn.Count > 0)
            {
                _logged = true;
                object firstEv = drawn[0], lastEv = drawn[drawn.Count - 1];
                Skin.Log("map events: " + drawn.Count + " drawn, rows " + _fEvTop.GetValue(firstEv) + ".." + _fEvBottom.GetValue(lastEv) +
                         ", list in the form: " + ((IList)_fDrawn.GetValue(form)).Count);
            }
        }

        static bool _logged;

        // The player's own colours for the type (the game's colour table) win; else the category
        // colour, muted (EventColours.Muted); else the plain text colour.
        static void TypeColours(object race, object type, string typeName, Color std, out Color back, out Color fore)
        {
            back = Color.Empty;
            fore = std;
            var own = _fRaceColours.GetValue(race) as IDictionary;
            if (own != null)
                foreach (object c in own.Values)
                    if (_fColType.GetValue(c) == type)
                    {
                        back = (Color)_fColBack.GetValue(c);
                        fore = (Color)_fColText.GetValue(c);
                        return;
                    }
            Color cat = EventColours.For(typeName);
            if (cat.IsEmpty) return;
            // translucent ([Map] Opacity in themes\events\default.ini): the map shows through the cell
            int alpha = EventColours.MapAlpha;
            back = alpha > 0 ? Color.FromArgb(alpha, cat) : Color.Empty;
            fore = EventColours.MapText(cat, alpha);
        }

        static bool Resolve(Type form)
        {
            if (_resolved) return _ok;
            _resolved = true;
            try
            {
                Assembly asm = form.Assembly;
                Func<string, Type> T = n => { Type t = asm.GetType(n); if (t == null) throw new MissingMemberException("type " + n); return t; };
                Func<Type, string, BindingFlags, FieldInfo> F = (t, n, b) => { FieldInfo f = t.GetField(n, b); if (f == null) throw new MissingMemberException(t.Name + "." + n); return f; };
                Func<Type, string, Type[], MethodInfo> M = (t, n, ps) => { MethodInfo m = t.GetMethod(n, I, null, ps, null); if (m == null) throw new MissingMemberException(t.Name + "." + n); return m; };

                Type a3 = T("a3"), gr = T("gr"), gq = T("gq"), gm = T("gm"), gn = T("gn"), aj = T("aj"), k5 = T("k5"), gp = T("gp"), l4 = T("l4"), fy = T("fy");
                _fGame = F(form, "a", I); _fRace = F(form, "d", I); _fEvents = F(form, "b0", I); _fAllRaces = F(form, "fm", I); _fDrawn = F(form, "c", I);
                if (_fGame.FieldType != a3 || _fRace.FieldType != aj || _fEvents.FieldType != typeof(CheckBox) || _fAllRaces.FieldType != typeof(CheckBox) ||
                    _fDrawn.FieldType != typeof(List<>).MakeGenericType(gm))
                    throw new MissingMemberException("map form fields");
                _fIncrements = F(a3, "bl", I); _fShowHidden = F(a3, "hk", I);
                _mDate = M(a3, "a6", new[] { typeof(double), typeof(bool) });
                _mDuration = M(a3, "a6", new[] { typeof(int), typeof(bool) });
                _mWrap = M(a3, "a6", new[] { typeof(string), typeof(Font), typeof(int) });
                _fIncDict = F(gr, "a", I);
                _fIncEvents = F(gq, "a", I); _fIncSeconds = F(gq, "c", I); _fIncStart = F(gq, "d", I);
                _fEvRace = F(gm, "a", I); _fEvType = F(gm, "b", I); _fEvSystem = F(gm, "c", I); _fEvText = F(gm, "m", I); _fEvTop = F(gm, "j", I); _fEvBottom = F(gm, "k", I);
                _fTypeKey = F(gn, "a", I); _fTypeName = F(gn, "h", I);
                _fRaceHidden = F(aj, "ae", I); _fRaceColours = F(aj, "f1", I);
                _mTypeHidden = M(aj, "cj", new[] { fy });
                _mSystemName = M(aj, "cm", new[] { typeof(int) });
                _pRaceTitle = aj.GetProperty("RaceTitle", I);
                _fSystemId = F(k5, "h", I);
                _fColType = F(gp, "a", I); _fColText = F(gp, "b", I); _fColBack = F(gp, "c", I);
                _fFontName = F(l4, "ip", S); _fStdColour = F(l4, "fn", S);
                _fCheckState = F(typeof(CheckBox), "checkState", I);
                if (_fIncSeconds.FieldType != typeof(int) || _fIncStart.FieldType != typeof(decimal) || _fEvText.FieldType != typeof(string) ||
                    _fEvTop.FieldType != typeof(double) || _fTypeName.FieldType != typeof(string) || _fColBack.FieldType != typeof(Color) ||
                    _fFontName.FieldType != typeof(string) || _fStdColour.FieldType != typeof(Color) || _mDate.ReturnType != typeof(string) ||
                    _mDuration.ReturnType != typeof(string) || _mSystemName.ReturnType != typeof(string) || _mTypeHidden.ReturnType != typeof(bool))
                    throw new MissingMemberException("field types");
                _ok = true;
            }
            catch (Exception ex) { Skin.Log("map events: not this game build (" + ex.Message + "), the game draws its own"); }
            return _ok;
        }
    }
}
