"""Lists the game's IL2CPP (arm64) methods as pseudo-C#, with the game's own names and texts.

   py -3 -X utf8 tools\\decompile.py            every class, one file each, into analysis
   py -3 -X utf8 tools\\decompile.py <regex>    prints the classes whose name matches

   Needs: pip package capstone, and tools\\unpack.py run first.
   Reading it: !> means "not greater, or not a number"; tN is a value kept under a name; pN is a value that differs
   by the way a label was reached; "copy of &a+0x20 (68 bytes)" is an array element taken out whole."""
import os, re, struct, sys
sys.dont_write_bytecode = True
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__))).replace('\\', '/')
sys.path.insert(0, ROOT + '/tools')
from il2cpp import *
import capstone
from capstone import arm64 as A

g = load(ROOT)
md = capstone.Cs(capstone.CS_ARCH_ARM64, capstone.CS_MODE_ARM); md.detail = True

NORET = {0xbf5704: 'throw_null', 0xbf570c: 'throw_index', 0xbf55c8: 'throw', 0xbf5a84: 'x'}
del NORET[0xbf5a84]
SKIP = {0xbf5494, 0xbf5440}
HELP = {0xbf55d8: 'new_array', 0xbf56f4: 'new', 0xbf54a8: 'metadata', 0xbf5550: 'new_array2', 0xbf5a84: 'cctor_check',
        0xc23df0: 'CompareExchange', 0xbf55dc: 'isinst', 0xbf55e0: 'box', 0xbf5728: 'throw_cast', 0xbf5560: 'is_static',
        0x1b344e0: 'memset', 0x1b344f0: 'memcpy'}
VT = 0x138

class E:
    """a value: text, il2cpp type address, kind, extra, reads memory"""
    __slots__ = ('t', 'ty', 'k', 'x', 'v')
    def __init__(s, t, ty=None, k='', x=None, v=False): s.t, s.ty, s.k, s.x, s.v = t, ty, k, x, v

def num(e):
    return e.x if e.k == 'num' else None
def mk(n, ty=None):
    return E(str(n) if -4096 < n < 65536 else hex(n), ty, 'num', n)
def fl(bits):
    f = struct.unpack('<f', struct.pack('<I', bits & 0xffffffff))[0]; r = repr(f)
    for p in range(1, 9):
        c = f'%.{p}g' % f
        try:
            if struct.pack('<f', float(c)) == struct.pack('<f', f): r = c; break
        except OverflowError: pass
    return r + 'f'
def par(t):
    return t if re.fullmatch(r'[\w.\[\]<>@$#\-]+|[\w.<>]+\([^()]*\)', t) else '(' + t + ')'

def resolve(ta):
    """type address -> (typedef index or None, generic args)"""
    if not ta: return None, None
    k, d = g.tkind(ta)
    if k in (0x11, 0x12): return d, None
    if k == 0x15: return resolve(g.q(d))[0], g.q(d + 8)
    if k == 0xe: return STRING, None
    if k == 0x1c: return OBJECT, None
    return None, None
BYNAME = {}
for i in range(len(g.types)): BYNAME.setdefault(g.tdname(i, True), i)
STRING, OBJECT = BYNAME['System.String'], BYNAME['System.Object']
VALUETYPE = {i for i, T in enumerate(g.types) if T[4] >= 0 and g.tname(T[4]) in ('ValueType', 'Enum')}
ENUMS = {i for i in VALUETYPE if g.tname(g.types[i][4]) == 'Enum'}
_fl = {}
def fields(t):
    if t not in _fl: _fl[t] = g.fieldlist(t)
    return _fl[t]
def isval(ta):
    k, d = g.tkind(ta)
    if 2 <= k <= 0xd or k in (0x18, 0x19): return True
    if k == 0x11: return True
    if k == 0x15: return resolve(ta)[0] in VALUETYPE
    return False
SIZE = {2: 1, 3: 2, 4: 1, 5: 1, 6: 2, 7: 2, 8: 4, 9: 4, 0xa: 8, 0xb: 8, 0xc: 4, 0xd: 8}
def sizeof(ta):
    k, d = g.tkind(ta)
    if k in SIZE: return SIZE[k]
    if k == 0x11:
        if d in ENUMS: return 4
        fs = [f for f in fields(d) if not f[3]]
        if not fs: return 1
        return max(f[2] - 0x10 + sizeof(f[1]) for f in fs)
    return 8
def hfa(ta):
    """list of float member names when the type travels in float registers"""
    k, d = g.tkind(ta)
    if k == 0xc or k == 0xd: return ['']
    if k != 0x11 or d in ENUMS: return None
    r = []
    for f in fields(d):
        if f[3]: continue
        s = hfa(f[1])
        if s is None: return None
        r += [('.' + f[0] + x) for x in s]
    return r if 1 <= len(r) <= 4 else None
def field_at(ta, off, vt=False):
    """field path at a byte offset from an object (or from a struct when vt)"""
    t, ga = resolve(ta); o = off + 0x10 if vt else off
    while t is not None:
        nm = g.tdname(t)
        if nm == 'List`1' and not vt:
            if off == 0x10: return '._items', None, 'listitems'
            if off == 0x18: return '._size', None, ''
            if off == 0x1c: return '._version', None, ''
        if t == STRING and off == 0x10: return '.Length', None, ''
        best = None
        for f in fields(t):
            if f[3] or f[2] < 0: continue
            if f[2] <= o and (best is None or f[2] > best[2]): best = f
        par_ = g.types[t][4]
        own = [f[2] for f in fields(t) if not f[3]]
        if best and (o < best[2] + max(sizeof(best[1]), 1)):
            rest = o - best[2]; k = g.tkind(best[1])[0]
            if k == 0x11 and resolve(best[1])[0] not in ENUMS and [f for f in fields(resolve(best[1])[0]) if not f[3]]:
                sub = field_at(best[1], rest, True)
                if sub: return '.' + best[0] + sub[0], sub[1], ('whole', best[0], best[1]) if rest == 0 else ''
            if rest == 0: return '.' + best[0], best[1], ''
            return f'.{best[0]}+{rest:#x}', None, ''
        if vt or par_ < 0: return None
        pa = g.typetab[par_]; t, ga = resolve(pa)
    return None
def vmethod(ta, slot):
    t, _ = resolve(ta)
    if t is None: return None
    T = g.types[t]
    if slot >= T[21]: return None
    v = g.vt[T[14] + slot]; k = v >> 29; i = (v & 0x1ffffffe) >> 1
    if k == 3: return ('m', i)
    if k == 6: return ('g', i)
    if v == 0 and T[7] & 0x20 is None: return None
    return None
def is_delegate(ta):
    t, _ = resolve(ta)
    while t is not None and g.types[t][4] >= 0:
        n = g.tname(g.types[t][4])
        if n == 'MulticastDelegate': return t
        t, _ = resolve(g.typetab[g.types[t][4]])
    return None
def subst(ta, ga_class, ga_meth=None):
    """replace a bare generic parameter by its argument"""
    if not ta: return ta
    k, d = g.tkind(ta)
    if k in (0x13, 0x1e):
        gi = ga_class if k == 0x13 else ga_meth
        num_ = g.gpars[d][4]
        if gi and num_ < g.q(gi): return g.q(g.q(gi + 8) + 8 * num_)
        return None
    return ta

COND = {'eq': '==', 'ne': '!=', 'lt': '<', 'le': '<=', 'gt': '>', 'ge': '>=', 'lo': '<u', 'ls': '<=u', 'hi': '>u', 'hs': '>=u',
        'mi': '<', 'pl': '>='}
FCOND = {'eq': '==', 'ne': '!=', 'mi': '<', 'ls': '<=', 'gt': '>', 'ge': '>=', 'lt': '!>=', 'le': '!>', 'hi': '!<=', 'pl': '!<',
         'lo': '<', 'hs': '!<', 'vs': 'unordered', 'vc': 'ordered'}
INV = {'eq': 'ne', 'ne': 'eq', 'lt': 'ge', 'ge': 'lt', 'gt': 'le', 'le': 'gt', 'lo': 'hs', 'hs': 'lo', 'hi': 'ls', 'ls': 'hi', 'mi': 'pl', 'pl': 'mi'}
CC = {A.ARM64_CC_EQ: 'eq', A.ARM64_CC_NE: 'ne', A.ARM64_CC_HS: 'hs', A.ARM64_CC_LO: 'lo', A.ARM64_CC_MI: 'mi', A.ARM64_CC_PL: 'pl',
      A.ARM64_CC_VS: 'vs', A.ARM64_CC_VC: 'vc', A.ARM64_CC_HI: 'hi', A.ARM64_CC_LS: 'ls', A.ARM64_CC_GE: 'ge', A.ARM64_CC_LT: 'lt',
      A.ARM64_CC_GT: 'gt', A.ARM64_CC_LE: 'le'}

def regkey(n):
    if n in ('wzr', 'xzr'): return 'zr'
    if n in ('sp', 'wsp'): return 'sp'
    if n[0] in 'wx': return 'x' + n[1:]
    if n[0] in 'sdqvbh' and n[1:2].isdigit(): return 'v' + re.match(r'\d+', n[1:]).group()
    return n
