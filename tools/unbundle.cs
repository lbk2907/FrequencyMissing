// Unpacks a UnityFS file (LZ4/LZ4HC blocks), such as the game's data.unity3d, into a folder of its data files, which
// tools\recovered.py and tools\values.py read. Needs the .NET SDK (10 or later):
//   dotnet run tools\unbundle.cs -- game\assets\bin\Data\data.unity3d build\data
using System.Buffers.Binary; using System.Text;
var d = File.ReadAllBytes(args[0]); int p = 0;
string Z(byte[] b, ref int q) { int e = Array.IndexOf(b, (byte)0, q); var s = Encoding.UTF8.GetString(b, q, e - q); q = e + 1; return s; }
uint U4(byte[] b, ref int q) { var v = BinaryPrimitives.ReadUInt32BigEndian(b.AsSpan(q)); q += 4; return v; }
long I8(byte[] b, ref int q) { var v = BinaryPrimitives.ReadInt64BigEndian(b.AsSpan(q)); q += 8; return v; }
byte[] Lz4(ReadOnlySpan<byte> s, int n) {
    var o = new byte[n]; int i = 0, w = 0;
    while (i < s.Length) {
        int t = s[i++], l = t >> 4; if (l == 15) { int x; do { x = s[i++]; l += x; } while (x == 255); }
        s.Slice(i, l).CopyTo(o.AsSpan(w)); i += l; w += l; if (i >= s.Length) break;
        int off = s[i] | s[i + 1] << 8; i += 2; int m = t & 15; if (m == 15) { int x; do { x = s[i++]; m += x; } while (x == 255); }
        m += 4; for (int k = 0; k < m; k++, w++) o[w] = o[w - off];
    }
    if (w != n) throw new Exception($"block gave {w} bytes, {n} expected"); return o;
}
var sig = Z(d, ref p); var ver = U4(d, ref p); Z(d, ref p); var rev = Z(d, ref p); I8(d, ref p); int ci = (int)U4(d, ref p), ui = (int)U4(d, ref p); uint fl = U4(d, ref p);
if (ver >= 7) p = (p + 15) & ~15;
var info = (fl & 63) switch { 0 => d[p..(p + ci)], 2 or 3 => Lz4(d.AsSpan(p, ci), ui), _ => throw new Exception("compression " + (fl & 63)) }; p += ci;
if ((fl & 0x200) != 0) p = (p + 15) & ~15;
int q = 16; int nb = (int)U4(info, ref q); var bl = new List<(int u, int c, int f)>();
for (int i = 0; i < nb; i++) { int u = (int)U4(info, ref q), c = (int)U4(info, ref q); int f = info[q] << 8 | info[q + 1]; q += 2; bl.Add((u, c, f)); }
var ms = new MemoryStream(); foreach (var (u, c, f) in bl) { ms.Write((f & 63) == 0 ? d.AsSpan(p, c) : Lz4(d.AsSpan(p, c), u)); p += c; }
var all = ms.ToArray(); int nn = (int)U4(info, ref q); Directory.CreateDirectory(args[1]);
for (int i = 0; i < nn; i++) { long o = I8(info, ref q), z = I8(info, ref q); U4(info, ref q); var n = Z(info, ref q); File.WriteAllBytes(Path.Combine(args[1], Path.GetFileName(n)), all.AsSpan((int)o, (int)z).ToArray()); Console.WriteLine($"{z,10} {n}"); }
Console.WriteLine($"{sig} {ver} {rev} blocks {nb} files {nn}");
