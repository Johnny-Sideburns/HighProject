using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

using Unity.NetCode;

[WorldSystemFilter(
    WorldSystemFilterFlags.ServerSimulation |
    WorldSystemFilterFlags.ClientSimulation)]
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
        state.RequireForUpdate<ZombieFSM>();
        state.RequireForUpdate<RandomSeed>();
        //state.RequireForUpdate<DonTDoThisFlag>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        NetworkTick tick = SystemAPI.GetSingleton<NetworkTime>().ServerTick;
        //if (!tick.IsValid) return;
        var transformLookup = SystemAPI.GetComponentLookup<LocalToWorld>(true);
        var infectionLookup = SystemAPI.GetComponentLookup<Infection>(false);
        var ecbParallel = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem .Singleton>().CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();
        float deltaTime = SystemAPI.Time.DeltaTime;

        uint seed = SystemAPI.GetSingleton<RandomSeed>().seed;

        new ZombieFSMJob{
            _transformLookup = transformLookup,
            _infectionLookup = infectionLookup,
            _ecb = ecbParallel,
            _dt = deltaTime,
            _tick = tick,
            _seed = seed
        }.Schedule();
        
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
