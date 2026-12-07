using Unity.Burst;
using Unity.Transforms;
using Unity.Mathematics;
using Unity.Entities;

[BurstCompile]
public static class ZombieBiteState
{
    //[BurstCompile]
    public static EZombieState GetNextState(in NPC npc, in Zombie zombie)
    {
        if (npc.timer <= 0) return EZombieState.Roam;
        if (zombie.target == Entity.Null) return EZombieState.Roam;
        return EZombieState.Bite;
    }

    //[BurstCompile]
    public static void EnterState(ref NPCRandom npcRandom, in Zombie zombie, ComponentLookup<NPC> componentLookup)
    {
        Unity.Mathematics.Random random = new Unity.Mathematics.Random(npcRandom.random);
        npcRandom.random = random.NextUInt();
        //npc.timer = random.NextFloat(0,3);
        if (componentLookup.TryGetComponent(zombie.target, out var targetNPC))
        {
            targetNPC.hold = true;
        }
        //npc.hold = true;
    }

    //[BurstCompile]
    public static void UpdateState(ref NPC npc, ref Zombie zombie, float dt, EntityCommandBuffer.ParallelWriter _ecb)
    {
        npc.timer += dt;
        if (npc.timer >= zombie.biteCoolDown && zombie.target != Entity.Null)
        {
            _ecb.AddComponent(zombie.target.Index, zombie.target, new Infection{infection = 18});
            npc.timer = -1;
            zombie.target = Entity.Null;
        }

    }

    //[BurstCompile]
    public static void ExitState(ref NPC npc)
    {
        npc.timer = 0;
        npc.hold = false;
        
    }
}
