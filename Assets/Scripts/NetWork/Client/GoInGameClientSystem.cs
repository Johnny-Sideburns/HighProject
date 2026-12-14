using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
public partial struct GoInGameClientSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        using var ecb = new EntityCommandBuffer(Allocator.Temp);

        foreach (var (networkId, connection) in
                 SystemAPI.Query<RefRO<NetworkId>>()
                     .WithNone<NetworkStreamInGame>()
                     .WithEntityAccess())
        {
            ecb.AddComponent<NetworkStreamInGame>(connection);

            Entity rpc = ecb.CreateEntity();

            ecb.AddComponent<GoInGameRequest>(rpc);

            ecb.AddComponent(rpc, new SendRpcCommandRequest
            {
                TargetConnection = connection
            });
        }

        ecb.Playback(state.EntityManager);
    }
}

public struct GoInGameRequest : IRpcCommand
{
}