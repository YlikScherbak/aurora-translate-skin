// Prints every user string literal (#US metadata heap) of a .NET assembly, one per line (\n escaped).
using System;
using System.IO;
using System.Text;

static class UsHeap
{
    static int Main(string[] args)
    {
        byte[] f = File.ReadAllBytes(args[0]);
        int pe = BitConverter.ToInt32(f, 0x3C);
        int sections = BitConverter.ToUInt16(f, pe + 6);
        int optSize = BitConverter.ToUInt16(f, pe + 20);
        int opt = pe + 24;
        bool pe32plus = BitConverter.ToUInt16(f, opt) == 0x20B;
        int dataDirs = opt + (pe32plus ? 112 : 96);
        int cliRva = BitConverter.ToInt32(f, dataDirs + 14 * 8);
        int secTable = opt + optSize;
        Func<int, int> off = rva =>
        {
            for (int i = 0; i < sections; i++)
            {
                int s = secTable + i * 40;
                int va = BitConverter.ToInt32(f, s + 12), size = BitConverter.ToInt32(f, s + 8), raw = BitConverter.ToInt32(f, s + 20);
                if (rva >= va && rva < va + Math.Max(size, BitConverter.ToInt32(f, s + 16))) return rva - va + raw;
            }
            throw new Exception("rva not mapped");
        };
        int cli = off(cliRva);
        int mdRva = BitConverter.ToInt32(f, cli + 8);
        int md = off(mdRva);
        int verLen = BitConverter.ToInt32(f, md + 12);
        int p = md + 16 + verLen + 2;
        int streams = BitConverter.ToUInt16(f, p); p += 2;
        var o = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false));
        for (int i = 0; i < streams; i++)
        {
            int so = BitConverter.ToInt32(f, p), ss = BitConverter.ToInt32(f, p + 4); p += 8;
            int n = p; while (f[n] != 0) n++;
            string name = Encoding.ASCII.GetString(f, p, n - p);
            p = (n + 4) & ~3;
            if (name != "#US") continue;
            int q = md + so + 1, end = md + so + ss;
            while (q < end)
            {
                int len; int b = f[q];
                if ((b & 0x80) == 0) { len = b; q += 1; }
                else if ((b & 0xC0) == 0x80) { len = ((b & 0x3F) << 8) | f[q + 1]; q += 2; }
                else { len = ((b & 0x1F) << 24) | (f[q + 1] << 16) | (f[q + 2] << 8) | f[q + 3]; q += 4; }
                if (len == 0) continue;
                string s = Encoding.Unicode.GetString(f, q, len - 1);
                q += len;
                o.WriteLine(s.Replace("\r", "\\r").Replace("\n", "\\n"));
            }
        }
        o.Flush();
        return 0;
    }
}
