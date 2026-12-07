using System;
using System.IO;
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

    static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        string dir = Path.GetDirectoryName(typeof(LocTest).Assembly.Location);
        string po = Path.Combine(dir, "sample.po");

        // Parser
        var entries = PoFile.Parse(po);
        Eq("entry count (header + 10 entries; obsolete ignored)", 11, entries.Count);
        Eq("header msgid empty", "", entries[0].Id);
        Eq("reference parsed", "Economics / tabSummary", entries[1].References[0]);
        Eq("extracted comment parsed", "max-width: 96px (~14 chars)", entries[1].ExtractedComments[0]);
        Eq("fuzzy flag", true, entries[4].Fuzzy);

        // Lookup
        int n = Localization.Load(po);
        Eq("loaded (header, fuzzy, empty skipped)", 8, n);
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
            "msgctxt \"fragment\"\nmsgid \"Executive Officer\"\nmsgstr \"старший помощник\"\n", new System.Text.UTF8Encoding(false));
        Eq("events loaded", 6, Localization.LoadEvents(ev));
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

        // ---------- achievements: pass_if and context queries ----------
        Eq("pass >=", true, Achievements.Passes(10L, ">= 10"));
        Eq("pass >= fails", false, Achievements.Passes(9, ">= 10"));
        Eq("pass <", true, Achievements.Passes(4999.5, "< 5000"));
        Eq("pass =", true, Achievements.Passes(1, "= 1"));
        Eq("pass > 0 with string number", true, Achievements.Passes("3", "> 0"));
        Eq("null never passes", false, Achievements.Passes(null, ">= 0"));
        Eq("bad condition never passes", false, Achievements.Passes(5, "about 5"));
        Eq("context sql comment stripped", "SELECT 1 FROM T LIMIT 1", Achievements.StripComment("SELECT 1 FROM T LIMIT 1 -- Assumption: x"));

        Console.WriteLine(_pass + " passed, " + _fail + " failed");
        return _fail == 0 ? 0 : 1;
    }
}
