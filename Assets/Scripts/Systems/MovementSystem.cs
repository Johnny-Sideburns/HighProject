using Unity.Burst;
using Unity.Entities;

partial struct MovementSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<NPC>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecbParallel = SystemAPI.GetSingleton <BeginSimulationEntityCommandBufferSystem .Singleton>().CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();

        float deltaTime = SystemAPI.Time.DeltaTime;

        new GrappleJob
        {
            _ecb = ecbParallel,
            _dt = deltaTime
        }.ScheduleParallel();
        
        new MovementJob{
            _dt = deltaTime,
        }.ScheduleParallel();
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
