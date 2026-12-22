"""Counts the objects in the game's unpacked data files, by Unity class: py -3 tools\\objects.py <folder>"""
import collections, os, struct, sys
CLASS = {1: 'GameObject', 4: 'Transform', 20: 'Camera', 21: 'Material', 28: 'Texture2D', 48: 'Shader', 49: 'TextAsset', 50: 'Rigidbody2D', 58: 'CircleCollider2D', 60: 'PolygonCollider2D',
         61: 'BoxCollider2D', 74: 'AnimationClip', 81: 'AudioListener', 82: 'AudioSource', 83: 'AudioClip', 91: 'AnimatorController', 95: 'Animator', 114: 'MonoBehaviour',
         115: 'MonoScript', 128: 'Font', 142: 'AssetBundle', 150: 'PreloadData', 169: 'AudioLowPassFilter', 198: 'ParticleSystem', 199: 'ParticleSystemRenderer', 212: 'SpriteRenderer',
         213: 'Sprite', 222: 'CanvasRenderer', 223: 'Canvas', 224: 'RectTransform', 225: 'CanvasGroup', 240: 'AudioMixer', 241: 'AudioMixerController', 243: 'AudioMixerGroup',
         245: 'AudioMixerSnapshot', 687078895: 'SpriteAtlas', 111: 'Animation', 23: 'MeshRenderer', 33: 'MeshFilter', 43: 'Mesh', 108: 'Light', 102: 'TextMesh', 141: 'BuildSettings', 129: 'PlayerSettings'}
def read(p):
    d = open(p, 'rb').read(); ver = struct.unpack_from('>I', d, 8)[0]
    if not 22 <= ver < 30: return None
    ms, fs, do = struct.unpack_from('>IQQ', d, 20); q = 48; e = d.index(b'\0', q); uv = d[q:e].decode(); q = e + 1; plat, tree = struct.unpack_from('<iB', d, q); q += 5
    n = struct.unpack_from('<i', d, q)[0]; q += 4; T = []
    if tree: return uv, plat, 'type trees present', None
    for _ in range(n):
        cid, strip, si = struct.unpack_from('<iBh', d, q); q += 7
        if cid == 114: q += 16
        q += 16; T.append(cid)
    n = struct.unpack_from('<i', d, q)[0]; q += 4; c = collections.Counter()
    for _ in range(n):
        q = (q + 3) & ~3; pid, st, sz, ti = struct.unpack_from('<qqIi', d, q); q += 24; c[T[ti]] += 1
    return uv, plat, 'no type trees', c
if __name__ == '__main__':
    for f in sorted(os.listdir(sys.argv[1])):
        if f.endswith('.resS'): continue
        r = read(os.path.join(sys.argv[1], f))
        if not r: print(f, 'not a data file'); continue
        print(f, r[0], 'platform', r[1], r[2], ', '.join(f'{CLASS.get(k, k)} {v}' for k, v in r[3].most_common()) if r[3] else '')
