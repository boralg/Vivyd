using Vivyd.ECS;

namespace Vivyd.Snake;

public record BreadcrumbMap : Component
{
    public readonly Direction[,] Map;

    public BreadcrumbMap()
    {
        Map = new Direction[WorldSettings.MAP_SIZE, WorldSettings.MAP_SIZE];
        for (int i = 0; i < WorldSettings.MAP_SIZE; i++)
        {
            for (int j = 0; j < WorldSettings.MAP_SIZE; j++)
            {
                Map[i, j] = Direction.Right;
            }
        }
    }
}