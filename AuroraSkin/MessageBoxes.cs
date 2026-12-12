// The game's message boxes (MessageBox.Show: native #32770 dialogs): their text is translated
// (lang\<lang>\interface.po, like any other text) and they are painted in the dark theme.
// Called from the CBT hook (HCBT_ACTIVATE) on the game's UI thread, before the box is shown.
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace AuroraSkin
{
    static class MessageBoxes
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool SetWindowText(IntPtr h, string s);
        [DllImport("user32.dll")] static extern int GetWindowTextLength(IntPtr h);
        [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr parent, EnumProc p, IntPtr l);
        [DllImport("user32.dll")] static extern int GetDlgCtrlID(IntPtr h);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RECT r);
        [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h, out RECT r);
        [DllImport("user32.dll")] static extern bool MapWindowPoints(IntPtr from, IntPtr to, ref RECT r, int n);
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int index);
        [DllImport("gdi32.dll")] static extern int SetTextColor(IntPtr hdc, int color);
        [DllImport("gdi32.dll")] static extern int SetBkColor(IntPtr hdc, int color);
        [DllImport("gdi32.dll")] static extern IntPtr CreateSolidBrush(int color);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr o);
        [DllImport("user32.dll")] static extern IntPtr BeginPaint(IntPtr h, out PAINTSTRUCT ps);
        [DllImport("user32.dll")] static extern bool EndPaint(IntPtr h, ref PAINTSTRUCT ps);
        [DllImport("user32.dll")] static extern int FillRect(IntPtr hdc, ref RECT r, IntPtr brush);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string ids);
        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int value, int size);

        delegate bool EnumProc(IntPtr h, IntPtr l);
        [StructLayout(LayoutKind.Sequential)] struct RECT { public int L, T, R, B; }
        [StructLayout(LayoutKind.Sequential)]
        struct PAINTSTRUCT { public IntPtr hdc; public bool fErase; public RECT rc; public bool fRestore; public bool fIncUpdate; [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] reserved; }

        const int WM_GETFONT = 0x31, SS_ICON = 0x3, GWL_STYLE = -16, MessageTextId = 0xFFFF;
        static readonly HashSet<IntPtr> _done = new HashSet<IntPtr>();

        // one box the skin itself asked for (the game's "Are you sure you want to delete …?" of Discard draft):
        // answered at once when its text matches; the next box is shown as usual
        static Func<string, bool> _answerIf;
        static int _answer;

        /// <summary>Answers the next message box whose text matches (Yes, No…), then the hook is off again.</summary>
        public static void AnswerNext(Func<string, bool> match, DialogResult answer) { _answerIf = match; _answer = (int)answer; }

        public static void StopAnswering() { _answerIf = null; }

        static string ClassOf(IntPtr h) { var s = new StringBuilder(64); GetClassName(h, s, 64); return s.ToString(); }
        static string TextOf(IntPtr h) { var s = new StringBuilder(GetWindowTextLength(h) + 2); GetWindowText(h, s, s.Capacity); return s.ToString(); }

        /// <summary>Translates and darkens a message box being activated; anything else is left alone.</summary>
        public static void OnActivate(IntPtr h)
        {
            if (h == IntPtr.Zero || ClassOf(h) != "#32770") return;
            lock (_done) { if (!_done.Add(h)) return; if (_done.Count > 200) _done.Clear(); _done.Add(h); }
            var statics = new List<IntPtr>();
            var buttons = new List<IntPtr>();
            EnumChildWindows(h, (c, l) =>
            {
                string cls = ClassOf(c);
                if (cls == "Static" && (GetWindowLong(c, GWL_STYLE) & 0x1F) != SS_ICON) statics.Add(c);
                else if (cls == "Button") buttons.Add(c);
                return true;
            }, IntPtr.Zero);
            if (buttons.Count == 0) return;   // helper dialogs, not message boxes
            if (_answerIf != null)
            {
                string all = string.Join("\n", statics.Select(TextOf).ToArray());
                if (_answerIf(all))
                {
                    _answerIf = null;
                    // the button of that answer (an OK-only box gives its button another id): a click on it
                    IntPtr button = buttons.FirstOrDefault(b => GetDlgCtrlID(b) == _answer);
                    if (button == IntPtr.Zero && buttons.Count == 1) button = buttons[0];
                    if (button != IntPtr.Zero) PostMessage(button, 0x00F5 /* BM_CLICK */, IntPtr.Zero, IntPtr.Zero);
                    else PostMessage(h, 0x0111 /* WM_COMMAND */, new IntPtr(_answer), IntPtr.Zero);
                    return;
                }
            }

            string title = TextOf(h);
            string t = Localization.TranslateBuilt(null, title);
            if (t != title) SetWindowText(h, t);
            foreach (IntPtr s in statics)
            {
                string text = TextOf(s);
                if (Collector.Enabled) Collector.RecordText("MessageBox", text);
                string tr = Translated(text);
                if (tr != text && !SetText(h, s, tr)) Skin.Log("message box: translation does not fit, English kept: " + text.Replace("\r\n", " / "));
            }
            new DarkDialog(h, buttons);
        }

        /// <summary>The whole text, else paragraph by paragraph (message boxes join sentences with line breaks).</summary>
        internal static string Translated(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            string whole = Localization.TranslateBuilt(null, text);
            if (whole != text) return whole;
            string[] lines = text.Replace("\r\n", "\n").Split('\n');
            if (lines.Length == 1) return text;
            bool changed = false;
            for (int i = 0; i < lines.Length; i++)
            {
                string tr = Localization.TranslateBuilt(null, lines[i]);
                if (tr != lines[i]) { lines[i] = tr; changed = true; }
            }
            return changed ? string.Join("\r\n", lines) : text;
        }

        /// <summary>Sets the translated text if it fits the message as the game laid it out; the box is never resized.</summary>
        static bool SetText(IntPtr dlg, IntPtr label, string text)
        {
            RECT r;
            GetWindowRect(label, out r);
            MapWindowPoints(IntPtr.Zero, dlg, ref r, 2);
            IntPtr hfont = SendMessage(label, WM_GETFONT, IntPtr.Zero, IntPtr.Zero);
            int need;
            using (Font f = hfont != IntPtr.Zero ? Font.FromHfont(hfont) : SystemFonts.MessageBoxFont)
                need = TextRenderer.MeasureText(text, f, new Size(r.R - r.L, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            if (need > r.B - r.T) return false;
            SetWindowText(label, text);
            return true;
        }

        static int Rgb(Color c) { return c.R | (c.G << 8) | (c.B << 16); }

        /// <summary>Dark caption, body and buttons for one message box (until it closes).</summary>
        sealed class DarkDialog : NativeWindow
        {
            const int WM_CTLCOLORDLG = 0x136, WM_CTLCOLORSTATIC = 0x138, WM_CTLCOLORBTN = 0x135, WM_PAINT = 0xF, WM_ERASEBKGND = 0x14, WM_NCDESTROY = 0x82;
            readonly IntPtr _brush = CreateSolidBrush(Rgb(Palette.Bg));

            public DarkDialog(IntPtr h, List<IntPtr> buttons)
            {
                AssignHandle(h);
                int on = 1;
                DwmSetWindowAttribute(h, 20, ref on, 4);   // DWMWA_USE_IMMERSIVE_DARK_MODE
                foreach (IntPtr b in buttons) SetWindowTheme(b, "DarkMode_Explorer", null);
            }

            protected override void WndProc(ref Message m)
            {
                switch (m.Msg)
                {
                    case WM_CTLCOLORDLG:
                    case WM_CTLCOLORSTATIC:
                    case WM_CTLCOLORBTN:
                        SetTextColor(m.WParam, Rgb(Palette.Text));
                        SetBkColor(m.WParam, Rgb(Palette.Bg));
                        m.Result = _brush;
                        return;
                    case WM_ERASEBKGND:
                        m.Result = (IntPtr)1;
                        return;
                    case WM_PAINT:
                        {
                            // the box paints a light footer behind its buttons: one dark surface instead
                            PAINTSTRUCT ps;
                            IntPtr dc = BeginPaint(Handle, out ps);
                            RECT rc;
                            GetClientRect(Handle, out rc);
                            FillRect(dc, ref rc, _brush);
                            EndPaint(Handle, ref ps);
                            m.Result = IntPtr.Zero;
                            return;
                        }
                    case WM_NCDESTROY:
                        // Windows gives the next box the same handle again: it must be translated (and answered) too
                        lock (_done) _done.Remove(Handle);
                        base.WndProc(ref m);
                        ReleaseHandle();
                        DeleteObject(_brush);
                        return;
                }
                base.WndProc(ref m);
            }
        }
    }
}
