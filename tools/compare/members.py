"""Lists every class, field and method of the original with its types, access and parameters."""
import os, sys
sys.dont_write_bytecode = True
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))).replace(os.sep, '/')
S = R + '/build/compare/'; sys.argv = ['x']; sys.path.insert(0, R + '/tools')
import sys,re
import decompile as D
g=D.g; fx=lambda s:re.sub(r'\bT_?\w*\b(?=$)',lambda m:m.group(0),s)
o=[]
for t,T in enumerate(g.types):
    if g.img_of[t]!='Assembly-CSharp.dll': continue
    n=g.tdname(t)
    if n in('<Module>',) or 'PrivateImpl' in n or 'UnitySource' in n or 'Embedded' in n: continue
    o.append(f'T {n} : {g.tname(T[4]) if T[4]>=0 else ""}'+(' serializable' if T[7]&0x2000 else ''))
    for a,ta,_,st,li,f in g.fieldlist(t): o.append(f'F {n}.{a} : {g.tname_at(ta)} {g.u(ta+8)&7} {"static" if st else ""}')
    for k in range(T[9],T[9]+T[16]) if T[16] else ():
        M=g.meths[k]; ps=', '.join(f'{g.tname_at(a)} {q}{"?" if g.u(a+8)&0x10 else ""}' for q,a in g.margs(k))
        o.append(f'M {n}.{g.s(M[0])}({ps}) : {g.tname(M[2])} {M[7]&7} {"static" if M[7]&16 else ""}'+(('virtual' if M[7]&0x100 else 'override') if M[7]&0x40 else ''))
open(S+'orig.txt','w',encoding='utf8').write('\n'.join(x.rstrip() for x in o)+'\n')
