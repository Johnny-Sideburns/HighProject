using Unity.Burst;
using Unity.Mathematics;
using Unity.Entities;

[BurstCompile]
public static class ZombieIdleState
{
    //[BurstCompile]
    public static EZombieState GetNextState(in NPC npc, in Zombie zombie)
    {
        //if (zombie.target != Entity.Null) return EZombieState.Hunt;
        if (npc.timer <= 0) return EZombieState.Roam;
        return EZombieState.Idle;
    }

    //[BurstCompile]
    public static void EnterState(ref NPC npc, ref NPCRandom npcRandom)
    {
        Unity.Mathematics.Random random = new Unity.Mathematics.Random(npcRandom.random);
        npcRandom.random = random.NextUInt();
        npc.timer = random.NextFloat(0,4);
        npc.hasTarget = false;
    }

    //[BurstCompile]
    public static void UpdateState(ref NPC npc, float dt)
    {
        npc.timer -= dt;
    }

    //[BurstCompile]
    public static void ExitState(ref NPC npc)
    {
        npc.timer = 0;
    }
}
