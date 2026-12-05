using Unity.Burst;
using Unity.Mathematics;

using UnityEngine;

[BurstCompile]
public static class NPCIdleState
{
    //[BurstCompile]
    public static ENPCState GetNextState(ref NPC npc)
    {
        if (npc.timer <= 0) return ENPCState.Walk;
        return ENPCState.Idle;
    }

    //[BurstCompile]
    public static void EnterState(ref NPC npc, ref NPCRandom npcRandom)
    {
        Unity.Mathematics.Random random = new Unity.Mathematics.Random(npcRandom.random);
        npcRandom.random = random.NextUInt();
        npc.timer = 4 + random.NextFloat(0,3);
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
