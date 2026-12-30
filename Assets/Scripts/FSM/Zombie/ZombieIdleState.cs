using Unity.Burst;
using Unity.Mathematics;
using Unity.NetCode;

[BurstCompile]
public static class ZombieIdleState
{
    public static EZombieState GetNextState(in NPC npc, in Zombie zombie)
    {
        if (npc.timer <= 0) return EZombieState.Roam;
        return EZombieState.Idle;
    }

    public static void EnterState(ref NPC npc, in GhostInstance ghost, NetworkTick tick, uint seed)
    {

        Random random = DeterministicNetRandom.CreateNetRandom(seed, ghost, tick, 8);
        
        npc.timer = 2 + random.NextFloat(0,2);
        npc.hasTarget = false;
    }

    public static void UpdateState(ref NPC npc, float dt)
    {
        npc.timer -= dt;
    }

    public static void ExitState(ref NPC npc)
    {
        npc.timer = 0;
    }
}
