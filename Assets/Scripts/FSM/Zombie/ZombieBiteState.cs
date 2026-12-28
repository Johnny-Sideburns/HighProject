using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;
using Unity.Mathematics;

[BurstCompile]
public static class ZombieBiteState
{
    public static EZombieState GetNextState(in NPC npc, in Zombie zombie)
    {
        if (npc.timer <= 0) return EZombieState.Idle;
        if (zombie.target == Entity.Null) return EZombieState.Idle;
        return EZombieState.Bite;
    }

    public static void EnterState([ChunkIndexInQuery] int sortKey, ref NPC npc, in GhostInstance ghost, NetworkTick tick, uint seed, in Zombie zombie, EntityCommandBuffer.ParallelWriter _ecb)
    {

        Random random = DeterministicNetRandom.CreateNetRandom(seed, ghost, tick, 10);
        float r = random.NextFloat(0,3);
        npc.timer = r;
        
        if (zombie.target != Entity.Null)
        {
            //_ecb.SetComponentEnabled<Grappled>(zombie.target.Index, zombie.target, true);
            _ecb.SetComponent(sortKey, zombie.target, new Grappled
            {
                timer = r
            });
            _ecb.SetComponentEnabled<Grappled>(sortKey, zombie.target, true);
            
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
                    if (targetInfection.ValueRW.infection >= 20)
                    {
                        zombie.target = Entity.Null;
                        return;    
                    }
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
