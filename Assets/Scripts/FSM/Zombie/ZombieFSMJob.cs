using HighProject.Pathfinding;
using Unity.Entities;
using Unity.Transforms;
using Unity.Burst;
using Unity.Collections;
using Unity.NetCode;

[BurstCompile]
[WithPresent(typeof(PathRequest))]
[WithAll(typeof(Simulate))]
public partial struct ZombieFSMJob : IJobEntity
{
    [ReadOnly]
    public ComponentLookup<LocalTransform> _transformLookup;
    public ComponentLookup<Infection> _infectionLookup;
    public EntityCommandBuffer.ParallelWriter _ecb;
    public float _dt;
    public NetworkTick _tick;
    public uint _seed;
    
    [BurstCompile]
    public void Execute([ChunkIndexInQuery] int sortKey, in Entity entity,in LocalTransform transform, ref ZombieFSM zombieFsm, ref NPC npc, ref Zombie zombie, in GhostInstance ghost,
        ref PathRequest pathRequest, EnabledRefRW<PathRequest> pathRequestEnabled, ref PathResult pathResult, in DynamicBuffer<PathWaypoint> waypoints)
    {
        EZombieState state = zombieFsm.state;
        EZombieState nextState;
        switch (state)
        {
            case EZombieState.Hunt:
                if (!zombieFsm.initiated)
                {
                    ZombieHuntState.EnterState(ref npc, ref zombie,_transformLookup);
                    zombieFsm.initiated = true;
                    break;
                }

                nextState = ZombieHuntState.GetNextState(in npc, in transform, in zombie);
                if (nextState == state)
                {
                    ZombieHuntState.UpdateState(ref npc, ref zombie, in transform, _transformLookup);
                    break;
                }
                ZombieHuntState.ExitState(ref npc, ref zombie);
                zombieFsm.state = nextState;
                zombieFsm.initiated = false;
                break;
            
            case EZombieState.Roam:
                if (!zombieFsm.initiated)
                {
                    ZombieRoamState.EnterState(ref npc, ref zombie, in transform, in ghost, _tick, _seed,
                    ref pathRequest, pathRequestEnabled, ref pathResult);
                    zombieFsm.initiated = true;
                    break;
                }
                
                nextState = ZombieRoamState.GetNextState(in transform, in zombie, in pathRequest, in pathResult);
                if (nextState == state) 
                {
                    ZombieRoamState.UpdateState(sortKey, in entity, ref npc, in transform, _dt, _ecb,
                    ref pathResult, in waypoints);
                    break;
                }
                ZombieRoamState.ExitState(sortKey, in entity, ref npc, _ecb,
                pathRequestEnabled, ref pathResult
                );
                zombieFsm.state = nextState;
                zombieFsm.initiated = false;
                break;

            case EZombieState.Idle:
                if (!zombieFsm.initiated)
                {
                    ZombieIdleState.EnterState(ref npc, in ghost, _tick, _seed);
                    zombieFsm.initiated = true;
                    break;
                }

                nextState = ZombieIdleState.GetNextState(in npc, in zombie);
                if (nextState == state) 
                {
                    ZombieIdleState.UpdateState(ref npc, _dt);
                    break;
                }
                ZombieIdleState.ExitState(ref npc);
                zombieFsm.state = nextState;
                zombieFsm.initiated = false;
                break;
            
            case EZombieState.Bite:
                if (!zombieFsm.initiated)
                {
                    ZombieBiteState.EnterState(sortKey, ref npc, in ghost, _tick, _seed, in zombie, _ecb);
                    zombieFsm.initiated = true;
                    break;
                }

                nextState = ZombieBiteState.GetNextState(in npc, in zombie);
                if (nextState == state) 
                {
                    ZombieBiteState.UpdateState(ref npc, ref zombie, _dt, _infectionLookup);
                    break;
                }
                ZombieBiteState.ExitState(ref npc, ref zombie);
                zombieFsm.state = nextState;
                zombieFsm.initiated = false;
                break;
                
            default:
                break;
        }
    }
}

public enum EZombieState : byte
{
    Roam = 0,
    Idle = 1,
    Hunt = 2,
    Bite = 3
}