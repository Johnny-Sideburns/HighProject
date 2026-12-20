using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using Unity.Physics.Systems;
using UnityEngine;

using Unity.NetCode;

[WorldSystemFilter(
    WorldSystemFilterFlags.ServerSimulation |
    WorldSystemFilterFlags.ClientSimulation)]
[UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
//[UpdateInGroup(typeof(AfterPhysicsSystemGroup))]
partial struct ZombieAISystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<ZombieFSM>();
    }

        /*
        var world = SystemAPI.GetSingleton<PhysicsWorldSingleton>().PhysicsWorld;

        Debug.Log(world.NumBodies);
        Debug.Log(world.NumStaticBodies);
        */
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        //var physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>();
        var transformLookup = SystemAPI.GetComponentLookup<LocalToWorld>(true);
        var infectionLookup = SystemAPI.GetComponentLookup<Infection>(false);
        var ecbParallel = SystemAPI.GetSingleton <BeginSimulationEntityCommandBufferSystem .Singleton>().CreateCommandBuffer(state.WorldUnmanaged).AsParallelWriter();
        float deltaTime = SystemAPI.Time.DeltaTime;
        

        /*
        var getVictimHandle = new GetVictimJob
        {
            _physicsWorld = physicsWorld
        }.ScheduleParallel(state.Dependency);
        */

        new ZombieFSMJob{
            _transformLookup = transformLookup,
            _infectionLookup = infectionLookup,
            _ecb = ecbParallel,
            _dt = deltaTime
        }.Schedule();
        
        //state.Dependency = fsmHandle;
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
