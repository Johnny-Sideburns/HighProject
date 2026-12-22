using Unity.Burst;
using Unity.Entities;
using Unity.Collections;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct GoInGameServerSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<RandomSeed>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        using var ecb = new EntityCommandBuffer(Allocator.Temp);
        var seed = SystemAPI.GetSingleton<RandomSeed>().seed;

        foreach (var (receive, rpcEntity) in
                 SystemAPI.Query<RefRO<ReceiveRpcCommandRequest>>()
                     .WithAll<GoInGameRequest>()
                     .WithEntityAccess())
        {
            Entity connection = receive.ValueRO.SourceConnection;

            if (!state.EntityManager.HasComponent<NetworkStreamInGame>(connection))
            {
                ecb.AddComponent<NetworkStreamInGame>(connection);
            }

            Entity seedRpc = ecb.CreateEntity();

            ecb.AddComponent(seedRpc, new SeedRpc
            {
                seed = seed
            });

            ecb.AddComponent(seedRpc, new SendRpcCommandRequest
            {
                TargetConnection = connection
            });

            ecb.DestroyEntity(rpcEntity);
        }

        ecb.Playback(state.EntityManager);
    }
}

public struct SeedRpc : IRpcCommand
{
    public uint seed;
}