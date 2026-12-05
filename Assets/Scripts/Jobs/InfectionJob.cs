using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Extensions;

[BurstCompile]
public partial struct InfectionJob : IJobEntity
{
    public EntityCommandBuffer.ParallelWriter _ecb;
    public float _dt;
    public BlobAssetReference<Collider> _zombieCollider;

    [BurstCompile]
    public void Execute([ChunkIndexInQuery] int sortKey, Entity entity, ref Infection infection, ref BaseColor baseColor, ref PhysicsCollider collider)
    {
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
            //TODO: this needs to be fixed, make unique is going to create TONS of new collider categories
            //collider.MakeUnique(entity, _ecb, sortKey);
            collider.Value = _zombieCollider;
            /*
            */
        }
    }
}

public struct Infection : IComponentData
{
    public float infection;
}

public struct Zombie : IComponentData
{
    public bool hasTarget;
    public Entity target;
    public float biteCoolDown;
}