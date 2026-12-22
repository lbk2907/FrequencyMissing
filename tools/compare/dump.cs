// dumps types, fields, methods and, for each method, its calls, texts and numbers, from a compiled assembly
using System; using System.Collections.Generic; using System.Collections.Immutable; using System.IO; using System.Linq; using System.Reflection; using System.Reflection.Emit; using System.Reflection.Metadata; using System.Reflection.Metadata.Ecma335; using System.Reflection.PortableExecutable; using System.Text; using System.Globalization;
class TP : ISignatureTypeProvider<string, object> {
  public MetadataReader r;
  static readonly Dictionary<string,string> pr=new(){{"Boolean","bool"},{"Char","char"},{"SByte","sbyte"},{"Byte","byte"},{"Int16","short"},{"UInt16","ushort"},{"Int32","int"},{"UInt32","uint"},{"Int64","long"},{"UInt64","ulong"},{"Single","float"},{"Double","double"},{"String","string"},{"Object","object"},{"Void","void"}};
  public string GetPrimitiveType(PrimitiveTypeCode t)=>pr.TryGetValue(t.ToString(),out var s)?s:t.ToString();
  public string GetTypeFromDefinition(MetadataReader r,TypeDefinitionHandle h,byte k){var t=r.GetTypeDefinition(h);var n=r.GetString(t.Name);var d=t.GetDeclaringType();return d.IsNil?n:GetTypeFromDefinition(r,d,0)+"."+n;}
  public string GetTypeFromReference(MetadataReader r,TypeReferenceHandle h,byte k){var t=r.GetTypeReference(h);var n=r.GetString(t.Name);if(t.ResolutionScope.Kind==HandleKind.TypeReference)return GetTypeFromReference(r,(TypeReferenceHandle)t.ResolutionScope,0)+"."+n;return n;}
  public string GetTypeFromSpecification(MetadataReader r,object c,TypeSpecificationHandle h,byte k)=>r.GetTypeSpecification(h).DecodeSignature(this,c);
  public string GetSZArrayType(string e)=>e+"[]"; public string GetArrayType(string e,ArrayShape s)=>e+"[,]"; public string GetByReferenceType(string e)=>"ref "+e; public string GetPointerType(string e)=>e+"*";
  public string GetGenericInstantiation(string g,ImmutableArray<string> a)=>g.Split('`')[0]+"<"+string.Join(",",a)+">";
  public string GetGenericTypeParameter(object c,int i)=>"T"; public string GetGenericMethodParameter(object c,int i)=>"T";
  public string GetFunctionPointerType(MethodSignature<string> s)=>"fn"; public string GetModifiedType(string m,string u,bool q)=>u; public string GetPinnedType(string e)=>e;
}
class P {
  static MetadataReader r; static TP tp=new();
  static string TN(EntityHandle h)=>h.Kind switch{HandleKind.TypeDefinition=>tp.GetTypeFromDefinition(r,(TypeDefinitionHandle)h,0),HandleKind.TypeReference=>tp.GetTypeFromReference(r,(TypeReferenceHandle)h,0),HandleKind.TypeSpecification=>tp.GetTypeFromSpecification(r,null,(TypeSpecificationHandle)h,0),_=>"?"};
  static string MN(EntityHandle h){ switch(h.Kind){
    case HandleKind.MethodDefinition:{var m=r.GetMethodDefinition((MethodDefinitionHandle)h);return TN(m.GetDeclaringType())+"."+r.GetString(m.Name);}
    case HandleKind.MemberReference:{var m=r.GetMemberReference((MemberReferenceHandle)h);return TN(m.Parent)+"."+r.GetString(m.Name);}
    case HandleKind.MethodSpecification:{var m=r.GetMethodSpecification((MethodSpecificationHandle)h);return MN(m.Method)+"<"+string.Join(",",m.DecodeSignature(tp,null))+">";}
    case HandleKind.FieldDefinition:{var f=r.GetFieldDefinition((FieldDefinitionHandle)h);return TN(f.GetDeclaringType())+"."+r.GetString(f.Name);} } return "?"; }
  static void Main(string[] a){
    using var pe=new PEReader(File.OpenRead(a[0])); r=pe.GetMetadataReader(); var o=new StringBuilder(); var il=new StringBuilder();
    var ops=typeof(OpCodes).GetFields().Select(f=>(OpCode)f.GetValue(null)).ToDictionary(x=>(ushort)x.Value);
    foreach(var th in r.TypeDefinitions){ var t=r.GetTypeDefinition(th); var n=TN(th); if(n.Contains("<Module>")||n.Contains("PrivateImpl")||n.Contains("EmbeddedAttribute")||n.Contains("RefSafety")||n.Contains("Nullable"))continue;
      o.Append("T "+n+" : "+(t.BaseType.IsNil?"":TN(t.BaseType))+((t.Attributes&TypeAttributes.Serializable)!=0?" serializable":"")+"\n");
      foreach(var fh in t.GetFields()){var f=r.GetFieldDefinition(fh);o.Append($"F {n}.{r.GetString(f.Name)} : {f.DecodeSignature(tp,null)} {(int)(f.Attributes&FieldAttributes.FieldAccessMask)} {((f.Attributes&FieldAttributes.Static)!=0?"static":"")}\n");}
      foreach(var mh in t.GetMethods()){var m=r.GetMethodDefinition(mh);var s=m.DecodeSignature(tp,null);var pn=m.GetParameters().Select(p=>r.GetParameter(p)).Where(p=>p.SequenceNumber>0).OrderBy(p=>p.SequenceNumber).Select(p=>r.GetString(p.Name)+((p.Attributes&ParameterAttributes.Optional)!=0?"?":"")).ToArray();
        var mn=n+"."+r.GetString(m.Name); var key=$"{mn}({string.Join(", ",s.ParameterTypes.Select((x,i)=>x+" "+(i<pn.Length?pn[i]:"")))})";
        o.Append($"M {key} : {s.ReturnType} {(int)(m.Attributes&MethodAttributes.MemberAccessMask)} {((m.Attributes&MethodAttributes.Static)!=0?"static":"")}{((m.Attributes&MethodAttributes.Virtual)!=0?((m.Attributes&MethodAttributes.NewSlot)!=0?"virtual":"override"):"")}\n");
        if(m.RelativeVirtualAddress==0)continue; il.Append("== "+key+"\n"); var b=pe.GetMethodBody(m.RelativeVirtualAddress).GetILReader();
        while(b.RemainingBytes>0){ ushort c=b.ReadByte(); if(c==0xfe)c=(ushort)(0xfe00|b.ReadByte()); var op=ops[c];
          switch(op.OperandType){
            case OperandType.InlineNone: break;
            case OperandType.ShortInlineBrTarget: case OperandType.ShortInlineVar: b.ReadByte(); break;
            case OperandType.ShortInlineI: b.ReadSByte(); break;
            case OperandType.InlineVar: b.ReadInt16(); break;
            case OperandType.InlineI8: b.ReadInt64(); break;
            case OperandType.InlineBrTarget: b.ReadInt32(); break;
            case OperandType.InlineI: il.Append("i "+b.ReadInt32()+"\n"); break;
            case OperandType.ShortInlineR: il.Append("r "+b.ReadSingle().ToString("R",CultureInfo.InvariantCulture)+"\n"); break;
            case OperandType.InlineR: il.Append("r "+b.ReadDouble().ToString("R",CultureInfo.InvariantCulture)+"\n"); break;
            case OperandType.InlineSwitch: {int k=b.ReadInt32();for(int i=0;i<k;i++)b.ReadInt32();} break;
            case OperandType.InlineString: il.Append("s "+r.GetUserString((UserStringHandle)MetadataTokens.Handle(b.ReadInt32())).Replace("\n","\\n")+"\n"); break;
            case OperandType.InlineMethod: il.Append((op==OpCodes.Newobj?"n ":op==OpCodes.Ldftn||op==OpCodes.Ldvirtftn?"p ":"c ")+MN((EntityHandle)MetadataTokens.Handle(b.ReadInt32()))+"\n"); break;
            case OperandType.InlineField: il.Append((op.Name.StartsWith("st")?"w ":"g ")+MN((EntityHandle)MetadataTokens.Handle(b.ReadInt32()))+"\n"); break;
            case OperandType.InlineType: il.Append("t "+TN((EntityHandle)MetadataTokens.Handle(b.ReadInt32()))+"\n"); break;
            default: b.ReadInt32(); break; } }
      } }
    File.WriteAllText(a[1],o.ToString()); File.WriteAllText(a[2],il.ToString()); } }
