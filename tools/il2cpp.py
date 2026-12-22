"""Loads a Unity IL2CPP arm64 build (metadata v31): types, fields with offsets, methods with addresses, literals."""
import struct, bisect
P = struct.unpack_from
PRIM = {1:'void',2:'bool',3:'char',4:'sbyte',5:'byte',6:'short',7:'ushort',8:'int',9:'uint',0xa:'long',0xb:'ulong',
        0xc:'float',0xd:'double',0xe:'string',0x16:'typedref',0x18:'IntPtr',0x19:'UIntPtr',0x1c:'object'}
class Game:
    def __init__(s, so, meta):
        s.so = bytearray(open(so,'rb').read()); s.m = open(meta,'rb').read()
        s._elf(); s._meta(); s._reg()
    # --- ELF
    def _elf(s):
        d = s.so; ph = P('<Q',d,32)[0]; n = P('<H',d,56)[0]; s.seg=[]; dyn=None
        for i in range(n):
            t,f,o,v,p,fs,ms,al = P('<IIQQQQQQ',d,ph+56*i)
            if t==1: s.seg.append((v,fs,o,f,ms))
            if t==2: dyn=(o,fs)
        D={}
        for q in range(dyn[0],dyn[0]+dyn[1],16):
            a,b=P('<qQ',d,q); D[a]=b
        s.syms={}; s.imports={}
        def sym(i):
            nm,info,oth,shx,val,sz=P('<IBBHQQ',d,s.off(D[6])+24*i); e=s.off(D[5])+nm
            return d[e:d.index(0,e)].decode(),val,shx
        s.rel={}
        for base,size in ((D[7],D[8]),(D[23],D[2])):
            b=s.off(base)
            for q in range(b,b+size,24):
                r,info,add=P('<QQq',d,q); ty=info&0xffffffff
                if ty==0x403: struct.pack_into('<q',d,s.off(r),add); s.rel[r]=add
                elif ty in (0x401,0x402,0x101):
                    nm,val,shx=sym(info>>32)
                    if val: struct.pack_into('<q',d,s.off(r),val+add); s.rel[r]=val+add
                    s.imports[r]=nm
        k=1
        cnt=(D[5]-D[6])//24
        cnt=min(cnt,0xf948//24)
        for i in range(cnt):
            nm,val,shx=sym(i)
            if val: s.syms[val]=nm
    def off(s,va):
        for v,fs,o,f,ms in s.seg:
            if v<=va<v+fs: return va-v+o
        raise ValueError(hex(va))
    def has(s,va):
        return any(v<=va<v+fs for v,fs,o,f,ms in s.seg)
    def q(s,va): return P('<Q',s.so,s.off(va))[0]
    def i(s,va): return P('<i',s.so,s.off(va))[0]
    def u(s,va): return P('<I',s.so,s.off(va))[0]
    def cstr(s,va): o=s.off(va); return s.so[o:s.so.index(0,o)].decode('utf8','replace')
    # --- metadata
    def _meta(s):
        m=s.m; h=s.h=P('<64i',m,0); assert h[1]==31
        s._sc={}
        s.types=[P('<16i8HII',m,h[40]+88*k) for k in range(h[41]//88)]
        s.meths=[P('<iiiIiiIHHHH',m,h[12]+36*k) for k in range(h[13]//36)]
        s.fields=[P('<iiI',m,h[24]+12*k) for k in range(h[25]//12)]
        s.params=[P('<iIi',m,h[22]+12*k) for k in range(h[23]//12)]
        s.gconts=[P('<iiii',m,h[30]+16*k) for k in range(h[31]//16)]
        s.gpars=[P('<iihhHH',m,h[26]+16*k) for k in range(h[27]//16)]
        s.imgs=[P('<iiiIiIiIiI',m,h[42]+40*k) for k in range(h[43]//40)]
        s.fdef={}
        for k in range(h[17]//12):
            f,t,dx=P('<iii',m,h[16]+12*k); s.fdef[f]=(t,dx)
        s.pdef={}
        for k in range(h[15]//12):
            f,t,dx=P('<iii',m,h[14]+12*k); s.pdef[f]=(t,dx)
        s.lits=[]
        for k in range(h[3]//8):
            n,o=P('<Ii',m,h[2]+8*k); s.lits.append(m[h[4]+o:h[4]+o+n].decode('utf8','replace'))
        s.img_of=[None]*len(s.types)
        for im in s.imgs:
            for t in range(im[2],im[2]+im[3]): s.img_of[t]=s.s(im[0])
        s.vt=P('<%dI'%(h[37]//4),m,h[36]); s.ifo=[P('<ii',m,h[38]+8*k) for k in range(h[39]//8)]
        s.ifs=P('<%di'%(h[35]//4),m,h[34])
        s.fieldrefs=[P('<ii',m,h[46]+8*k) for k in range(h[47]//8)]
    def s(s,i):
        c=s._sc.get(i)
        if c is None:
            b=s.h[6]+i; c=s._sc[i]=s.m[b:s.m.index(b'\0',b)].decode('utf8','replace')
        return c
    # --- registrations
    def _reg(s):
        nt=len(s.types); d=s.so; mr=None; pat=struct.pack('<Q',nt); s.modules={}
        lo=0x1b326c0; hi=len(d)
        k=d.find(pat,lo)
        while k>=0:
            if k%8==0 and d[k+16:k+24]==pat: mr=k-8*10; break
            k=d.find(pat,k+1)
        assert mr, 'metadata registration not found'
        s.mr=R=P('<16Q',d,mr)
        s.gclass,s.ginst=(R[0],R[1]),(R[2],R[3]); s.gmt=(R[4],R[5]); s.tcount,s.tptr=R[6],R[7]
        s.mspec=(R[8],R[9]); s.foff=R[11]; s.tsize=R[13]
        s.typetab=P('<%dQ'%s.tcount,d,s.off(s.tptr)); s._tn={}
        s.typeaddr={a:k for k,a in enumerate(s.typetab)}
        # code gen modules, by their names
        names={}
        for im in s.imgs:
            n=s.s(im[0]).encode()+b'\0'; a=d.find(b'\0'+n)
            while a>=0:
                names.setdefault(a+1,s.s(im[0])); a=d.find(b'\0'+n,a+1)
        ptrs={}
        for r,v in s.rel.items():
            if v in names: ptrs[r]=names[v]
        s.maddr=[0]*len(s.meths); s.at={}
        for r,nm in ptrs.items():
            try: cnt=s.q(r+8); mp=s.q(r+16)
            except ValueError: continue
            if 0<cnt<200000 and s.has(mp) and nm not in s.modules:
                s.modules[nm]=(r,cnt,mp)
        for im in s.imgs:
            nm=s.s(im[0])
            if nm not in s.modules: continue
            r,cnt,mp=s.modules[nm]; tab=P('<%dQ'%cnt,d,s.off(mp))
            for t in range(im[2],im[2]+im[3]):
                T=s.types[t]
                for k in range(T[9],T[9]+T[16]) if T[16] else ():
                    a=tab[(s.meths[k][6]&0xffffff)-1]; s.maddr[k]=a
                    if a: s.at.setdefault(a,[]).append(('m',k))
        # generic instances: code registration found through the module table
        n=len(s.modules); s.gptr=None
        firstmods={v[0] for v in s.modules.values()}
        for r,v in s.rel.items():
            if v in firstmods and s.rel.get(r-8) not in firstmods:
                # r = start of codeGenModules array; find who points to it
                for r2,v2 in s.rel.items():
                    if v2==r and s.q(r2-8)==len(s.imgs): s.cr=r2-8*15-8; break
                else: continue
                break
        cr=s.cr; s.gcount,s.gptr=s.q(cr+16),s.q(cr+24)
        gp=P('<%dQ'%s.gcount,d,s.off(s.gptr))
        s.specs=[P('<iii',d,s.off(s.mspec[1])+12*k) for k in range(s.mspec[0])]
        for k in range(s.gmt[0]):
            g,mi,iv,ad=P('<iiii',d,s.off(s.gmt[1])+16*k)
            if 0<=mi<len(gp) and gp[mi]: s.at.setdefault(gp[mi],[]).append(('g',g))
        s.starts=sorted(set(s.at)|set(s.syms))
    # --- names
    def tdname(s,t,full=False):
        T=s.types[t]; n=s.s(T[0]); ns=s.s(T[1])
        if T[3]>=0 and T[3]<s.tcount:
            ta=s.typetab[T[3]]; di=s.q(ta); n=s.tdname(di)+'.'+n
        elif full and ns: n=ns+'.'+n
        return n
    def inst(s,a):
        c=s.q(a); v=s.q(a+8); return [s.tname_at(s.q(v+8*k)) for k in range(c)]
    def tname_at(s,a,full=False):
        c=s._tn.get(a)
        if c: return c
        data=s.q(a); bits=s.u(a+8); ty=(bits>>16)&255
        if ty in PRIM: r=PRIM[ty]
        elif ty in (0x11,0x12): r=s.tdname(data)
        elif ty==0x15:
            r=s.tname_at(s.q(data)).split('`')[0]; ci=s.q(data+8); r+='<'+','.join(s.inst(ci) if ci else [])+'>'
        elif ty==0x1d: r=s.tname_at(data)+'[]'
        elif ty==0xf: r=s.tname_at(data)+'*'
        elif ty in (0x13,0x1e): r=s.s(s.gpars[data][1])
        elif ty==0x14: r=s.tname_at(s.q(data))+'[,]'
        else: r='type%x'%ty
        if bits>>29&1: r='ref '+r
        s._tn[a]=r; return r
    def tname(s,k): return s.tname_at(s.typetab[k])
    def tkind(s,a): return (s.u(a+8)>>16)&255, s.q(a)
    def mname(s,k,decl=True):
        M=s.meths[k]; return (s.tdname(M[1])+'.' if decl else '')+s.s(M[0])
    def spname(s,g):
        mi,ci,gi=s.specs[g]; M=s.meths[mi]; r=s.tdname(M[1]).split('`')[0]
        gin=lambda k: s.inst(s.q(s.ginst[1]+8*k))
        if ci>=0: r+='<'+','.join(gin(ci))+'>'
        r+='.'+s.s(M[0])
        if gi>=0: r+='<'+','.join(gin(gi))+'>'
        return r
    def margs(s,k):
        M=s.meths[k]; return [(s.s(s.params[p][0]),s.typetab[s.params[p][2]]) for p in range(M[4],M[4]+M[10])] if M[10] else []
    def fieldlist(s,t):
        """(name, type address, offset, static, literal, field index)"""
        T=s.types[t]; r=[]; base=s.q(s.foff+8*t)
        for k in range(T[18]):
            f=T[8]+k; F=s.fields[f]; ta=s.typetab[F[1]]; at=s.u(ta+8)&0xffff
            o=s.i(base+4*k) if base else -1
            r.append((s.s(F[0]),ta,o,bool(at&0x10),bool(at&0x40),f))
        return r
    def end(s,a):
        k=bisect.bisect_right(s.starts,a); return s.starts[k] if k<len(s.starts) else a+0x4000
    def usage(s,v):
        """decode a metadata usage token stored in the data section"""
        if not v&1 or v>>32: return None
        k=v>>29; i=(v&0x1ffffffe)>>1
        try:
            if k==1: return ('class',s.tname(i),s.typetab[i])
            if k==2: return ('type',s.tname(i),s.typetab[i])
            if k==3: return ('method',s.mname(i),i)
            if k==4:
                t,fi=s.fieldrefs[i]; ta=s.typetab[t]; return ('field',s.tname(t)+'#%d'%fi,ta)
            if k==5: return ('str',s.lits[i],None)
            if k==6: return ('gmethod',s.spname(i),i)
            if k==7: return ('rva',str(i),None)
        except (IndexError,ValueError): return None
def load(root):
    w = root + '/build/work/'
    return Game(w + 'lib/arm64-v8a/libil2cpp.so', w + 'assets/bin/Data/Managed/Metadata/global-metadata.dat')
