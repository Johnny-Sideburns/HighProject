using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using Unity.Physics.Systems;

//[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation, WorldSystemFilterFlags.ClientSimulation)]
[WorldSystemFilter(WorldSystemFilterFlags.LocalSimulation)]
[UpdateInGroup(typeof(AfterPhysicsSystemGroup))]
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

        state.Dependency = new GetVictimJob
        {
            _physicsWorld = physicsWorld
        }.ScheduleParallel(state.Dependency);

    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
