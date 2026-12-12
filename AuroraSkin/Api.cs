// Local HTTP API (--api, 127.0.0.1 only): the game's open windows as text, player-like actions on
// the game's own controls, message boxes, window snapshots. Used for testing the skin without
// screenshots, and later as the bridge for new windows (help, achievements, web screens).
// Ideas follow AbsolutelyNoFires/aurora-assistant-api (MIT); the code is written for AuroraSkin.
//
//   GET  /health                                   skin version, main window title
//   GET  /forms                                    open windows (JSON)
//   GET  /forms/{window}?all=1&hidden=1&items=1&max=N   window as indented text
//   GET  /forms/{window}/png                       window snapshot
//   POST /forms/{window}/controls/{control}/{action}?value=…&index=…&wait=ms
//        action: click | set | select | doubleclick
//   POST /forms/{window}/close                     close the window (as its X button; the main map is refused)
//   GET  /dialogs                                  open message boxes (JSON)
//   POST /dialogs/{id}/click?button=OK
//
// {window} = form designer name (Economics), a title prefix, or the window handle in hex.
// No authentication: anyone on this computer can read and operate the game while --api is on.
//
// Development builds only: compiled when the symbol API is defined (build.ps1 -Dev); release builds
// contain no testing interface.
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).
#if API

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace AuroraSkin
{
    static class Api
    {
        public static bool Enabled;
        public static int Port = 47100;

        static TcpListener _listener;
        static Form _ui;          // a live form on the game's UI thread, for marshalling calls
        static uint _uiThreadId;  // native id of that thread, for message boxes

        [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();

        public static void Start()
        {
            Enabled = true;
            try
            {
                _listener = new TcpListener(IPAddress.Loopback, Port);
                _listener.Start();
                var t = new Thread(AcceptLoop) { IsBackground = true, Name = "AuroraSkin API" };
                t.Start();
                Skin.Log("api: listening on http://127.0.0.1:" + Port + "/");
            }
            catch (Exception ex) { Skin.Log("api: cannot listen on port " + Port + ": " + ex.Message); Enabled = false; }
        }

        /// <summary>Called on the UI thread for every styled window.</summary>
        public static void NoteForm(Form f)
        {
            if (!Enabled) return;
            _uiThreadId = GetCurrentThreadId();
            if (_ui == null || _ui.IsDisposed || !_ui.IsHandleCreated) _ui = f;
            f.FormClosed += delegate { if (_ui == f) _ui = null; };
        }

        // ---------- UI thread ----------

        static T OnUi<T>(Func<T> func, int timeoutMs)
        {
            Form ui = _ui;
            if (ui == null || ui.IsDisposed) throw new InvalidOperationException("no game window yet");
            T result = default(T);
            Exception error = null;
            var done = new ManualResetEvent(false);
            ui.BeginInvoke((MethodInvoker)delegate
            {
                try { result = func(); }
                catch (Exception e) { error = e; }
                finally { done.Set(); }
            });
            if (!done.WaitOne(timeoutMs)) throw new TimeoutException("the game is busy (UI thread did not answer)");
            if (error != null) throw new InvalidOperationException(error.Message, error);
            return result;
        }

        static List<Form> OpenForms()
        {
            return Application.OpenForms.Cast<Form>().ToList();
        }

        static Form FindForm(string key)
        {
            List<Form> forms = OpenForms();
            Form f = forms.FirstOrDefault(x => string.Equals(x.Name, key, StringComparison.OrdinalIgnoreCase));
            if (f == null) f = forms.FirstOrDefault(x => Skin.OriginalText(x).StartsWith(key, StringComparison.OrdinalIgnoreCase));
            if (f == null)
            {
                long h;
                if (long.TryParse(key, System.Globalization.NumberStyles.HexNumber, null, out h))
                    f = forms.FirstOrDefault(x => x.IsHandleCreated && x.Handle.ToInt64() == h);
            }
            return f;
        }

        // ---------- HTTP ----------

        sealed class Response
        {
            public int Status = 200;
            public string ContentType = "application/json; charset=utf-8";
            public byte[] Body = new byte[0];
            public static Response Json(string json, int status) { return new Response { Status = status, Body = Encoding.UTF8.GetBytes(json) }; }
            public static Response Text(string text) { return new Response { ContentType = "text/plain; charset=utf-8", Body = Encoding.UTF8.GetBytes(text) }; }
            public static Response Error(int status, string message) { return Json("{\"status\":\"error\",\"error\":" + J(message) + "}", status); }
        }

        static void AcceptLoop()
        {
            while (true)
            {
                TcpClient client;
                try { client = _listener.AcceptTcpClient(); }
                catch (Exception ex) { Skin.Log("api: accept: " + ex.Message); return; }
                ThreadPool.QueueUserWorkItem(delegate { Serve(client); });
            }
        }

        static void Serve(TcpClient client)
        {
            using (client)
            {
                try
                {
                    NetworkStream stream = client.GetStream();
                    stream.ReadTimeout = 15000;
                    var data = new MemoryStream();
                    var buf = new byte[16384];
                    int headerEnd = -1;
                    while (headerEnd < 0)
                    {
                        int n = stream.Read(buf, 0, buf.Length);
                        if (n <= 0) return;
                        data.Write(buf, 0, n);
                        headerEnd = IndexOf(data.GetBuffer(), (int)data.Length, new byte[] { 13, 10, 13, 10 });
                        if (data.Length > 1 << 20) return;
                    }
                    string head = Encoding.ASCII.GetString(data.GetBuffer(), 0, headerEnd);
                    string[] lines = head.Split(new[] { "\r\n" }, StringSplitOptions.None);
                    string[] first = lines[0].Split(' ');
                    if (first.Length < 2) return;
                    string method = first[0].ToUpperInvariant(), target = first[1];

                    int contentLength = 0;
                    foreach (string l in lines.Skip(1))
                        if (l.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                            int.TryParse(l.Substring(15).Trim(), out contentLength);
                    int bodyStart = headerEnd + 4;
                    while (data.Length - bodyStart < contentLength)
                    {
                        int n = stream.Read(buf, 0, buf.Length);
                        if (n <= 0) break;
                        data.Write(buf, 0, n);
                    }
                    string body = contentLength > 0
                        ? Encoding.UTF8.GetString(data.GetBuffer(), bodyStart, Math.Min(contentLength, (int)data.Length - bodyStart))
                        : "";

                    string path = target, query = "";
                    int q = target.IndexOf('?');
                    if (q >= 0) { path = target.Substring(0, q); query = target.Substring(q + 1); }
                    var args = ParseQuery(query);
                    foreach (var kv in ParseQuery(body)) args[kv.Key] = kv.Value; // form-encoded body

                    Response r;
                    try { r = Route(method, path, args); }
                    catch (TimeoutException ex) { r = Response.Error(503, ex.Message); }
                    catch (Exception ex) { r = Response.Error(500, ex.Message); }

                    string status = r.Status == 200 ? "200 OK" : r.Status == 404 ? "404 Not Found" : r.Status == 400 ? "400 Bad Request"
                                  : r.Status == 503 ? "503 Service Unavailable" : r.Status + " Error";
                    byte[] header = Encoding.ASCII.GetBytes("HTTP/1.1 " + status + "\r\nContent-Type: " + r.ContentType +
                                                           "\r\nContent-Length: " + r.Body.Length + "\r\nConnection: close\r\n\r\n");
                    stream.Write(header, 0, header.Length);
                    stream.Write(r.Body, 0, r.Body.Length);
                }
                catch (Exception ex) { Skin.Log("api: request: " + ex.Message); }
            }
        }

        static Dictionary<string, string> ParseQuery(string s)
        {
            var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string pair in s.Split('&'))
            {
                if (pair.Length == 0) continue;
                int eq = pair.IndexOf('=');
                string k = eq < 0 ? pair : pair.Substring(0, eq), v = eq < 0 ? "" : pair.Substring(eq + 1);
                d[Unescape(k)] = Unescape(v);
            }
            return d;
        }

        static string Unescape(string s) { return Uri.UnescapeDataString(s.Replace('+', ' ')); }

        static int IndexOf(byte[] hay, int length, byte[] needle)
        {
            for (int i = 0; i + needle.Length <= length; i++)
            {
                int j = 0;
                while (j < needle.Length && hay[i + j] == needle[j]) j++;
                if (j == needle.Length) return i;
            }
            return -1;
        }

        static Response Route(string method, string path, Dictionary<string, string> args)
        {
            string[] seg = path.Trim('/').Split('/').Select(Unescape).ToArray();
            if (seg.Length == 1 && seg[0] == "health" && method == "GET") return Health();
            if (seg.Length == 1 && seg[0] == "forms" && method == "GET") return Forms(Flag(args, "all"));
            if (seg.Length == 2 && seg[0] == "forms" && method == "GET") return FormText(seg[1], args);
            if (seg.Length == 3 && seg[0] == "forms" && seg[2] == "png" && method == "GET") return FormPng(seg[1]);
            if (seg.Length == 5 && seg[0] == "forms" && seg[2] == "controls" && method == "POST") return Act(seg[1], seg[3], seg[4], args);
            if (seg.Length == 3 && seg[0] == "forms" && seg[2] == "close" && method == "POST") return CloseForm(seg[1]);
            if (seg.Length == 1 && seg[0] == "dialogs" && method == "GET") return Response.Json(DialogsJson(), 200);
            if (seg.Length == 3 && seg[0] == "dialogs" && seg[2] == "click" && method == "POST")
            {
                string button;
                args.TryGetValue("button", out button);
                string err = ClickDialog(seg[1], button ?? "OK");
                return err == null ? Response.Json("{\"status\":\"done\"}", 200) : Response.Error(404, err);
            }
            if (seg.Length == 2 && seg[0] == "skin" && method == "POST") return SkinAction(seg[1], args);
            return Response.Error(404, "unknown endpoint " + method + " " + path);
        }

        // ---------- endpoints ----------

        // POST /skin/help?window=Economics   help of a window (at its active tab when it is open)
        // POST /skin/achievements?select=id  achievements window
        // POST /skin/goto?target=Window/control   outline the control if its window is open (help links)
        // POST /skin/check                   run the achievement database checks now
        // POST /skin/designer                the new class designer (Class Design must be open)
        static Response SkinAction(string action, Dictionary<string, string> args)
        {
            string window, target, select;
            args.TryGetValue("window", out window);
            args.TryGetValue("target", out target);
            args.TryGetValue("select", out select);
            string msg = OnUi(() =>
            {
                switch (action)
                {
                    case "help":
                        Form f = window != null ? FindForm(window) : null;
                        if (f != null && !Help.IsOwn(f)) Help.ShowFor(f); else Help.Show(window ?? "TacticalMap", null);
                        return "";
                    case "achievements": Achievements.ShowWindow(select); return "";
                    case "goto": return target == null ? "target missing" : Help.GoTo(target) ?? "";
                    case "check": Achievements.CheckNow(); return "";
                }
                return AddOns.Action(action, args);   // local add-ons (AddOns.cs)
            }, 10000);
            if (msg == null) return Response.Error(404, "unknown skin action " + action);
            return Response.Json("{\"status\":\"done\",\"message\":" + J(msg) + "}", 200);
        }

        static Response Health()
        {
            string title = OnUi(() =>
            {
                Form main = OpenForms().FirstOrDefault(f => f.Name == "TacticalMap");
                return main != null ? main.Text : null;
            }, 5000);
            return Response.Json("{\"api\":\"AuroraSkin\",\"version\":" + J(typeof(Api).Assembly.GetName().Version.ToString()) +
                                 ",\"language\":" + J(Localization.Language) + ",\"mainTitle\":" + J(title) + "}", 200);
        }

        static Response Forms(bool all)
        {
            string json = OnUi(() =>
            {
                Form active = Form.ActiveForm;
                // the skin's helper windows ("?" buttons, flashes, toasts) are not listed; its help
                // and achievements windows are, marked "own"
                var items = OpenForms().Where(f => all || !Help.IsOwn(f) || f is HelpWindow || f is AchievementsWindow).Select(f =>
                    "{\"id\":" + J(f.IsHandleCreated ? f.Handle.ToInt64().ToString("x") : "") + ",\"name\":" + J(f.Name) +
                    ",\"title\":" + J(Skin.OriginalText(f)) + ",\"visible\":" + B(f.Visible) + ",\"active\":" + B(f == active) + (Help.IsOwn(f) ? ",\"own\":true" : "") + ",\"bounds\":[" + f.Left + "," + f.Top + "," + f.Width + "," + f.Height + "]}");
                return "[" + string.Join(",", items) + "]";
            }, 5000);
            return Response.Json(json, 200);
        }

        static Response FormText(string key, Dictionary<string, string> args)
        {
            var o = new TreeOptions
            {
                AllTabs = Flag(args, "all"),
                Hidden = Flag(args, "hidden"),
                Items = Flag(args, "items"),
                Max = IntArg(args, "max", 200)
            };
            string text = OnUi(() =>
            {
                Form f = FindForm(key);
                if (f == null) return null;
                var sb = new StringBuilder();
                WriteTree(sb, f, 0, o);
                return sb.ToString();
            }, 10000);
            return text == null ? Response.Error(404, "window not found: " + key) : Response.Text(text);
        }

        [DllImport("user32.dll")] static extern bool PrintWindow(IntPtr hwnd, IntPtr hdc, uint flags);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hwnd, out RECT r);
        [StructLayout(LayoutKind.Sequential)] struct RECT { public int L, T, R, B; }

        static Response FormPng(string key)
        {
            IntPtr h = OnUi(() => { Form f = FindForm(key); return f != null && f.IsHandleCreated ? f.Handle : IntPtr.Zero; }, 5000);
            if (h == IntPtr.Zero) return Response.Error(404, "window not found: " + key);
            RECT r;
            GetWindowRect(h, out r);
            int w = Math.Max(1, r.R - r.L), hgt = Math.Max(1, r.B - r.T);
            using (var bmp = new Bitmap(w, hgt))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    IntPtr dc = g.GetHdc();
                    try { PrintWindow(h, dc, 2); } finally { g.ReleaseHdc(dc); }
                }
                using (var ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Png);
                    return new Response { ContentType = "image/png", Body = ms.ToArray() };
                }
            }
        }

        // ---------- window as text ----------

        sealed class TreeOptions { public bool AllTabs, Hidden, Items; public int Max; }

        static void WriteTree(StringBuilder sb, Control c, int depth, TreeOptions o)
        {
            if (!o.Hidden && !(c is Form) && !Skin.OwnVisible(c)) return;
            string line = Describe(c, o);
            int childDepth = depth;
            if (line != null)
            {
                sb.Append(' ', depth * 2).Append(line).Append('\n');
                childDepth = depth + 1;
                WriteContent(sb, c, childDepth, o);
            }
            if (c is UpDownBase || c is ComboBox || c is TextBoxBase || c is ListView || c is TreeView || c is ListBox) return;

            var tabs = c as TabControl;
            foreach (Control child in c.Controls)
            {
                if (tabs != null && !o.AllTabs && child != tabs.SelectedTab) continue;
                WriteTree(sb, child, childDepth, o);
            }
        }

        static string Describe(Control c, TreeOptions o)
        {
            string name = c.Name.Length > 0 ? c.Name : "(" + c.GetType().Name + ")";
            string text = OneLine(Skin.OriginalText(c));
            string hidden = Skin.OwnVisible(c) ? "" : " [hidden]";
            string disabled = c.Enabled ? "" : " [disabled]";

            var form = c as Form;
            if (form != null) return "Window " + name + " " + Q(text);
            var tabs = c as TabControl;
            if (tabs != null)
            {
                string sel = tabs.SelectedTab != null ? Skin.OriginalText(tabs.SelectedTab) : "";
                return "Tabs " + name + " tab=" + Q(sel) + " of [" +
                       string.Join(", ", tabs.TabPages.Cast<TabPage>().Select(p => Skin.OriginalText(p))) + "]" + hidden;
            }
            if (c is TabPage) return "Tab " + name + " " + Q(text);
            if (c is GroupBox) return text.Length > 0 ? "Group " + name + " " + Q(text) + hidden : null;
            if (c is Button) return "Button " + name + " " + Q(text) + disabled + hidden;
            var cb = c as CheckBox;
            if (cb != null)
                return "CheckBox " + name + " " + Q(text) + " = " +
                       (cb.CheckState == CheckState.Checked ? "on" : cb.CheckState == CheckState.Indeterminate ? "mixed" : "off") + disabled + hidden;
            var rb = c as RadioButton;
            if (rb != null) return "Radio " + name + " " + Q(text) + " = " + (rb.Checked ? "on" : "off") + disabled + hidden;
            if (c is Label) return text.Length > 0 ? "Label " + name + " " + Q(text) + hidden : null;
            var tb = c as TextBoxBase;
            if (tb != null)
                return "TextBox " + name + (tb.Multiline ? "" : " = " + Q(text)) + (tb.ReadOnly ? " [read-only]" : "") + disabled + hidden;
            var combo = c as ComboBox;
            if (combo != null) return "ComboBox " + name + " = " + Q(OneLine(combo.Text)) + " (" + combo.Items.Count + " options)" + disabled + hidden;
            var num = c as NumericUpDown;
            if (num != null) return "Number " + name + " = " + num.Value + disabled + hidden;
            var lb = c as ListBox;
            if (lb != null) return "List " + name + " (" + lb.Items.Count + " items)" + disabled + hidden;
            var lv = c as ListView;
            if (lv != null) return "Table " + name + " (" + lv.Items.Count + " rows)" + disabled + hidden;
            if (c is TreeView) return "Tree " + name + disabled + hidden;
            if (c is Panel || c is SplitContainer || c is UserControl || c is TableLayoutPanel) return text.Length > 0 ? "Panel " + name + " " + Q(text) : null;
            return text.Length > 0 ? c.GetType().Name + " " + name + " " + Q(text) + hidden : null;
        }

        static void WriteContent(StringBuilder sb, Control c, int depth, TreeOptions o)
        {
            string pad = new string(' ', depth * 2);
            var tb = c as TextBoxBase;
            if (tb != null && tb.Multiline)
            {
                foreach (string l in tb.Lines.Take(o.Max)) sb.Append(pad).Append("│ ").Append(l).Append('\n');
                return;
            }
            var combo = c as ComboBox;
            if (combo != null && o.Items)
            {
                for (int i = 0; i < combo.Items.Count && i < o.Max; i++)
                    sb.Append(pad).Append(i == combo.SelectedIndex ? "> " : "  ").Append(OneLine(combo.GetItemText(combo.Items[i]))).Append('\n');
                return;
            }
            var lb = c as ListBox;
            if (lb != null)
            {
                for (int i = 0; i < lb.Items.Count && i < o.Max; i++)
                    sb.Append(pad).Append(lb.GetSelected(i) ? "> " : "  ").Append(OneLine(lb.GetItemText(lb.Items[i]))).Append('\n');
                if (lb.Items.Count > o.Max) sb.Append(pad).Append("… ").Append(lb.Items.Count - o.Max).Append(" more\n");
                return;
            }
            var lv = c as ListView;
            if (lv != null)
            {
                for (int i = 0; i < lv.Items.Count && i < o.Max; i++)
                {
                    ListViewItem it = lv.Items[i];
                    string row = string.Join(" | ", it.SubItems.Cast<ListViewItem.ListViewSubItem>().Select(s => OneLine(s.Text).Trim()));
                    sb.Append(pad).Append(it.Selected ? "> " : "  ").Append(row).Append('\n');
                }
                if (lv.Items.Count > o.Max) sb.Append(pad).Append("… ").Append(lv.Items.Count - o.Max).Append(" more\n");
                return;
            }
            var tv = c as TreeView;
            if (tv != null)
            {
                int budget = o.Max;
                WriteNodes(sb, tv.Nodes, depth, tv.SelectedNode, ref budget, o.Items); // items=1: also nodes not expanded
            }
        }

        static void WriteNodes(StringBuilder sb, TreeNodeCollection nodes, int depth, TreeNode selected, ref int budget, bool all)
        {
            foreach (TreeNode n in nodes)
            {
                if (budget-- <= 0) return;
                sb.Append(' ', depth * 2).Append(n == selected ? "> " : "  ").Append(OneLine(n.Text));
                if (!n.IsExpanded && !all && n.Nodes.Count > 0) sb.Append(" [+").Append(n.Nodes.Count).Append(']');
                sb.Append('\n');
                if (n.IsExpanded || all) WriteNodes(sb, n.Nodes, depth + 1, selected, ref budget, all);
            }
        }

        // ---------- actions ----------

        static Response Act(string formKey, string controlName, string action, Dictionary<string, string> args)
        {
            int wait = IntArg(args, "wait", 3000);
            Action perform = null;
            string error = OnUi(() =>
            {
                Form f = FindForm(formKey);
                if (f == null) return "window not found: " + formKey;
                Control c = Find(f, controlName);
                if (c == null) return "control not found: " + controlName;
                if (!c.Visible || !c.Enabled) return "control is not visible and enabled";
                return Prepare(c, action, args, out perform);
            }, 10000);
            if (error != null) return Response.Error(400, error);

            // Run asynchronously: an action that opens a modal dialog does not return until the
            // dialog closes; the caller is told it is still running and can answer the dialog.
            var done = new ManualResetEvent(false);
            string failure = null;
            _ui.BeginInvoke((MethodInvoker)delegate
            {
                try { perform(); }
                catch (Exception e) { failure = e.Message; }
                finally { done.Set(); }
            });
            if (!done.WaitOne(wait)) return Response.Json("{\"status\":\"running\",\"dialogs\":" + DialogsJson() + "}", 200);
            if (failure != null) return Response.Error(500, failure);
            return Response.Json("{\"status\":\"done\",\"dialogs\":" + DialogsJson() + "}", 200);
        }

        static Response CloseForm(string formKey)
        {
            string error = OnUi(() =>
            {
                Form f = FindForm(formKey);
                if (f == null) return "window not found: " + formKey;
                if (f == Application.OpenForms.Cast<Form>().FirstOrDefault()) return "the main window is not closed by the API";
                f.BeginInvoke((MethodInvoker)f.Close);   // after this call returns: Close may show a dialog
                return null;
            }, 10000);
            return error == null ? Response.Json("{\"status\":\"done\"}", 200) : Response.Error(error.StartsWith("window not found") ? 404 : 400, error);
        }

        static Control Find(Control root, string name)
        {
            Control hiddenMatch = null;
            var stack = new Stack<Control>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                Control c = stack.Pop();
                if (c.Name == name)
                {
                    if (c.Visible) return c;
                    if (hiddenMatch == null) hiddenMatch = c;
                }
                foreach (Control child in c.Controls) stack.Push(child);
            }
            return hiddenMatch;
        }

        static readonly MethodInfo OnClickMethod = typeof(Control).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly MethodInfo OnDoubleClickMethod = typeof(Control).GetMethod("OnDoubleClick", BindingFlags.Instance | BindingFlags.NonPublic);

        static string Prepare(Control c, string action, Dictionary<string, string> args, out Action perform)
        {
            perform = null;
            string value; args.TryGetValue("value", out value);
            string indexText; args.TryGetValue("index", out indexText);
            int index;
            if (!int.TryParse(indexText, out index)) index = -1;

            switch (action)
            {
                case "hover":
                    // as if the mouse rests on the control (the game shows hints/descriptions on hover)
                    perform = () =>
                    {
                        foreach (string m in new[] { "OnMouseEnter", "OnMouseHover" })
                        {
                            MethodInfo mi = typeof(Control).GetMethod(m, BindingFlags.Instance | BindingFlags.NonPublic);
                            if (mi != null) mi.Invoke(c, new object[] { EventArgs.Empty });
                        }
                        MethodInfo move = typeof(Control).GetMethod("OnMouseMove", BindingFlags.Instance | BindingFlags.NonPublic);
                        if (move != null) move.Invoke(c, new object[] { new MouseEventArgs(MouseButtons.None, 0, 2, 2, 0) });
                    };
                    return null;
                case "clickat":
                    {
                        // value "x,y" in the control's own pixels: a left click delivered to the control (owner-drawn tables)
                        if (value == null) return "missing value x,y";
                        string[] xy = value.Split(',');
                        int px, py;
                        if (xy.Length != 2 || !int.TryParse(xy[0], out px) || !int.TryParse(xy[1], out py)) return "value must be x,y";
                        perform = () =>
                        {
                            var mea = new MouseEventArgs(MouseButtons.Left, 1, px, py, 0);
                            var t2 = typeof(Control);
                            System.Reflection.BindingFlags bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                            t2.GetMethod("OnMouseMove", bf).Invoke(c, new object[] { mea });
                            t2.GetMethod("OnMouseDown", bf).Invoke(c, new object[] { mea });
                            t2.GetMethod("OnMouseUp", bf).Invoke(c, new object[] { mea });
                            t2.GetMethod("OnMouseClick", bf).Invoke(c, new object[] { mea });
                        };
                        return null;
                    }
                case "click":
                    {
                        var button = c as Button;
                        if (button != null) { perform = () => button.PerformClick(); return null; }
                        if (c is ButtonBase) { perform = () => OnClickMethod.Invoke(c, new object[] { EventArgs.Empty }); return null; }
                        return "control is not clickable (use select or set)";
                    }
                case "set":
                    {
                        if (value == null) return "missing value";
                        var tb = c as TextBoxBase;
                        if (tb != null) { if (tb.ReadOnly) return "text box is read-only"; perform = () => { tb.Focus(); tb.Text = value; }; return null; }
                        var num = c as NumericUpDown;
                        decimal d;
                        if (num != null) { if (!decimal.TryParse(value, out d)) return "value is not a number"; perform = () => num.Value = Math.Max(num.Minimum, Math.Min(num.Maximum, d)); return null; }
                        var cb = c as CheckBox;
                        // a click, as the player's: the game handles Click on some boxes (Class Design:
                        // Tanker), and setting Checked alone does not raise it
                        if (cb != null)
                        {
                            bool on = IsTrue(value);
                            perform = () =>
                            {
                                if (cb.Checked == on) return;
                                if (cb.AutoCheck) typeof(Control).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(cb, new object[] { EventArgs.Empty });
                                if (cb.Checked != on) cb.Checked = on;
                            };
                            return null;
                        }
                        var rb = c as RadioButton;
                        if (rb != null) { perform = () => rb.PerformClick(); return null; }
                        var combo = c as ComboBox;
                        if (combo != null && combo.DropDownStyle != ComboBoxStyle.DropDownList) { perform = () => combo.Text = value; return null; }
                        return "control does not take a value (use select)";
                    }
                case "select":
                    {
                        var combo = c as ComboBox;
                        if (combo != null)
                        {
                            int i = index >= 0 ? index : Match(combo.Items.Cast<object>().Select(x => combo.GetItemText(x)), value);
                            if (i < 0 || i >= combo.Items.Count) return "option not found";
                            perform = () => combo.SelectedIndex = i; return null;
                        }
                        var lb = c as ListBox;
                        if (lb != null)
                        {
                            int i = index >= 0 ? index : Match(lb.Items.Cast<object>().Select(x => lb.GetItemText(x)), value);
                            if (i < 0 || i >= lb.Items.Count) return "item not found";
                            // Never pass through "nothing selected": the game's SelectedIndexChanged handlers
                            // dereference the selection (ClearSelected first raised NullReference #2220).
                            perform = () =>
                            {
                                lb.SetSelected(i, true);
                                if (lb.SelectionMode == SelectionMode.MultiSimple || lb.SelectionMode == SelectionMode.MultiExtended)
                                    foreach (int j in lb.SelectedIndices.Cast<int>().Where(j => j != i).ToList()) lb.SetSelected(j, false);
                            };
                            return null;
                        }
                        var lv = c as ListView;
                        if (lv != null)
                        {
                            int i = index >= 0 ? index : Match(lv.Items.Cast<ListViewItem>().Select(x => x.Text), value);
                            if (i < 0 || i >= lv.Items.Count) return "row not found";
                            perform = () =>
                            {
                                ListViewItem row = lv.Items[i];
                                row.Selected = true; row.Focused = true; row.EnsureVisible();   // new row first (see ListBox)
                                foreach (ListViewItem it in lv.SelectedItems.Cast<ListViewItem>().Where(x => x != row).ToList()) it.Selected = false;
                            };
                            return null;
                        }
                        var tv = c as TreeView;
                        if (tv != null)
                        {
                            TreeNode node = FindNode(tv.Nodes, value);
                            if (node == null) return "node not found (use a path like \"Parent > Child\")";
                            perform = () => { node.EnsureVisible(); tv.SelectedNode = node; }; return null;
                        }
                        var tabs = c as TabControl;
                        if (tabs != null)
                        {
                            int i = index >= 0 ? index : Match(tabs.TabPages.Cast<TabPage>().Select(p => Skin.OriginalText(p)), value);
                            if (i < 0) i = Match(tabs.TabPages.Cast<TabPage>().Select(p => p.Text), value); // translated caption
                            if (i < 0 || i >= tabs.TabPages.Count) return "tab not found";
                            perform = () => tabs.SelectedIndex = i; return null;
                        }
                        return "control is not selectable";
                    }
                case "doubleclick":
                    {
                        Action select = null;
                        if (value != null || index >= 0)
                        {
                            string err = Prepare(c, "select", args, out select);
                            if (err != null) return err;
                        }
                        perform = () => { if (select != null) select(); OnDoubleClickMethod.Invoke(c, new object[] { EventArgs.Empty }); };
                        return null;
                    }
            }
            return "unknown action (click, set, select, doubleclick)";
        }

        // Exact, then case-insensitive, then prefix; runs of spaces count as one (Aurora pads names).
        static int Match(IEnumerable<string> items, string value)
        {
            if (value == null) return -1;
            List<string> list = items.Select(Norm).ToList();
            string v = Norm(value);
            int i = list.IndexOf(v);
            if (i < 0) i = list.FindIndex(s => s.Equals(v, StringComparison.OrdinalIgnoreCase));
            if (i < 0) i = list.FindIndex(s => s.StartsWith(v, StringComparison.OrdinalIgnoreCase));
            return i;
        }

        static string Norm(string s) { return System.Text.RegularExpressions.Regex.Replace((s ?? "").Trim(), @"\s+", " "); }

        // "Parent > Child": parents are expanded on the way, as Aurora fills some trees lazily.
        static TreeNode FindNode(TreeNodeCollection nodes, string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            string[] parts = path.Split(new[] { " > " }, StringSplitOptions.None);
            TreeNode found = null;
            for (int p = 0; p < parts.Length; p++)
            {
                List<TreeNode> candidates = nodes.Cast<TreeNode>().ToList();
                int i = Match(candidates.Select(n => n.Text), parts[p]);
                if (i < 0) return null;
                found = candidates[i];
                if (p < parts.Length - 1 && !found.IsExpanded) found.Expand();
                nodes = found.Nodes;
            }
            return found;
        }

        static bool IsTrue(string v)
        {
            return v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase) || v.Equals("on", StringComparison.OrdinalIgnoreCase);
        }

        // ---------- message boxes (native #32770 dialogs on the UI thread) ----------

        delegate bool EnumProc(IntPtr hwnd, IntPtr lParam);
        [DllImport("user32.dll")] static extern bool EnumThreadWindows(uint threadId, EnumProc proc, IntPtr lParam);
        [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr parent, EnumProc proc, IntPtr lParam);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr hwnd);
        [DllImport("user32.dll")] static extern bool IsWindow(IntPtr hwnd);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr hwnd, StringBuilder text, int max);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr hwnd, StringBuilder name, int max);
        [DllImport("user32.dll")] static extern IntPtr PostMessage(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")] static extern int GetDlgCtrlID(IntPtr hwnd);

        static string WinText(IntPtr h) { var sb = new StringBuilder(1024); GetWindowText(h, sb, sb.Capacity); return sb.ToString(); }
        static string WinClass(IntPtr h) { var sb = new StringBuilder(256); GetClassName(h, sb, sb.Capacity); return sb.ToString(); }

        static List<IntPtr> Children(IntPtr h)
        {
            var list = new List<IntPtr>();
            EnumChildWindows(h, (c, l) => { list.Add(c); return true; }, IntPtr.Zero);
            return list;
        }

        static string DialogsJson()
        {
            var items = new List<string>();
            if (_uiThreadId != 0)
                EnumThreadWindows(_uiThreadId, (h, l) =>
                {
                    if (IsWindowVisible(h) && WinClass(h) == "#32770")
                    {
                        var buttons = new List<string>();
                        var message = new List<string>();
                        foreach (IntPtr c in Children(h))
                        {
                            if (!IsWindowVisible(c)) continue;
                            string t = WinText(c);
                            if (WinClass(c).Equals("Button", StringComparison.OrdinalIgnoreCase)) buttons.Add(t.Replace("&", ""));
                            else if (!string.IsNullOrWhiteSpace(t)) message.Add(t);
                        }
                        if (buttons.Count == 0) return true;   // helper #32770 windows, not message boxes
                        items.Add("{\"id\":" + J(h.ToInt64().ToString("x")) + ",\"title\":" + J(WinText(h)) + ",\"message\":" +
                                  J(string.Join("\n", message)) + ",\"buttons\":[" + string.Join(",", buttons.Select(J)) + "]}");
                    }
                    return true;
                }, IntPtr.Zero);
            return "[" + string.Join(",", items) + "]";
        }

        static string ClickDialog(string id, string button)
        {
            long v;
            if (!long.TryParse(id, System.Globalization.NumberStyles.HexNumber, null, out v)) return "bad dialog id";
            var h = new IntPtr(v);
            if (!IsWindow(h)) return "dialog not found";
            foreach (IntPtr c in Children(h))
                if (WinClass(c).Equals("Button", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(WinText(c).Replace("&", ""), button, StringComparison.OrdinalIgnoreCase))
                {
                    // WM_COMMAND(id, BN_CLICKED) to the dialog = what the button itself sends; BM_CLICK
                    // is ignored when the dialog is not the active window. Posted: the dialog's loop handles it.
                    int ctrlId = GetDlgCtrlID(c);
                    PostMessage(h, 0x0111 /* WM_COMMAND */, new IntPtr(ctrlId & 0xFFFF), c);
                    return null;
                }
            return "button not found: " + button;
        }

        // ---------- helpers ----------

        static string OneLine(string s) { return (s ?? "").Replace("\r\n", " / ").Replace('\n', ' ').Replace('\r', ' '); }
        static string Q(string s) { return "\"" + s.Replace("\"", "\\\"") + "\""; }
        static string B(bool b) { return b ? "true" : "false"; }
        static bool Flag(Dictionary<string, string> a, string k) { string v; return a.TryGetValue(k, out v) && (v == "" || IsTrue(v)); }
        static int IntArg(Dictionary<string, string> a, string k, int def) { string v; int n; return a.TryGetValue(k, out v) && int.TryParse(v, out n) ? n : def; }

        public static string J(string s)
        {
            if (s == null) return "null";
            var sb = new StringBuilder(s.Length + 2);
            sb.Append('"');
            foreach (char ch in s)
            {
                switch (ch)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (ch < 0x20) sb.Append("\\u").Append(((int)ch).ToString("x4"));
                        else sb.Append(ch);
                        break;
                }
            }
            return sb.Append('"').ToString();
        }
    }
}
#endif
