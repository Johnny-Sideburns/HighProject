using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;

[BurstCompile]
[WorldSystemFilter(
    WorldSystemFilterFlags.ServerSimulation |
    WorldSystemFilterFlags.ClientSimulation)]
[UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
public partial struct PlayerMovementSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerInput>();
    }
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;
        float speed = 30f;

        foreach (var (input, transform) in SystemAPI.Query<RefRO<PlayerInput>, RefRW<LocalTransform>>())
        {
            //moving the player (camera)
            float2 move = math.normalizesafe(input.ValueRO.move);
            if (input.ValueRO.sprint != 0) speed = 180f;

            transform.ValueRW.Position += dt * speed * new float3(move.x, 0, move.y);
            transform.ValueRW.Position += new float3(input.ValueRO.dragDelta.x, 0, input.ValueRO.dragDelta.y);

        }

    }
}