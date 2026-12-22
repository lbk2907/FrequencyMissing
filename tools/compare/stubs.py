"""Writes C# stand-ins for the Unity classes the game uses, from the game's own metadata, to compile against."""
import os, sys
sys.dont_write_bytecode = True
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))).replace(os.sep, '/')
S = R + '/build/compare/'; sys.argv = ['x']; sys.path.insert(0, R + '/tools')
import sys, re, glob, struct
import decompile as D
g=D.g; P=struct.unpack_from
MODS={'UnityEngine.%s.dll'%m for m in 'CoreModule AudioModule Physics2DModule AnimationModule IMGUIModule InputLegacyModule UI TextRenderingModule UIModule SharedInternalsModule PhysicsModule'.split()}
props=[P('<5i',g.m,g.h[10]+20*k) for k in range(g.h[11]//20)]
events=[P('<6i',g.m,g.h[8]+24*k) for k in range(g.h[9]//24)]
words=set()
for f in glob.glob(R+'/unity/Assets/Scripts/**/*.cs',recursive=True): words|=set(re.findall(r'[A-Za-z_]\w*',open(f,encoding='utf8').read()))
words.add('Bounds')
KW={'object','string','params','base','event','lock','ref','out','in','is','as','default','operator','this','checked','fixed','internal'}
top={}
for t,T in enumerate(g.types):
    if g.img_of[t] in MODS and T[3]<0: top.setdefault(g.s(T[0]).split('`')[0],t)
full=set(); shells=set(); nested={}
for t,T in enumerate(g.types):
    if g.img_of[t] in MODS and T[3]>=0: nested.setdefault(g.q(g.typetab[T[3]]),[]).append(t)
def outer(t):
    while g.types[t][3]>=0: t=g.q(g.typetab[g.types[t][3]])
    return t
def addfull(t):
    if t in full: return
    full.add(t); T=g.types[t]
    if T[4]>=0:
        k,d=g.tkind(g.typetab[T[4]])
        if k in (0x11,0x12) and g.img_of[d] in MODS: addfull(outer(d))
for w in words:
    if w in top: addfull(top[w])
def refs(a,r):
    k,d=g.tkind(a)
    if k in (0x11,0x12): r.append(d)
    elif k==0x15: refs(g.q(a) and g.q(g.q(a)) and g.q(a),r) if 0 else inst(a,r)
    elif k in (0x1d,0xf): refs(d,r)
    elif k==0x14: refs(g.q(d),r)
    elif k==0x16 or k==0x1b: r.append(-1)
    return r
def inst(a,r):
    d=g.q(a); refs(g.q(d) if False else d,r) if False else None
    ta=g.q(d); r_=refs(ta,[]) if g.has(ta) else []
    r+=r_
    ci=g.q(d+8)
    if ci:
        c=g.q(ci); v=g.q(ci+8)
        for k in range(c): refs(g.q(v+8*k),r)
def ok(types):
    for a in types:
        if '*' in g.tname_at(a): return False
        for d in refs(a,[]):
            if d<0: return False
            m=g.img_of[d]
            if m in MODS: 
                if g.types[d][7]&7 not in (1,2): return False
                shells.add(outer(d))
            elif m not in ('mscorlib.dll','System.dll','System.Core.dll'): return False
            elif g.types[d][7]&7 not in (1,2): return False
    return True
def nm(a):
    s=g.tname_at(a); s=re.sub(r'`\d','',s); return re.sub(r'Nullable<(\w+(?:\.\w+)*)>',r'\1?',s).replace('ref ','')
def ident(n): return '@'+n if n in KW else n
def args(k):
    r=[]; M=g.meths[k]
    for p in range(M[4],M[4]+M[10]):
        n,_,ty=g.params[p]; a=g.typetab[ty]; bits=g.u(a+8); at=bits&0xffff
        s=nm(a); pre=''
        if bits>>29&1: pre='out ' if at&2 and not at&1 else 'ref '
        elif p==M[4]+M[10]-1 and s.endswith('[]') and s in('GUILayoutOption[]','Keyframe[]','Type[]','string[]') and g.s(M[0]) in ('BeginArea','Button','ExpandHeight','BeginHorizontal','BeginVertical','.ctor'): pre='params '
        x=pre+s+' '+ident(g.s(n))
        if at&0x10 and not pre: x+=' = default'
        r.append(x)
    return ', '.join(r)
def gen(c):
    if c<0: return ''
    o,n,ism,st=g.gconts[c]; return '<'+','.join(g.s(g.gpars[st+k][1]) for k in range(n))+'>'
OPS={'op_Implicit':'implicit','op_Explicit':'explicit','op_Addition':'+','op_Subtraction':'-','op_UnaryNegation':'-','op_Multiply':'*','op_Division':'/','op_Equality':'==','op_Inequality':'!=','op_BitwiseOr':'|'}
def isstruct(t): return g.types[t][24]&1
def emit(t,ind,shell):
    T=g.types[t]; name=g.s(T[0]).split('`')[0]; par=g.tname(T[4]) if T[4]>=0 else ''
    if T[7]&7 not in (1,2) or '<' in name: return []
    G=gen(T[6]); L=[]
    if name in ('MonoBehaviour',) : pass
    if par=='Enum':
        mem=[]
        for n,ta,o,st,li,f in g.fieldlist(t):
            if li: mem.append(f'{ident(n)} = {D.const(f)}')
        return [ind+f'public enum {name} {{ {", ".join(mem)} }}']
    if par=='MulticastDelegate':
        k=next(k for k in range(T[9],T[9]+T[16]) if g.s(g.meths[k][0])=='Invoke'); M=g.meths[k]
        if not ok([g.typetab[M[2]]]+[a for _,a in g.margs(k)]): return []
        return [ind+f'public delegate {nm(g.typetab[M[2]])} {name}{G}({args(k)});']
    if T[7]&0x20: return [ind+f'public interface {name}{G} {{ }}']
    st=par=='ValueType'
    stat=T[7]&0x180==0x180
    head=ind+'public '+('static ' if stat else 'abstract ' if T[7]&0x80 else '')+('partial struct ' if st else 'partial class ')+name+G
    if not st and not stat and par not in('object',''):
        k,d=g.tkind(g.typetab[T[4]])
        if k in (0x11,0x12) and (g.img_of[d] in MODS or par in('Attribute','Exception')):
            head+=' : '+par
            if g.img_of[d] in MODS: shells.add(outer(d))
    L.append(head); L.append(ind+'{'); I=ind+'    '
    ctor0=False
    if not shell:
        for n,ta,o,sta,li,f in g.fieldlist(t):
            ac=g.u(ta+8)&7
            if ac!=6 or not ok([ta]): continue
            if li: L.append(I+f'public static readonly {nm(ta)} {ident(n)};')
            else: L.append(I+f'public {"static " if sta else ""}{nm(ta)} {ident(n)};')
        acc=set()
        for k in range(T[17]):
            n,ge,se,_,_=props[T[11]+k]; n=g.s(n)
            ks=[(w,T[9]+q) for w,q in(('get',ge),('set',se)) if q>=0]
            for _,q in ks: acc.add(q)
            ks=[(w,q) for w,q in ks if g.meths[q][7]&7==6]
            if not ks or '.' in n: continue
            w,q=ks[0]; M=g.meths[q]
            ty=g.typetab[M[2]] if w=='get' else g.margs(q)[-1][1]
            if not ok([ty]): continue
            sta='static ' if M[7]&0x10 else ''
            idx=(w=='get' and M[10]==1) or (w=='set' and M[10]==2)
            virt='virtual ' if M[7]&0x140==0x140 and not M[7]&0x20 and not st else 'override ' if 0 else ''
            if M[7]&0x40 and not M[7]&0x100: virt='new ' 
            b=' '.join(w+' { throw null; }' for w,_ in ks)
            if idx: L.append(I+f'public {nm(ty)} this[{nm(g.margs(q)[0][1])} index] {{ {b} }}')
            else: L.append(I+f'public {sta}{virt}{nm(ty)} {ident(n)} {{ {b} }}')
        for k in range(T[19]):
            n,ty,ad,re_,ra,_=events[T[10]+k]
            for q in (ad,re_): acc.add(T[9]+q)
        for k in range(T[9],T[9]+T[16]) if T[16] else ():
            M=g.meths[k]; n=g.s(M[0])
            if k in acc or n=='.cctor' or M[7]&7!=6 or '.' in n[1:] or '<' in n: continue
            if n in('Equals','GetHashCode','ToString','Finalize','CompareTo') : continue
            if not ok([g.typetab[M[2]]]+[a for _,a in g.margs(k)]): continue
            rt=nm(g.typetab[M[2]]); A=args(k)
            if n=='.ctor':
                if not A: ctor0=True
                if st and not A: continue
                L.append(I+f'public {name}({A}) {{ throw null; }}'); continue
            if n.startswith('op_'):
                o=OPS[n]
                L.append(I+(f'public static {o} operator {rt}({A})' if o in('implicit','explicit') else f'public static {rt} operator {o}({A})')+' { throw null; }'); continue
            L.append(I+f'public {"static " if M[7]&16 else ""}{rt} {n}{gen(M[5])}({A}) {{ throw null; }}')
        for q in nested.get(t,()): L+=emit(q,I,False)
    else:
        for q in nested.get(t,()): L+=emit(q,I,True)
    if not st and not stat and not ctor0: L.append(I+f'protected {name}() {{ }}' if not any(re.match(rf'\s*public {name}\(\)',x) for x in L) else '')
    L.append(ind+'}'); return L
out=[]; done=set(); full={t for t in full}
def put(t,shell):
    ns=g.s(g.types[t][1]); b=emit(t,'    ' if ns else '',shell)
    if ns: b=['namespace '+ns,'{']+b+['}']
    out.extend(b); done.add(t)
for t in sorted(full): put(t,False)
while shells-done:
    for t in sorted(shells-done): put(t,True)
open(S+'stubs.cs','w',encoding='utf8').write('#pragma warning disable\nusing System;\nusing System.Collections;\nusing System.Collections.Generic;\nusing UnityEngine;\nusing UnityEngine.UI;\nusing UnityEngine.EventSystems;\nusing UnityEngine.Events;\nusing UnityEngine.Audio;\nusing Unity.IntegerTime;\nusing System.Threading;\nusing Object = UnityEngine.Object;\n'.replace('using UnityEngine.EventSystems;\n','using UnityEngine.EventSystems;\n')+'\n'.join(x for x in out if x)+'\n')
open(S+'stubs.cs','a',encoding='utf8').write('namespace UnityEngine { public class SleepTimeout { public const int NeverSleep = -1; public const int SystemSetting = -2; } }\n')
print(len(full), 'Unity classes in full,', len(done) - len(full), 'as names only')
