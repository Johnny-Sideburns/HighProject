using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;
using Unity.Burst;

[BurstCompile]
[WithNone(typeof(Grappled))]
[WithAll(typeof(Simulate))]
public partial struct MovementJob : IJobEntity
{
    public float _dt;
    public void Execute(ref LocalTransform transform, ref NPC npc)
    {
        if (npc.hold) return;
        if (!npc.hasTarget) return;
        float3 direction = npc.targetPosition - transform.Position;
        direction = math.normalize(direction);
        float run = npc.isRunning? 2 : 1;
        transform.Position += _dt * npc.speed * run * direction;
    }
}
