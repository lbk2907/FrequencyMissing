"""Reads every script object from the raw bytes of the original data files, with the fields of the C# classes, and
compares the values with the recovered Unity project: py -3 -X utf8 tools\\values.py <data folder> <recovered project>
Needs build\\compare\\mine.txt (made by compare.py). Each object must be used up to its last byte."""
import collections, glob, json, os, re, struct, sys
R = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); data, proj = sys.argv[1:3]
base, flds, enums = {}, collections.defaultdict(list), set()
for l in open(R + '/build/compare/mine.txt', encoding='utf8'):
    l = l.replace('`1', '').rstrip()
    if l.startswith('T '):
        m = re.match(r'T (\S+) : (\S+)', l)
        if m: base[m[1]] = m[2]; m[2] in ('Enum', 'System.Enum') and enums.add(m[1])
    elif l.startswith('F ') and l.endswith(' 6'):
        n, t = l[2:-2].split(' : ', 1); c, f = n.rsplit('.', 1); flds[c].append((f, t.strip()))
if not enums: enums = {c for c, f in flds.items() if f[0][0] == 'value__'}
UO = {'MonoBehaviour', 'ScriptableObject'}
def isobj(t):
    while t in base:
        if base[t] in UO: return True
        t = base[t]
    return False
def layout(c): return (layout(base[c]) if base.get(c) in base else []) + flds[c]
class Rd:
    def __init__(s, d, q, e): s.d, s.q, s.e = d, q, e
    def g(s, f, n):
        v = struct.unpack_from('<' + f, s.d, s.q)[0]; s.q += n
        if s.q > s.e: raise ValueError('past the end')
        return v
    def al(s): s.q = (s.q + 3) & ~3
    def st(s):
        n = s.g('i', 4)
        if not 0 <= n <= s.e - s.q: raise ValueError('text length %d' % n)
        v = s.d[s.q:s.q + n].decode(); s.q += n; s.al(); return v
    def pp(s): return ('ref', s.g('i', 4), s.g('q', 8))
def val(r, t):
    if t.endswith('[]') or t.startswith('List<'):
        n = r.g('i', 4)
        if not 0 <= n < 100000: raise ValueError('array length %d' % n)
        e = t[:-2] if t.endswith('[]') else t[5:-1]; v = [val(r, e) for _ in range(n)]; r.al(); return v
    if t == 'string': return r.st()
    if t == 'int' or t in enums: return r.g('i', 4)
    if t == 'LayerMask': return r.g('I', 4)
    if t == 'float': return r.g('f', 4)
    if t == 'bool': v = r.g('B', 1); r.al(); return v
    if t in ('Vector2', 'Vector3', 'Color', 'Vector4'): return tuple(r.g('f', 4) for _ in range({'2': 2, '3': 3}.get(t[-1], 4)))
    if t == 'AnimationCurve':
        n = r.g('i', 4); k = [(r.g('f', 4), r.g('f', 4), r.g('f', 4), r.g('f', 4), r.g('i', 4), r.g('f', 4), r.g('f', 4)) for _ in range(n)]
        return ('curve', k, r.g('i', 4), r.g('i', 4), r.g('i', 4))
    if t in base and not isobj(t): return {f: val(r, u) for f, u in layout(t)}
    return r.pp()
def objects(p):
    d = open(p, 'rb').read(); do = struct.unpack_from('>Q', d, 32)[0]; q = d.index(b'\0', 48) + 1; q += 5
    T = []; n = struct.unpack_from('<i', d, q)[0]; q += 4
    for _ in range(n):
        c = struct.unpack_from('<i', d, q)[0]; q += 7 + 16 + (16 if c == 114 else 0); T.append(c)
    n = struct.unpack_from('<i', d, q)[0]; q += 4; O = []
    for _ in range(n):
        q = (q + 3) & ~3; pid, st, sz, ti = struct.unpack_from('<qqIi', d, q); q += 24; O.append((pid, do + st, sz, T[ti]))
    n = struct.unpack_from('<i', d, q)[0]; q += 4
    for _ in range(n): q = (q + 4 + 3) & ~3; q += 8
    X = []; n = struct.unpack_from('<i', d, q)[0]; q += 4
    for _ in range(n):
        q = d.index(b'\0', q) + 1 + 20; e = d.index(b'\0', q); X.append(d[q:e].decode()); q = e + 1
    return d, O, X
S = {}; files = {f: objects(os.path.join(data, f)) for f in os.listdir(data) if not f.endswith('.resS') and open(os.path.join(data, f), 'rb').read(8) != b''}
for f, (d, O, X) in files.items():
    for pid, a, sz, c in O:
        if c == 115: S[f, pid] = Rd(d, a, a + sz).st()
NAMED = {21, 28, 48, 49, 74, 83, 91, 128, 213}
OB = {(f, pid): (d, a, sz, c) for f, (d, O, X) in files.items() for pid, a, sz, c in O}
def goname(f, pid):
    d, a, sz, c = OB[f, pid]; q = Rd(d, a, a + sz); [q.pp() for _ in range(q.g('i', 4))]; q.g('i', 4); return q.st()
