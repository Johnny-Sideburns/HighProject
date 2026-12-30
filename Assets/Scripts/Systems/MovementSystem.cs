using HighProject.Simulation;
using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;

// Only the server simulates agents; clients interpolate them.
[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(PredictedSimulationSystemGroup))]

/*
[WorldSystemFilter(WorldSystemFilterFlags.LocalSimulation)]
[UpdateInGroup(typeof(SimulationSystemGroup))]
*/
partial struct MovementSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<SimulationConfig>();
        state.RequireForUpdate<NPC>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecbParallel = SystemAPI.GetSingleton <BeginSimulationEntityCommandBufferSystem .Singleton>().CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();

        float deltaTime = SystemAPI.Time.DeltaTime;

        var grappleJob = new GrappleJob
        {
            _ecb = ecbParallel,
            _dt = deltaTime
        };

        var movementJob = new MovementJob{
            _dt = deltaTime,
        };

        switch (SystemAPI.GetSingleton<SimulationConfig>().JobMode)
        {
            case JobMode.Run:
                state.CompleteDependency();
                grappleJob.Run();
                movementJob.Run();
                break;
            case JobMode.Schedule:
                grappleJob.Schedule();
                movementJob.Schedule();
                break;
            default:
                grappleJob.ScheduleParallel();
                movementJob.ScheduleParallel();
                break;
        }
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
