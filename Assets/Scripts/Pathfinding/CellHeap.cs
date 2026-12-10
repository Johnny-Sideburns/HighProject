using System;
using Unity.Collections;

namespace HighProject.Pathfinding
{
    // Binary min-heap of grid cells ordered by priority: the open set of A*. A cell may be pushed more than once
    // (when a cheaper way to it is found); the search skips the outdated copies when it pops them.
    public struct CellHeap : IDisposable
    {
        struct Entry
        {
            public int Cell;
            public float Priority;
        }

        NativeList<Entry> entries;

        public CellHeap(int initialCapacity, Allocator allocator)
        {
            entries = new NativeList<Entry>(initialCapacity, allocator);
        }

        public void Push(int cell, float priority)
        {
            entries.Add(new Entry { Cell = cell, Priority = priority });

            // Move the new entry up while it is smaller than its parent.
            int child = entries.Length - 1;
            while (child > 0)
            {
                int parent = (child - 1) / 2;
                if (entries[parent].Priority <= entries[child].Priority)
                {
                    break;
                }

                Swap(parent, child);
                child = parent;
            }
        }

        // Removes and returns the cell with the lowest priority, or false if the heap is empty.
        public bool TryPop(out int cell)
        {
            if (entries.Length == 0)
            {
                cell = -1;
                return false;
            }

            cell = entries[0].Cell;
            entries[0] = entries[entries.Length - 1];
            entries.RemoveAt(entries.Length - 1);

            // Move the new root down while a child is smaller.
            int parent = 0;
            while (true)
            {
                int smallest = parent;
                int left = 2 * parent + 1;
                int right = left + 1;
                if (left < entries.Length && entries[left].Priority < entries[smallest].Priority)
                {
                    smallest = left;
                }

                if (right < entries.Length && entries[right].Priority < entries[smallest].Priority)
                {
                    smallest = right;
                }

                if (smallest == parent)
                {
                    break;
                }

                Swap(parent, smallest);
                parent = smallest;
            }

            return true;
        }

        public void Dispose()
        {
            entries.Dispose();
        }

        void Swap(int a, int b)
        {
            Entry temp = entries[a];
            entries[a] = entries[b];
            entries[b] = temp;
        }
    }
}
