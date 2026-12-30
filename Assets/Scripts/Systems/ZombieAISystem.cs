using HighProject.Simulation;
using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

using Unity.NetCode;

// Only the server simulates agents; clients interpolate them.
[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(PredictedSimulationSystemGroup))]


/*
[WorldSystemFilter(WorldSystemFilterFlags.LocalSimulation)]
[UpdateInGroup(typeof(SimulationSystemGroup))]
*/
partial struct ZombieAISystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<SimulationConfig>();
        state.RequireForUpdate<ZombieFSM>();
        state.RequireForUpdate<RandomSeed>();
        //state.RequireForUpdate<DonTDoThisFlag>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        NetworkTick tick = SystemAPI.GetSingleton<NetworkTime>().ServerTick;
        //if (!tick.IsValid) return;
        var transformLookup = SystemAPI.GetComponentLookup<LocalTransform>(true);
        var infectionLookup = SystemAPI.GetComponentLookup<Infection>(false);
        var ecbParallel = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem .Singleton>().CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();
        float deltaTime = SystemAPI.Time.DeltaTime;

        uint seed = SystemAPI.GetSingleton<RandomSeed>().seed;

        var job = new ZombieFSMJob{
            _transformLookup = transformLookup,
            _infectionLookup = infectionLookup,
            _ecb = ecbParallel,
            _dt = deltaTime,
            _tick = tick,
            _seed = seed
        };

        // A biting zombie writes to its victim's Infection, and two zombies can bite the same victim.
        // So this job always stays on one thread, also in the ScheduleParallel mode.
        if (SystemAPI.GetSingleton<SimulationConfig>().JobMode == JobMode.Run)
        {
            state.CompleteDependency();
            job.Run();
        }
        else
        {
            job.Schedule();
        }
        
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
