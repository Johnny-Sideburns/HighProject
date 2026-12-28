using Unity.Burst;
using Unity.Mathematics;
using Unity.NetCode;

[BurstCompile]
public static class NPCIdleState
{
    public static ENPCState GetNextState(ref NPC npc)
    {
        if (npc.timer <= 0) return ENPCState.Walk;
        return ENPCState.Idle;
    }

    public static void EnterState(ref NPC npc, in GhostInstance ghost, NetworkTick tick, uint seed)
    {
        
        Random random = DeterministicNetRandom.CreateNetRandom(seed, ghost, tick, 8);
        npc.timer = 4 + random.NextFloat(0,3);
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