def width(n):
    return {'w': 4, 'x': 8, 's': 4, 'd': 8, 'q': 16, 'v': 16, 'b': 1, 'h': 2}.get(n[0], 8)

def target(a, args=None):
    L = g.at.get(a, [])
    return L

def lhs_split(s, b, off, ix, val, w):
    """8 or 16 constant bytes written to the stack are kept as separate 4-byte values, for structs built there"""
    if b.k not in ('sp', 'spaddr') or ix or w not in (8, 16): return False
    o = b.x + off
    if val.k == 'vec': parts = val.x
    elif val.k == 'num' and val.x == 0 and w == 16: parts = [mk(0)] * 4
    elif val.k == 'dbl': parts = [mk(val.x & 0xffffffff), mk(val.x >> 32)]
    else: return False
    for j, v in enumerate(parts): s.S[o + 4 * j] = v
    return True

class Func:
    def __init__(s, a, k):
        s.a, s.k = a, k; M = g.meths[k]
        end = g.end(a); s.ins = list(md.disasm(bytes(g.so[g.off(a):g.off(end - 4) + 4]), a))
        s.static = bool(M[7] & 0x10); s.out = {}; s.tn = 0
        s.decl = g.typetab[g.types[M[1]][2]]
        s.blocks()
    # ---- control flow
    def jumptable(s, i):
        """br through a table of byte, halfword or word offsets"""
        reg = s.ins[i].op_str; base = None; tab = None; size = None; cnt = None; pages = {}
        for j in range(max(0, i - 14), i):
            I = s.ins[j]; o = I.op_str
            if I.mnemonic == 'adrp': r, v = o.split(', #'); pages[r] = int(v, 16)
            elif I.mnemonic == 'add' and (m := re.fullmatch(r'(x\d+), (x\d+), #(0x[0-9a-f]+|\d+)', o)) and m[2] in pages: pages[m[1]] = pages[m[2]] + int(m[3], 0)
            elif I.mnemonic == 'adr': r, v = o.split(', #'); base = int(v, 16)
            elif I.mnemonic in ('ldrb', 'ldrh', 'ldrsw') and (m := re.fullmatch(r'[wx]\d+, \[(x\d+), [wx]\d+.*\]', o)):
                tab = pages.get(m[1]); size = {'ldrb': 1, 'ldrh': 2, 'ldrsw': 4}[I.mnemonic]
        for j in range(i - 1, max(0, i - 25), -1):
            I = s.ins[j]
            if I.mnemonic == 'cmp' and (m := re.fullmatch(r'\w+, #(0x[0-9a-f]+|\d+)', I.op_str)): cnt = int(m[1], 0) + 1; break
        if not tab or not cnt: return None
        r = []
        for n in range(cnt):
            o = g.off(tab + n * size); v = struct.unpack_from({1: '<B', 2: '<H', 4: '<i'}[size], g.so, o)[0]
            r.append(tab + v if size == 4 else base + 4 * v)
        return r
    def blocks(s):
        ins = s.ins; idx = {I.address: i for i, I in enumerate(ins)}; lead = {0}; s.jt = {}
        end = ins[-1].address + 4
        def tgt(I): return int(I.op_str.split('#')[-1], 16)
        for i, I in enumerate(ins):
            m = I.mnemonic
            if m == 'b' or m.startswith('b.') or m in ('cbz', 'cbnz', 'tbz', 'tbnz'):
                t = tgt(I)
                if t in idx: lead.add(idx[t])
                lead.add(i + 1)
            elif m == 'br':
                jt = s.jumptable(i)
                if jt:
                    s.jt[i] = jt
                    for t in jt:
                        if t in idx: lead.add(idx[t])
                lead.add(i + 1)
            elif m == 'ret' or (m == 'bl' and tgt(I) in NORET): lead.add(i + 1)
        L = sorted(x for x in lead if x < len(ins)); s.B = {}
        for n, x in enumerate(L):
            e = L[n + 1] if n + 1 < len(L) else len(ins); I = ins[e - 1]; m = I.mnemonic; suc = []
            nxt = e if e < len(ins) else None; term = None
            if m == 'b':
                t = tgt(I)
                if t in idx: suc = [idx[t]]; term = 'jmp'
                else: term = 'tail'
            elif m.startswith('b.') or m in ('cbz', 'cbnz', 'tbz', 'tbnz'):
                t = tgt(I); suc = [nxt] + ([idx[t]] if t in idx else []); term = 'cond'
            elif m == 'ret': term = 'ret'
            elif m == 'br': suc = sorted({idx[t] for t in s.jt.get(e - 1, []) if t in idx}); term = 'switch' if suc else 'tailr'
            elif m == 'bl' and tgt(I) in NORET: term = 'noret'
            else: suc = [nxt] if nxt is not None else []; term = 'fall'
            s.B[x] = dict(s=x, e=e, suc=[q for q in suc if q is not None], term=term, tgt=(idx.get(tgt(I)) if m not in ('br', 'ret', 'blr') and '#' in I.op_str and re.fullmatch(r'b|b\..*|cbn?z|tbn?z', m) else None), nxt=nxt)
        s.idx = idx
        # trap blocks: only a null or index check that failed
        s.trap = set()
        for x, b in s.B.items():
            if b['term'] == 'noret' and tgt(ins[b['e'] - 1]) in (0xbf5704, 0xbf570c) and b['e'] - b['s'] <= 1: s.trap.add(x)
        for b in s.B.values():
            if b['term'] == 'cond':
                if b['tgt'] in s.trap: b['suc'] = [b['nxt']]; b['term'] = 'check'
                elif b['nxt'] in s.trap: b['suc'] = [b['tgt']]; b['term'] = 'check'
        # method initialised flags: ldrb from the zeroed data, tested with bit 0
        for x, b in s.B.items():
            I = ins[b['e'] - 1]
            if b['term'] == 'cond' and I.mnemonic == 'tbnz' and I.op_str.split(', ')[1] == '#0':
                T = ins[b['nxt']:b['nxt'] + 60]; r = I.op_str.split(',')[0]
                if any(q.mnemonic == 'ldrb' and q.op_str.startswith(r + ',') for q in ins[b['s']:b['e'] - 1]) and ins[b['nxt']].mnemonic in ('adrp', 'ldr', 'mov', 'bl') and \
                   any(q.mnemonic == 'bl' and tgt(q) == 0xbf5494 for q in ins[b['nxt']:b['tgt']]):
                    b['suc'] = [b['tgt']]; b['term'] = 'init'
        seen = {0}; st = [0]
        while st:
            for q in s.B[st.pop()]['suc']:
                if q not in seen: seen.add(q); st.append(q)
        s.order = [x for x in sorted(s.B) if x in seen and x not in s.trap]
        for x in s.order: s.B[x]['pred'] = [p for p in s.order if x in s.B[p]['suc']]
    # ---- registers read and written, for liveness and merges
    def rw(s, i):
        if i in s._rw: return s._rw[i]
        I = s.ins[i]; m = I.mnemonic
        if m in ('bl', 'blr') or (m == 'b' and not (int(I.op_str[1:], 16) in s.idx)) or (m == 'br' and i not in s.jt):
            u = set()
            if m in ('blr', 'br'): u |= {regkey(I.op_str)} | {'x0', 'x1', 'x2', 'x3', 'v0', 'v1', 'v2', 'v3'}
            else:
                a = int(I.op_str[1:], 16)
                if a in SKIP: pass
                elif a in g.at: u |= set(s.argregs(a)[1])
                else: u |= {'x0', 'x1', 'x2'}
            w = set() if (m == 'bl' and int(I.op_str[1:], 16) in SKIP) else {'x%d' % r for r in range(19)} | {'v%d' % r for r in range(8)} | {'v%d' % r for r in range(16, 32)}
        elif m == 'ret':
            u = {'x0', 'v0', 'v1', 'v2', 'v3'} if s.rettype() == 'any' else set(s.retregs()); w = set()
        else:
            r, wr = I.regs_access(); u = {regkey(I.reg_name(q)) for q in r}; w = {regkey(I.reg_name(q)) for q in wr}
            u -= {'nzcv', 'zr', 'sp'}; w -= {'nzcv', 'zr', 'sp'}
            if m == 'movk': u |= w
            if m in ('cmp', 'cmn', 'tst', 'fcmp', 'fcmpe', 'ccmp', 'fccmp', 'cbz', 'cbnz', 'tbz', 'tbnz'): u |= w; w = set()
        s._rw[i] = (u, w); return s._rw[i]
    def rettype(s): return ''
    def retregs(s):
        ta = g.typetab[g.meths[s.k][2]]; k = g.tkind(ta)[0]
        if k == 1: return []
        h = hfa(ta)
        if h: return ['v%d' % n for n in range(len(h))]
        return ['x0'] + (['x1'] if isval(ta) and 8 < sizeof(ta) <= 16 else [])
    def sig(s, a):
        """(name, static, params [(name, type)], return type, class generic args, method generic args)"""
        c = s.cache.get(a)
        if c: return c
        k, i = g.at[a][0]; ga = gm = None
        if k == 'g':
            mi, ci, gi = g.specs[i]
            if ci >= 0: ga = g.q(g.ginst[1] + 8 * ci)
            if gi >= 0: gm = g.q(g.ginst[1] + 8 * gi)
            nm = g.spname(i)
        else: mi = i; nm = g.mname(i)
        M = g.meths[mi]; more = len(g.at[a])
        c = s.cache[a] = (nm, bool(M[7] & 0x10), [(n, subst(t, ga, gm)) for n, t in g.margs(mi)], subst(g.typetab[M[2]], ga, gm), M[1], mi)
        return c
    cache = {}
    def layout(s, static, params, ret=None):
        x, v, regs, plan = 0, 0, [], []
        if not static: plan.append(('this', ['x0'], None, None)); regs.append('x0'); x = 1
        for n, t in params:
            h = hfa(t) if t else None
            byref = bool(t and g.u(t + 8) >> 29 & 1)
            if h and not byref:
                rr = ['v%d' % (v + j) for j in range(len(h))]; v += len(h); plan.append((n, rr, t, h))
            else:
                sz = sizeof(t) if t and isval(t) and not byref else 8
                c = 2 if 8 < sz <= 16 else 1; rr = ['x%d' % (x + j) for j in range(c)]; x += c; plan.append((n, rr, t, 'ptr' if sz > 16 else None))
            regs += rr
        return plan, [r for r in regs if int(r[1:]) < 8]
    def argregs(s, a):
        c = s.sig(a); return s.layout(c[1], c[2])
    def analyse(s):
        s._rw = {}; O = s.order; live = {x: set() for x in O}; s.liveout = {}
        ch = True
        while ch:
            ch = False
            for x in reversed(O):
                L = set()
                for q in s.B[x]['suc']: L |= live.get(q, set())
                s.liveout[x] = L; L = set(L)
                for i in range(s.B[x]['e'] - 1, x - 1, -1):
                    u, w = s.rw(i); L -= w; L |= u
                if L != live[x]: live[x] = L; ch = True
        s.live = live
        # one definition per register at each block's start, or a merge
        inn = {x: {} for x in O}; ch = True; n = 0
        while ch and n < 60:
            ch = False; n += 1
            for x in O:
                ps = s.B[x]['pred']; new = {}
                for r in live[x]:
                    if x == 0 and not ps: new[r] = 'arg'; continue
                    vs = set()
                    for p in ps:
                        d = s.lastdef(p, r); d = inn[p].get(r) if d is None else d
                        if d is not None: vs.add(d)
                    if x == 0: vs.add('arg')
                    vs.discard(('phi', x)); new[r] = next(iter(vs)) if len(vs) == 1 else ('phi', x) if vs else None
                new = {k: v for k, v in new.items() if v is not None}
                if new != inn[x]: inn[x] = new; ch = True
        s.phi = {x: sorted(r for r, d in inn[x].items() if d == ('phi', x)) for x in O}
        s.liveat = {}
        for x in O:
            L = set(s.liveout[x])
            for i in range(s.B[x]['e'] - 1, x - 1, -1):
                s.liveat[i] = set(L); u, w = s.rw(i); L -= w; L |= u
    def lastdef(s, p, r):
        for i in range(s.B[p]['e'] - 1, p - 1, -1):
            if r in s.rw(i)[1]: return i
        return None
    # ---- printing
    def emit(s, t): s.lines.append(t)
    def flush(s, i, keep=()):
        """before a side effect: values read from memory and still needed get a name"""
        L = s.liveat.get(i, set()) | set(keep); done = {}
        for r in sorted(L):
            e = s.R.get(r)
            if e and e.v and e.k in ('', 'items'):
                if e.t in done: s.R[r] = done[e.t]; continue
                s.tn += 1; n = 't%d' % s.tn; s.emit(f'{n} = {e.t}')
                ne = E(n, e.ty, e.k, e.x); done[e.t] = ne; s.R[r] = ne
        for sl, e in list(s.S.items()):
            if e.v and e.t in done: s.S[sl] = done[e.t]
    def reg(s, n):
        k = regkey(n)
        if k == 'zr': return mk(0)
        if k == 'sp': return E('sp', None, 'sp', s.spoff)
        e = s.R.get(k)
        return e if e else E('?' + n)
    def asfloat(s, e, w=4):
        if e.k == 'num':
            if w == 4: return E(fl(e.x))
            if w == 8: return E(repr(struct.unpack('<d', struct.pack('<Q', e.x & (1 << 64) - 1))[0]) + 'd')
        return e
    def show(s, e, ta=None):
        if ta and e.k == 'num':
            k, d = g.tkind(ta)
            if k == 0xc: return fl(e.x)
            if k == 2: return 'true' if e.x else 'false'
            if k == 0x11 and d in ENUMS: return enumname(d, e.x)
            if not isval(ta) and e.x == 0: return 'null'
        if e.k == 'spaddr': return '&sp%x' % e.x
        return e.t
    def addr(s, op):
        """memory operand -> base value, offset, index text"""
        b = s.reg(md_reg(op.mem.base)); off = op.mem.disp; ix = None
        if op.mem.index:
            e = s.reg(md_reg(op.mem.index)); sh = op.shift.value if op.shift.type else 0
            if num(e) is not None: off += num(e) << sh
            else: ix = (e, 1 << sh)
        return b, off, ix
    def deref(s, b, off, ix, w, fp=False, sx=False):
        if b.k == 'sp' or b.k == 'spaddr':
            o = b.x + off
            if ix: return E(f'sp{o:x}[{ix[0].t}*{ix[1]}]', None, '', None, True)
            if o in s.S and s.S[o].k != 'saved': return s.S[o]
            return E('sp%x' % o, None, '', None, True)
        if b.k == 'num':
            a = b.x + off
            if w == 1 and a >= 0x1d34d30: return E('inited', None, 'num', 1)
            if ix is None:
                if a in g.rel:
                    v = g.rel[a]
                    try: u = g.usage(g.q(v))
                    except ValueError: u = None
                    if u: return E('&' + u[0], None, 'slot', u)
                    return mk(v)
                if a in g.imports: return E('&' + g.imports[a])
                try:
                    if fp and a < 0x1b3a6c0:
                        if w == 4: return E(fl(g.u(a)))
                        if w == 8: return E(repr(struct.unpack('<d', struct.pack('<Q', g.q(a)))[0]) + 'd', None, 'dbl', g.q(a))
                        return E('(' + ','.join(fl(g.u(a + 4 * j)) for j in range(4)) + ')', None, 'vec', [E(fl(g.u(a + 4 * j))) for j in range(4)])
                    if a < 0x1b3a6c0: return mk(g.q(a) if w == 8 else g.u(a))
                    u = g.usage(g.q(a))
                    if u: return s.tok(u)
                except (ValueError, struct.error): pass
            return E(f'mem[{a:#x}]', None, '', None, True)
        if b.k == 'slot' and off == 0 and not ix: return s.tok(b.x)
        if b.k == 'class':
            if off == 0xb8: return E('statics', b.ty, 'statics')
            if off == 0xe0 or off == 0xe4: return E('inited', None, 'num', 1)
            if off >= VT and (off - VT) % 16 in (0, 8): return E('vt', b.ty, 'vf', ((off - VT) // 16, (off - VT) % 16))
        if b.k == 'statics' and not ix:
            t, _ = resolve(b.ty)
            for f in fields(t) if t is not None else ():
                if f[3] and not f[4] and f[2] <= off < f[2] + max(1, sizeof(f[1])):
                    nm = f'{g.tdname(t)}.{f[0]}'; r = off - f[2]
                    if r or (g.tkind(f[1])[0] == 0x11 and resolve(f[1])[0] not in ENUMS):
                        q = field_at(f[1], r, True)
                        if q: return E(nm + q[0], q[1], '', None, True)
                    return E(nm + (f'+{r:#x}' if r else ''), f[1], '', None, True)
            return E(f'{b.t}[{off:#x}]', None, '', None, True)
        if b.k == 'klass':
            if off >= VT and (off - VT) % 16 in (0, 8): return E('vf', b.ty, 'vf', ((off - VT) // 16, (off - VT) % 16))
            return E(f'klass({b.t})[{off:#x}]', None, '', None, True)
        if b.k == 'addr': base, o0, ty0 = b.x; b, off = base, off + o0
        if b.k == 'elem': return s.elem(b, off, w)
        if off == 0 and not ix and b.k != 'ref': return E(b.t, b.ty, 'klass')
        if b.ty:
            k, d = g.tkind(b.ty)
            if b.k == 'ref':
                if k == 0x11 and resolve(b.ty)[0] not in ENUMS:
                    q = field_at(b.ty, off, True)
                    if q: return E(b.t + q[0], q[1], '', None, True)
                if off == 0: return E(b.t, b.ty, '', None, True)
            if k == 0x1d or b.k == 'items':
                if off == 0x18 and not ix and k == 0x1d: return E(b.t + '.Length', None, '', None, True)
                if off >= 0x20: return s.arr(b, off - 0x20, ix, w)
            elif not ix:
                if is_delegate(b.ty) is not None and off in (0x18, 0x40, 0x28): return E({0x18: 'dinvoke', 0x40: b.t, 0x28: 'mi'}[off], b.ty, 'dg', (off, b))
                q = field_at(b.ty, off)
                if q:
                    if q[2] == 'listitems':
                        t, ga = resolve(b.ty); et = g.q(g.q(ga + 8)) if ga else None
                        return E(b.t, et, 'items', None, True)
                    e = E(par(b.t) + q[0], q[1], '', None, True)
                    if isinstance(q[2], tuple) and w > sizeof(q[1] or q[2][2]) and q[1]: e = E(par(b.t) + '.' + q[2][1], q[2][2], '', None, True)
                    if isinstance(q[2], tuple): e.x = ('whole', par(b.t) + '.' + q[2][1], q[2][2])
                    return e
        t = f'{par(b.t)}[{off:#x}' + (f' + {ix[0].t}*{ix[1]}' if ix else '') + ']'
        return E(t, None, '', None, True)
    def arr(s, b, off, ix, w):
        et = b.ty if b.k == 'items' else g.tkind(b.ty)[1]; sz = sizeof(et) if isval(et) else 8
        n = off // sz; r = off % sz
        it = (ix[0].t if ix else '') + (f' + {n}' if ix and n else '' if ix else str(n))
        if ix and ix[1] != sz: it = f'{ix[0].t}*{ix[1]}/{sz}' + (f'+{n}' if n else '')
        nm = f'{par(b.t)}[{it}]'
        if isval(et) and g.tkind(et)[0] == 0x11 and resolve(et)[0] not in ENUMS:
            q = field_at(et, r, True)
            if q: return E(nm + q[0], q[1], '', None, True)
        return E(nm + (f'+{r:#x}' if r else ''), et, '', None, True)
    def elem(s, b, off, w):
        arrv, o0, e, sc = b.x; return s.arr(arrv, o0 + off - 0x20, (e, sc), w) if arrv.ty and (arrv.k == 'items' or g.tkind(arrv.ty)[0] == 0x1d) and o0 + off >= 0x20 else E(f'{b.t}[{off:#x}]', None, '', None, True)
    def tok(s, u):
        k, n, x = u
        if k == 'class': return E(n, x, 'class')
        if k == 'str': return E('"' + n.replace('\\', '\\\\').replace('\n', '\\n').replace('"', '\\"') + '"', g.typetab[g.types[STRING][2]], 'str')
        return E(f'{k}:{n}', None, 'token', u)
    def store(s, i, b, off, ix, val, w, fp):
        if lhs_split(s, b, off, ix, val, w): return
        if (b.k in ('sp', 'spaddr')) and not ix:
            o = b.x + off
            s.S[o] = val; s.maybe.append((o, val)); return
        lhs = s.deref(b, off, ix, w, fp)
        if lhs.k == 'klass': lhs = E(f'*({lhs.t})', b.ty if b.k == 'ref' else None)
        if w == 8 and fp and lhs.x and lhs.x[0] == 'whole': lhs = E(lhs.x[1], lhs.x[2])
        val0 = val
        if w > 1 and not ix and lhs.ty and isval(lhs.ty) and not (lhs.x and isinstance(lhs.x, tuple) and lhs.x[0] == 'whole' and sizeof(lhs.x[2]) >= w and s.val_whole(val)) and b.k in ('', 'addr', 'ref', 'statics', 'elem', 'items') and sizeof(lhs.ty) < w:
            # one instruction that sets several neighbouring fields
            Q = []; o = 0
            while o < w:
                q = s.deref(b, off + o, None, 4 if (w - o) >= 4 else 1, fp); z = sizeof(q.ty) if q.ty and isval(q.ty) else 8 if q.ty else 1
                if q.ty: Q.append((q, o, z))
                o += max(z, 1)
            bits = val.x if val.k in ('dbl', 'num') else None
            s.flush(i)
            for q, o, z in Q:
                if bits is not None: v = mk(bits >> 8 * o & (1 << 8 * z) - 1)
                elif val.k == 'vec' and o % 4 == 0 and z == 4: v = val.x[o // 4]
                elif re.fullmatch(r'-?[\d.e+-]+f', val.t): v = val
                else: v = E(f'{val.t}<{z} bytes from {o}>')
                if v.k == 'num' and z == 4 and v.x >= 1 << 31 and g.tkind(q.ty)[0] == 8: v = mk(v.x - (1 << 32))
                s.emit(f'{q.t} = {s.show(v, q.ty)}')
            return
        s.flush(i)
        s.emit(f'{lhs.t} = {s.show(val0, lhs.ty if w <= 8 else None)}')
        for r, e in list(s.S.items()):
            pass
    def val_whole(s, v):
        """a value that is itself a whole small struct (such as a Vector2 copied in one go)"""
        return v.k not in ('num', 'dbl', 'vec')
    # ---- calls
    def call(s, i, nm, static, params, ret, ind=False):
        plan, regs = s.layout(static, params); args = []; recv = None
        for n, rr, t, h in plan:
            es = [s.R.get(r) or E('?' + r) for r in rr] if all(int(r[1:]) < 8 for r in rr) else [E('stackarg')]
            if n == 'this' and t is None and not static and recv is None: recv = es[0]; continue
            if h == 'ptr': args.append(s.strukt(es[0], t)); continue
            if h and len(h) > 1:
                m0 = re.fullmatch(r'(.*)' + re.escape(h[0]), es[0].t)
                if m0 and all(e.t == m0[1] + q for e, q in zip(es, h)): args.append(m0[1])
                else: args.append(f'{g.tname_at(t)}(' + ', '.join(s.asfloat(e).t for e in es) + ')')
            elif h: args.append(s.asfloat(es[0], 8 if g.tkind(t)[0] == 0xd else 4).t)
            elif len(es) == 2: args.append(f'{g.tname_at(t)}({es[0].t}, {es[1].t})')
            else: args.append(s.show(es[0], t))
        return recv, args
    def strukt(s, e, t):
        """a struct passed by its address on the stack"""
        if e.k == 'spaddr':
            parts = []; sz = sizeof(t)
            for o in sorted(o for o in s.S if e.x <= o < e.x + sz):
                q = field_at(t, o - e.x, True)
                if s.S[o].k != 'saved': parts.append(f'{q[0][1:] if q else hex(o - e.x)}: {s.show(s.S[o], q[1] if q else None)}')
            return f'{g.tname_at(t)}@sp{e.x:x}' + ('{' + ', '.join(parts) + '}' if parts and len(parts) <= 6 else '')
        return e.t
    def result(s, i, txt, ret):
        s.flush(i)
        rx = {'x%d' % r for r in range(18)} | {'v%d' % r for r in range(8)} | {'v%d' % r for r in range(16, 32)}
        x8 = s.R.get('x8')
        for r in rx: s.R.pop(r, None)
        k = g.tkind(ret)[0] if ret else 0
        if ret and k == 1 and not g.u(ret + 8) >> 29 & 1: s.emit(txt); return
        h = hfa(ret) if ret else None; L = s.liveat.get(i, set())
        if ret and not h and isval(ret) and sizeof(ret) > 16 and x8 and x8.k == 'spaddr':
            s.emit(f'sp{x8.x:x} = {txt}   // {g.tname_at(ret)}')
            for o in [o for o in s.S if x8.x <= o < x8.x + sizeof(ret)]: del s.S[o]
            return
        outs = ['v%d' % n for n in range(len(h))] if h else ['x0']
        if ret and not h and isval(ret) and 8 < sizeof(ret) <= 16: outs = ['x0', 'x1']
        if not any(r in L for r in outs): s.emit(txt); return
        s.tn += 1; n = 't%d' % s.tn; s.emit(f'{n} = {txt}')
        if h:
            for r, q in zip(outs, h): s.R[r] = E(n + q, None)
        elif len(outs) == 2: s.R['x0'] = E(n + '.lo'); s.R['x1'] = E(n + '.hi')
        else: s.R['x0'] = E(n, ret if ret and ret in g.typeaddr or ret else None)
    def docall(s, i, a):
        if a in SKIP: return
        if a == 0xbf56f4:
            c = s.R.get('x0'); s.flush(i); s.clob(); s.tn += 1; n = 't%d' % s.tn
            s.emit(f'{n} = new {c.t if c else "?"}'); s.R['x0'] = E(n, c.ty if c else None); return
        if a == 0xbf55d8 or a == 0xbf5550:
            c = s.R.get('x0'); l = s.R.get('x1'); s.flush(i); s.clob(); s.tn += 1; n = 't%d' % s.tn
            s.emit(f'{n} = new {c.t if c else "?"} (length {l.t if l else "?"})'); s.R['x0'] = E(n, c.ty if c else None); return
        if a == 0xbf5a84:
            c = s.R.get('x0'); s.clob(); s.R['x0'] = c or E('?'); return
        if a in g.at:
            nm, st, ps, ret, dc, mi = s.sig(a); more = len(g.at[a])
            # shared generic code: the method argument tells which one it really is
            plan, regs = s.layout(st, ps); nx = sum(len(rr) for n, rr, t, h in plan if rr[0][0] == 'x')
            tk = s.R.get('x%d' % nx) if nx < 8 else None
            if tk and tk.k == 'token' and tk.x[0] in ('gmethod', 'method'):
                nm = tk.x[1]
                if tk.x[0] == 'gmethod':
                    m2, ci, gi = g.specs[tk.x[2]]; ga = g.q(g.ginst[1] + 8 * ci) if ci >= 0 else None; gm = g.q(g.ginst[1] + 8 * gi) if gi >= 0 else None
                    M = g.meths[m2]; ps = [(n, subst(t, ga, gm)) for n, t in g.margs(m2)]; ret = subst(g.typetab[M[2]], ga, gm) or ret; st = bool(M[7] & 0x10); mi = m2
            elif more > 1: nm += f'/*{more} share this code*/'
            recv, args = s.call(i, nm, st, ps, ret); short = nm.rsplit('.', 1)[1] if not nm.endswith('..ctor') else '.ctor'
            if '<' in nm: short = g.s(g.meths[mi][0]) + (nm[nm.rindex('<'):] if nm.endswith('>') and not nm.split('.')[-1].count('>') == 0 and tk is not None and g.meths[mi][5] >= 0 else '')
            cls = nm[:len(nm) - len(short) - 1] if nm.endswith(short) else g.tdname(dc)
            if recv is not None:
                if short == '.ctor': txt = f'{recv.t}..ctor[{cls}](' + ', '.join(args) + ')'
                else:
                    own = resolve(recv.ty)[0] if recv.ty else None
                    txt = f'{s.show(recv) if recv.k == "spaddr" else par(recv.t)}.{short}(' + ', '.join(args) + ')' + ('' if own is not None and (own == dc or g.tdname(dc) in ('Component', 'Object', 'GameObject', 'Behaviour', 'MonoBehaviour', 'Transform')) else f'   // {cls}')
            else: txt = f'{cls}.{short}(' + ', '.join(args) + ')'
            s.result(i, txt, ret); return
        nm = HELP.get(a) or g.syms.get(a) or 'fn_%x' % a
        ar = [s.show(s.R[r]) for r in ('x0', 'x1', 'x2') if r in s.R]
        if a in (0x1b344f0, 0x1b344e0):
            d, sr, ln = (s.R.get(r) for r in ('x0', 'x1', 'x2')); s.flush(i)
            if a == 0x1b344f0 and d and d.k == 'spaddr':
                s.emit(f'sp{d.x:x} = copy of {s.show(sr)} ({ln.t} bytes)'); [s.S.pop(o) for o in list(s.S) if num(ln) and d.x <= o < d.x + num(ln)]; s.clob(); s.R['x0'] = d; return
        s.flush(i); s.clob(); s.tn += 1; s.emit(f't{s.tn} = {nm}({", ".join(ar)})'); s.R['x0'] = E('t%d' % s.tn, None)
    def clob(s):
        for r in [r for r in s.R if (r[0] == 'x' and r[1:].isdigit() and int(r[1:]) < 19) or (r[0] == 'v' and not 8 <= int(r[1:]) < 16)]: s.R.pop(r)
    def callreg(s, i, r):
        f = s.reg(r)
        if f.k == 'vf':
            m = vmethod(f.ty, f.x[0]) if f.ty else None
            if m:
                if m[0] == 'm': mi = m[1]; nm = g.mname(mi)
                else: mi = g.specs[m[1]][0]; nm = g.spname(m[1])
                M = g.meths[mi]; recv, args = s.call(i, nm, False, g.margs(mi), None)
                s.result(i, f'{par(recv.t)}.{g.s(M[0])}(' + ', '.join(args) + ')   // virtual ' + nm.rsplit('.', 1)[0], g.typetab[M[2]]); return
            rv = s.R.get('x0'); s.result(i, f'{rv.t if rv else "?"}.virtual_slot{f.x[0]}(' + ', '.join(s.show(s.R[q]) for q in ('x1', 'x2') if q in s.R) + ')', None); return
        if f.k == 'dg':
            d = f.x[1]; t = is_delegate(d.ty); T = g.types[t]
            for k in range(T[9], T[9] + T[16]):
                if g.s(g.meths[k][0]) == 'Invoke':
                    ps = g.margs(k); recv, args = s.call(i, 'Invoke', False, ps, None)
                    ga = resolve(d.ty)[1]
                    s.result(i, f'{par(d.t)}.Invoke(' + ', '.join(args) + ')', subst(g.typetab[g.meths[k][2]], ga)); return
        ar = [s.show(s.R[q]) for q in ('x0', 'x1', 'x2', 'v0') if q in s.R]
        s.result(i, f'{f.t}(' + ', '.join(ar) + ')', None)
    # ---- conditions
    def cond(s, cc):
        f = s.F
        if not f: return f'flag_{cc}'
        k, a, b = f
        if k == 'txt': return a if cc != 'inv' else a
        if k == 'fcmp': return f'{par(s.asfloat(a).t)} {FCOND.get(cc, cc)} {par(s.asfloat(b).t)}'
        if k == 'tst':
            t = f'({par(a.t)} & {par(b.t)})' if a.t != b.t else par(a.t)
            return f'{t} {COND.get(cc, cc)} 0'
        ta = a.ty
        op = COND.get(cc, cc)
        bt = s.show(b, a.ty) if a.ty and g.tkind(a.ty)[0] != 0xc else s.show(b)
        at = s.show(a, b.ty) if b.ty and a.k == 'num' else a.t
        if num(b) == 0 and a.ty and not isval(a.ty): bt = 'null'
        return f'{par(at)} {op} {par(bt)}'
    def ccmp(s, cc, k, a, b, nzcv):
        c = s.cond(cc); s.F = ('cc', (c, k, a, b, nzcv), None)
    # ---- one block
    def run(s, x):
        b = s.B[x]; s.lines = []; s.maybe = []; s.F = None
        for i in range(b['s'], b['e']):
            I = s.ins[i]; m = I.mnemonic; ops = I.operands; n = [I.reg_name(o.reg) if o.type == A.ARM64_OP_REG else None for o in ops]
            last = i == b['e'] - 1
            if last and b['term'] in ('jmp', 'check', 'init'): break
            if m in ('nop', 'paciasp', 'dmb'): continue
            if last and b['term'] == 'cond': s.branch(i, I, m, ops, n, b); break
            if last and b['term'] == 'switch': break
            try: s.step(i, I, m, ops, n)
            except (KeyError, IndexError, struct.error, ValueError, TypeError) as e: s.emit(f'!! {I.address:x} {m} {I.op_str}  ({type(e).__name__} {e})')
        if b['term'] == 'switch':
            br = b['e'] - 1; ix = None
            for j in range(br - 1, max(0, br - 25), -1):
                q = s.ins[j]
                if q.mnemonic == 'cmp': break
            sel = None
            for j in range(b['s'], b['e']):
                mm = re.fullmatch(r'[wx]\d+, \[x\d+, ([wx]\d+).*\]', s.ins[j].op_str)
                if s.ins[j].mnemonic in ('ldrb', 'ldrh', 'ldrsw') and mm: sel = s.selreg.get(j)
            s.emit('switch ' + (sel or '?') + ': ' + ', '.join(f'{n}->{s.lab(s.idx.get(t, -1))}' for n, t in enumerate(s.jt[br])))
        if b['term'] == 'noret':
            pass
    def lab(s, x): return 'L%x' % (s.ins[x].address & 0xfffff) if x >= 0 else 'out'
    def branch(s, i, I, m, ops, n, b):
        if m in ('cbz', 'cbnz'):
            e = s.reg(n[0])
            if e.k == 'num': s.F = None; s.taken = (e.x == 0) == (m == 'cbz'); s.br = 'const'; b['const'] = s.taken; return
            z = 'null' if e.ty and not isval(e.ty) else '0'
            if e.ty and g.tkind(e.ty)[0] == 2: c = ('!' if m == 'cbz' else '') + par(e.t)
            else: c = f'{par(e.t)} {"==" if m == "cbz" else "!="} {z}'
        elif m in ('tbz', 'tbnz'):
            e = s.reg(n[0]); bit = ops[1].imm
            if e.k == 'num': b['const'] = ((e.x >> bit & 1) == 0) == (m == 'tbz'); return
            if bit == 0 and (e.ty and g.tkind(e.ty)[0] == 2 or e.k == 'bool' or True): c = ('!' if m == 'tbz' else '') + par(e.t)
            elif bit in (31, 63): c = f'{par(e.t)} {">=" if m == "tbz" else "<"} 0'
            else: c = f'{par(e.t)} bit{bit} {"clear" if m == "tbz" else "set"}'
        else: c = s.condx(m[2:])
        b['c'] = c
    def condx(s, cc):
        if s.F and s.F[0] == 'cc':
            c, k, a, bb, nz = s.F[1]; s.F = (k, a, bb); inner = s.cond(cc)
            N, Z, C, V = nz >> 3 & 1, nz >> 2 & 1, nz >> 1 & 1, nz & 1
            no = {'eq': Z, 'ne': not Z, 'lt': N != V, 'ge': N == V, 'gt': not Z and N == V, 'le': Z or N != V, 'mi': N, 'pl': not N, 'hi': C and not Z, 'ls': not C or Z, 'hs': C, 'lo': not C}[cc]
            return f'({c}) && ({inner})' if not no else f'!({c}) || ({inner})'
        return s.cond(cc)
    def step(s, i, I, m, ops, n):
        def W(k, e):
            if regkey(n[k]) == 'zr': return
            if len(e.t) > 64 and e.k == '' and m not in ('ldr', 'ldp', 'mov'):
                s.tn += 1; s.emit(f't{s.tn} = {e.t}'); e = E('t%d' % s.tn, e.ty)
            s.R[regkey(n[k])] = e
        def V(k):
            o = ops[k]
            if o.type == A.ARM64_OP_IMM:
                v = o.imm << (o.shift.value if o.shift.type else 0); return mk(v)
            if o.type == A.ARM64_OP_FP: return E(fl(struct.unpack('<I', struct.pack('<f', o.fp))[0]))
            e = s.reg(n[k])
            if o.shift.type == A.ARM64_SFT_LSL and o.shift.value: return E(f'({par(e.t)} << {o.shift.value})', None, '', None, e.v)
            if o.shift.type and o.shift.value: return E(f'({par(e.t)} >> {o.shift.value})', None, '', None, e.v)
            return e
        def bad(): s.emit(f'!! {I.address:x} {m} {I.op_str}')
        def setb(b, off, ix, ops):
            """pre and post indexing"""
            if I.writeback:
                mo = next(k for k, o in enumerate(ops) if o.type == A.ARM64_OP_MEM); r = md_reg(ops[mo].mem.base)
                post = len(ops) > mo + 1 and ops[mo + 1].type == A.ARM64_OP_IMM
                d = ops[mo + 1].imm if post else ops[mo].mem.disp
                if r == 'sp': s.spoff += d
                else: s.R[regkey(r)] = s.plus(b, d)
        if m in ('ldr', 'ldur', 'ldrb', 'ldurb', 'ldrh', 'ldurh', 'ldrsw', 'ldursw', 'ldrsb', 'ldrsh'):
            w = {'ldrb': 1, 'ldurb': 1, 'ldrh': 2, 'ldurh': 2, 'ldrsw': 4, 'ldursw': 4, 'ldrsb': 1, 'ldrsh': 2}.get(m, width(n[0]))
            if ops[1].type == A.ARM64_OP_IMM: b, off, ix = mk(ops[1].imm), 0, None
            else: b, off, ix = s.addr(ops[1])
            if ops[1].type == A.ARM64_OP_MEM and ops[1].mem.index: s.selreg[i] = s.reg(md_reg(ops[1].mem.index)).t
            post = I.writeback and len(ops) > 2
            e = s.deref(b, 0 if post else off, ix, w, n[0][0] in 'sdqv')
            if e.x and isinstance(e.x, tuple) and e.x[0] == 'whole' and n[0][0] in 'dq' and w > 4: e = E(e.x[1], e.x[2], 'vec2', None, True)
            if n[0][0] == 'x' and e.x and isinstance(e.x, tuple) and e.x[0] == 'whole': e = E(e.x[1], e.x[2], '', None, True)
            W(0, e); setb(b, off, ix, ops); return
        if m in ('ldp',):
            w = width(n[0]); b, off, ix = s.addr(ops[2]); post = I.writeback and len(ops) > 3
            o = 0 if post else off
            e1 = s.deref(b, o, ix, w, n[0][0] in 'sdqv'); e2 = s.deref(b, o + w, ix, w, n[0][0] in 'sdqv')
            fixv = lambda e: E(e.x[1], e.x[2], 'vec2', None, True) if e.x and isinstance(e.x, tuple) and e.x[0] == 'whole' and n[0][0] in 'dq' else e
            W(0, fixv(e1)); W(1, fixv(e2)); setb(b, off, ix, ops); return
        if m in ('str', 'stur', 'strb', 'sturb', 'strh', 'sturh'):
            w = {'strb': 1, 'sturb': 1, 'strh': 2, 'sturh': 2}.get(m, width(n[0])); b, off, ix = s.addr(ops[1]); post = I.writeback and len(ops) > 2
            val = s.reg(n[0])
            if i in s.saves: s.saves.discard(i); s.S[b.x + (0 if post else off)] = E('saved', None, 'saved'); setb(b, off, ix, ops); return
            s.store(i, b, 0 if post else off, ix, val, w, n[0][0] in 'sdqv'); setb(b, off, ix, ops); return
        if m == 'stp':
            w = width(n[0]); b, off, ix = s.addr(ops[2]); post = I.writeback and len(ops) > 3; o = 0 if post else off
            if i in s.saves: s.S[b.x + o] = s.S[b.x + o + w] = E('saved', None, 'saved'); setb(b, off, ix, ops); return
            v1, v2 = s.reg(n[0]), s.reg(n[1])
            s.store(i, b, o, ix, v1, w, n[0][0] in 'sdqv'); s.store(i, b, o + w, ix, v2, w, n[0][0] in 'sdqv'); setb(b, off, ix, ops); return
        if m == 'bl': s.docall(i, ops[0].imm); return
        if m == 'blr': s.callreg(i, n[0]); return
        if m == 'b': s.tail(i, ops[0].imm); return
        if m == 'br': s.callreg(i, n[0]); s.emit('return'); return
        if m == 'ret': s.ret(); return
        if m in ('adrp', 'adr'): W(0, mk(ops[1].imm)); return
        if m in ('mov', 'movz'):
            if ops[0].type == A.ARM64_OP_REG and ops[1].type == A.ARM64_OP_REG and n[1] == 'sp': W(0, E('&sp%x' % s.spoff, None, 'spaddr', s.spoff)); return
            if n[0].startswith('v') and ops[0].vector_index not in (-1, None): bad(); return
            W(0, V(1)); return
        if m == 'movn': W(0, mk(~(ops[1].imm << ops[1].shift.value))); return
        if m == 'movk':
            e = s.reg(n[0]); sh = ops[1].shift.value if ops[1].shift.type else 0; v = num(e)
            W(0, mk((v & ~(0xffff << sh)) | ops[1].imm << sh) if v is not None else E(f'movk({e.t},{ops[1].imm:#x}<<{sh})')); return
        if m == 'movi':
            v = ops[1].imm << (ops[1].shift.value if ops[1].shift.type else 0)
            W(0, E('(0,0,0,0)', None, 'num', 0) if v == 0 else E(fl(v)) if re.search(r'\.[24]s,', I.op_str) else mk(v)); return
        if m == 'fmov': W(0, V(1)); return
        if m in ('add', 'sub', 'subs', 'adds'):
            if len(ops) < 3: bad(); return
            if n[1] == 'sp':
                d = ops[2].imm << (ops[2].shift.value if ops[2].shift.type else 0); d = -d if m == 'sub' else d
                if n[0] == 'sp': s.spoff += d
                else: W(0, E('&sp%x' % (s.spoff + d), None, 'spaddr', s.spoff + d))
                return
            a, b = V(1), V(2)
            if m[-1] == 's': s.F = ('cmp', a, b)
            if ops[2].type == A.ARM64_OP_IMM: W(0, s.plus(a, b.x if m[:3] == 'add' else -b.x)); return
            if m == 'add' and a.k in ('', 'items') and a.ty and n[0][0] == 'x' and (a.k == 'items' or g.tkind(a.ty)[0] == 0x1d):
                e = s.reg(n[2]); sc = 1 << (ops[2].shift.value if ops[2].shift.type else 0); W(0, E(f'&{par(a.t)}[{e.t}]', None, 'elem', (a, 0, e, sc))); return
            if num(a) is not None and num(b) is not None: W(0, mk(a.x + b.x if m[:3] == 'add' else a.x - b.x)); return
            W(0, E(f'{par(a.t)} {"+" if m[:3] == "add" else "-"} {par(b.t)}', None, '', None, a.v or b.v)); return
        if m in ('cmp', 'fcmp', 'tst', 'cmn'):
            a, b = V(0), V(1) if len(ops) > 1 else mk(0)
            if m == 'cmn': b = mk(-b.x) if num(b) is not None else E(f'-{par(b.t)}'); m = 'cmp'
            s.F = (m, a, b); return
        if m in ('ccmp', 'fccmp'): s.F = ('cc', (s.condx(CC[I.cc]), m[1:] if m == 'ccmp' else 'fcmp', V(0), V(1), ops[2].imm), None); return
        if m in ('csel', 'fcsel', 'csinc', 'csneg', 'csinv'):
            c = s.condx(CC[I.cc]); a, b = V(1), V(2); f = m == 'fcsel'
            if f: a, b = s.asfloat(a, width(n[0])), s.asfloat(b, width(n[0]))
            bt = {'csel': b.t, 'fcsel': b.t, 'csinc': f'{par(b.t)} + 1', 'csneg': f'-{par(b.t)}', 'csinv': f'~{par(b.t)}'}[m]
            W(0, E(f'({c} ? {a.t} : {bt})', a.ty if a.ty else b.ty, '', None, a.v or b.v or '.' in c)); return
        if m in ('cset', 'csetm'): c = s.condx(CC[I.cc]); W(0, E(f'({c})', None, 'bool' if False else '', None, '.' in c or '[' in c)); return
        if m in ('cinc', 'cneg'): c = s.condx(CC[I.cc]); a = V(1); W(0, E(f'({c} ? {par(a.t)}{" + 1" if m == "cinc" else " neg"} : {a.t})', None, '', None, True)); return
        BIN = {'mul': '*', 'and': '&', 'orr': '|', 'eor': '^', 'bic': '&~', 'orn': '|~', 'lsl': '<<', 'lsr': '>>>', 'asr': '>>', 'sdiv': '/', 'udiv': '/u', 'fadd': '+', 'fsub': '-', 'fmul': '*', 'fdiv': '/', 'ands': '&'}
        if m in BIN:
            a, b = V(1), V(2)
            if m == 'ands': s.F = ('tst', a, b)
            if m[0] == 'f': a, b = s.asfloat(a, width(n[0])), s.asfloat(b, width(n[0]))
            if m == 'and' and num(b) in (0xffffffff, 1) : W(0, E(a.t, a.ty, a.k, a.x, a.v)); return
            W(0, E(f'{par(a.t)} {BIN[m]} {par(b.t)}', None, '', None, a.v or b.v)); return
        if m in ('sxtw', 'uxtw', 'sxtb', 'uxtb', 'sxth', 'uxth'): W(0, V(1)); return
        if m in ('ubfx', 'sbfx', 'ubfiz', 'sbfiz', 'lsl'): a = V(1); W(0, E(f'{m}({a.t},{ops[2].imm},{ops[3].imm})', None, '', None, a.v)); return
        UN = {'fneg': '-{}', 'neg': '-{}', 'mvn': '~{}', 'fabs': 'Abs({})', 'fsqrt': 'Sqrt({})', 'scvtf': '(float){}', 'ucvtf': '(float)(uint){}', 'fcvtzs': '(int){}', 'fcvtzu': '(uint){}',
              'frintp': 'Ceil({})', 'frintm': 'Floor({})', 'frintx': 'Rint({})', 'frintn': 'RoundEven({})', 'frintz': 'Trunc({})', 'fcvtps': '(int)Ceil({})', 'fcvtms': '(int)Floor({})', 'fcvt': '(' + ('double' if n and n[0] and n[0][0] == 'd' else 'float') + '){}'}
        if m in UN:
            a = V(1)
            if m[0] == 'f': a = s.asfloat(a, width(n[1]))
            W(0, E(UN[m].format(par(a.t)), None, '', None, a.v)); return
        TRI = {'fmadd': '{a} * {b} + {c}', 'fmsub': '{c} - {a} * {b}', 'fnmadd': '-({a} * {b}) - {c}', 'fnmsub': '{a} * {b} - {c}', 'madd': '{c} + {a} * {b}', 'msub': '{c} - {a} * {b}', 'smaddl': '{c} + {a} * {b}', 'umaddl': '{c} + {a} * {b}'}
        if m in TRI:
            a, b, c = V(1), V(2), V(3)
            if m[0] == 'f': a, b, c = map(s.asfloat, (a, b, c))
            if m in ('madd', 'smaddl', 'umaddl') and c.ty and c.k in ('', 'items') and num(b) and (c.k == 'items' or g.tkind(c.ty)[0] == 0x1d): W(0, E(f'&{par(c.t)}[{a.t}]', None, 'elem', (c, 0, a, b.x))); return
            W(0, E(TRI[m].format(a=par(a.t), b=par(b.t), c=par(c.t)), None, '', None, a.v or b.v or c.v)); return
        if m in ('fnmul', 'fabd', 'fmax', 'fmin', 'fmaxnm', 'fminnm', 'smull', 'umull'):
            a, b = V(1), V(2)
            if m[0] == 'f': a, b = s.asfloat(a), s.asfloat(b)
            W(0, E({'fnmul': '-({} * {})', 'fabd': 'Abs({} - {})', 'smull': '{} * {}', 'umull': '{} * {}'}.get(m, m + '({}, {})').format(par(a.t), par(b.t)), None, '', None, a.v or b.v)); return
        bad()
        for r in s.rw(i)[1]: s.R[r] = E(f'<{m}>')
    def plus(s, a, d):
        if a.k == 'num': return mk(a.x + d)
        if a.k in ('sp', 'spaddr'): return E('&sp%x' % (a.x + d), None, 'spaddr', a.x + d)
        if a.k == 'addr': b, o, t = a.x; return E(f'&{b.t}+{o + d:#x}', None, 'addr', (b, o + d, t)) if o + d else b
        if a.k == 'elem': r, o, e, sc = a.x; return E(a.t, None, 'elem', (r, o + d, e, sc))
        if a.ty and not (isval(a.ty) and a.k != 'ref'):
            q = field_at(a.ty, d, a.k == 'ref') if a.k != 'items' else None
            return E(f'&{par(a.t)}{q[0]}' if q else f'&{par(a.t)}+{d:#x}', None, 'addr', (a, d, None), a.v)
        if d == 0: return a
        return E(f'{par(a.t)} {"+" if d > 0 else "-"} {abs(d) if abs(d) < 4096 else hex(abs(d))}', a.ty if a.ty and g.tkind(a.ty)[0] == 8 else None, '', None, a.v)
    def tail(s, i, a):
        if a in SKIP: s.emit('return'); return
        s.liveat[i] = set(s.retregs()); L0 = len(s.lines); s.docall(i, a); s.ret()
    def ret(s):
        ta = g.typetab[g.meths[s.k][2]]; k = g.tkind(ta)[0]
        if k == 1: s.emit('return'); return
        h = hfa(ta)
        if h:
            es = [s.asfloat(s.R.get('v%d' % n) or E('?')) for n in range(len(h))]
            s.emit('return ' + (es[0].t if len(h) == 1 else f'{g.tname_at(ta)}(' + ', '.join(e.t for e in es) + ')')); return
        e = s.R.get('x0') or E('?'); s.emit('return ' + s.show(e, ta))
    def go(s):
        s.analyse(); M = g.meths[s.k]; s.R = {}; s.S = {}; s.spoff = 0; s.selreg = {}
        s.saves = set()
        for i in range(0, min(40, len(s.ins))):
            I = s.ins[i]
            if I.mnemonic in ('stp', 'str') and '[sp' in I.op_str:
                rr = [q.strip() for q in I.op_str.split('[')[0].split(',') if q.strip()]
                if all(re.fullmatch(r'x(19|2\d|30)|d(8|9|1[0-5])', q) for q in rr) and not any(set(map(regkey, rr)) & s.rw(j)[1] for j in range(i)): s.saves.add(i)
        plan, _ = s.layout(s.static, g.margs(s.k))
        for n, rr, t, h in plan:
            if int(rr[0][1:]) >= 8: continue
            if n == 'this' and not s.static and t is None:
                s.R['x0'] = E('this', s.decl, 'ref' if resolve(s.decl)[0] in VALUETYPE else ''); continue
            if h and h != 'ptr':
                for r, q in zip(rr, h): s.R[r] = E(n + q, t if not q else None)
            elif len(rr) == 2: s.R[rr[0]] = E(n + '.lo'); s.R[rr[1]] = E(n + '.hi')
            else: s.R[rr[0]] = E(n, t, 'ref' if h == 'ptr' or (t and g.u(t + 8) >> 29 & 1) else '')
        out = {}; res = {}; phin = {}; order = s.order; k = 0
        for x in order:
            for r in s.phi[x]: k += 1; phin[x, r] = f'{r}_{k}' if False else f'p{k}'
        start = (dict(s.R), {}, 0); phity = {}
        for rnd in (0, 1, 2):
            s.tn = 0
            for x in order:
                b = s.B[x]; ps = [p for p in b['pred'] if p in out]
                if x == 0: s.R, s.S, s.spoff = dict(start[0]), {}, 0
                elif ps:
                    s.R = dict(out[ps[0]][0]); s.S = dict(out[ps[0]][1]); s.spoff = out[ps[0]][2]
                    for p in ps[1:]:
                        o = out[p]
                        for q in list(s.S):
                            if q not in o[1] or o[1][q].t != s.S[q].t: s.S.pop(q)
                        for r in list(s.R):
                            if r not in o[0]: s.R.pop(r)
                else: continue
                if len(b['pred']) > len(ps) or rnd and any(p >= x for p in b['pred']): s.S = {q: e for q, e in s.S.items() if e.k == 'saved'}
                for r in s.phi[x]:
                    es = [out[p][0].get(r) for p in b['pred'] if p in out] if x else [None]
                    s.R[r] = es[0] if es[0] and all(e and (e.t, e.k, e.ty) == (es[0].t, es[0].k, es[0].ty) for e in es) and (es[0].k in ('statics', 'class', 'klass', 'slot', 'token', 'addr', 'num', 'spaddr', 'str') or rnd == 2 and re.fullmatch('t\\d+|p\\d+|this', es[0].t)) and all(p in out for p in b['pred']) else E(phin[x, r], phity.get((x, r)))
                s.taken = None; s.run(x); res[x] = s.lines; out[x] = (s.R, s.S, s.spoff)
                for q in b['suc']:
                    for r in s.phi.get(q, []):
                        e = s.R.get(r)
                        if e and e.ty and (e.k in ('', 'items')) and (q, r) not in phity: phity[q, r] = e.ty
        # text
        T = [f'{"static " if s.static else ""}{g.tname(M[2])} {g.mname(s.k)}({", ".join(g.tname_at(t) + " " + n for n, t in g.margs(s.k))})   // {s.a:#x}']
        jumped = set()
        for x in order:
            b = s.B[x]
            if b['term'] == 'cond':
                if 'const' in b: jumped.add(b['tgt'] if b['const'] else b['nxt'])
                else: jumped |= {b['tgt'], b['nxt']}
            elif b['term'] == 'switch': jumped |= set(b['suc'])
            else: jumped |= set(b['suc'])
        reach = {0}; st = [0]
        while st:
            b = s.B[st.pop()]; su = b['suc']
            if 'const' in b: su = [b['tgt'] if b['const'] else b['nxt']]
            for q in su:
                if q not in reach: reach.add(q); st.append(q)
        order = [x for x in order if x in reach]; ref = set(); body = []
        def phis(x, q):
            r = []
            for rg in s.phi.get(q, []):
                e = out[x][0].get(rg); n = phin[q, rg]
                if e and e.t != n and rg in s.live[q]: r.append(f'{n} = {s.show(e, phity.get((q, rg)))}')
            return r
        for j, x in enumerate(order):
            b = s.B[x]; nx = order[j + 1] if j + 1 < len(order) else None; L = list(res.get(x, ['(not reached)']))
            def goto(q):
                if q in s.B and q != nx and s.B[q]['e'] - q <= 12 and s.B[q]['term'] == 'ret' and not s.phi.get(q) and len(res.get(q, [])) == 1: return res[q][0]
                ref.add(q); return 'goto ' + s.lab(q)
            su = b['suc']
            if b['term'] == 'cond' and 'const' in b: su = [b['tgt'] if b['const'] else b['nxt']]
            if b['term'] == 'cond' and 'const' not in b:
                c = b.get('c', '?'); f1 = phis(x, b['tgt']); f2 = phis(x, b['nxt'])
                L.append(f'if ({c}) ' + ('{ ' + '; '.join(f1 + [goto(b["tgt"])]) + ' }' if f1 else goto(b['tgt']))); L += f2
                if b['nxt'] != nx: L.append(goto(b['nxt']))
            elif b['term'] == 'switch':
                for q in su:
                    f = phis(x, q)
                    if f: L.append(f'  [{s.lab(q)}: {"; ".join(f)}]')
                    ref.add(q)
            elif su:
                L += phis(x, su[0])
                if su[0] != nx: L.append(goto(su[0]))
            body.append((x, L))
        for x, L in body:
            if x in ref: T.append(f' {s.lab(x)}:')
            T += ['  ' + l for j, l in enumerate(L) if not (j and l == 'return' and L[j - 1].startswith(('return', 'goto')))]
        return '\n'.join(T)

md_reg = lambda r: md_name(r)
_probe = list(md.disasm(b'\x1f\x20\x03\xd5', 0))[0]
def md_name(r): return _probe.reg_name(r)
def enumname(t, v):
    for f, (n, ta, o, st, li, fi) in enumerate(fields(t)):
        if li and fi in g.fdef:
            d = g.fdef[fi][1]; p = g.h[18] + d; q = g.m[p]
            # enum constants are stored as compressed ints (zigzag)
            if q < 0x80: u = q
            elif q < 0xc0: u = (q & 0x3f) << 8 | g.m[p + 1]
            elif q < 0xf0: u = (q & 0x1f) << 24 | g.m[p + 1] << 16 | g.m[p + 2] << 8 | g.m[p + 3]
            else: u = 0xffffffff
            if (u >> 1 ^ -(u & 1)) == v: return f'{g.tdname(t)}.{n}'
    return f'({g.tdname(t)}){v}'

def attributes():
    """token -> attribute class names, for the game's own assembly"""
    im = next(q for q in g.imgs if g.s(q[0]) == 'Assembly-CSharp.dll'); r = {}; base, rng = g.h[50], g.h[52]
    def cu(p):
        q = g.m[p]
        if q < 0x80: return q, p + 1
        if q < 0xc0: return (q & 0x3f) << 8 | g.m[p + 1], p + 2
        return (q & 0x1f) << 24 | g.m[p + 1] << 16 | g.m[p + 2] << 8 | g.m[p + 3], p + 4
    for k in range(im[8], im[8] + im[9]):
        tok, o = struct.unpack_from('<II', g.m, rng + 8 * k); n, p = cu(base + o)
        r[tok] = [g.tdname(g.meths[struct.unpack_from('<I', g.m, p + 4 * j)[0]][1]).removesuffix('Attribute') for j in range(n)]
    return r
ATTR = attributes(); HIDE = {'CompilerGenerated', 'DebuggerBrowsable', 'DebuggerHidden', 'IteratorStateMachine', 'IsReadOnly', 'NullableContext', 'Nullable', 'RefSafetyRules'}
ACC = {1: 'private ', 2: 'private protected ', 3: 'internal ', 4: 'protected ', 5: 'protected internal ', 6: 'public '}
def marks(tok): return ''.join(f'[{a}] ' for a in ATTR.get(tok, []) if a not in HIDE)
SKIPPED = ('System.IDisposable.Dispose', 'System.Collections.IEnumerator.Reset', 'BeginInvoke', 'EndInvoke')
def listing(t):
    nm = g.tdname(t, True); T = g.types[t]
    L = [f'#### {marks(T[25])}class {nm} : {g.tname(T[4]) if T[4] >= 0 else ""}   (typedef {t})']
    for n, ta, o, st, li, f in fields(t):
        v = ''
        if li and f in g.fdef and g.tkind(g.typetab[g.fdef[f][0]])[0] in (8, 9) or li and t in ENUMS: v = ' = ' + str(const(f))
        L.append(f'  {marks(g.fields[f][2])}{ACC.get(g.u(ta + 8) & 7, "")}{"static " if st else ""}{"const " if li else ""}{g.tname_at(ta)} {n};{v}   // {o:#x}')
    if T[4] >= 0 and g.tname(T[4]) == 'MulticastDelegate':
        k = next(k for k in range(T[9], T[9] + T[16]) if g.s(g.meths[k][0]) == 'Invoke')
        return L[0] + f'\n  delegate {g.tname(g.meths[k][2])} ({", ".join(g.tname_at(x) + " " + q for q, x in g.margs(k))})\n'
    for k in range(T[9], T[9] + T[16]) if T[16] else ():
        a = g.maddr[k]; n = g.s(g.meths[k][0])
        if not a or n in SKIPPED or n.endswith('get_Current') or n == '.ctor' and '>d__' in nm: continue
        if g.tname(g.meths[k][2]) == 'IEnumerator' and g.end(a) - a <= 0x90:
            L.append(f'{marks(g.meths[k][6])}{ACC.get(g.meths[k][7] & 7, "")}{"virtual " if g.meths[k][7] & 0x140 == 0x140 else "override " if g.meths[k][7] & 0x40 else ""}IEnumerator {g.mname(k)}({", ".join(g.tname_at(x) + " " + q for q, x in g.margs(k))})   // starts its coroutine, {a:#x}'); continue
        try:
            L.append(marks(g.meths[k][6]) + ACC.get(g.meths[k][7] & 7, '') + ('virtual ' if g.meths[k][7] & 0x140 == 0x140 else 'override ' if g.meths[k][7] & 0x40 else '') + Func(a, k).go())
        except Exception as e: L.append(f'{g.mname(k)}   // {a:#x} FAILED {type(e).__name__} {e}')
    return '\n'.join(L) + '\n'
def const(f):
    p = g.h[18] + g.fdef[f][1]; q = g.m[p]
    u = q if q < 0x80 else (q & 0x3f) << 8 | g.m[p + 1] if q < 0xc0 else (q & 0x1f) << 24 | g.m[p + 1] << 16 | g.m[p + 2] << 8 | g.m[p + 3] if q < 0xf0 else 0xffffffff
    return (u >> 1) ^ -(u & 1)
if __name__ == '__main__':
    mine = [t for t in range(len(g.types)) if g.img_of[t] == 'Assembly-CSharp.dll' and g.tdname(t) != '<Module>']
    if len(sys.argv) > 1:
        for t in mine:
            if re.search(sys.argv[1], g.tdname(t, True)): print(listing(t))
    else:
        # nested classes go into the file of the class around them
        files = {}
        for t in sorted(mine, key=lambda t: g.tdname(t).count('.')): files.setdefault(g.tdname(t).split('.')[0], []).append(listing(t))
        os.makedirs(ROOT + '/analysis', exist_ok=True)
        for n, L in files.items():
            with open(f'{ROOT}/analysis/{re.sub(r"[<>`]", "_", n)}.txt', 'w', encoding='utf8', newline='\n') as f: f.write('\n'.join(L))
        txt = ''.join('\n'.join(L) for L in files.values())
        print('classes', len(mine), 'files', len(files), 'failed methods', txt.count(' FAILED '), 'not understood', txt.count('!! '))
