using HighProject.Map;
using HighProject.Simulation;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using UnityEngine;

[WorldSystemFilter(WorldSystemFilterFlags.ServerSimulation)]
//[WorldSystemFilter(WorldSystemFilterFlags.LocalSimulation)]
[UpdateInGroup(typeof(InitializationSystemGroup))]
partial struct NPCSpawnSystem : ISystem
{
    private Entity _spawnFlag;
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        _spawnFlag = state.EntityManager.CreateEntity();
        state.EntityManager.AddComponent<SpawnFlag>(_spawnFlag);
        state.RequireForUpdate<SpawnFlag>();
        state.RequireForUpdate<NPCSpawner>();
        state.RequireForUpdate<MapSingleton>();
        state.RequireForUpdate<SimulationConfig>();

    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        //Debug.Log("commencing spawning");
        //Debug.Log($"NPCSpawnSystem executing in: {state.WorldUnmanaged.Name}");
        var npcSpawner = SystemAPI.GetSingleton<NPCSpawner>();
        var config = SystemAPI.GetSingleton<SimulationConfig>();
        ref MapBlob map = ref SystemAPI.GetSingleton<MapSingleton>().Blob.Value;
        var _random = new Unity.Mathematics.Random(config.RandomSeed);

        // The server sends this seed to the clients (GoInGameServerSystem).
        state.EntityManager.CreateSingleton(new RandomSeed { seed = config.RandomSeed });

        float2 mapMin = map.Origin;
        float2 mapMax = map.Origin + new float2(map.Width, map.Height) * map.CellSize;
        if (config.SpawnAreaSize > 0f)
        {
            mapMin = -config.SpawnAreaSize * 0.5f;
            mapMax = config.SpawnAreaSize * 0.5f;
        }

        for (int n = 0; n < config.AgentCount; n++)
        {
            // Draw positions anywhere on the map until one lands on a spawnable cell (walkable, in the main connected area).
            float randomX, randomZ;
            do
            {
                randomX = _random.NextFloat(mapMin.x, mapMax.x);
                randomZ = _random.NextFloat(mapMin.y, mapMax.y);
            } while (!map.TryGetCell(new float2(randomX, randomZ), out int x, out int z) || !map.IsSpawnable(map.Index(x, z)));
            Entity npc = state.EntityManager.Instantiate(npcSpawner.npcPrefab);
            state.EntityManager.SetComponentData(npc, LocalTransform.FromPosition(new float3(randomX, 1f, randomZ)));
          
            if (n >= config.InfectedCount) continue;
            state.EntityManager.AddComponentData(npc, new Infection
            {
                infection = 15f,
                isInfected = true
            });
        }
        //Debug.Log("finished spawning");
        state.EntityManager.DestroyEntity(_spawnFlag);
    }
}

public struct SpawnFlag : IComponentData {}
