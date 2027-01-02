using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;
using Unity.Mathematics;

[BurstCompile]
[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
public partial struct GhostImportanceSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        if (SystemAPI.HasSingleton<GhostImportance>())
            return;

        Entity entity = state.EntityManager.CreateEntity();

        state.EntityManager.AddComponentData(entity, new GhostDistanceData
        {
            TileSize = new int3(32, 64, 32),
            TileCenter = new int3(0, 0, 0),
            TileBorderWidth = new float3(2f, 4f, 2f)
        });

        state.EntityManager.AddComponentData(entity, new GhostImportance
        {
            BatchScaleImportanceFunction = GhostDistanceImportance.BatchScaleFunctionPointer,
            GhostConnectionComponentType = ComponentType.ReadOnly<GhostConnectionPosition>(),
            GhostImportanceDataType = ComponentType.ReadOnly<GhostDistanceData>(),
            GhostImportancePerChunkDataType = ComponentType.ReadOnly<GhostDistancePartitionShared>()
        });
    }

    public void OnUpdate(ref SystemState state) {}
}