using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;

[BurstCompile]
[WithAll(typeof(Simulate))]
public partial struct GrappleJob : IJobEntity
{
    public EntityCommandBuffer.ParallelWriter _ecb;
    public float _dt;

    public void Execute([ChunkIndexInQuery] int sortKey, Entity entity, ref Grappled grappled)
    {
        grappled.timer -= _dt;
        if (grappled.timer > 0) return;
        _ecb.SetComponentEnabled<Grappled>(sortKey, entity, false);
    }
}