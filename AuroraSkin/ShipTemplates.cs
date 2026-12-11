// Ship class templates: export to a file, import from a file, the starter set (templates\ships).
//
// The game keeps class templates in AuroraDB.db, not tied to a game (Class Design window: Create
// Template; tab Class Templates: Create Class). It has no import or export: players asked the
// author for it. Three tables:
//   FCT_ShipClassTemplate       one row per class template (ShipClassTemplateID, name, HullID, armour, flags…)
//   FCT_ClassComponentTemplate  class template -> component: ShipComponentTemplateID (a designed component)
//                               or StandardComponentID (a ready-made component of the game, FCT_ShipDesignComponents)
//   FCT_ShipComponentTemplate   designed components (engine, jump drive, sensors…: type, size, techs BGTech1..7)
//
// A file (*.shiptemplates, UTF-8 text) holds the rows of the three tables with their columns:
//   [Pack]                     Name / Id / Version / Game (lines "key<TAB>value")
//   [FCT_ShipClassTemplate]    first line "columns<TAB>…", then one row per line, tab-separated
//   …
// Values: \t \n \r \\ escaped, \N = NULL, numbers in invariant culture. Lines starting with # are comments.
//
// Import gives every row a new ID (the largest in the table + 1) and keeps the links; a designed
// component equal to one already there is reused. Before writing it checks that the tables have the
// same columns as the file and that every hull, ready-made component and tech the file refers to
// exists in this database (another version of the game could differ). Everything in one transaction.
// The game must be closed: it keeps its own copy of the data and writes it back when saving.
//
// C# 5 only (built by the .NET Framework csc, see build.ps1).

