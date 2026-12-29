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
partial struct InfectionSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<SimulationConfig>();
        state.RequireForUpdate<NPCFSM>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecbParallel = SystemAPI.GetSingleton <BeginSimulationEntityCommandBufferSystem .Singleton>().CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();
        var zombieCollider = SystemAPI.GetSingleton<NPCSpawner>().ZombieCollider;

        float deltaTime = SystemAPI.Time.DeltaTime;

        var job = new InfectionJob{
            _ecb = ecbParallel,
            _dt = deltaTime,
            _zombieCollider = zombieCollider

        };

        switch (SystemAPI.GetSingleton<SimulationConfig>().JobMode)
        {
            case JobMode.Run:
                state.CompleteDependency();
                job.Run();
                break;
            case JobMode.Schedule:
                job.Schedule();
                break;
            default:
                job.ScheduleParallel();
                break;
        }
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
