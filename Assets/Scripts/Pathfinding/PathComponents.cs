using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;

namespace HighProject.Pathfinding
{
    // Ask for a path: set Start and Goal, set PathResult.Status to Pending and enable this component.
    // PathfindingSystem answers in PathResult and PathWaypoint and disables the component again.
    // Positions are local metres on the map: x east, y north (the scene's x and z axes).
    [GhostComponent(PrefabType = GhostPrefabType.Server)]
    public struct PathRequest : IComponentData, IEnableableComponent
    {
        public float2 Start;
        public float2 Goal;
    }

    public enum PathStatus : byte
    {
        // No path was asked for yet.
        None = 0,

        // Asked for, not answered yet.
        Pending = 1,

        // PathWaypoint holds the path.
        Found = 2,

        // Start or goal is outside the map or blocked, or the goal cannot be reached from the start.
        NotFound = 3
    }

    [GhostComponent(PrefabType = GhostPrefabType.Server)]
    public struct PathResult : IComponentData
    {
        public PathStatus Status;

        // Index of the waypoint the agent is walking to. Set to 0 when a path is found; the agent advances it.
        public int NextWaypoint;
    }

    // The found path, in walking order. The start is left out (the agent is already there) and the last
    // waypoint is exactly PathRequest.Goal.
    [GhostComponent(PrefabType = GhostPrefabType.Server)]
    public struct PathWaypoint : IBufferElementData
    {
        public float2 Position;
    }
}