using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace AuroraSkin
{
    sealed class TemplatePack
    {
        public string Name = "", Id = "", Version = "", Game = "";
        public readonly Dictionary<string, TemplateTable> Tables = new Dictionary<string, TemplateTable>(StringComparer.OrdinalIgnoreCase);

        public TemplateTable Table(string name)
        {
            TemplateTable t;
            if (!Tables.TryGetValue(name, out t)) Tables[name] = t = new TemplateTable();
            return t;
        }

        /// <summary>Class template names in the file.</summary>
        public List<string> ClassNames()
        {
            TemplateTable t;
            if (!Tables.TryGetValue(ShipTemplates.ClassTable, out t)) return new List<string>();
            int i = t.Col("ShipClassTemplateName");
            return t.Rows.Select(r => i >= 0 ? (string)r[i] : "").ToList();
        }
    }

    sealed class TemplateTable
    {
        public readonly List<string> Columns = new List<string>();
        public readonly List<object[]> Rows = new List<object[]>();
        public int Col(string name) { return Columns.FindIndex(c => string.Equals(c, name, StringComparison.OrdinalIgnoreCase)); }
    }

    static class ShipTemplates
    {
        public const string ClassTable = "FCT_ShipClassTemplate", LinkTable = "FCT_ClassComponentTemplate", CompTable = "FCT_ShipComponentTemplate";
        public const string Extension = ".shiptemplates";
        static readonly string[] AllTables = { ClassTable, LinkTable, CompTable };

        public static string Dir { get { return Path.Combine(Localization.BaseDir, "templates", "ships"); } }
        public static string StarterFile { get { return Path.Combine(Dir, "starter" + Extension); } }
        static string DbFile { get { return Path.Combine(Localization.BaseDir, "AuroraDB.db"); } }

        // ---------- file ----------

        public static void Write(TemplatePack pack, string file)
        {
            var sb = new StringBuilder();
            sb.Append("# Aurora ship class templates (Aurora Translate Skin). Import: launcher settings > Ship templates > Import.\n");
            sb.Append("# Rows are tab-separated in the order of \"columns\"; \\t \\n \\\\ escaped, \\N = empty (NULL).\n");
            sb.Append("[Pack]\n");
            sb.Append("Name\t").Append(Esc(pack.Name)).Append('\n');
            sb.Append("Id\t").Append(Esc(pack.Id)).Append('\n');
            sb.Append("Version\t").Append(Esc(pack.Version)).Append('\n');
            sb.Append("Game\t").Append(Esc(pack.Game)).Append('\n');
            foreach (string name in AllTables)
            {
                TemplateTable t;
                if (!pack.Tables.TryGetValue(name, out t)) continue;
                sb.Append('[').Append(name).Append("]\n");
                sb.Append("columns\t").Append(string.Join("\t", t.Columns)).Append('\n');
                foreach (object[] row in t.Rows) sb.Append(string.Join("\t", row.Select(Text))).Append('\n');
            }
            File.WriteAllText(file, sb.ToString(), new UTF8Encoding(false));
        }

        public static TemplatePack Read(string file)
        {
            var pack = new TemplatePack();
            string section = null;
            TemplateTable table = null;
            int n = 0;
            foreach (string raw in File.ReadAllLines(file, Encoding.UTF8))
            {
                n++;
                string line = raw.TrimEnd('\r');
                if (line.Length == 0 || line[0] == '#') continue;
                if (line[0] == '[' && line.EndsWith("]"))
                {
                    section = line.Substring(1, line.Length - 2).Trim();
                    table = string.Equals(section, "Pack", StringComparison.OrdinalIgnoreCase) ? null : pack.Table(section);
                    continue;
                }
                string[] cells = line.Split('\t');
                if (section == null) throw new FormatException("line " + n + ": data before a [section]");
                if (table == null)
                {
                    string v = cells.Length > 1 ? Unesc(cells[1]) : "";
                    switch (cells[0].Trim().ToLowerInvariant())
                    {
                        case "name": pack.Name = v; break;
                        case "id": pack.Id = v; break;
                        case "version": pack.Version = v; break;
                        case "game": pack.Game = v; break;
                    }
                    continue;
                }
                if (cells[0] == "columns" && table.Columns.Count == 0) { table.Columns.AddRange(cells.Skip(1)); continue; }
                if (table.Columns.Count == 0) throw new FormatException("line " + n + ": [" + section + "] has no \"columns\" line");
                if (cells.Length != table.Columns.Count) throw new FormatException("line " + n + ": " + cells.Length + " values for " + table.Columns.Count + " columns");
                table.Rows.Add(cells.Select(c => (object)Unesc(c)).ToArray());
            }
            if (!pack.Tables.ContainsKey(ClassTable)) throw new FormatException("no [" + ClassTable + "] in the file");
            return pack;
        }

        static string Text(object v)
        {
            if (v == null || v is DBNull) return "\\N";
            if (v is double) return ((double)v).ToString("R", CultureInfo.InvariantCulture);
            if (v is float) return ((float)v).ToString("R", CultureInfo.InvariantCulture);
            if (v is decimal) return ((decimal)v).ToString(CultureInfo.InvariantCulture);
            if (v is bool) return (bool)v ? "1" : "0";
            var f = v as IFormattable;
            return Esc(f != null ? f.ToString(null, CultureInfo.InvariantCulture) : v.ToString());
        }

        static string Esc(string s) { return (s ?? "").Replace("\\", "\\\\").Replace("\t", "\\t").Replace("\n", "\\n").Replace("\r", "\\r"); }

        static string Unesc(string s)
        {
            if (s == "\\N") return null;
            if (s.IndexOf('\\') < 0) return s;
            var sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != '\\' || i + 1 == s.Length) { sb.Append(s[i]); continue; }
                char c = s[++i];
                sb.Append(c == 't' ? '\t' : c == 'n' ? '\n' : c == 'r' ? '\r' : c);
            }
            return sb.ToString();
        }

        // ---------- database ----------

        static SQLiteConnection Open(string db, bool write)
        {
            if (!File.Exists(db)) throw new FileNotFoundException("No game database: " + db);
            var cn = new SQLiteConnection("Data Source=" + db + ";FailIfMissing=True;" + (write ? "" : "Read Only=True;"));
            cn.Open();
            return cn;
        }

        // column -> declared type, in table order
        static List<KeyValuePair<string, string>> Columns(SQLiteConnection cn, string table)
        {
            var list = new List<KeyValuePair<string, string>>();
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info(\"" + table + "\")";
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read()) list.Add(new KeyValuePair<string, string>(rd.GetString(1), rd.IsDBNull(2) ? "" : rd.GetString(2)));
            }
            return list;
        }

        static List<object[]> Select(SQLiteConnection cn, string sql, List<string> columns)
        {
            var rows = new List<object[]>();
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = sql;
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read())
                    {
                        var row = new object[columns.Count];
                        for (int i = 0; i < columns.Count; i++) row[i] = rd.IsDBNull(rd.GetOrdinal(columns[i])) ? null : rd.GetValue(rd.GetOrdinal(columns[i]));
                        rows.Add(row);
                    }
            }
            return rows;
        }

        static long Long(object v)
        {
            if (v == null || v is DBNull) return 0;
            if (v is string) { long l; double d; if (long.TryParse((string)v, NumberStyles.Integer, CultureInfo.InvariantCulture, out l)) return l; if (double.TryParse((string)v, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) return (long)d; return 0; }
            return Convert.ToInt64(v, CultureInfo.InvariantCulture);
        }

        public sealed class ClassInfo { public long Id; public string Name; public string Hull; public override string ToString() { return Name; } }

        /// <summary>The class templates in the database, by name.</summary>
        public static List<ClassInfo> List(string db = null)
        {
            using (var cn = Open(db ?? DbFile, false))
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT t.ShipClassTemplateID, t.ShipClassTemplateName, h.Description FROM " + ClassTable +
                                  " t LEFT JOIN FCT_HullDescription h ON h.HullDescriptionID = t.HullID ORDER BY t.ShipClassTemplateName";
                var list = new List<ClassInfo>();
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read())
                        list.Add(new ClassInfo { Id = Long(rd.GetValue(0)), Name = rd.IsDBNull(1) ? "" : rd.GetString(1), Hull = rd.IsDBNull(2) ? "" : rd.GetString(2) });
                return list;
            }
        }

        /// <summary>The chosen class templates with every designed component they use.</summary>
        public static TemplatePack Export(IEnumerable<long> classIds, string name, string db = null)
        {
            var ids = new HashSet<long>(classIds);
            var pack = new TemplatePack { Name = name ?? "", Id = "", Version = "1", Game = "Aurora C# 3.3.1" };
            using (var cn = Open(db ?? DbFile, false))
            {
                var cls = pack.Table(ClassTable);
                cls.Columns.AddRange(Columns(cn, ClassTable).Select(c => c.Key));
                int cid = cls.Col("ShipClassTemplateID");
                cls.Rows.AddRange(Select(cn, "SELECT * FROM " + ClassTable, cls.Columns).Where(r => ids.Contains(Long(r[cid]))));

                var link = pack.Table(LinkTable);
                link.Columns.AddRange(Columns(cn, LinkTable).Select(c => c.Key));
                int lcls = link.Col("ShipClassTemplateID"), lcomp = link.Col("ShipComponentTemplateID");
                link.Rows.AddRange(Select(cn, "SELECT * FROM " + LinkTable, link.Columns).Where(r => ids.Contains(Long(r[lcls]))));

                var comp = pack.Table(CompTable);
                comp.Columns.AddRange(Columns(cn, CompTable).Select(c => c.Key));
                int pid = comp.Col("ShipComponentTemplateID"), turret = comp.Col("TurretWeaponTemplateID");
                var all = Select(cn, "SELECT * FROM " + CompTable, comp.Columns).ToDictionary(r => Long(r[pid]));
                // the components the classes use, and the weapons inside their turrets
                var need = new Queue<long>(link.Rows.Select(r => Long(r[lcomp])).Where(v => v != 0));
                var taken = new HashSet<long>();
                while (need.Count > 0)
                {
                    long id = need.Dequeue();
                    object[] row;
                    if (!taken.Add(id) || !all.TryGetValue(id, out row)) continue;
                    comp.Rows.Add(row);
                    if (turret >= 0 && Long(row[turret]) != 0) need.Enqueue(Long(row[turret]));
                }
                comp.Rows.Sort((a, b) => Long(a[pid]).CompareTo(Long(b[pid])));
            }
            return pack;
        }

        public sealed class Result
        {
            public int Added, Replaced, Skipped, ComponentsAdded, ComponentsReused;
            public readonly List<string> SkippedNames = new List<string>();
        }

        /// <summary>
        /// Problems that keep the file from this database (other columns, missing hulls, ready-made
        /// components or techs), or an empty list.
        /// </summary>
        public static List<string> Check(TemplatePack pack, string db = null)
        {
            using (var cn = Open(db ?? DbFile, false)) return Check(pack, cn);
        }

        static List<string> Check(TemplatePack pack, SQLiteConnection cn)
        {
            var problems = new List<string>();
            foreach (string name in AllTables)
            {
                TemplateTable t;
                if (!pack.Tables.TryGetValue(name, out t)) { if (name != ClassTable) continue; problems.Add("no " + name); continue; }
                var have = new HashSet<string>(Columns(cn, name).Select(c => c.Key), StringComparer.OrdinalIgnoreCase);
                if (have.Count == 0) { problems.Add("the database has no table " + name); continue; }
                var missing = t.Columns.Where(c => !have.Contains(c)).ToList();
                var extra = have.Where(c => !t.Columns.Contains(c, StringComparer.OrdinalIgnoreCase)).ToList();
                if (missing.Count > 0 || extra.Count > 0)
                    problems.Add(name + ": the columns differ (another version of the game?)" +
                                 (missing.Count > 0 ? " not in the database: " + string.Join(", ", missing) + "." : "") +
                                 (extra.Count > 0 ? " not in the file: " + string.Join(", ", extra) + "." : ""));
            }
            if (problems.Count > 0) return problems;

            Refs(cn, pack, ClassTable, new[] { "HullID" }, "FCT_HullDescription", "HullDescriptionID", "hull type", problems);
            Refs(cn, pack, LinkTable, new[] { "StandardComponentID" }, "FCT_ShipDesignComponents", "SDComponentID", "ready-made component", problems);
            Refs(cn, pack, CompTable, Enumerable.Range(1, 7).Select(i => "BGTech" + i).ToArray(), "FCT_TechSystem", "TechSystemID", "tech", problems);
            return problems;
        }

        static void Refs(SQLiteConnection cn, TemplatePack pack, string table, string[] columns, string target, string key, string what, List<string> problems)
        {
            TemplateTable t;
            if (!pack.Tables.TryGetValue(table, out t)) return;
            var ids = new HashSet<long>();
            foreach (string c in columns)
            {
                int i = t.Col(c);
                if (i >= 0) foreach (object[] r in t.Rows) { long v = Long(r[i]); if (v != 0) ids.Add(v); }
            }
            if (ids.Count == 0) return;
            var have = new HashSet<long>();
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT " + key + " FROM " + target + " WHERE " + key + " IN (" + string.Join(",", ids) + ")";
                using (var rd = cmd.ExecuteReader()) while (rd.Read()) have.Add(Long(rd.GetValue(0)));
            }
            var missing = ids.Where(v => !have.Contains(v)).OrderBy(v => v).ToList();
            if (missing.Count > 0) problems.Add("this game has no " + what + " " + string.Join(", ", missing) + " (another version of the game?)");
        }

        /// <summary>
        /// Adds the file's templates to the database. Templates whose name is already there are
        /// replaced when <paramref name="replace"/> is set (the starter set updating itself), else
        /// left alone and skipped. Throws with the problems if the file does not fit (Check).
        /// </summary>
        public static Result Import(TemplatePack pack, bool replace, string db = null)
        {
            var result = new Result();
            using (var cn = Open(db ?? DbFile, true))
            {
                var problems = Check(pack, cn);
                if (problems.Count > 0) throw new InvalidOperationException(string.Join("\n", problems));
                using (var tx = cn.BeginTransaction())
                {
                    TemplateTable cls = pack.Tables[ClassTable], link, comp;
                    pack.Tables.TryGetValue(LinkTable, out link);
                    pack.Tables.TryGetValue(CompTable, out comp);
                    var types = AllTables.ToDictionary(n => n, n => Columns(cn, n).ToDictionary(c => c.Key, c => c.Value, StringComparer.OrdinalIgnoreCase));

                    int cid = cls.Col("ShipClassTemplateID"), cname = cls.Col("ShipClassTemplateName");
                    var names = List(cn).ToLookup(c => c.Name, StringComparer.OrdinalIgnoreCase);
                    // the classes that go in (same name: replaced, or skipped)
                    var classes = new List<object[]>();
                    foreach (object[] row in cls.Rows)
                    {
                        string name = Convert.ToString(row[cname], CultureInfo.InvariantCulture) ?? "";
                        if (names.Contains(name) && !replace) { result.Skipped++; result.SkippedNames.Add(name); continue; }
                        classes.Add(row);
                    }
                    var classIds = new HashSet<long>(classes.Select(r => Long(r[cid])));

                    // designed components those classes use: reuse an equal one, else a new ID
                    var compMap = new Dictionary<long, long>();
                    if (comp != null && comp.Rows.Count > 0 && link != null)
                    {
                        int pid = comp.Col("ShipComponentTemplateID"), turret = comp.Col("TurretWeaponTemplateID");
                        int lc = link.Col("ShipClassTemplateID"), lp = link.Col("ShipComponentTemplateID");
                        var byId = comp.Rows.GroupBy(r => Long(r[pid])).ToDictionary(g => g.Key, g => g.First());
                        var used = new HashSet<long>();
                        var queue = new Queue<long>(link.Rows.Where(l => classIds.Contains(Long(l[lc]))).Select(l => Long(l[lp])).Where(v => v != 0));
                        while (queue.Count > 0)
                        {
                            long id = queue.Dequeue();
                            object[] r;
                            if (!used.Add(id) || !byId.TryGetValue(id, out r)) continue;
                            if (turret >= 0 && Long(r[turret]) != 0) queue.Enqueue(Long(r[turret]));
                        }
                        var existing = Select(cn, "SELECT * FROM " + CompTable, comp.Columns);
                        long next = NextId(cn, CompTable, "ShipComponentTemplateID");
                        // turret weapons first, so a turret can point to its weapon's new ID
                        foreach (object[] row in comp.Rows.Where(r => used.Contains(Long(r[pid]))).OrderBy(r => turret >= 0 && Long(r[turret]) != 0 ? 1 : 0))
                        {
                            object[] mine = (object[])row.Clone();
                            if (turret >= 0 && Long(mine[turret]) != 0) { long t; mine[turret] = compMap.TryGetValue(Long(mine[turret]), out t) ? t : 0L; }
                            object[] same = existing.FirstOrDefault(e => SameExceptId(e, mine, pid, types[CompTable], comp.Columns));
                            if (same != null) { compMap[Long(row[pid])] = Long(same[pid]); result.ComponentsReused++; continue; }
                            mine[pid] = next;
                            compMap[Long(row[pid])] = next++;
                            Insert(cn, CompTable, comp.Columns, mine, types[CompTable]);
                            existing.Add(mine);
                            result.ComponentsAdded++;
                        }
                    }

                    long nextClass = NextId(cn, ClassTable, "ShipClassTemplateID");
                    foreach (object[] row in classes)
                    {
                        string name = Convert.ToString(row[cname], CultureInfo.InvariantCulture) ?? "";
                        if (names.Contains(name))
                        {
                            foreach (ClassInfo old in names[name]) DeleteClass(cn, old.Id);
                            result.Replaced++;
                        }
                        else result.Added++;
                        object[] mine = (object[])row.Clone();
                        long newId = nextClass++;
                        mine[cid] = newId;
                        Insert(cn, ClassTable, cls.Columns, mine, types[ClassTable]);
                        if (link == null) continue;
                        int lcls = link.Col("ShipClassTemplateID"), lcomp = link.Col("ShipComponentTemplateID");
                        foreach (object[] l in link.Rows.Where(l => Long(l[lcls]) == Long(row[cid])))
                        {
                            object[] ml = (object[])l.Clone();
                            ml[lcls] = newId;
                            long c = Long(ml[lcomp]), mapped;
                            if (c != 0) ml[lcomp] = compMap.TryGetValue(c, out mapped) ? mapped : 0L;
                            Insert(cn, LinkTable, link.Columns, ml, types[LinkTable]);
                        }
                    }
                    if (replace) DeleteUnusedComponents(cn, pack);
                    tx.Commit();
                }
            }
            return result;
        }

        /// <summary>Removes the database's class templates named as in the file (and their designed components no other template uses). Returns how many.</summary>
        public static int Remove(TemplatePack pack, string db = null)
        {
            int n = 0;
            using (var cn = Open(db ?? DbFile, true))
            using (var tx = cn.BeginTransaction())
            {
                var names = new HashSet<string>(pack.ClassNames(), StringComparer.OrdinalIgnoreCase);
                foreach (ClassInfo c in List(cn).Where(c => names.Contains(c.Name))) { DeleteClass(cn, c.Id); n++; }
                DeleteUnusedComponents(cn, pack);
                tx.Commit();
            }
            return n;
        }

        /// <summary>How many of the file's class templates the database has (by name).</summary>
        public static int Installed(TemplatePack pack, string db = null)
        {
            var names = new HashSet<string>(pack.ClassNames(), StringComparer.OrdinalIgnoreCase);
            return List(db).Count(c => names.Contains(c.Name));
        }

        static List<ClassInfo> List(SQLiteConnection cn)
        {
            var list = new List<ClassInfo>();
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT ShipClassTemplateID, ShipClassTemplateName FROM " + ClassTable;
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read()) list.Add(new ClassInfo { Id = Long(rd.GetValue(0)), Name = rd.IsDBNull(1) ? "" : rd.GetString(1) });
            }
            return list;
        }

        static void DeleteClass(SQLiteConnection cn, long id)
        {
            foreach (string t in new[] { LinkTable, ClassTable })
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM " + t + " WHERE ShipClassTemplateID = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
        }

        // designed components named as in the file that no class template and no turret uses any more
        static void DeleteUnusedComponents(SQLiteConnection cn, TemplatePack pack)
        {
            TemplateTable comp;
            if (!pack.Tables.TryGetValue(CompTable, out comp) || comp.Col("ComponentName") < 0) return;
            var names = new HashSet<string>(comp.Rows.Select(r => Convert.ToString(r[comp.Col("ComponentName")], CultureInfo.InvariantCulture) ?? ""), StringComparer.Ordinal);
            var unused = new List<long>();
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT ShipComponentTemplateID, ComponentName FROM " + CompTable + " c WHERE NOT EXISTS (SELECT 1 FROM " + LinkTable +
                                  " l WHERE l.ShipComponentTemplateID = c.ShipComponentTemplateID) AND NOT EXISTS (SELECT 1 FROM " + CompTable +
                                  " t WHERE t.TurretWeaponTemplateID = c.ShipComponentTemplateID)";
                using (var rd = cmd.ExecuteReader())
                    while (rd.Read()) if (names.Contains(rd.IsDBNull(1) ? "" : rd.GetString(1))) unused.Add(Long(rd.GetValue(0)));
            }
            foreach (long id in unused)
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM " + CompTable + " WHERE ShipComponentTemplateID = @id";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
        }

        static long NextId(SQLiteConnection cn, string table, string column)
        {
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "SELECT COALESCE(MAX(" + column + "), 0) FROM " + table;
                return Long(cmd.ExecuteScalar()) + 1;
            }
        }

        static void Insert(SQLiteConnection cn, string table, List<string> columns, object[] row, Dictionary<string, string> types)
        {
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO " + table + " (" + string.Join(", ", columns.Select(c => "\"" + c + "\"")) + ") VALUES (" +
                                  string.Join(", ", columns.Select((c, i) => "@p" + i)) + ")";
                for (int i = 0; i < columns.Count; i++) cmd.Parameters.AddWithValue("@p" + i, Typed(row[i], types[columns[i]]));
                cmd.ExecuteNonQuery();
            }
        }

        // a value read from a file (string) or from the database, as the column's declared type
        static object Typed(object v, string type)
        {
            if (v == null || v is DBNull) return DBNull.Value;
            string t = (type ?? "").ToUpperInvariant();
            string s = v as string;
            if (s == null) return v;
            if (t.Contains("INT") || t.Contains("BOOL")) return Long(s);
            if (t.Contains("DOUB") || t.Contains("REAL") || t.Contains("FLOA") || t.Contains("NUM") || t.Contains("DEC"))
            {
                double d;
                return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out d) ? (object)d : s;
            }
            return s;
        }

        static bool SameExceptId(object[] a, object[] b, int idCol, Dictionary<string, string> types, List<string> columns)
        {
            for (int i = 0; i < columns.Count; i++)
            {
                if (i == idCol) continue;
                object x = Typed(a[i], types[columns[i]]), y = Typed(b[i], types[columns[i]]);
                if (x is DBNull || y is DBNull) { if (!(x is DBNull && y is DBNull)) return false; continue; }
                if (x is string || y is string) { if (!string.Equals(Convert.ToString(x, CultureInfo.InvariantCulture), Convert.ToString(y, CultureInfo.InvariantCulture), StringComparison.Ordinal)) return false; continue; }
                if (Math.Abs(Convert.ToDouble(x, CultureInfo.InvariantCulture) - Convert.ToDouble(y, CultureInfo.InvariantCulture)) > 1e-9) return false;
            }
            return true;
        }

        /// <summary>Copies the database to _backup\AuroraDB.templates-&lt;time&gt;.db before a change; returns the copy.</summary>
        public static string Backup(string db = null)
        {
            db = db ?? DbFile;
            string dir = Path.Combine(Path.GetDirectoryName(db), "_backup");
            Directory.CreateDirectory(dir);
            string copy = Path.Combine(dir, "AuroraDB.templates-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + ".db");
            File.Copy(db, copy, true);
            // keep the last five
            foreach (string old in Directory.GetFiles(dir, "AuroraDB.templates-*.db").OrderByDescending(f => f, StringComparer.Ordinal).Skip(5))
                try { File.Delete(old); } catch (IOException) { }
            return copy;
        }
    }
}
