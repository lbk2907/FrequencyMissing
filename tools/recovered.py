"""Counts the objects of the original data files and of the recovered Unity project, by Unity class:
py -3 -X utf8 tools\\recovered.py <data folder> <recovered project>"""
import collections, os, re, sys
sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from objects import read, CLASS
data, proj = sys.argv[1:3]
SC = {'level0': 0, 'level1': 1, 'level2': 2, 'level3': 3, 'level4': 4, 'level5': 5}
o = {f: read(os.path.join(data, f)) for f in sorted(os.listdir(data)) if not f.endswith('.resS')}
o = {f: r[3] for f, r in o.items() if r and r[3]}
order = [re.search(r'Scenes/(\w+)\.unity', l)[1] for l in open(os.path.join(proj, 'ProjectSettings/EditorBuildSettings.asset'), encoding='utf8') if '.unity' in l]
print('scenes in build order:', order)
def yaml(p): return collections.Counter(int(m) for m in re.findall(r'^--- !u!(\d+) ', open(p, encoding='utf8', errors='replace').read(), re.M))
nm = lambda k: CLASS.get(k, str(k))
for i, s in enumerate(order):
    a, b = o[f'level{i}'], yaml(os.path.join(proj, 'Assets/Scenes', s + '.unity'))
    d = [f'{nm(k)} {a[k]}->{b[k]}' for k in sorted(set(a) | set(b)) if a[k] != b[k]]
    print(f'level{i} {s}: {sum(a.values())} objects, {sum(b.values())} recovered; different:', ', '.join(d) or 'none')
rest = collections.Counter()
for f, c in o.items():
    if f not in SC: rest += c
got = collections.Counter()
for d, _, fs in os.walk(os.path.join(proj, 'Assets')):
    for f in fs:
        e = os.path.splitext(f)[1]
        if e in ('.asset', '.prefab', '.mat', '.anim', '.controller'): got += yaml(os.path.join(d, f))
        else: got[{'.ogg': 83, '.wav': 83, '.png': 28, '.shader': 48, '.txt': 49, '.json': 49, '.ttf': 128, '.cs': 115}.get(e, 0)] += 1
print('shared files:'); [print(f'  {nm(k)}: {rest[k]} -> {got[k]}') for k in sorted(set(rest) | set(got)) if rest[k] or got[k]]
