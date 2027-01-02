using Unity.Burst;
using Unity.Entities;
using Unity.Collections;
using Unity.NetCode;
using Unity.Mathematics;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct GoInGameServerSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<RandomSeed>();
        state.RequireForUpdate<PlayerSpawner>();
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

                int networkId = state.EntityManager.GetComponentData<NetworkId>(connection).Value;

                Entity player = ecb.Instantiate(SystemAPI.GetSingleton<PlayerSpawner>().playerPrefab);

                //set the starting position
                ecb.SetComponent(player, LocalTransform.FromPosition(float3.zero));
                
                // Associate the Ghost with this client
                ecb.SetComponent(player, new GhostOwner
                {
                    NetworkId = networkId
                });

                ecb.AddComponent(connection, new GhostConnectionPosition());

                ecb.SetComponent(connection, new CommandTarget
                {
                    targetEntity = player
                });

                ecb.AppendToBuffer(connection, new LinkedEntityGroup
                {
                    Value = player
                });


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