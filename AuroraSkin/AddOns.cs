// Optional add-ons of a local build (build.ps1 -Local or -Dev compiles AuroraSkin\local\*.cs too).
// The shared build has none: every call below then does nothing.
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AuroraSkin
{
    /// <summary>A feature that lives only in local builds.</summary>
    public interface IAddOn
    {
        /// <summary>Game start: the command line flags (" --a --b ").</summary>
        void Start(string flags);
        /// <summary>A game window was just skinned.</summary>
        void Attach(Form form);
        /// <summary>Launcher: flags for the game from the settings.</summary>
        void AddFlags(Dictionary<string, string> ini, List<string> flags);
        /// <summary>Launcher settings: the caption of the add-on's own window, or null.</summary>
        string SettingsTitle { get; }
        /// <summary>Launcher settings: the add-on's own window.</summary>
        void ShowSettings(IWin32Window owner, Dictionary<string, string> ini);
        /// <summary>Testing API (dev builds): a skin action, or null if it is not the add-on's.</summary>
        string Action(string action, Dictionary<string, string> args);
    }

    public static class AddOns
    {
        static List<IAddOn> _all;

        public static List<IAddOn> All
        {
            get
            {
                if (_all == null)
                    _all = typeof(AddOns).Assembly.GetTypes()
                        .Where(t => typeof(IAddOn).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract)
                        .Select(t => (IAddOn)Activator.CreateInstance(t)).ToList();
                return _all;
            }
        }

        public static void Start(string flags) { foreach (IAddOn a in All) Safe(a, "start", () => a.Start(flags)); }
        public static void Attach(Form form) { foreach (IAddOn a in All) Safe(a, "attach", () => a.Attach(form)); }
        public static void AddFlags(Dictionary<string, string> ini, List<string> flags) { foreach (IAddOn a in All) a.AddFlags(ini, flags); }

        public static string Action(string action, Dictionary<string, string> args)
        {
            foreach (IAddOn a in All) { string r = a.Action(action, args); if (r != null) return r; }
            return null;
        }

        static void Safe(IAddOn a, string what, Action run)
        {
            try { run(); }
            catch (Exception ex) { Skin.Log(a.GetType().Name + " " + what + ": " + ex.Message); }
        }
    }
}
