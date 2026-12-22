"""Unpacks what the port needs from the game's .apks (a zip of APKs) into game: its data and code, and its icons.
py -3 tools\\unpack.py"""
import io, os, sys, zipfile
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def out(z, d, want):
    for i in z.infolist():
        if i.is_dir() or not i.filename.startswith(want): continue
        p = os.path.normpath(os.path.join(d, i.filename))
        if not p.startswith(os.path.normpath(d) + os.sep): raise SystemExit('unsafe path ' + i.filename)
        os.makedirs(os.path.dirname(p), exist_ok=True)
        with open(p, 'wb') as f: f.write(z.read(i))
def main():
    src = [f for f in os.listdir(os.path.join(ROOT, 'original')) if f.endswith('.apks')]
    with zipfile.ZipFile(os.path.join(ROOT, 'original', src[0])) as a:
        out(a, os.path.join(ROOT, 'game'), ('icon.png',))
        for n in ('base.apk', 'split_config.arm64_v8a.apk'):
            with zipfile.ZipFile(io.BytesIO(a.read(n))) as z:
                out(z, os.path.join(ROOT, 'game'), ('assets/', 'lib/', 'res/mipmap-'))
    print('unpacked to', os.path.join(ROOT, 'game'))
if __name__ == '__main__': main()
