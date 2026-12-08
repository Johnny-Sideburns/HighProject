using Unity.Entities;

public partial struct GrappleJob : IJobEntity
{
    public EntityCommandBuffer.ParallelWriter _ecb;
    public float _dt;

    public void Execute([ChunkIndexInQuery] int sortKey, Entity entity, ref Grappled grappled)
    {
        grappled.timer -= _dt;
        if (grappled.timer > 0) return;
        _ecb.RemoveComponent<Grappled>(sortKey, entity);
    }
}

public struct Grappled : IComponentData{
    public float timer;
}