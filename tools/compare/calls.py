"""Compares what each original method calls and which texts it uses with the compiled C#."""
import os, sys
sys.dont_write_bytecode = True
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))).replace(os.sep, '/')
S = R + '/build/compare/'; sys.argv = ['x']; sys.path.insert(0, R + '/tools')
import sys,re,capstone
from collections import Counter,defaultdict
import decompile as D
g=D.g; md=capstone.Cs(capstone.CS_ARCH_ARM64,capstone.CS_MODE_ARM)
def norm(n):
    n=n.replace('`1','').replace('`2','')
    # generics out, but keep <X>d__ and <X>b__
    while True:
        m=re.sub(r'(?<=[\w\]])<[^<>]*>','',n)
        if m==n: break
        n=m
    n=n.replace('Object.','object.') if n.startswith('Object..ctor') else n
    return n
mine={}; cur=None
for l in open(S+'mine_il.txt',encoding='utf8').read().split('\n'):
    if l.startswith('== '): cur=mine.setdefault(re.sub(r'\?(?=[,)])','',l[3:].replace('`1','')),[]); continue
    if l and cur is not None: cur.append(l)
def slotval(a):
    try: return g.usage(g.q(g.q(a)))
    except Exception: return None
miss=[];extra=[];mstr=[];xstr=[]
for t,T in enumerate(g.types):
    if g.img_of[t]!='Assembly-CSharp.dll' or not T[16]: continue
    n=g.tdname(t)
    if 'PrivateImpl' in n or 'UnitySource' in n or n=='<Module>': continue
    for k in range(T[9],T[9]+T[16]):
        a=g.maddr[k]; M=g.meths[k]
        if not a: continue
        key=f'{n}.{g.s(M[0])}({", ".join(f"{g.tname_at(x)} {q}" for q,x in g.margs(k))})'
        if key not in mine: print('no such method in mine:',key); continue
        e=g.end(a); adrp={}; calls=Counter(); strs=set(); pre=set(); names=defaultdict(set)
        code=list(md.disasm(bytes(g.so[g.off(a):g.off(a)+e-a]),a))
        for at,ins in enumerate(code):
            o=ins.op_str
            if ins.mnemonic=='adrp': r,v=o.split(', '); adrp[r]=int(v[1:],16)
            elif ins.mnemonic=='ldr' and '[' in o:
                m=re.match(r'(\w+), \[(\w+)(?:, #(0x[0-9a-f]+|\d+))?\]$',o)
                # a slot loaded only for the start-up call at the top of a method is not a use of the text
                if m and m[2] in adrp:
                    u=slotval(adrp[m[2]]+int(m[3] or '0',0))
                    if u and u[0]=='str': (pre if code[at+1].mnemonic=='bl' and code[at+1].op_str=='#0xbf5494' else strs).add(u[1].replace('\\n','\n'))
            elif ins.mnemonic in('bl','b') and o.startswith('#'):
                q=int(o[1:],16)
                if a<=q<e: continue
                r=[norm(g.mname(i) if kk=='m' else g.spname(i)) for kk,i in g.at.get(q,[])]
                if r: calls[r[0]]+=1; names[r[0]]|=set(r)
            # a register that is written again no longer holds the address of a slot
            if ins.mnemonic!='adrp' and not ins.mnemonic.startswith(('st','cb','tb','cmp','b')):
                for x in o.split(', ')[:2 if ins.mnemonic=='ldp' else 1]: adrp.pop('x'+x[1:],None)
            if ins.mnemonic in('bl','blr'): [adrp.pop(f'x{x}',None) for x in range(19)]
        L=mine[key]; ic=Counter(norm(x[2:]) if x[0]!='n' else norm(x[2:]) for x in L if x[0] in 'cnp'); st={x[2:].replace('\\n','\n') for x in L if x[0]=='s'}
        allm=set(ic)
        for c,q in calls.items():
            short={y.split('.')[-1] for y in names[c]}
            if not names[c]&allm and not any(z.split('.')[-1] in short for z in allm): miss.append((key.split('(')[0],c))
        flat={y for s_ in names.values() for y in s_}; fs={y.split('.')[-1] for y in flat}
        for c in ic:
            if c not in flat and c.split('.')[-1] not in fs: extra.append((key.split('(')[0],c))
        for x in strs-st: mstr.append((key.split('(')[0],x))
        for x in st-strs-pre: xstr.append((key.split('(')[0],x))
def show(h,L,by=1):
    d=defaultdict(list)
    for a,b in L: d[(a,b)[by]].append((a,b)[1-by])
    print('\n###',h,len(L))
    for k,v in sorted(d.items()): print(repr(k),'<-',', '.join(repr(x) if by==0 else x for x in v[:6]),f'(+{len(v)-6})' if len(v)>6 else '')
show('texts in the original, not in mine',mstr,0); show('texts in mine, not in the original',xstr,0)
show('called by the original, not by mine',miss); 
show('called by mine, not seen in the original (inlined?)',extra)
