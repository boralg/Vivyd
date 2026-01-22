using System.Numerics;
using System.Reflection;

namespace Vivyd.ECS;

internal class ComponentTypeInstance
{
    public int Id { get; }
    public BigInteger Bit { get; }

    static int nextId = 0;

    public ComponentTypeInstance? BaseType { get; }
    public ComponentTypeInstance RootType { get; }

    public ComponentTypeInstance(Type type)
    {
        Id = nextId++;
        Bit = (BigInteger)1 << Id;

        // Assume the root type to be this type itself (in case of no ancestors)
        RootType = this;

        // Set the recorded base type to null if it's Component
        var baseType = type.BaseType;
        if (baseType == typeof(Component)) return;

        // The base type is also a derived type of Component
        // Find (or create) the corresponding Component Type Instance
        BaseType = (ComponentTypeInstance?)typeof(ComponentType<>).MakeGenericType(baseType!)
            .GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)!.GetValue(null);

        // Find the root type by traversing the inheritance tree upwards
        while (RootType.BaseType != null)
            RootType = RootType.BaseType;
    }
}

internal static class ComponentType<T> where T : Component
{
    public static ComponentTypeInstance Instance { get; }
    static ComponentType()
    {
        Instance = new(typeof(T));
    }
}

