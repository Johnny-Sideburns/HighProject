using Unity.Burst;

[BurstCompile]
public static class ZombieIdleState
{
    public static EZombieState GetNextState(in NPC npc, in Zombie zombie)
    {
        if (npc.timer <= 0) return EZombieState.Roam;
        return EZombieState.Idle;
    }

    public static void EnterState(ref NPC npc, ref NPCRandom npcRandom)
    {
        Unity.Mathematics.Random random = new Unity.Mathematics.Random(npcRandom.random);
        npcRandom.random = random.NextUInt();
        npc.timer = random.NextFloat(0,4);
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
