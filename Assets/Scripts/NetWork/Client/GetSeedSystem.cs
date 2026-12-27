using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.NetCode;

[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
partial struct GetSeedSystem : ISystem
{
    private Entity _seedFlag;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        _seedFlag = state.EntityManager.CreateEntity();
        state.EntityManager.AddComponent<GotNoSeedFlag>(_seedFlag);
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecb = new EntityCommandBuffer(Allocator.Temp);
        bool hasSeed = SystemAPI.TryGetSingletonEntity<RandomSeed>(out var seedEntity);

        foreach (var (rpc, rpcEntity) in SystemAPI.Query<RefRO<SeedRpc>>().WithAll<ReceiveRpcCommandRequest>().WithEntityAccess())
        {
            if (hasSeed)
            {
                ecb.SetComponent(seedEntity, new RandomSeed
                    {
                        seed = rpc.ValueRO.seed
                    });
            }
            else
            {
                seedEntity = ecb.CreateEntity();

                ecb.AddComponent(seedEntity, new RandomSeed
                    {
                        seed = rpc.ValueRO.seed
                    });

                hasSeed = true;
            }

            ecb.DestroyEntity(rpcEntity);
            ecb.DestroyEntity(_seedFlag);
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}

public struct GotNoSeedFlag : IComponentData {}