using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;

// Shows agents half a second in the past on the client. With 10,000 agents one agent gets an update only about
// every 0.7 s, and the default delay of 2 ticks would leave nothing to interpolate towards.
// Keep it below 32 ticks: the client stores only the last 32 updates of an agent.
[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
[UpdateInGroup(typeof(InitializationSystemGroup))]
partial struct InterpolationDelaySystem : ISystem
{
    const uint DelayMs = 500;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        ClientTickRate tickRate = NetworkTimeSystem.DefaultClientTickRate;
        tickRate.InterpolationTimeMS = DelayMs;
        state.EntityManager.CreateSingleton(tickRate);
        state.Enabled = false;
    }
}
