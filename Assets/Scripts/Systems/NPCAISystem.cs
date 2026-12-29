using HighProject.Simulation;
using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;
using UnityEngine;

// Only the server simulates agents; clients interpolate them.
[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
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
        state.RequireForUpdate<SimulationConfig>();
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
        
        var job = new NPCFSMJob{
            _tick = tick,
            _dt = deltaTime,
            _seed = seed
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
