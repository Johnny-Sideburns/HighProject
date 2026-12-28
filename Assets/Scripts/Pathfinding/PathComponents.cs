using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;

namespace HighProject.Pathfinding
{
    // Ask for a path: set Start and Goal, set PathResult.Status to Pending and enable this component.
    // PathfindingSystem answers in PathResult and PathWaypoint and disables the component again.
    // Positions are local metres on the map: x east, y north (the scene's x and z axes).
    [GhostEnabledBit]
    public struct PathRequest : IComponentData, IEnableableComponent
    {
        [GhostField] public float2 Start;
        [GhostField] public float2 Goal;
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

    public struct PathResult : IComponentData
    {
        [GhostField] public PathStatus Status;

        // Index of the waypoint the agent is walking to. Set to 0 when a path is found; the agent advances it.
        [GhostField] public int NextWaypoint;
    }

    // The found path, in walking order. The start is left out (the agent is already there) and the last
    // waypoint is exactly PathRequest.Goal.
    public struct PathWaypoint : IBufferElementData
    {
        [GhostField] public float2 Position;
    }
}
