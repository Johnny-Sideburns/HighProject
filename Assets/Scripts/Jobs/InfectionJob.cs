using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Physics;
using Unity.Physics.Extensions;

[BurstCompile]
[WithAll(typeof(Simulate))]
public partial struct InfectionJob : IJobEntity
{
    public EntityCommandBuffer.ParallelWriter _ecb;
    public float _dt;
    public BlobAssetReference<Collider> _zombieCollider;

    [BurstCompile]
    public void Execute([ChunkIndexInQuery] int sortKey, Entity entity, ref Infection infection, ref AgentState agentState, ref PhysicsCollider collider)
    {
        if (!infection.isInfected) return;
        agentState.Value = EAgentState.Infected;
        infection.infection += _dt;
        if (infection.infection >= 20)
        {
            /*
            _ecb.RemoveComponent<NPCFSM>(sortKey, entity);
            _ecb.RemoveComponent<Infection>(sortKey, entity);
            _ecb.AddComponent(sortKey, entity, new ZombieFSM
            {
                state = EZombieState.Idle,
                initiated = false
            });
            _ecb.AddComponent(sortKey, entity, new Zombie
            {
                hasTarget = false,
                target = Entity.Null,
                biteCoolDown = 5f
            });
            */
            _ecb.SetComponentEnabled<NPCFSM>(sortKey, entity, false);
            //_ecb.SetComponentEnabled<Infection>(sortKey, entity, false);
            _ecb.SetComponentEnabled<ZombieFSM>(sortKey, entity, true);
            _ecb.SetComponentEnabled<Zombie>(sortKey, entity, true);
            agentState.Value = EAgentState.Zombie;
            collider.Value = _zombieCollider;
        }
    }
}