using Unity.Burst;
using Unity.Transforms;
using UnityEngine;
using Unity.Mathematics;

[BurstCompile]
public static class NPCWalkState
{
    //[BurstCompile]
    public static ENPCState GetNextState(ref NPC npc, ref LocalTransform transform)
    {
        if (math.distance(transform.Position, npc.targetPosition) < 0.2f) return ENPCState.Idle;
        return ENPCState.Walk;
    }

    //[BurstCompile]
    public static void EnterState(ref NPC npc, ref LocalTransform transform, ref NPCRandom npcRandom)
    {
        Unity.Mathematics.Random random = new Unity.Mathematics.Random(npcRandom.random);
        npcRandom.random = random.NextUInt();
        
        float randomX = random.NextFloat(-50f, 50f);
        float randomZ = random.NextFloat(-50f, 50f);
        npc.targetPosition = new float3(randomX, 1, randomZ);
        npc.hasTarget = true;
    }

    //[BurstCompile]
    public static void UpdateState(ref NPC npc, ref LocalTransform transform, float deltaTime)
    {
        /*
        float3 direction = math.normalize(npc.targetPosition - transform.Position);
        transform.Position += deltaTime * npc.speed * direction;
        */
    }

    //[BurstCompile]
    public static void ExitState(ref NPC npc)
    {
        npc.hasTarget = false;
    }
}