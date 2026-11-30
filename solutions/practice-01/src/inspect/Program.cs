using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

if (args.Length != 1)
{
    Console.Error.WriteLine("usage: inspect <assembly.dll>");
    return 2;
}

using FileStream stream = File.OpenRead(args[0]);
using PEReader pe = new(stream);
MetadataReader md = pe.GetMetadataReader();
AssemblyDefinition asm = md.GetAssemblyDefinition();

Console.WriteLine($"name: {md.GetString(asm.Name)}");
Console.WriteLine($"version: {asm.Version}");
Console.WriteLine($"types: {md.TypeDefinitions.Count}");
Console.WriteLine($"methods: {md.MethodDefinitions.Count}");

int total = 0;
foreach (MethodDefinitionHandle handle in md.MethodDefinitions)
{
    MethodDefinition method = md.GetMethodDefinition(handle);
    int rva = method.RelativeVirtualAddress;
    int il = rva == 0 ? 0 : pe.GetMethodBody(rva).GetILContent().Length;
    total += il;
    Console.WriteLine($"  {md.GetString(method.Name),-16} {il,4}");
}

Console.WriteLine($"il bytes: {total}");
return 0;
