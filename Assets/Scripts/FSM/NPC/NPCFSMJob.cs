using Unity.Entities;
using Unity.Burst;
using Unity.Transforms;
using Unity.Physics;

[BurstCompile]
public partial struct NPCFSMJob : IJobEntity
{
    public float _dt;
    
    [BurstCompile]
    public void Execute(ref LocalTransform transform, ref NPCFSM npcFsm, ref NPC npc, ref NPCRandom npcRandom, ref PhysicsCollider collider)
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
                    NPCWalkState.EnterState(ref npc, ref transform, ref npcRandom);
                    npcFsm.initiated = true;
                    break;
                }

                nextState = NPCWalkState.GetNextState(ref npc, ref transform);
                if (nextState == state) 
                {
                    NPCWalkState.UpdateState(ref npc, ref transform, _dt);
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
    public ENPCState state;
    public bool initiated;
}