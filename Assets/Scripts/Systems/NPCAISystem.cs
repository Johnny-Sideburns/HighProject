using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

[WorldSystemFilter(
    WorldSystemFilterFlags.ServerSimulation |
    WorldSystemFilterFlags.ClientSimulation)]
[UpdateInGroup(typeof(PredictedSimulationSystemGroup))]

/*
[WorldSystemFilter(WorldSystemFilterFlags.LocalSimulation)]
[UpdateInGroup(typeof(SimulationSystemGroup))]
*/
partial struct NPCAISystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<NPCFSM>();
        state.RequireForUpdate<RandomSeed>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        //Debug.Log($"NPCFsm executing in: {state.WorldUnmanaged.Name}");
        NetworkTick tick = SystemAPI.GetSingleton<NetworkTime>().ServerTick;
        
        float deltaTime = SystemAPI.Time.DeltaTime;
        uint seed = SystemAPI.GetSingleton<RandomSeed>().seed;
        
        new NPCFSMJob{
            _tick = tick,
            _dt = deltaTime,
            _seed = seed
        }.ScheduleParallel();
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
