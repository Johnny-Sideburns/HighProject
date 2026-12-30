using HighProject.Simulation;
using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using Unity.Physics.Systems;
using UnityEngine;

using Unity.NetCode;
// Only the server simulates agents; clients interpolate them.
[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
/*

[WorldSystemFilter(WorldSystemFilterFlags.LocalSimulation)]
*/
[UpdateInGroup(typeof(AfterPhysicsSystemGroup))]
[WithAll(typeof(Simulate))]
partial struct ZombieTargetSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<SimulationConfig>();
        state.RequireForUpdate<ZombieFSM>();
        state.RequireForUpdate<NPCFSM>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>();

        var job = new GetVictimJob
        {
            _physicsWorld = physicsWorld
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
