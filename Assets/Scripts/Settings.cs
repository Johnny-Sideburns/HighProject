using Unity.Entities;
using UnityEngine;
using Unity.Mathematics;

public class Settings : MonoBehaviour
{
    [SerializeField] private int _nPCCount;
    [SerializeField] private GameObject _nPCPrefab;
    [SerializeField] private int _infectedCount;
    [SerializeField] private string _seed;
    [SerializeField] private int _square;
    
    class Baker : Baker<Settings>
    {
        public override void Bake(Settings authoring)
        {
            //creating the second collider blob
            BlobAssetReference<Unity.Physics.Collider> zombieCollider = Unity.Physics.SphereCollider.Create(
                    new Unity.Physics.SphereGeometry
                    {
                        Center = float3.zero,
                        Radius = 0.5f
                    },
                    new Unity.Physics.CollisionFilter
                    {
                        BelongsTo = PhysicsFilters.Zombie,
                        CollidesWith = uint.MaxValue,
                        GroupIndex = 0
                    },
                    Unity.Physics.Material.Default
                );

            AddBlobAsset(ref zombieCollider, out _);

            //creating the npcspawner
            var entity = GetEntity(TransformUsageFlags.None);
            AddComponent(entity, new NPCSpawner
            {
                npcCount = authoring._nPCCount,
                infectedCount = authoring._infectedCount,
                npcPrefab = GetEntity(authoring._nPCPrefab, TransformUsageFlags.Dynamic),
                ZombieCollider = zombieCollider,
                square = authoring._square
            });
            //creating the seed
            uint seed = authoring._seed == null? (uint) Time.time.GetHashCode() : (uint) authoring._seed.GetHashCode();
            AddComponent(entity, new RandomSeed
            {
                seed = seed
            });
        }
    }
    
}

public struct NPCSpawner : IComponentData
{
    public int npcCount;
    public int infectedCount;
    public Entity npcPrefab;
    public BlobAssetReference<Unity.Physics.Collider> ZombieCollider;
    public int square;
}

public struct RandomSeed : IComponentData
{
    public uint seed;
}