using HighProject.Pathfinding;
using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;
using Unity.Mathematics;

[BurstCompile]
public static class NPCWalkState
{
    //[BurstCompile]
    public static ENPCState GetNextState(ref LocalTransform transform, in PathRequest pathRequest, in PathResult pathResult)
    {
        // The random goal was inside a building or cut off: stand idle and pick a new one later.
        if (pathResult.Status == PathStatus.NotFound) return ENPCState.Idle;
        if (pathResult.Status == PathStatus.Found && math.distance(transform.Position.xz, pathRequest.Goal) < 0.2f) return ENPCState.Idle;
        return ENPCState.Walk;
    }

    //[BurstCompile]
    public static void EnterState(ref NPC npc, ref LocalTransform transform, ref NPCRandom npcRandom,
        ref PathRequest pathRequest, EnabledRefRW<PathRequest> pathRequestEnabled, ref PathResult pathResult)
    {
        Unity.Mathematics.Random random = new Unity.Mathematics.Random(npcRandom.random);
        npcRandom.random = random.NextUInt();

        // A goal up to 50 m away, so agents wander their part of the city and paths stay short.
        float randomX = random.NextFloat(-50f, 50f);
        float randomZ = random.NextFloat(-50f, 50f);

        // Ask for a path to the goal; the agent waits until it arrives.
        pathRequest.Start = transform.Position.xz;
        pathRequest.Goal = transform.Position.xz + new float2(randomX, randomZ);
        pathResult.Status = PathStatus.Pending;
        pathRequestEnabled.ValueRW = true;
        npc.hasTarget = false;
    }

    //[BurstCompile]
    public static void UpdateState(ref NPC npc, ref LocalTransform transform, ref PathResult pathResult, in DynamicBuffer<PathWaypoint> waypoints)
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

    //[BurstCompile]
    public static void ExitState(ref NPC npc)
    {
        npc.hasTarget = false;
    }
}