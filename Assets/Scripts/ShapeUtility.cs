using System.Collections.Generic;

public static class ShapeUtility
{
    public static List<List<int>> GetIslands(IShape shape)
    {
        var list = new List<List<int>>();

        var visited = new HashSet<int>();

        var totalSize = shape.Width * shape.Height;
        var grid = new Grid2D(shape.Width, shape.Height);

        for (int i = 0; i < totalSize; i++)
        {
            if (visited.Contains(i))
            {
                continue;
            }

            var solid = shape.CellAt(i);

            if (!solid)
            {
                continue;
            }

            var island = TraverseIsland(i, shape, grid, visited);

            list.Add(island);
        }

        return list;
    }

    private static List<int> TraverseIsland(
        int cellIndex,
        IShape shape,
        Grid2D grid,
        HashSet<int> visited
    )
    {
        var outline = new List<int>();

        var stack = new Stack<int>();

        stack.Push(cellIndex);

        while (true)
        {
            if (stack.Count == 0)
            {
                break;
            }

            var currentCellIndex = stack.Pop();

            grid.IndexToGrid(currentCellIndex, out var cellX, out var cellY);

            for (int y = -1; y <= 1; y++)
            {
                for (int x = -1; x <= 1; x++)
                {
                    var xx = cellX + x;
                    var yy = cellY + y;

                    if (!grid.IsInside(xx, yy))
                    {
                        continue;
                    }

                    var neighborIndex = grid.GridToIndex(xx, yy);

                    if (visited.Contains(neighborIndex))
                    {
                        continue;
                    }

                    visited.Add(neighborIndex);

                    if (shape.CellAt(xx, yy))
                    {
                        outline.Add(neighborIndex);

                        stack.Push(neighborIndex);
                    }
                }
            }
        }

        return outline;
    }
}
