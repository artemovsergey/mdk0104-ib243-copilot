using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

if (args.Length != 1)
{
    Console.Error.WriteLine("usage: inspect <assembly.dll>");
    return 2;
}

using var stream = File.OpenRead(args[0]);
using var pe = new PEReader(stream);
MetadataReader md = pe.GetMetadataReader();
AssemblyDefinition asm = md.GetAssemblyDefinition();

Console.WriteLine($"name: {md.GetString(asm.Name)}");
Console.WriteLine($"version: {asm.Version}");
Console.WriteLine($"types: {md.TypeDefinitions.Count}");
Console.WriteLine($"methods: {md.MethodDefinitions.Count}");
Console.WriteLine($"assembly refs: {md.AssemblyReferences.Count}");
return 0;
