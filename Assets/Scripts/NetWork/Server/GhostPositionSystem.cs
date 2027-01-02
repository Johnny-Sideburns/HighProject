using Unity.Burst;
using Unity.Entities;
using Unity.NetCode;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(SimulationSystemGroup))]
[UpdateAfter(typeof(PredictedSimulationSystemGroup))]
[UpdateBefore(typeof(GhostSendSystem))]
public partial struct UpdateGhostPositionSystem : ISystem
{
    [BurstCompile]
   public void OnUpdate(ref SystemState state)
    {
        var transforms = SystemAPI.GetComponentLookup<LocalTransform>(true);

        foreach (var (position, target) in SystemAPI.Query<RefRW<GhostConnectionPosition>, RefRO<CommandTarget>>().WithAll<NetworkStreamInGame>())
        {
            Entity player = target.ValueRO.targetEntity;

        
            if (!transforms.TryGetComponent(player, out var playerTransform))
            {
                continue;
            }
            position.ValueRW.Position = playerTransform.Position;


        }
    }
}