using Unity.Burst;
using Unity.Entities;
using Unity.Collections;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct GoInGameServerSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        using var ecb = new EntityCommandBuffer(Allocator.Temp);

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

            ecb.DestroyEntity(rpcEntity);
        }

        ecb.Playback(state.EntityManager);
    }
}
