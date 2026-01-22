namespace Vivyd.ECS;

internal static class EntityId
{
    const int INDEX_BITS = 32;
    const long INDEX_MASK = (1L << INDEX_BITS) - 1;

    const int WORLD_BITS = 4;
    const int WORLD_OFFSET = INDEX_BITS;
    const long WORLD_MASK = ((1L << (WORLD_OFFSET + WORLD_BITS)) - 1) & ~INDEX_MASK;

    const int GENERATION_COUNT_OFFSET = INDEX_BITS + WORLD_BITS;
    const long GENERATION_COUNT_ONE = 1L << GENERATION_COUNT_OFFSET;
    const long GENERATION_COUNT_MASK = (-1L & ~(INDEX_MASK | WORLD_MASK)) & ~ALIVE_BIT;

    const long ALIVE_BIT = 1L << 63;

    internal static int ToIndex(long id) => (int)(id & INDEX_MASK);
    internal static int ToWorldIndex(long id) => (int)((id & WORLD_MASK) >> WORLD_OFFSET);
    internal static long SetWorld(long id, int worldIndex) => (id & ~WORLD_MASK) + ((long)worldIndex << WORLD_OFFSET);
    internal static long RefreshGeneration(long id) => id + GENERATION_COUNT_ONE;
    internal static bool IsAlive(long id) => (id & ALIVE_BIT) == 0;
    internal static long SetAlive(long id) => id & ~ALIVE_BIT;
    internal static long UnsetAlive(long id) => id | ALIVE_BIT;
    internal static int ToGenerationCount(long id) => (int)((id & GENERATION_COUNT_MASK) >> GENERATION_COUNT_OFFSET);
}