using Unity.Burst;
using Unity.Entities;

[BurstCompile]
public static class ZombieBiteState
{
    public static EZombieState GetNextState(in NPC npc, in Zombie zombie)
    {
        if (npc.timer <= 0) return EZombieState.Roam;
        if (zombie.target == Entity.Null) return EZombieState.Roam;
        return EZombieState.Bite;
    }

    public static void EnterState(ref NPC npc, ref NPCRandom npcRandom, in Zombie zombie, EntityCommandBuffer.ParallelWriter _ecb)
    {
        Unity.Mathematics.Random random = new Unity.Mathematics.Random(npcRandom.random);
        npcRandom.random = random.NextUInt();
        float r = random.NextFloat(0,3);
        npc.timer = r;
        if (zombie.target != Entity.Null)
        {
            /*
            _ecb.AddComponent(zombie.target.Index, zombie.target, new Grappled{
                timer = r
                });
            */
            _ecb.SetComponentEnabled<Grappled>(zombie.target.Index, zombie.target, true);
        }
        npc.hold = true;
    }

    public static void UpdateState(ref NPC npc, ref Zombie zombie, float dt, ComponentLookup<Infection> infectionLookup)
    {
        npc.timer += dt;
        if (npc.timer >= zombie.biteCoolDown && zombie.target != Entity.Null)
        {    
            if (infectionLookup.TryGetRefRW(zombie.target, out var targetInfection))
                {
                    targetInfection.ValueRW.isInfected = true;
                    targetInfection.ValueRW.infection += 8;
                    npc.timer = -1;
                }
            else
            {
                zombie.target = Entity.Null;
                
            }
        }
    }

    public static void ExitState(ref NPC npc, ref Zombie zombie)
    {
        npc.timer = 0;
        npc.hold = false;
        zombie.target = Entity.Null;
    }
}