memo = {}
def who(f, p):
    if p[2] == 0: return None
    f = f if p[1] == 0 else os.path.basename(files[f][2][p[1] - 1]); k = f, p[2]
    if k not in OB: return 'built in'
    if k not in memo:
        d, a, sz, c = OB[k]; q = Rd(d, a, a + sz)
        if c == 1: memo[k] = (1, goname(*k))
        elif c in NAMED: memo[k] = (c, q.st())
        else:
            g = q.pp(); n = ''
            if c == 114: q.g('B', 1); q.al(); x = q.pp(); nm = q.st(); n = S.get((f if x[1] == 0 else os.path.basename(files[f][2][x[1] - 1]), x[2]), '?')
            if c == 114 and n not in base: n = '?'
            memo[k] = (c, n, goname(f, g[2])) if g[2] else (c, n, nm, q.g('i', 4) if 'id' in dict(layout(n)) else None)
    return memo[k]
orig = collections.defaultdict(collections.Counter); bad = []; seen = collections.Counter(); skipped = collections.Counter()
def flat(v):
    """every value; a reference becomes what it points to, since the project numbers objects differently"""
    if isinstance(v, dict): return [x for y in v.values() for x in flat(y)]
    if isinstance(v, list): return [('len', len(v))] + [x for y in v for x in flat(y)]
    if isinstance(v, tuple):
        if v[:1] == ('ref',): return [who(CUR, v)]
        if v[:1] == ('curve',): return [('len', len(v[1]))] + [round(x, 4) for k in v[1] for x in k] + list(v[2:])
        return [round(x, 4) for x in v]
    return [round(v, 4) if isinstance(v, float) else v]
for f, (d, O, X) in files.items():
    for pid, a, sz, c in O:
        if c != 114: continue
        CUR = f; r = Rd(d, a, a + sz); r.pp(); en = r.g('B', 1); r.al(); s = r.pp(); r.st()
        n = S.get((f if s[1] == 0 else os.path.basename(X[s[1] - 1]), s[2]), '?')
        if n not in base: skipped[n] += 1; continue
        try:
            v = [(k, val(r, t)) for k, t in layout(n)]
            if (r.q + 3) & ~3 != (a + sz + 3) & ~3: raise ValueError('%d bytes left' % (a + sz - r.q))
        except Exception as e: bad.append((n, f, pid, str(e))); continue
        seen[n] += 1
        for k, x in v: orig[n, k][repr(flat(x))] += 1
print(sum(seen.values()), 'objects of', len(seen), 'classes read to the last byte;', len(bad), 'not'); [print('  ', b) for b in bad[:12]]
print('Unity\'s own classes, not read here:', dict(skipped))

# the recovered project: Unity writes a simple kind of YAML, read here line by line
def scalar(x):
    x = x.strip()
    if x.startswith('{'):
        m = dict(p.split(': ', 1) for p in x[1:-1].split(', ') if ': ' in p)
        return ('ref', m.get('guid', ''), m['fileID']) if 'fileID' in m else tuple(float(m[k]) for k in ('x', 'y', 'z', 'w', 'r', 'g', 'b', 'a') if k in m)
    if x == '[]': return []
    if x[:1] == "'": return x[1:-1].replace("''", "'")
    if x[:1] == '"': return json.loads(re.sub(r'\\x([0-9A-Fa-f]{2})', r'\\u00\1', x))
    return x
def node(L, i, ind):
    """the value of the lines from i on that are indented by at least ind"""
    out = None
    while i < len(L):
        l = L[i]; n = len(l) - len(l.lstrip(' '))
        if n < ind: break
        if l[n:n + 2] == '- ' or l[n:] == '-':
            if out is None: out = []
            if not isinstance(out, list): break
            if re.match(r'- \w+:( |$)', l[n:]): L[i] = ' ' * (n + 2) + l[n + 2:]; v, i = node(L, i, n + 2)
            else: v = scalar(l[n + 2:]); i += 1
            out.append(v); continue
        if isinstance(out, list): break
        if out is None: out = {}
        k, _, v = l[n:].partition(':'); i += 1
        if v.strip():
            while i < len(L) and len(L[i]) - len(L[i].lstrip(' ')) > n and v.strip()[:1] not in '{[': v += ' ' + L[i].strip(); i += 1   # a long text goes on
            out[k] = scalar(v)
        elif i < len(L) and (len(L[i]) - len(L[i].lstrip(' ')) > n or L[i][n:n + 2] == '- '):
            out[k], i = node(L, i, n if L[i][n:n + 2] == '- ' and len(L[i]) - len(L[i].lstrip(' ')) == n else n + 1)
        else: out[k] = ''
    return out, i
