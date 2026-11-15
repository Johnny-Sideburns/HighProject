using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

partial struct NPCSpawnSystem : ISystem
{
    private Unity.Mathematics.Random _random;
    private Entity _spawnFlag;
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        _random = new Unity.Mathematics.Random(1234);
        _spawnFlag = state.EntityManager.CreateEntity();
        state.EntityManager.AddComponent<SpawnFlag>(_spawnFlag);
        state.RequireForUpdate<SpawnFlag>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var npcSpawner = SystemAPI.GetSingletonRW<NPCSpawner>();
        for (int n = 0; n < npcSpawner.ValueRO.npcCount; n++)
        {
            float randomX = _random.NextFloat(-50f, 50f);
            float randomZ = _random.NextFloat(-50f, 50f);
            Entity npc = state.EntityManager.Instantiate(npcSpawner.ValueRO.npcPrefab);
            state.EntityManager.SetComponentData(npc, LocalTransform.FromPosition(new float3(randomX, 1f, randomZ)));
            state.EntityManager.SetComponentData(npc, new NPCRandom
            {
               random = _random.NextUInt()
            });
        }
        state.EntityManager.DestroyEntity(_spawnFlag);
    }
}

public struct SpawnFlag : IComponentData {}

public struct NPCRandom : IComponentData
{
    public uint random;
}