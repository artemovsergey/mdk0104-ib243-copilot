using System.Reflection;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: inspect <assembly-path>");
    return 2;
}

var assemblyPath = Path.GetFullPath(args[0]);
if (!File.Exists(assemblyPath))
{
    Console.Error.WriteLine($"Assembly not found: {assemblyPath}");
    return 2;
}

var assembly = Assembly.LoadFrom(assemblyPath);
var type = assembly.GetType("RangeModule.RangeClassifier");
var method = type?.GetMethod(
    "Classify",
    BindingFlags.Public | BindingFlags.Static);
var il = method?.GetMethodBody()?.GetILAsByteArray();

if (type is null || method is null || il is null)
{
    Console.Error.WriteLine(
        "Expected type, method, or method body was not found.");
    return 1;
}

Console.WriteLine($"Assembly: {assembly.GetName().Name}");
Console.WriteLine($"Type: {type.FullName}");
Console.WriteLine($"Method: {method.Name}");
Console.WriteLine($"IL bytes: {il.Length}");
return 0;
