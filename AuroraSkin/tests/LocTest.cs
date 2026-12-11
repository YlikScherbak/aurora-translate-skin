using System;
using System.IO;
using System.Linq;
using System.Xml;
using AuroraSkin;

static class LocTest
{
    static int _fail, _pass;

    static void Eq(string name, object expected, object actual)
    {
        if (Equals(expected, actual)) { _pass++; return; }
        _fail++;
        Console.WriteLine("FAIL " + name + ": expected [" + expected + "] got [" + actual + "]");
    }

    static XmlElement Colour(string file, string name)
    {
        var d = new XmlDocument(); d.Load(file);
        return (XmlElement)d.SelectSingleNode("/AuroraConfig/Colours/" + name);
    }
    static string Rgb(string file, string name) { var e = Colour(file, name); return e.GetAttribute("R") + "," + e.GetAttribute("G") + "," + e.GetAttribute("B"); }
    static string Attr(string file, string name, string a) { return Colour(file, name).GetAttribute(a); }
    static string Colours(string xml) { var d = new XmlDocument(); d.LoadXml(xml); return d.SelectSingleNode("/AuroraConfig/Colours").OuterXml; }
    static string Section(string file, string name)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var kv in Themes.Read(file)[name]) sb.Append(kv.Key + "=" + kv.Value + ";");
        return sb.ToString();
    }
    // ---------- ship templates (temporary databases with the game's three template tables) ----------
    static void Sql(string db, string sql)
    {
        using (var cn = new System.Data.SQLite.SQLiteConnection("Data Source=" + db + ";")) { cn.Open(); using (var c = cn.CreateCommand()) { c.CommandText = sql; c.ExecuteNonQuery(); } }
    }
    static string One(string db, string sql)
    {
        using (var cn = new System.Data.SQLite.SQLiteConnection("Data Source=" + db + ";")) { cn.Open(); using (var c = cn.CreateCommand()) { c.CommandText = sql; return Convert.ToString(c.ExecuteScalar(), System.Globalization.CultureInfo.InvariantCulture); } }
    }
    static string NewDb(string dir, string name, bool extraColumn)
    {
        string db = Path.Combine(dir, name);
        if (File.Exists(db)) File.Delete(db);
        System.Data.SQLite.SQLiteConnection.CreateFile(db);
        Sql(db, "CREATE TABLE FCT_ShipClassTemplate (ShipClassTemplateID Integer DEFAULT 0, ShipClassTemplateName Text, HullID Integer DEFAULT 0, ArmourThickness Integer DEFAULT 1, PlannedDeployment Double DEFAULT 3" + (extraColumn ? ", NewColumn Integer DEFAULT 0" : "") + ")");
        Sql(db, "CREATE TABLE FCT_ClassComponentTemplate (ShipClassTemplateID Integer DEFAULT 0, NumComponent Integer DEFAULT 0, ShipComponentTemplateID Integer DEFAULT 0, StandardComponentID Integer DEFAULT 0)");
        Sql(db, "CREATE TABLE FCT_ShipComponentTemplate (ShipComponentTemplateID Integer DEFAULT 0, ComponentTypeID Integer DEFAULT 0, ComponentName Text, ComponentSize Double DEFAULT 0, EnginePowerMod Double DEFAULT 1, BGTech1 Integer DEFAULT 0, BGTech2 Integer DEFAULT 0, BGTech3 Integer DEFAULT 0, BGTech4 Integer DEFAULT 0, BGTech5 Integer DEFAULT 0, BGTech6 Integer DEFAULT 0, BGTech7 Integer DEFAULT 0, TurretWeaponTemplateID Integer DEFAULT 0)");
        Sql(db, "CREATE TABLE FCT_HullDescription (HullDescriptionID Integer, Description Text)");
        Sql(db, "CREATE TABLE FCT_ShipDesignComponents (SDComponentID Integer, Name Text)");
        Sql(db, "CREATE TABLE FCT_TechSystem (TechSystemID Integer, Name Text)");
        Sql(db, "INSERT INTO FCT_HullDescription VALUES (57,'Geosurvey Ship'),(17,'Freighter')");
        Sql(db, "INSERT INTO FCT_ShipDesignComponents VALUES (480,'Geo Sensors'),(18,'Bridge'),(43528,'Cargo Hold')");
        Sql(db, "INSERT INTO FCT_TechSystem VALUES (24605,'Nuclear Pulse'),(25130,'Fuel 0.8')");
        return db;
    }

    static void ShipTemplateTests(string dir)
    {
        string tdir = Path.Combine(dir, "shiptemplates"); Directory.CreateDirectory(tdir);
        string src = NewDb(tdir, "src.db", false);
        // two classes sharing one designed engine (id 10), a player's own standalone component (id 3)
        Sql(src, "INSERT INTO FCT_ShipComponentTemplate (ShipComponentTemplateID, ComponentTypeID, ComponentName, ComponentSize, EnginePowerMod, BGTech1, BGTech2) VALUES (3,8,'Own Sensor',1,1,0,0),(10,1,'NP-T1 Survey Drive',25,0.6,24605,25130),(11,1,'NP-T1 Cargo Drive',40,0.4,24605,25130)");
        Sql(src, "INSERT INTO FCT_ShipClassTemplate VALUES (1,'T1 Geo Survey',57,1,36),(2,'T1 Freighter',17,1,3),(5,'My Own Class',57,2,12)");
        Sql(src, "INSERT INTO FCT_ClassComponentTemplate VALUES (1,2,10,0),(1,2,0,480),(1,1,0,18),(2,4,11,0),(2,1,0,43528),(5,1,10,0)");
        var picked = ShipTemplates.List(src).Where(c => c.Name.StartsWith("T1 ")).Select(c => c.Id).ToList();
        Eq("templates: list with hull names", "My Own Class (Geosurvey Ship); T1 Freighter (Freighter); T1 Geo Survey (Geosurvey Ship)",
           string.Join("; ", ShipTemplates.List(src).Select(c => c.Name + " (" + c.Hull + ")")));
        var pack = ShipTemplates.Export(picked, "Starter", src);
        Eq("export: chosen classes only", "T1 Geo Survey,T1 Freighter", string.Join(",", pack.ClassNames()));
        Eq("export: only the components they use (not the player's own)", 2, pack.Tables[ShipTemplates.CompTable].Rows.Count);
        string file = Path.Combine(tdir, "starter" + ShipTemplates.Extension);
        ShipTemplates.Write(pack, file);
        var back = ShipTemplates.Read(file);
        Eq("file: round trip of names, rows and a fraction", "Starter|5|0.6", back.Name + "|" + back.Tables[ShipTemplates.LinkTable].Rows.Count + "|" +
           back.Tables[ShipTemplates.CompTable].Rows[0][back.Tables[ShipTemplates.CompTable].Col("EnginePowerMod")]);

        // the player's database already has templates with the same IDs
        string dst = NewDb(tdir, "dst.db", false);
        Sql(dst, "INSERT INTO FCT_ShipComponentTemplate (ShipComponentTemplateID, ComponentTypeID, ComponentName, ComponentSize, EnginePowerMod, BGTech1, BGTech2) VALUES (1,1,'Player Drive',10,1,24605,0),(10,1,'Player Other',5,1,0,0)");
        Sql(dst, "INSERT INTO FCT_ShipClassTemplate VALUES (1,'Player Scout',57,1,12)");
        Sql(dst, "INSERT INTO FCT_ClassComponentTemplate VALUES (1,1,1,0),(1,1,10,0)");
        Eq("check: fits", 0, ShipTemplates.Check(back, dst).Count);
        var r = ShipTemplates.Import(back, false, dst);
        Eq("import: 2 classes, 2 components added", "2 0 2", r.Added + " " + r.Skipped + " " + r.ComponentsAdded);
        Eq("import: the player's templates untouched", "Player Scout|Player Drive|Player Other",
           One(dst, "SELECT ShipClassTemplateName FROM FCT_ShipClassTemplate WHERE ShipClassTemplateID=1") + "|" +
           One(dst, "SELECT ComponentName FROM FCT_ShipComponentTemplate WHERE ShipComponentTemplateID=1") + "|" + One(dst, "SELECT ComponentName FROM FCT_ShipComponentTemplate WHERE ShipComponentTemplateID=10"));
        Eq("import: new class IDs after the largest", "2,3", One(dst, "SELECT group_concat(ShipClassTemplateID) FROM (SELECT ShipClassTemplateID FROM FCT_ShipClassTemplate WHERE ShipClassTemplateName LIKE 'T1 %' ORDER BY 1)"));
        Eq("import: links point to the new component IDs", "NP-T1 Survey Drive",
           One(dst, "SELECT c.ComponentName FROM FCT_ClassComponentTemplate l JOIN FCT_ShipClassTemplate t ON t.ShipClassTemplateID=l.ShipClassTemplateID JOIN FCT_ShipComponentTemplate c ON c.ShipComponentTemplateID=l.ShipComponentTemplateID WHERE t.ShipClassTemplateName='T1 Geo Survey'"));
        Eq("import: ready-made components kept", "18,480", One(dst, "SELECT group_concat(StandardComponentID) FROM (SELECT StandardComponentID FROM FCT_ClassComponentTemplate l JOIN FCT_ShipClassTemplate t ON t.ShipClassTemplateID=l.ShipClassTemplateID WHERE t.ShipClassTemplateName='T1 Geo Survey' AND StandardComponentID<>0 ORDER BY 1)"));
        Eq("import: values and fractions", "25|0.6|36", One(dst, "SELECT ComponentSize FROM FCT_ShipComponentTemplate WHERE ComponentName='NP-T1 Survey Drive'") + "|" +
           One(dst, "SELECT EnginePowerMod FROM FCT_ShipComponentTemplate WHERE ComponentName='NP-T1 Survey Drive'") + "|" + One(dst, "SELECT PlannedDeployment FROM FCT_ShipClassTemplate WHERE ShipClassTemplateName='T1 Geo Survey'"));

        var again = ShipTemplates.Import(back, false, dst);
        Eq("import again: same names skipped, equal components reused", "0 2 0 0", again.Added + " " + again.Skipped + " " + again.ComponentsAdded + " " + again.ComponentsReused);
        var upd = ShipTemplates.Import(back, true, dst);
        Eq("install over: replaced, components reused, nothing doubled", "2 2 2", upd.Replaced + " " + upd.ComponentsReused + " " +
           One(dst, "SELECT COUNT(*) FROM FCT_ShipClassTemplate WHERE ShipClassTemplateName LIKE 'T1 %'"));
        Eq("install over: no orphan links", "0", One(dst, "SELECT COUNT(*) FROM FCT_ClassComponentTemplate WHERE ShipClassTemplateID NOT IN (SELECT ShipClassTemplateID FROM FCT_ShipClassTemplate)"));
        Eq("installed: counted by name", 2, ShipTemplates.Installed(back, dst));
        Eq("remove: 2 class templates", 2, ShipTemplates.Remove(back, dst));
        Eq("remove: the pack's components gone, the player's kept", "Player Drive,Player Other", One(dst, "SELECT group_concat(ComponentName) FROM (SELECT ComponentName FROM FCT_ShipComponentTemplate ORDER BY 1)"));
        Eq("remove: the player's class and links kept", "Player Scout|2", One(dst, "SELECT group_concat(ShipClassTemplateName) FROM FCT_ShipClassTemplate") + "|" + One(dst, "SELECT COUNT(*) FROM FCT_ClassComponentTemplate"));

        // another version of the game
        string other = NewDb(tdir, "other.db", true);
        var p1 = ShipTemplates.Check(back, other);
        Eq("check: other columns refused", true, p1.Count == 1 && p1[0].Contains("NewColumn"));
        string nohull = NewDb(tdir, "nohull.db", false);
        Sql(nohull, "DELETE FROM FCT_HullDescription WHERE HullDescriptionID=17"); Sql(nohull, "DELETE FROM FCT_TechSystem WHERE TechSystemID=25130");
        var p2 = ShipTemplates.Check(back, nohull);
        Eq("check: missing hull and tech named", "hull type 17|tech 25130", string.Join("|", p2.Select(x => x.Substring(x.IndexOf("no ") + 3, x.IndexOf(" (") - x.IndexOf("no ") - 3))));
        bool threw = false;
        try { ShipTemplates.Import(back, false, nohull); } catch (InvalidOperationException) { threw = true; }
        Eq("import: refused, nothing written", "True|0", threw + "|" + One(nohull, "SELECT COUNT(*) FROM FCT_ShipClassTemplate"));
        File.WriteAllText(Path.Combine(tdir, "bad" + ShipTemplates.Extension), "[FCT_ShipClassTemplate]\n1\tT1\n");
        bool bad = false;
        try { ShipTemplates.Read(Path.Combine(tdir, "bad" + ShipTemplates.Extension)); } catch (FormatException) { bad = true; }
        Eq("file: rows without columns refused", true, bad);
    }

    static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        string dir = Path.GetDirectoryName(typeof(LocTest).Assembly.Location);
        string po = Path.Combine(dir, "sample.po");

        // Parser
        var entries = PoFile.Parse(po);
        Eq("entry count (header + 25 entries; obsolete ignored)", 26, entries.Count);
        Eq("header msgid empty", "", entries[0].Id);
        Eq("reference parsed", "Economics / tabSummary", entries[1].References[0]);
        Eq("extracted comment parsed", "max-width: 96px (~14 chars)", entries[1].ExtractedComments[0]);
        Eq("fuzzy flag", true, entries[4].Fuzzy);

        // Lookup
        int n = Localization.Load(po);
        Eq("loaded (header, fuzzy, empty skipped)", 23, n);
        Eq("plain", "Сводка", Localization.Translate(null, "Summary"));
        Eq("context wins", "Шахта", Localization.Translate("Economics", "Mine"));
        Eq("other context falls back", "Мина", Localization.Translate("Research", "Mine"));
        Eq("no context", "Мина", Localization.Translate(null, "Mine"));
        Eq("fuzzy ignored", "Fuzzy One", Localization.Translate(null, "Fuzzy One"));
        Eq("empty msgstr ignored", "Untranslated", Localization.Translate(null, "Untranslated"));
        Eq("unknown text unchanged", "Whatever", Localization.Translate(null, "Whatever"));
        Eq("null text", null, Localization.Translate(null, null));
        Eq("multi-line + escapes", "Многострочный \"текст\"\nконец", Localization.Translate(null, "Multi line"));
        Eq("entries without blank line", "Без пустой строки", Localization.Translate(null, "No Blank Line Before"));
        // tree nodes (translated when drawn)
        Eq("node: whole text", "Учёные", Localization.TranslateNode("CommandersWindow", "Scientists"));
        Eq("node: count kept", "Учёные (12)", Localization.TranslateNode("CommandersWindow", "Scientists (12)"));
        Eq("node: number template + count", "Рейтинг администратора 6  (1)", Localization.TranslateNode("CommandersWindow", "Admin Rating 6  (1)"));
        Eq("node: number template alone", "Рейтинг администратора 3", Localization.TranslateNode(null, "Admin Rating 3"));
        Eq("node: window-specific", "Боевой флот", Localization.TranslateNode("FleetWindow", "Battle Fleet"));
        Eq("node: count with separators", "В отставке / погибшие (1,204)", Localization.TranslateNode(null, "Retired / Died (1,204)"));
        Eq("node: player's name unchanged", "Battle Fleet Alpha", Localization.TranslateNode("FleetWindow", "Battle Fleet Alpha"));
        Eq("node: unknown with count unchanged", "HMS Hood (2)", Localization.TranslateNode(null, "HMS Hood (2)"));
        Eq("node: null", null, Localization.TranslateNode(null, null));
        Eq("node template", "Admin Rating {0}  ({1})", Localization.NodeTemplate("Admin Rating 6  (1)"));
        // labels built in code: group by group
        Eq("label: groups, name templates, whole group", "Система Sol     На орбите Earth     Нет приказов", Localization.TranslateLabel("FleetWindow", "Sol System     Orbiting Earth     No Orders"));
        Eq("label: number template, trailing spaces kept", "Скорость 1 км/с    ", Localization.TranslateLabel(null, "Speed 1 km/s    "));
        Eq("label: two numbers", "Топливо 12m / 30m л", Localization.TranslateLabel(null, "Fuel 12m / 30m litres"));
        Eq("label: partly translated", "Топливо 0m / 0m л    MSP 0 / 0    Fleet Cost 0    ", Localization.TranslateLabel(null, "Fuel 0m / 0m litres    MSP 0 / 0    Fleet Cost 0    "));
        Eq("label: nothing matches", "Stationed at Mars", Localization.TranslateLabel(null, "Stationed at Mars"));
        Eq("label: template needs its text", "Orbiting", Localization.TranslateLabel(null, "Orbiting"));
        Eq("label: null", null, Localization.TranslateLabel(null, null));
        Eq("date: month", "01 января 2050 00:00:00", Localization.Dates("01 January 2050 00:00:00"));
        Eq("date: inside a text", "Игра сохранена в 10 января 2026", Localization.Dates("Игра сохранена в 10 January 2026"));
        Eq("date: month without entry stays", "02 October 2052", Localization.Dates("02 October 2052"));
        Eq("date: not a date", "January plans", Localization.Dates("January plans"));
        Eq("built: number template in a cell", "22 / хорошее", Localization.TranslateBuilt(null, "22 / Good"));
        Eq("built: groups of a drop-down item", "Мощность двигателя: 100%    Расход топлива: 1", Localization.TranslateBuilt(null, "Engine Power: 100%    Fuel Consumption: 1"));
        Eq("built: a date in a cell", "01 января 2049", Localization.TranslateBuilt(null, "01 January 2049"));
        Eq("built: a name stays", "GEV-01 I.N.S Oberon", Localization.TranslateBuilt(null, "GEV-01 I.N.S Oberon"));
        Eq("lines: every line, breaks and blank lines kept", "22 / хорошее\r\n\r\nGEV-01 I.N.S Oberon\r\nМощность двигателя: 100%    Расход топлива: 1",
           Localization.TranslateLines(null, "22 / Good\r\n\r\nGEV-01 I.N.S Oberon\r\nEngine Power: 100%    Fuel Consumption: 1"));
        Eq("lines: a text without translations stays", "Acheron\nTCS 60    TH 20", Localization.TranslateLines(null, "Acheron\nTCS 60    TH 20"));
        Eq("lines: empty", "", Localization.TranslateLines(null, ""));
        Eq("message: a number with a full stop after it", "Минимальный запас топлива: 250,000. Его можно изменить на вкладке «Прочее»", Localization.TranslateBuilt(null, "Minimum fuel capacity set to 250,000. This can be adjusted on the Miscellaneous tab"));
        Eq("design errors: two numbers in brackets", "Реакторы дают недостаточно энергии для оружия (10/8)", Localization.TranslateLines(null, "Reactors are generating insufficient power for the weapons (10/8)"));
        Eq("plural: msgstr[0]", "Форма0", Localization.Translate(null, "Plural"));
        Eq("obsolete ignored", "Obsolete", Localization.Translate(null, "Obsolete"));
        Eq("padded text uses trimmed entry", "Сводка", Localization.Translate(null, "Summary      "));
        Eq("leading padding: trimmed entry, indent kept", "  Сводка", Localization.Translate(null, "  Summary"));
        Eq("whitespace-only unchanged", "   ", Localization.Translate(null, "   "));

        // Variants
        Eq("no limit -> full variant", "Переименовать верфь", Localization.Translate(null, "Rename SY"));
        Eq("first that fits", "Переим. верфь", Localization.Translate(null, "Rename SY", v => v.Length <= 14));
        Eq("shortest fits", "Переим.", Localization.Translate(null, "Rename SY", v => v.Length <= 8));
        Eq("none fits -> shortest", "Переим.", Localization.Translate(null, "Rename SY", v => false));
        Eq("literal pipe", "A|B", Localization.Translate(null, "Pipe"));
        Eq("variants of A||B|C", 2, Localization.Variants("A||B|C").Count);
        Eq("trailing separator ignored", 1, Localization.Variants("X|").Count);

        // Quote/Unquote round trip
        string tricky = "a \"b\" \\ c\nd\te";
        Eq("quote round trip", tricky, PoFile.Unquote(PoFile.Quote(tricky)));

        // Init: missing language file falls back to English
        Localization.Init("zz");
        Eq("missing language -> en", "en", Localization.Language);
        Eq("missing language -> translations cleared", "Summary", Localization.Translate(null, "Summary"));

        // ---------- the game's row colours on the dark theme (Tables) ----------
        Eq("HSL red", System.Drawing.Color.FromArgb(255, 0, 0).ToArgb(), Tables.FromHsl(0, 1, 0.5f).ToArgb());
        Eq("HSL blue", System.Drawing.Color.FromArgb(0, 0, 255).ToArgb(), Tables.FromHsl(240, 1, 0.5f).ToArgb());
        var palGreen = System.Drawing.Color.FromArgb(0x5F, 0xB8, 0x65);
        Eq("palette green untouched", palGreen.ToArgb(), Tables.AdaptFore(palGreen).ToArgb());
        var palRed = System.Drawing.Color.FromArgb(0xE5, 0x53, 0x4B);
        Eq("palette red untouched", palRed.ToArgb(), Tables.AdaptFore(palRed).ToArgb());
        var pureRed = Tables.AdaptFore(System.Drawing.Color.FromArgb(255, 0, 0));
        Eq("pure red keeps hue", true, Math.Abs(pureRed.GetHue() - 0f) < 2f || pureRed.GetHue() > 358f);
        Eq("pure red softened", true, pureRed.GetSaturation() <= 0.73f && pureRed.GetBrightness() >= 0.63f);
        var darkRed = Tables.AdaptFore(System.Drawing.Color.FromArgb(128, 0, 0));
        Eq("dark red lifted", true, darkRed.GetBrightness() >= 0.63f);
        var pureBlue = Tables.AdaptFore(System.Drawing.Color.FromArgb(0, 0, 255));
        Eq("pure blue light enough", true, pureBlue.GetBrightness() >= 0.71f);
        var black = Tables.AdaptFore(System.Drawing.Color.Black);
        Eq("black text becomes light grey", true, black.GetBrightness() >= 0.85f && black.GetSaturation() < 0.05f);
        var tint = Tables.DarkTint(System.Drawing.Color.Yellow, System.Drawing.Color.FromArgb(0, 0, 255));
        Eq("yellow highlight with blue text -> dark blue", true, Math.Abs(tint.GetHue() - 240f) < 3f && tint.GetBrightness() < 0.22f);
        Eq("white highlight with black text -> panel", Palette.Panel.ToArgb(),
           Tables.DarkTint(System.Drawing.Color.White, System.Drawing.Color.Black).ToArgb());

        // ---------- event messages: templates and fragments ----------
        string ev = Path.Combine(dir, "events.test.po");
        File.WriteAllText(ev, "msgid \"\"\nmsgstr \"\"\n\nmsgctxt \"template\"\nmsgid \"Research into {0} completed\"\nmsgstr \"Исследование «{0}» завершено\"\n\n" +
            "msgctxt \"template\"\nmsgid \"{0} assigned as {1} of {2}\"\nmsgstr \"{0}: {1}, корабль {2}\"\n\n" +
            "msgctxt \"fragment\"\nmsgid \" Meson Cannon\"\nmsgstr \" мезонная пушка\"\n\n" +
            "msgctxt \"fragment\"\nmsgid \" has completed an orbital survey of \"\nmsgstr \" завершил орбитальную разведку: \"\n\n" +
            "msgctxt \"fragment\"\nmsgid \" has completed \"\nmsgstr \" завершил \"\n\n" +
            "msgctxt \"fragment\"\nmsgid \"Executive Officer\"\nmsgstr \"старший помощник\"\n\n" +
            // one bare word: also inside names ("Imperium of Man", "Conventional Engine EP20.00"), so not used
            "msgctxt \"fragment\"\nmsgid \" of \"\nmsgstr \" от \"\n\n" +
            "msgctxt \"fragment\"\nmsgid \" Engine\"\nmsgstr \" Двигатель\"\n\n" +
            // one word with layout around it (a column of a report) or a unit after a number: used
            "msgctxt \"fragment\"\nmsgid \"   Shields \"\nmsgstr \"   Щиты \"\n\n" +
            "msgctxt \"fragment\"\nmsgid \" tons\"\nmsgstr \" т\"\n", new System.Text.UTF8Encoding(false));
        Eq("events loaded (bare one-word fragments skipped)", 8, Localization.LoadEvents(ev));
        Eq("race name keeps its 'of'", "Imperium of Man", Localization.TranslateEvent("Imperium of Man"));
        Eq("component name keeps its 'Engine'", "Prototype: Conventional Engine EP20.00", Localization.TranslateEvent("Prototype: Conventional Engine EP20.00"));
        Eq("one word in a report column is used", "Armour 1-18   Щиты 0-0", Localization.TranslateEvent("Armour 1-18   Shields 0-0"));
        Eq("unit after a number is used", "1,250 т", Localization.TranslateEvent("1,250 tons"));
        Eq("one-word check: bare", true, Localization.BareWordFragment(" of "));
        Eq("one-word check: two words", false, Localization.BareWordFragment(" Meson Cannon"));
        Eq("one-word check: layout spaces", false, Localization.BareWordFragment("   Shields "));
        Eq("one-word check: colon", false, Localization.BareWordFragment("Terraformer: "));
        Eq("one-word check: unit", false, Localization.BareWordFragment(" km"));
        Eq("event template", "Исследование «Шахта» завершено", Localization.TranslateEvent("Research into Шахта completed"));
        Eq("event template part gets fragments", "Исследование «R2/C3 мезонная пушка» завершено", Localization.TranslateEvent("Research into R2/C3 Meson Cannon completed"));
        Eq("event template with three parts", "Hunter A: старший помощник, корабль CA-1 B", Localization.TranslateEvent("Hunter A assigned as Executive Officer of CA-1 B"));
        Eq("event fragments, longest first", "Scout 1 завершил орбитальную разведку: Mars", Localization.TranslateEvent("Scout 1 has completed an orbital survey of Mars"));
        string names = Path.Combine(dir, "names.test.po");
        File.WriteAllText(names, "msgid \"\"\nmsgstr \"\"\n\nmsgctxt \"FCT_TechSystem.Name\"\nmsgid \"Cryogenic Transport - Small\"\nmsgstr \"Криогенный транспорт — малый\"\n", new System.Text.UTF8Encoding(false));
        Eq("names loaded", 1, Localization.LoadNames(names));
        Eq("template part = known name", "Исследование «Криогенный транспорт — малый» завершено", Localization.TranslateEvent("Research into Cryogenic Transport - Small completed"));
        Eq("event without match unchanged", "Nothing here", Localization.TranslateEvent("Nothing here"));
        Localization.LoadEvents(Path.Combine(dir, "sample.po"));   // no template/fragment entries: switches events off again

        // ---------- help Markdown (Content); the test folder has no content\ and no aurora.pot ----------
        var runs = Content.Inline("Press **Create** in [[Economics/cmdCreate]], see {{Sorium}} and [Guide](https://example.org/x) `code` [UNVERIFIED]");
        Eq("inline: run count", 12, runs.Count);
        Eq("inline: bold", true, runs[1].Bold && runs[1].Text == "Create");
        Eq("inline: bold ends", false, runs[2].Bold);
        Eq("inline: link target", "Economics/cmdCreate", runs[3].Target);
        Eq("inline: link without caption -> readable name", "Create", runs[3].Text);
        Eq("inline: unknown term stays text", RunKind.Text, runs[5].Kind);
        Eq("inline: url", "https://example.org/x", runs[7].Target);
        Eq("inline: code", RunKind.Code, runs[9].Kind);
        Eq("inline: mark", "[UNVERIFIED]", runs[11].Text);
        var shownRuns = Content.Inline("Watch your {{Wealth|казну}} and {{Sorium}}.");
        Eq("term with shown text: target", "Wealth", shownRuns[1].Target);
        Eq("term with shown text: text", "казну", shownRuns[1].Text);
        Eq("term without shown text", "Sorium", shownRuns[3].Text);
        var linkShown = Content.Inline("Pick in [[Economics/lstvTechnology|списке технологий]].");
        Eq("link with shown text: target", "Economics/lstvTechnology", linkShown[1].Target);
        Eq("link with shown text: text", "списке технологий", linkShown[1].Text);
        Eq("content T in English is identity", "Summary", Content.T("Summary"));
        Eq("content T format", "3 of 5 done", Content.T("{0} of {1} done", 3, 5));
        Eq("readable: cbo prefix", "Research Fields", Content.Readable("cboResearchFields"));
        Eq("readable: tv prefix", "Pop List", Content.Readable("tvPopList"));
        Eq("readable: no prefix", "button1", Content.Readable("button1"));
        var doc = Content.ParseHelp(new[] { "---", "window: Economics", "title: Economics", "level: core # comment",
            "related: [ClassDesign, FleetWindow]", "opened_from: \"Toolbar: icon 1\"", "---", "", "## Summary", "Text one.",
            "### [[Economics/tabMining]] Mining", "- item", "2. step", "Para" });
        Eq("front matter: window", "Economics", doc.Window);
        Eq("front matter: level without comment", "core", doc.Level);
        Eq("front matter: related", 2, doc.Related.Count);
        Eq("front matter: quoted value", "Toolbar: icon 1", doc.OpenedFrom);
        Eq("blocks", 6, doc.Blocks.Count);
        Eq("h3 anchor = tab link", "Economics/tabMining", doc.Blocks[2].Anchor);
        Eq("h3 shows the heading text when no caption is known", "Mining", doc.Blocks[2].PlainText);
        Eq("bullet", BlockKind.Bullet, doc.Blocks[3].Kind);
        Eq("numbered keeps its number", 2, doc.Blocks[4].Number);

        // ---------- newcomer path in the help ----------
        Eq("guide file", true, Content.HelpFile(Content.Guide).EndsWith(@"content\newcomer-path.md"));
        Eq("window help file", true, Content.HelpFile("Economics").EndsWith(@"content\help\Economics.md"));
        Eq("guide caption", "Newcomer path", Content.Caption(Content.Guide));
        Eq("guide is no form name", false, Content.Guide.All(char.IsLetterOrDigit));
        var guide = Content.ParseHelp(new[] { "# Your first fifty years", "", "Intro with {{Wealth}}.", "## Phase 1", "### Survey", "Open [[Economics/tabResearch]]." });
        Eq("guide: title block first", BlockKind.Title, guide.Blocks[0].Kind);
        Eq("guide: title text", "Your first fifty years", guide.Blocks[0].PlainText);
        Eq("guide: no front matter, no window", null, guide.Window);
        Eq("guide: headings", 2, guide.Blocks.Count(b => b.Kind == BlockKind.H2 || b.Kind == BlockKind.H3));
        Eq("guide: tab link", "Economics/tabResearch", guide.Blocks[4].Runs.First(r => r.Kind == RunKind.Link).Target);

        // ---------- achievements: pass_if and context queries ----------
        Eq("pass >=", true, Achievements.Passes(10L, ">= 10"));
        Eq("pass >= fails", false, Achievements.Passes(9, ">= 10"));
        Eq("pass <", true, Achievements.Passes(4999.5, "< 5000"));
        Eq("pass =", true, Achievements.Passes(1, "= 1"));
        Eq("pass > 0 with string number", true, Achievements.Passes("3", "> 0"));
        Eq("null never passes", false, Achievements.Passes(null, ">= 0"));
        Eq("bad condition never passes", false, Achievements.Passes(5, "about 5"));
        Eq("context sql comment stripped", "SELECT 1 FROM T LIMIT 1", Achievements.StripComment("SELECT 1 FROM T LIMIT 1 -- Assumption: x"));

        // ---------- colour themes ----------
        var themeIds = new System.Collections.Generic.List<string>();
        foreach (var th in Themes.List()) themeIds.Add(th.Id);
        Eq("themes listed: graphite", true, themeIds.Contains("graphite"));
        Eq("themes listed: classic", true, themeIds.Contains("classic"));
        Eq("themes listed: aurora-forum", true, themeIds.Contains("aurora-forum"));
        System.Drawing.Color col;
        Eq("colour #RRGGBB", true, Themes.TryColor("#1E1F22", out col) && col.R == 0x1E && col.B == 0x22 && col.A == 255);
        Eq("colour #AARRGGBB", true, Themes.TryColor("#4B6E737D", out col) && col.A == 0x4B && col.R == 0x6E);
        Eq("theme exists", true, Themes.Exists("aurora-forum"));
        Eq("deleted theme does not exist", false, Themes.Exists("no-such-theme"));
        Eq("colour bad", false, Themes.TryColor("blue", out col));
        string cfg = Path.Combine(dir, "AuroraConfig.xml");
        string origCfg = Path.Combine(dir, "_backup", "AuroraConfig.xml.orig");
        string original = File.ReadAllText(cfg);
        Eq("apply graphite", null, Themes.ApplyGame("graphite"));
        Eq("original kept in _backup", original, File.ReadAllText(origCfg));
        Eq("graphite background", "30,31,34", Rgb(cfg, "Background"));
        Eq("graphite warning colour differs", true, Rgb(cfg, "WarningColour") != Rgb(origCfg, "WarningColour"));
        Eq("graphite alpha", "75", Attr(cfg, "TacMapOrbitColour", "A"));
        Eq("apply aurora-forum", null, Themes.ApplyGame("aurora-forum"));
        Eq("forum background", "14,42,53", Rgb(cfg, "Background"));
        Eq("graphite-only colour restored", Rgb(origCfg, "WarningColour"), Rgb(cfg, "WarningColour"));
        Eq("apply classic", null, Themes.ApplyGame("classic"));
        Eq("classic = original game colours", original, File.ReadAllText(cfg));
        Eq("back to original", null, Themes.ApplyGame(null));
        Eq("original colours restored exactly", Colours(original), Colours(File.ReadAllText(cfg)));
        Eq("original file restored byte for byte", original, File.ReadAllText(cfg));
        Eq("stamp changes with theme", false, Themes.Stamp("graphite") == Themes.Stamp("aurora-forum"));
        // ---------- theme import / export ----------
        string exported = Path.Combine(dir, "Deep Blue.AuroraConfig.xml");
        Eq("export deep-blue", null, Themes.Export("deep-blue", exported));
        Eq("exported file has the theme background", "13,23,41", Rgb(exported, "Background"));
        Eq("exported file carries the skin", true, File.ReadAllText(exported).Contains("Aurora Translate Skin theme"));
        var imp = Themes.Import(exported);
        Eq("import exported: no error", null, imp.Error);
        Eq("import exported: name kept", "Deep Blue", imp.Name);
        Eq("import exported: free id", "deep-blue-2", imp.Id);
        Eq("import exported: skin exact", Section(Path.Combine(dir, "themes", "deep-blue.ini"), "Skin"), Section(Path.Combine(dir, "themes", "deep-blue-2.ini"), "Skin"));
        Themes.ApplyGame("deep-blue"); string a1 = Colours(File.ReadAllText(cfg));
        Themes.ApplyGame("deep-blue-2"); string a2 = Colours(File.ReadAllText(cfg));
        Eq("import exported: game colours same", a1, a2);
        Themes.ApplyGame(null);

        string green = Path.Combine(dir, "My Green.AuroraConfig.xml");
        File.WriteAllText(green, File.ReadAllText(origCfg)
            .Replace("<Background R=\"12\" G=\"12\" B=\"12\"/>", "<Background R=\"16\" G=\"32\" B=\"16\"/>")
            .Replace("<StandardTextColour R=\"220\" G=\"220\" B=\"220\"/>", "<StandardTextColour R=\"200\" G=\"180\" B=\"100\"/>")
            .Replace("<TextHighlightColour R=\"0\" G=\"230\" B=\"230\"/>", "<TextHighlightColour R=\"64\" G=\"255\" B=\"64\"/>"));
        imp = Themes.Import(green);
        Eq("import forum file: id from file name", "my-green", imp.Id);
        Eq("import forum file: dark, no warning", null, imp.Warning);
        var gi = Themes.Read(Path.Combine(dir, "themes", "my-green.ini"));
        Eq("import forum file: only changed game colours", 3, gi["Game"].Count);
        Eq("import forum file: background", "#102010", gi["Game"]["Background"]);
        System.Drawing.Color sText, sBg, sSel, sMuted;
        Themes.TryColor(gi["Skin"]["Text"], out sText); Themes.TryColor(gi["Skin"]["Background"], out sBg);
        Themes.TryColor(gi["Skin"]["RowSel"], out sSel); Themes.TryColor(gi["Skin"]["Muted"], out sMuted);
        Eq("derived skin: 14 colours", 14, gi["Skin"].Count);
        Eq("derived skin: text on selection >= 7", true, Themes.Contrast(sText, sSel) >= 7);
        Eq("derived skin: muted on background >= 4.5", true, Themes.Contrast(sMuted, sBg) >= 4.5);
        Eq("derived skin: button = background -> panel moved", true, gi["Skin"]["Panel"] != gi["Skin"]["Background"]);

        string light = Path.Combine(dir, "Light.xml");
        File.WriteAllText(light, File.ReadAllText(origCfg).Replace("<Background R=\"12\" G=\"12\" B=\"12\"/>", "<Background R=\"240\" G=\"240\" B=\"240\"/>"));
        Eq("light theme warns", true, Themes.Import(light).Warning != null);
        string junk = Path.Combine(dir, "junk.xml");
        File.WriteAllText(junk, "not xml");
        Eq("not xml: error", true, Themes.Import(junk).Error != null);
        File.WriteAllText(junk, "<AuroraConfig><MapDisplay/></AuroraConfig>");
        Eq("no colours: error", true, Themes.Import(junk).Error != null);
        string plainDir = Path.Combine(dir, "forum"); Directory.CreateDirectory(plainDir);
        string plain = Path.Combine(plainDir, "AuroraConfig.xml"); File.Copy(origCfg, plain, true);
        var pi = Themes.Import(plain);
        Eq("file named AuroraConfig.xml -> Imported", "imported", pi.Id);
        Eq("original colours -> empty [Game]", false, Themes.Read(Path.Combine(dir, "themes", "imported.ini")).ContainsKey("Game") && Themes.Read(Path.Combine(dir, "themes", "imported.ini"))["Game"].Count > 0);
        // ---------- event colours ----------
        var evc = EventColours.Parse(EventColours.File);
        Eq("event colours: types coloured", 224, evc.Count);
        Eq("event colours: Research Completed is science blue", "#2F6FD6", Themes.Hex(evc[60]));
        Eq("event colours: Ship Destroyed is war red", "#C8372D", Themes.Hex(evc[27]));
        Eq("event colours: empty category = no colour", false, evc.ContainsKey(45));
        Eq("ini: 'key = ; comment' is an empty value", "", Themes.Parse(new[] { "[S]", "a = ; note" })["S"]["a"]);
        string csv = Path.Combine(dir, "events.csv");
        Eq("event colours csv: written", null, EventColours.ExportCsv(csv));
        string[] csvLines = File.ReadAllLines(csv);
        Eq("event colours: text picks the better contrast (white on blue, black on green)", "White Black", EventColours.TextOn(evc[60]).Name + " " + EventColours.TextOn(evc[1]).Name);
        Eq("event colours csv: one line per type", 224, csvLines.Length);
        Eq("event colours csv: id,background,text (ARGB)", "1," + System.Drawing.ColorTranslator.FromHtml("#2E9E4F").ToArgb() + "," + System.Drawing.Color.Black.ToArgb(), csvLines[0]);
        // muted colours (tactical map, muted CSV): every category stays readable and dark enough for the map
        string weak = "";
        foreach (var c in new System.Collections.Generic.HashSet<System.Drawing.Color>(evc.Values))
        {
            var m = EventColours.Muted(c);
            if (Themes.Contrast(m[0], m[1]) < 4.5 || m[0].GetBrightness() > 0.35f) weak += Themes.Hex(c) + " ";
        }
        Eq("muted colours: text on background >= 4.5:1, dark background", "", weak);
        Eq("map opacity: default.ini says 30%", 30, EventColours.ParseOpacity(EventColours.File));
        string opDir = Path.Combine(dir, "opacity"); Directory.CreateDirectory(opDir);
        string op = Path.Combine(opDir, "e.ini");
        File.WriteAllText(op, "[Map]\nOpacity = 55% ; note\n"); Eq("map opacity: '55%' read", 55, EventColours.ParseOpacity(op));
        File.WriteAllText(op, "[Map]\nOpacity = 250\n"); Eq("map opacity: clamped to 100", 100, EventColours.ParseOpacity(op));
        File.WriteAllText(op, "[Map]\nOpacity = lots\n"); Eq("map opacity: not a number -> 30", 30, EventColours.ParseOpacity(op));
        Eq("map opacity: no [Map] -> 30", 30, EventColours.ParseOpacity(Path.Combine(opDir, "missing.ini")));
        Eq("map opacity: % -> alpha", "0 76 255", EventColours.OpacityToAlpha(0) + " " + EventColours.OpacityToAlpha(30) + " " + EventColours.OpacityToAlpha(100));
        // the type text stays readable at any opacity (light tint while it reads, else black/white)
        string weakMap = "";
        foreach (int pct in new[] { 0, 15, 30, 50, 75, 100 })
            foreach (var c in new System.Collections.Generic.HashSet<System.Drawing.Color>(evc.Values))
            {
                double a = EventColours.OpacityToAlpha(pct) / 255.0;   // cell over the dark map
                var under = System.Drawing.Color.FromArgb((int)Math.Round(22 + (c.R - 22) * a), (int)Math.Round(24 + (c.G - 24) * a), (int)Math.Round(30 + (c.B - 30) * a));
                if (Themes.Contrast(under, EventColours.MapText(c, EventColours.OpacityToAlpha(pct))) < 4.5) weakMap += pct + "%" + Themes.Hex(c) + " ";
            }
        Eq("map: type text on its cell >= 4.5:1 at every opacity", "", weakMap);
        Eq("muted: keeps the hue (blue stays bluest)", true, EventColours.Muted(evc[60])[0].B > EventColours.Muted(evc[60])[0].R);
        string mcsv = Path.Combine(dir, "events-muted.csv");
        Eq("muted csv: written", null, EventColours.ExportCsv(mcsv, true, EventColours.File));
        string[] mLines = File.ReadAllLines(mcsv);
        var m1 = EventColours.Muted(System.Drawing.ColorTranslator.FromHtml("#2E9E4F"));
        Eq("muted csv: one line per type", 224, mLines.Length);
        Eq("muted csv: muted background and text", "1," + m1[0].ToArgb() + "," + m1[1].ToArgb(), mLines[0]);
        ShipTemplateTests(dir);
        Console.WriteLine(_pass + " passed, " + _fail + " failed");
        return _fail == 0 ? 0 : 1;
    }
}
