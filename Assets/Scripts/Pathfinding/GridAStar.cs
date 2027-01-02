using HighProject.Map;
using Unity.Collections;
using Unity.Mathematics;

namespace HighProject.Pathfinding
{
    // A* over the map's cells. Burst compatible; every call uses its own temporary memory, so it can run for many agents in parallel jobs.
    //
    // Moves go to the 8 neighbours. Entering a cell costs the cell's Cost (times sqrt(2) on a diagonal). A diagonal
    // move is allowed only when both cells beside it are free, so agents never cut a building corner.
    public static class GridAStar
    {
        const float Diagonal = 1.41421356f;

        // The Cost of a typical walkable cell. Multiplying the distance by it leads the search straighter to the goal.
        // Footpaths cost only 1, so the found path can cost slightly more than the cheapest one (about 4 % on average).
        const float TypicalCellCost = 2f;

        // A search gives up after this many cells. It only happens when a near goal needs a long way around.
        const int MaxVisitedCells = 5000;

        struct Node
        {
            // Cheapest known cost from the start.
            public float Cost;
            public int Parent;
            public bool Closed;
        }

        // Fills path with the cells from start to goal (both included). Returns false, with path empty, if there is no path
        // or the search gave up.
        public static bool FindPath(ref MapBlob map, int2 start, int2 goal, NativeList<int2> path)
        {
            path.Clear();
            if (!map.InBounds(start.x, start.y) || !map.InBounds(goal.x, goal.y))
            {
                return false;
            }

            int startIndex = map.Index(start.x, start.y);
            int goalIndex = map.Index(goal.x, goal.y);
            if (map.IsBlocked(startIndex) || map.IsBlocked(goalIndex))
            {
                return false;
            }

            // Spawnable marks the main connected area, so a cell inside it and a cell outside it are never
            // connected. Checking this up front avoids searching the whole main area for nothing.
            if (map.IsSpawnable(startIndex) != map.IsSpawnable(goalIndex))
            {
                return false;
            }

            var nodes = new NativeHashMap<int, Node>(1024, Allocator.Temp);
            var open = new CellHeap(1024, Allocator.Temp);

            nodes[startIndex] = new Node { Cost = 0f, Parent = -1 };
            open.Push(startIndex, Heuristic(start, goal));

            bool found = false;
            int visited = 0;
            while (open.TryPop(out int current))
            {
                Node node = nodes[current];
                if (node.Closed)
                {
                    // An outdated copy: this cell was already reached more cheaply.
                    continue;
                }

                node.Closed = true;
                nodes[current] = node;

                if (current == goalIndex)
                {
                    found = true;
                    break;
                }

                if (++visited >= MaxVisitedCells)
                {
                    break;
                }

                int x = current % map.Width;
                int z = current / map.Width;
                for (int dz = -1; dz <= 1; dz++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dz == 0)
                        {
                            continue;
                        }

                        int nx = x + dx;
                        int nz = z + dz;
                        if (!IsFree(ref map, nx, nz))
                        {
                            continue;
                        }

                        bool diagonal = dx != 0 && dz != 0;
                        if (diagonal && (!IsFree(ref map, nx, z) || !IsFree(ref map, x, nz)))
                        {
                            continue;
                        }

                        int neighbour = map.Index(nx, nz);
                        float cost = node.Cost + map.CostAt(neighbour) * (diagonal ? Diagonal : 1f);
                        if (nodes.TryGetValue(neighbour, out Node known) && (known.Closed || known.Cost <= cost))
                        {
                            continue;
                        }

                        nodes[neighbour] = new Node { Cost = cost, Parent = current };
                        open.Push(neighbour, cost + Heuristic(new int2(nx, nz), goal));
                    }
                }
            }

            if (found)
            {
                // Walk back from the goal along the parents, then reverse into start-to-goal order.
                for (int cell = goalIndex; cell != -1; cell = nodes[cell].Parent)
                {
                    path.Add(new int2(cell % map.Width, cell / map.Width));
                }

                for (int i = 0, j = path.Length - 1; i < j; i++, j--)
                {
                    int2 temp = path[i];
                    path[i] = path[j];
                    path[j] = temp;
                }
            }

            nodes.Dispose();
            open.Dispose();
            return found;
        }

        static bool IsFree(ref MapBlob map, int x, int z)
        {
            return map.InBounds(x, z) && !map.IsBlocked(map.Index(x, z));
        }

        // Octile distance: the length of the shortest 8-direction route on an empty grid.
        static float Heuristic(int2 from, int2 to)
        {
            int2 d = math.abs(to - from);
            int straight = math.abs(d.x - d.y);
            int diagonal = math.min(d.x, d.y);
            return (straight + diagonal * Diagonal) * TypicalCellCost;
        }
    }
}
