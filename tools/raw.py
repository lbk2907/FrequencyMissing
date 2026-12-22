"""The original machine code of a method, with the names of what it calls:
py -3 -X utf8 tools\\raw.py 0xce6438 [0xfrom-0xto] ...   a method's address, or a part of one"""
import os, sys
sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from il2cpp import *
import capstone
g = load(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); md = capstone.Cs(capstone.CS_ARCH_ARM64, capstone.CS_MODE_ARM)

def name(a):
    r = [g.mname(i) if k == 'm' else g.spname(i) for k, i in g.at.get(a, [])[:2]]
    return ' | '.join(r) or g.syms.get(a, '')

for x in sys.argv[1:]:
    a, _, e = x.partition('-'); a = int(a, 16); e = int(e, 16) if e else g.end(a); print('==', name(a))
    for ins in md.disasm(bytes(g.so[g.off(a):g.off(a) + e - a]), a):
        t = name(int(ins.op_str[1:], 16)) if ins.mnemonic in ('bl', 'b') else ''
        print(f'{ins.address:x} {ins.mnemonic} {ins.op_str}' + (f'   ; {t}' if t else ''))
