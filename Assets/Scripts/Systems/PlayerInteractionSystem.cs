using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
[UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
public partial struct PlayerInteractionSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        state.EntityManager.CompleteDependencyBeforeRW<Infection>();
        var infectionLookup = SystemAPI.GetComponentLookup<Infection>(false);
        var ghostMap = SystemAPI.GetSingleton<SpawnedGhostEntityMap>().Value;

        foreach (var input in SystemAPI.Query<RefRO<PlayerInput>>()
                     .WithAll<Simulate>())
        {
            if (!input.ValueRO.interact.IsSet || !input.ValueRO.hasTarget) continue;

            var spawnedGhost = new SpawnedGhost(
                input.ValueRO.targetGhostId,
                new NetworkTick(input.ValueRO.targetSpawnTick));

            if (!ghostMap.TryGetValue(spawnedGhost, out Entity target)) continue;

            if (infectionLookup.TryGetRefRW(target, out var targetInfection))
            {
                targetInfection.ValueRW.isInfected = true;
                targetInfection.ValueRW.infection = 20;
            }
        }
    }
}