"""Compares the decimal numbers of each method with the listing of the original."""
import os, sys
sys.dont_write_bytecode = True
R = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))).replace(os.sep, '/')
S = R + '/build/compare/'; sys.argv = ['x']; sys.path.insert(0, R + '/tools')
import re,glob,struct
f32=lambda x:struct.unpack('<f',struct.pack('<f',float(x)))[0]
orig={}
for f in glob.glob(R+'/analysis/code/*.txt'):
    cur=None
    for l in open(f,encoding='utf8'):
        m=re.match(r'(?:\[.*?\] )?(?:public |private |protected |internal )?.*? ([\w.<>`]+)\((.*)\)   // 0x',l)
        if m and not l.startswith(' '): cur=orig.setdefault((m[1].replace('`1',''),m[2]),set()); continue
        if cur is not None: cur|={abs(f32(x)) for x in re.findall(r'(?<![\w.])(\d+(?:\.\d+)?(?:e[+-]?\d+)?)f\b',l)}
mine={}; cur=None
for l in open(S+'mine_il.txt',encoding='utf8'):
    if l.startswith('== '):
        m=re.match(r'== (.*?)\((.*)\)$',l.strip()); cur=mine.setdefault((m[1],m[2].replace('?','')),set())
    elif l.startswith('r '): cur.add(abs(f32(l[2:])))
n=0
for k,v in sorted(mine.items()):
    if k not in orig:
        if v: print('not in listing',k,v)
        continue
    a,b=v-orig[k]-{0.0},orig[k]-v-{0.0,1.0}
    n+=1
    if a or b: print(k[0],'only mine',sorted(a),'only original',sorted(b))
print(n,'methods compared')