def same(v, t):
    """a recovered value in the shape flat() gives"""
    if t.endswith('[]') or t.startswith('List<'):
        e = t[:-2] if t.endswith('[]') else t[5:-1]
        if isinstance(v, str) and (e in ('int', 'bool') or e in enums):   # packed as hex text
            b = bytes.fromhex(v); v = [str(x) for x in (struct.unpack('<%di' % (len(b) // 4), b) if e != 'bool' else b)]
        return [('len', len(v))] + [x for y in v for x in same(y, e)]
    if t == 'string': return [v if isinstance(v, str) else str(v)]
    if t == 'int' or t in enums: return [int(v)]
    if t == 'LayerMask': return [int(v['m_Bits'])]
    if t == 'float': return [round(struct.unpack('<f', struct.pack('<f', float(v)))[0], 4)]
    if t == 'bool': return [int(v)]
    if t in ('Vector2', 'Vector3', 'Color', 'Vector4'): return [round(struct.unpack('<f', struct.pack('<f', x))[0], 4) for x in v]
    if t == 'AnimationCurve':
        f = lambda x: round(struct.unpack('<f', struct.pack('<f', float(x)))[0], 4)
        K = v['m_Curve']; return [('len', len(K))] + [y for k in K for y in (f(k['time']), f(k['value']), f(k['inSlope']), f(k['outSlope']), int(k['weightedMode']), f(k['inWeight']), f(k['outWeight']))] + [int(v['m_PreInfinity']), int(v['m_PostInfinity']), int(v['m_RotationOrder'])]
    if t in base and not isobj(t): return [x for f, u in layout(t) for x in same(v[f], u)]
    return [what(FILE, v)]
guid = {re.search(r'guid: (\w+)', open(f).read())[1]: os.path.basename(f)[:-8] for f in glob.glob(proj + '/Assets/Scripts/**/*.cs.meta', recursive=True)}
EXT = {'.ogg': 83, '.wav': 83, '.png': 28, '.shader': 48, '.txt': 49, '.json': 49, '.ttf': 128}
allf = [f for f in glob.glob(proj + '/Assets/**/*.*', recursive=True) if not f.endswith(('.meta', '.cs', '.dll')) and os.path.isfile(f)]
path = {re.search(r'guid: (\w+)', open(f + '.meta').read())[1]: f for f in allf if os.path.isfile(f + '.meta')}
blocks, text = {}, {}
for f in allf:
    if os.path.splitext(f)[1] in EXT or f.endswith('.lighting'): continue
    text[f] = re.split(r'^--- ', open(f, encoding='utf8').read(), flags=re.M)[1:]
    for b in text[f]: m = re.match(r'!u!(\d+) &(-?\d+)', b); blocks[f, m[2]] = (int(m[1]), b)
def nameof(b): m = re.search(r'^  m_Name:(.*(?:\n    .*)*)', b, re.M); return scalar(' '.join(x.strip() for x in m[1].split('\n'))) if m else ''
def what(f, v):
    if v[2] == '0': return None
    if v[1]:
        if v[1] not in path: return 'built in'
        f = path[v[1]]
        if os.path.splitext(f)[1] in EXT: return (EXT[os.path.splitext(f)[1]], os.path.splitext(os.path.basename(f))[0])
    c, b = blocks[f, v[2]]
    if c == 1 or c in NAMED: return (c, nameof(b))
    n = ''
    if c == 114: g = re.search(r'm_Script: \{fileID: -?\d+, guid: (\w+)', b); n = guid.get(g[1], '?')
    g = re.search(r'm_GameObject: \{fileID: (-?\d+)', b)
    if g and g[1] != '0': return (c, n, nameof(blocks[f, g[1]][1]))
    m = re.search(r'^  id: (-?\d+)', b, re.M); return (c, n, nameof(b), int(m[1]) if m else None)
new = collections.defaultdict(collections.Counter); cnt = collections.Counter(); lost = collections.Counter(); more = collections.Counter()
for FILE in text:
    for b in text[FILE]:
        if not b.startswith('!u!114 '): continue
        g = re.search(r'm_Script: \{fileID: -?\d+, guid: (\w+)', b); n = guid.get(g[1]) if g else None
        if n not in base: continue
        cnt[n] += 1; v = node([l for l in b.split('\n')[2:] if l], 0, 2)[0]
        for k, t in layout(n):
            if k not in v: lost[n + '.' + k] += 1; continue
            new[n, k][repr(same(v[k], t))] += 1
        for k in v:
            if not k.startswith('m_') and k not in dict(layout(n)): more[n + '.' + k] += 1
print('objects per class the same:', cnt == seen, '; fields missing in the project:', dict(lost), '; fields only in the project:', dict(more))
tot = diff = 0
for k in sorted(orig):
    tot += sum(orig[k].values()); a, b = orig[k] - new[k], new[k] - orig[k]
    if a or b: diff += sum(a.values()); print('DIFFERENT', '.'.join(k), sum(a.values()), 'original:', list(a)[:2], 'recovered:', list(b)[:2])
print(tot, 'values compared,', diff, 'different')
