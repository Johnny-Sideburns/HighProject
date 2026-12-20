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
    public void Execute([ChunkIndexInQuery] int sortKey, Entity entity, ref Infection infection, ref BaseColor baseColor, ref PhysicsCollider collider)
    {
        if (!infection.isInfected) return;
        infection.infection += _dt;
        if (infection.infection >= 20)
        {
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
            baseColor.color = new float4(0f,1f,0f,1f);    
            collider.Value = _zombieCollider;
        }
    }
}

public struct Infection : IComponentData
{
    [GhostField]
    public float infection;
    [GhostField]
    public bool isInfected;
}

public struct Zombie : IComponentData
{
    [GhostField]
    public bool hasTarget;
    [GhostField]
    public Entity target;
    [GhostField]
    public float biteCoolDown;
}