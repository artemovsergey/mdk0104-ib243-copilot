using System.Reflection;
using System.Runtime.InteropServices;

namespace MemoryLayout;

public sealed record FieldOffset(string Name, int Offset);

public static class LayoutInspector
{
    public static int GetSize<T>() where T : struct
    {
        return Marshal.SizeOf<T>();
    }

    public static IReadOnlyList<FieldOffset> GetFieldOffsets<T>()
        where T : struct
    {
        return typeof(T)
            .GetFields(
                BindingFlags.Instance
                | BindingFlags.Public
                | BindingFlags.NonPublic)
            .OrderBy(field => field.MetadataToken)
            .Select(field => new FieldOffset(
                field.Name,
                Marshal.OffsetOf<T>(field.Name).ToInt32()))
            .ToArray();
    }
}
