using Unity.Burst;
using Unity.Transforms;
using Unity.Mathematics;
using Unity.Entities;

[BurstCompile]
public static class ZombieRoamState
{
    //[BurstCompile]
    public static EZombieState GetNextState(in NPC npc, in LocalTransform transform, in Zombie zombie)
    {
        if (zombie.target != Entity.Null) return EZombieState.Hunt;
        if (math.distance(transform.Position, npc.targetPosition) < 0.2f) return EZombieState.Idle;
        return EZombieState.Roam;
    }

    //[BurstCompile]
    public static void EnterState(ref NPC npc, in LocalTransform transform, ref NPCRandom npcRandom)
    {
        Unity.Mathematics.Random random = new Unity.Mathematics.Random(npcRandom.random);
        npcRandom.random = random.NextUInt();
        
        float randomX = random.NextFloat(-10f, 10f);
        float randomZ = random.NextFloat(-10f, 10f);
        randomX = math.clamp(transform.Position.x + randomX, -50f, 50f);
        randomZ = math.clamp(transform.Position.z + randomZ, -50f, 50f);
        npc.targetPosition = new float3(randomX, 1, randomZ);
        
        npc.hasTarget = true;
    }

    //[BurstCompile]
    public static void UpdateState()
    {
    }

    //[BurstCompile]
    public static void ExitState(ref NPC npc)
    {
        npc.hasTarget = false;
    }
}