"""Compiles the C# of unity\\Assets\\Scripts\\Assembly-CSharp without Unity (with stand-ins for the port's PortInput
and PortSaves) and compares it with the original game:
py -3 -X utf8 tools\\compare.py
Members (classes, fields, methods, parameters) must be the same. Calls, texts and numbers are listed where they
differ; the original's compiler put small methods inside others, so calls seen only in the C# are normal.
The results are in build\\compare."""
import glob, os, re, subprocess, sys
R = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); B = os.path.join(R, 'build', 'compare'); T = os.path.join(R, 'tools', 'compare')
os.makedirs(B, exist_ok=True)
N = os.path.join(os.environ['ProgramFiles'], 'dotnet'); ver = lambda p: [int(x) for x in re.findall(r'\d+', os.path.basename(p))]
SDK = max(glob.glob(N + r'\sdk\*'), key=ver); FW = max(glob.glob(N + r'\shared\Microsoft.NETCore.App\*'), key=ver)
CSC = SDK + r'\Roslyn\bincore\csc.dll'
def run(*a):
    r = subprocess.run(a, capture_output=True, text=True, encoding='utf8'); print((r.stdout + r.stderr).strip()[:6000]); r.returncode and sys.exit(1)
def csc(out, src, *extra):
    refs = ['-r:' + p for p in glob.glob(FW + r'\*.dll') if re.match(r'(System|mscorlib|netstandard)', os.path.basename(p)) and 'Native' not in p]
    rsp = os.path.join(B, out + '.rsp'); q = lambda x: re.sub(r'^(-r:|-out:|(?=[^-]))(.*)$', r'\1"\2"', x)
    open(rsp, 'w', encoding='utf8').write('\n'.join(q(x) for x in ['-nologo', '-nostdlib+', '-optimize+', '-nowarn:CS0169,CS0649,CS0660,CS0661', *extra, *refs, '-out:' + os.path.join(B, out), *src]))
    run('dotnet', 'exec', CSC, '-noconfig', '@' + rsp)
py = lambda f: run(sys.executable, '-X', 'utf8', os.path.join(T, f))
py('stubs.py'); csc('UnityStubs.dll', [os.path.join(B, 'stubs.cs')], '-target:library')
csc('Assembly-CSharp.dll', glob.glob(R + r'\unity\Assets\Scripts\Assembly-CSharp\*.cs') + [os.path.join(T, x) for x in ('PortInput.cs', 'PortSaves.cs')], '-target:library', '-langversion:9', '-r:' + os.path.join(B, 'UnityStubs.dll'))
csc('dump.dll', [os.path.join(T, 'dump.cs')])
open(os.path.join(B, 'dump.runtimeconfig.json'), 'w').write('{"runtimeOptions":{"framework":{"name":"Microsoft.NETCore.App","version":"%s"}}}' % os.path.basename(FW))
run('dotnet', *[os.path.join(B, x) for x in ('dump.dll', 'Assembly-CSharp.dll', 'mine.txt', 'mine_il.txt')])
py('members.py')
norm = lambda f: {re.sub(r': Object\b', ': object', l.replace('`1', '').strip()) for l in open(os.path.join(B, f), encoding='utf8')}
a, b = norm('orig.txt'), {x for x in norm('mine.txt') if not re.match(r'\w Port(Input|Saves)\b', x)}   # the port's own classes are not in the original
print(f'== members: {len(a)} in the original, {len(a & b)} the same')
for x in sorted(a - b): print('only in the original:', x)
for x in sorted(b - a): print('only in the C#:', x)
print('== calls and texts'); py('calls.py'); print('== numbers'); py('numbers.py')
