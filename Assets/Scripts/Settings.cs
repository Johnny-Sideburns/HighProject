using Unity.Entities;
using UnityEngine;
using Unity.Physics;
using Unity.Mathematics;

public class Settings : MonoBehaviour
{
    [SerializeField] private int _nPCCount;
    [SerializeField] private GameObject _nPCPrefab;
    [SerializeField] private int _infectedCount;
    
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
                ZombieCollider = zombieCollider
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
}