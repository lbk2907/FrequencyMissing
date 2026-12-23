"""Unpacks what the port needs from the game's .apks (a zip of APKs) into game, and nothing else: its code with the
names, its scenes, sounds and pictures, and its icon.
py -3 tools\\unpack.py"""
import fnmatch, io, os, sys, zipfile
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
WANT = {'base.apk': ['assets/bin/Data/data.unity3d', 'assets/bin/Data/*.resource',
                     'assets/bin/Data/Managed/Metadata/global-metadata.dat', 'res/mipmap-xxxhdpi-v4/app_icon.png'],
        'split_config.arm64_v8a.apk': ['lib/arm64-v8a/libil2cpp.so']}
def out(z, d, want):
    for w in want:
        found = [i for i in z.infolist() if fnmatch.fnmatchcase(i.filename, w)]
        if not found: raise SystemExit('not in the .apks: ' + w)
        for i in found:
            p = os.path.normpath(os.path.join(d, i.filename))
            if not p.startswith(os.path.normpath(d) + os.sep): raise SystemExit('unsafe path ' + i.filename)
            os.makedirs(os.path.dirname(p), exist_ok=True)
            with open(p, 'wb') as f: f.write(z.read(i))
def main():
    src = [f for f in os.listdir(os.path.join(ROOT, 'original')) if f.endswith('.apks')]
    with zipfile.ZipFile(os.path.join(ROOT, 'original', src[0])) as a:
        for n, want in WANT.items():
            with zipfile.ZipFile(io.BytesIO(a.read(n))) as z: out(z, os.path.join(ROOT, 'game'), want)
    print('unpacked to', os.path.join(ROOT, 'game'))
if __name__ == '__main__': main()
