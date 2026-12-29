using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using Unity.Physics.Systems;
using UnityEngine;

using Unity.NetCode;
[WorldSystemFilter(
    WorldSystemFilterFlags.ServerSimulation |
    WorldSystemFilterFlags.ClientSimulation)]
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
        state.RequireForUpdate<ZombieFSM>();
        state.RequireForUpdate<NPCFSM>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>();
        var ecbParallel = SystemAPI.GetSingleton<BeginSimulationEntityCommandBufferSystem .Singleton>().CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();

        state.Dependency = new GetVictimJob
        {
            _physicsWorld = physicsWorld,
            _ecb = ecbParallel
        }.ScheduleParallel(state.Dependency);

        
        /*
        new GetVictimJob
        {
            _physicsWorld = physicsWorld
        }.Schedule();
        */
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
