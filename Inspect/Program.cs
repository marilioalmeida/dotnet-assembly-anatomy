using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

// Opens the trivial Sample.dll and prints its metadata tables — the same
// structures dnSpyEx or ILSpy show you in their GUI, here read in-box with
// System.Reflection.Metadata.

var dll = Path.Combine(AppContext.BaseDirectory, "Sample.dll");

using var fs = File.OpenRead(dll);
using var pe = new PEReader(fs);
var mr = pe.GetMetadataReader();

// Entry point: the COR20 header carries the token of the method to run.
int epToken = pe.PEHeaders.CorHeader!.EntryPointTokenOrRelativeVirtualAddress;
var epMethod = mr.GetMethodDefinition((MethodDefinitionHandle)MetadataTokens.Handle(epToken));
Console.WriteLine($"entry-point token : 0x{epToken:X8}  ->  MethodDef '{mr.GetString(epMethod.Name)}'  RVA 0x{epMethod.RelativeVirtualAddress:X4}");
Console.WriteLine();

// #~ stream — the TypeDef table: each type, its fields and its methods.
Console.WriteLine("#~  TypeDef");
Console.WriteLine($"{"Type",-10}{"Fields",-12}Methods");
Console.WriteLine(new string('-', 40));
foreach (var h in mr.TypeDefinitions)
{
    var td = mr.GetTypeDefinition(h);
    var name = mr.GetString(td.Name);
    if (string.IsNullOrEmpty(name)) name = "<Module>";
    var fields = string.Join(", ", td.GetFields().Select(fh => mr.GetString(mr.GetFieldDefinition(fh).Name)));
    var methods = string.Join(", ", td.GetMethods().Select(mh => mr.GetString(mr.GetMethodDefinition(mh).Name)));
    Console.WriteLine($"{name,-10}{(fields.Length > 0 ? fields : "—"),-12}{(methods.Length > 0 ? methods : "—")}");
}

// #~ stream — the MethodDef table: each method, its token and its RVA (where the CIL lives).
Console.WriteLine();
Console.WriteLine("#~  MethodDef");
Console.WriteLine($"{"Method",-10}{"Token",-14}RVA");
Console.WriteLine(new string('-', 34));
foreach (var h in mr.MethodDefinitions)
{
    var md = mr.GetMethodDefinition(h);
    Console.WriteLine($"{mr.GetString(md.Name),-10}0x{MetadataTokens.GetToken(h):X8}    0x{md.RelativeVirtualAddress:X4}");
}

// #Strings — the internal names (types, methods, fields).
Console.WriteLine();
var names = new List<string>();
void Add(string n) { if (!string.IsNullOrEmpty(n) && !names.Contains(n)) names.Add(n); }
foreach (var h in mr.TypeDefinitions) Add(mr.GetString(mr.GetTypeDefinition(h).Name));
foreach (var h in mr.MethodDefinitions) Add(mr.GetString(mr.GetMethodDefinition(h).Name));
foreach (var h in mr.FieldDefinitions) Add(mr.GetString(mr.GetFieldDefinition(h).Name));
Console.WriteLine("#Strings : " + string.Join(", ", names.Select(n => $"\"{n}\"")));

// #US — the string literals from the code.
var us = new List<string>();
for (var ush = mr.GetNextHandle(MetadataTokens.UserStringHandle(0)); !ush.IsNil; ush = mr.GetNextHandle(ush))
{
    var s = mr.GetUserString(ush);
    if (s.Length > 0) us.Add(s);
}
Console.WriteLine("#US      : " + string.Join(", ", us.Select(s => $"\"{s}\"")));
