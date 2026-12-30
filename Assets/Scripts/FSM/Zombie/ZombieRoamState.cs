using Unity.Burst;
using Unity.Transforms;
using Unity.Mathematics;
using Unity.Entities;
using HighProject.Pathfinding;
using Unity.NetCode;


[BurstCompile]
public static class ZombieRoamState
{
    public static EZombieState GetNextState(in LocalTransform transform, in Zombie zombie,in PathRequest pathRequest, in PathResult pathResult)
    {
        if (zombie.target != Entity.Null) return EZombieState.Hunt;
        if (pathResult.Status == PathStatus.NotFound) return EZombieState.Idle;
        if (pathResult.Status == PathStatus.Found && math.distance(transform.Position.xz, pathRequest.Goal) < 0.2f) return EZombieState.Idle;

        return EZombieState.Roam;
    }

    public static void EnterState(int sortKey, in Entity entity, ref NPC npc, ref Zombie zombie, in LocalTransform transform, in GhostInstance ghost, NetworkTick tick, uint seed, EntityCommandBuffer.ParallelWriter ecb,
        ref PathRequest pathRequest, EnabledRefRW<PathRequest> pathRequestEnabled, ref PathResult pathResult)
    {
        zombie.target = Entity.Null;
        ecb.SetComponentEnabled<Targeting>(sortKey, entity, true);
        Random random = DeterministicNetRandom.CreateNetRandom(seed, ghost, tick, 8);
        
        float randomX = random.NextFloat(-20f, 20f);
        float randomZ = random.NextFloat(-20f, 20f);
  
        // Ask for a path to the goal; the agent waits until it arrives.
        pathRequest.Start = transform.Position.xz;
        pathRequest.Goal = transform.Position.xz + new float2(randomX, randomZ);
        pathResult.Status = PathStatus.Pending;
        pathRequestEnabled.ValueRW = true;
        npc.hasTarget = false;
    }

    public static void UpdateState(ref NPC npc, in LocalTransform transform, ref PathResult pathResult, in DynamicBuffer<PathWaypoint> waypoints)
    {
        if (pathResult.Status != PathStatus.Found) return;

        // Walk to the waypoints one after another; MovementJob moves the agent towards npc.targetPosition.
        float2 waypoint = waypoints[pathResult.NextWaypoint].Position;
        if (math.distance(transform.Position.xz, waypoint) < 0.2f && pathResult.NextWaypoint < waypoints.Length - 1)
        {
            pathResult.NextWaypoint++;
            waypoint = waypoints[pathResult.NextWaypoint].Position;
        }
        npc.targetPosition = new float3(waypoint.x, transform.Position.y, waypoint.y);
        npc.hasTarget = true;
    }

    public static void ExitState(ref NPC npc, EnabledRefRW<PathRequest> requestEnabled, ref PathResult pathResult)
    {
        npc.hasTarget = false;
        requestEnabled.ValueRW = false;
        pathResult.Status = PathStatus.None;
    }
}