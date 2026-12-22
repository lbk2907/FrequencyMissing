"""Puts the Unity project together from what AssetRipper recovered and the rewritten C#:
py -3 -X utf8 tools\\assemble.py <recovered project> [<Unity editor folder>]
The C# is never changed; it only gets the .meta files that connect it with the scenes. With the editor folder given,
the parts of Unity's own interface package (Image, Text...) are connected too. It can be run again at any time."""
import collections, glob, json, os, re, shutil, sys
from concurrent.futures import ThreadPoolExecutor
R = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); src = os.path.abspath(sys.argv[1]); dst = os.path.join(R, 'unity')
CODE = os.path.join('Scripts', 'Assembly-CSharp')
def put(p, s):
    with open(p + '.new', 'w', encoding='utf8', newline='\n') as f: f.write(s)
    os.replace(p + '.new', p)
def text(p): return open(p, encoding='utf8').read()
def one(job):
    """makes one file of the project; a file that is already right is left alone, so a second run is quick"""
    a, b, kind = job; data = open(a, 'rb').read()
    if kind == 'sounds':   # PCM: no second compression. AssetRipper writes quality 0
        data, k = re.subn(rb'^(  defaultSettings:\n(?:    .*\n)*?    compressionFormat: )\d', rb'\g<1>0', data, flags=re.M); assert k == 1, a
    elif kind == 'pictures':   # uncompressed, as most of the original's pictures are
        data, k = re.subn(rb'^(    textureCompression: )\d', rb'\g<1>0', data, flags=re.M); assert k >= 1, a
    if os.path.isfile(b) and os.path.getsize(b) == len(data) and open(b, 'rb').read() == data: return kind
    with open(b + '.new', 'wb') as f: f.write(data)
    os.replace(b + '.new', b); return kind
jobs = []
for d, _, fs in os.walk(os.path.join(src, 'Assets')):
    rel = os.path.relpath(d, os.path.join(src, 'Assets'))
    if rel == 'Plugins': continue   # empty shells of libraries that Unity has itself
    out = os.path.join(dst, 'Assets', rel); os.makedirs(out, exist_ok=True)
    for f in fs:
        a, b = os.path.join(d, f), os.path.join(out, f)
        if f == 'Plugins.meta': continue
        if rel == CODE:   # only the .meta of the classes that were rewritten
            if f.endswith('.cs.meta') and os.path.exists(b[:-5]): jobs.append((a, b, 'connected C# files'))
        else: jobs.append((a, b, 'sounds' if f.endswith(('.ogg.meta', '.wav.meta')) else 'pictures' if f.endswith('.png.meta') else '.meta files' if f.endswith('.meta') else 'other files'))
