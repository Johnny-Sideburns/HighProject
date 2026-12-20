using HighProject.Pathfinding;
using Unity.Entities;
using Unity.Burst;
using Unity.Transforms;
using Unity.Physics;
using Unity.NetCode;

[BurstCompile]
[WithPresent(typeof(PathRequest))] // run for every NPC, not only those with an open path request
[WithAll(typeof(Simulate))]
public partial struct NPCFSMJob : IJobEntity
{
    public float _dt;

    [BurstCompile]
    public void Execute(ref LocalTransform transform, ref NPCFSM npcFsm, ref NPC npc, ref NPCRandom npcRandom,
        ref PathRequest pathRequest, EnabledRefRW<PathRequest> pathRequestEnabled, ref PathResult pathResult, in DynamicBuffer<PathWaypoint> waypoints)
    {
        ENPCState state = npcFsm.state;
        ENPCState nextState;
        switch (state)
        {
            case ENPCState.Idle:
                if (!npcFsm.initiated)
                {
                    NPCIdleState.EnterState(ref npc, ref npcRandom);
                    npcFsm.initiated = true;
                    break;
                }
                nextState = NPCIdleState.GetNextState(ref npc);
                if (nextState == state) 
                {
                    NPCIdleState.UpdateState(ref npc, _dt);
                    break;
                }
                NPCIdleState.ExitState(ref npc);
                npcFsm.state = nextState;
                npcFsm.initiated = false;
                break;

            case ENPCState.Walk:
                if (!npcFsm.initiated)
                {
                    NPCWalkState.EnterState(ref npc, ref transform, ref npcRandom, ref pathRequest, pathRequestEnabled, ref pathResult);
                    npcFsm.initiated = true;
                    break;
                }

                nextState = NPCWalkState.GetNextState(ref transform, in pathRequest, in pathResult);
                if (nextState == state)
                {
                    NPCWalkState.UpdateState(ref npc, ref transform, ref pathResult, in waypoints);
                    break;
                }
                NPCWalkState.ExitState(ref npc);
                npcFsm.state = nextState;
                npcFsm.initiated = false;
                break;
                
            default:
                break;
        }
    }
}

public enum ENPCState : byte
{
    Idle = 0,
    Walk = 1,
    Grappled = 2
}

public struct NPCFSM : IComponentData
{
    //[GhostField]
    public ENPCState state;
    //[GhostField]
    public bool initiated;
}