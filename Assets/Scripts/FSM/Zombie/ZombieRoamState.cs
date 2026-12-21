using Unity.Burst;
using Unity.Transforms;
using Unity.Mathematics;
using Unity.Entities;
using HighProject.Pathfinding;


[BurstCompile]
public static class ZombieRoamState
{
    public static EZombieState GetNextState(in NPC npc, in LocalTransform transform, in Zombie zombie,in PathRequest pathRequest, in PathResult pathResult)
    {
        if (zombie.target != Entity.Null) return EZombieState.Hunt;
        if (pathResult.Status == PathStatus.NotFound) return EZombieState.Idle;
        //if (math.distance(transform.Position, npc.targetPosition) < 0.2f) return EZombieState.Idle;
        if (pathResult.Status == PathStatus.Found && math.distance(transform.Position.xz, pathRequest.Goal) < 0.2f) return EZombieState.Idle;

        return EZombieState.Roam;
    }

    public static void EnterState(ref NPC npc, in LocalTransform transform, ref NPCRandom npcRandom,
        ref PathRequest pathRequest, EnabledRefRW<PathRequest> pathRequestEnabled, ref PathResult pathResult)
    {
        Unity.Mathematics.Random random = new Unity.Mathematics.Random(npcRandom.random);
        npcRandom.random = random.NextUInt();
        
        float randomX = random.NextFloat(-10f, 10f);
        float randomZ = random.NextFloat(-10f, 10f);
        /*
        randomX = transform.Position.x + randomX;
        randomZ = transform.Position.z + randomZ;
        npc.targetPosition = new float3(randomX, 1, randomZ);
        
        npc.hasTarget = true;

        Unity.Mathematics.Random random = new Unity.Mathematics.Random(npcRandom.random);
        npcRandom.random = random.NextUInt();
        */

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

    public static void ExitState(ref NPC npc)
    {
        npc.hasTarget = false;
    }
}