with ThreadPoolExecutor(8) as T: n = collections.Counter(T.map(one, jobs, chunksize=1))
shutil.copytree(os.path.join(src, 'ProjectSettings'), os.path.join(dst, 'ProjectSettings'), dirs_exist_ok=True)
# PORT: Windows gets the phone's quality level (Medium, not Ultra) and the 60 frames a second the game asks for: a phone
# keeps to Application.targetFrameRate, a PC only when it does not wait for the screen (vSyncCount 0)
q = os.path.join(dst, 'ProjectSettings', 'QualitySettings.asset'); t = text(q)
t, k1 = re.subn(r'^(    Standalone: )\d+$', lambda m: m[1] + re.search(r'^    Android: (\d+)$', t, re.M)[1], t, flags=re.M)
t, k2 = re.subn(r'^(    name: Medium\n(?:    .*\n)*?    vSyncCount: )\d', r'\g<1>0', t, flags=re.M); assert k1 == k2 == 1; put(q, t)
# only the engine parts that the original game has; its libraries are listed next to the recovered project
libs = os.path.join(os.path.dirname(src), 'AuxiliaryFiles', 'GameAssemblies')
have = {f[12:-10].lower() for f in os.listdir(libs) if f.startswith('UnityEngine.') and f.endswith('Module.dll')}
mods = json.loads(text(os.path.join(src, 'Packages', 'manifest.json')))['dependencies']
keep = {k: v for k, v in mods.items() if k.rsplit('.', 1)[1] in have - {'androidjni'}}
S = [p for e in ('unity', 'prefab', 'asset') for p in glob.glob(dst + '/Assets/**/*.' + e, recursive=True)]
if len(sys.argv) > 2:
    pk = os.path.join(sys.argv[2], r'Editor\Data\Resources\PackageManager\BuiltInPackages\com.unity.ugui'); keep['com.unity.ugui'] = json.loads(text(pk + r'\package.json'))['version']
    old = re.search(r'guid: (\w+)', text(os.path.join(src, 'Assets', 'Plugins', 'UnityEngine.UI.dll.meta')))[1]
    ids = {}   # Unity numbers a class inside a library by the MD4 of "s\0\0\0" + namespace + name
    def md4(b):
        import struct
        F = lambda x, y, z: x & y | ~x & z; G = lambda x, y, z: x & y | x & z | y & z; H = lambda x, y, z: x ^ y ^ z; rl = lambda x, k: (x << k | (x & 0xffffffff) >> 32 - k) & 0xffffffff
        m = b + b'\x80' + b'\0' * ((55 - len(b)) % 64) + struct.pack('<Q', len(b) * 8); h = [0x67452301, 0xefcdab89, 0x98badcfe, 0x10325476]
        for o in range(0, len(m), 64):
            X = struct.unpack('<16I', m[o:o + 64]); a = h[:]
            for r, (f, k, order, sh) in enumerate(((F, 0, range(16), (3, 7, 11, 19)), (G, 0x5a827999, (0, 4, 8, 12, 1, 5, 9, 13, 2, 6, 10, 14, 3, 7, 11, 15), (3, 5, 9, 13)), (H, 0x6ed9eba1, (0, 8, 4, 12, 2, 10, 6, 14, 1, 9, 5, 13, 3, 11, 7, 15), (3, 9, 11, 15)))):
                for i, x in enumerate(order): j = -i % 4; a[j] = rl((a[j] + (f(a[(j + 1) % 4], a[(j + 2) % 4], a[(j + 3) % 4]) & 0xffffffff) + X[x] + k) & 0xffffffff, sh[i % 4])
            h = [(p + q) & 0xffffffff for p, q in zip(h, a)]
        return struct.pack('<4I', *h)
    for p in glob.glob(pk + '/Runtime/**/*.cs', recursive=True):
        s = text(p); ns = re.search(r'^\s*namespace\s+([\w.]+)', s, re.M); c = os.path.basename(p)[:-3]
        if ns: ids[str(int.from_bytes(md4(b's\0\0\0' + (ns[1] + c).encode())[:4], 'little', signed=True))] = re.search(r'guid: (\w+)', text(p + '.meta'))[1]
    for p in S:
        s = text(p); t = re.sub(r'\{fileID: (-?\d+), guid: %s, type: 3\}' % old, lambda m: '{fileID: 11500000, guid: %s, type: 3}' % ids[m[1]], s)
        if t != s: put(p, t); n['files connected with the interface package'] += 1
os.makedirs(os.path.join(dst, 'Packages'), exist_ok=True); put(os.path.join(dst, 'Packages', 'manifest.json'), json.dumps({'dependencies': dict(sorted(keep.items()))}, indent=2) + '\n')
print(dict(n)); print('packages:', ' '.join(k.replace('com.unity.', '') for k in keep))
# every reference in the scenes must lead to a file of the project, to Unity itself, or to the interface package
with ThreadPoolExecutor(8) as T:
    M = glob.glob(dst + '/Assets/**/*.meta', recursive=True) + (glob.glob(pk + '/**/*.meta', recursive=True) if len(sys.argv) > 2 else [])
    G = set(T.map(lambda p: re.search(rb'guid: (\w+)', open(p, 'rb').read())[1], M))
    w = collections.Counter(g.decode() for L in T.map(lambda p: re.findall(rb'guid: (\w{32})', open(p, 'rb').read()), S) for g in L if g not in G and not g.startswith(b'0' * 16))
print('references that lead nowhere yet:', dict(w) or 'none')
