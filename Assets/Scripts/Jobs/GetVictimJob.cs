using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using Unity.Collections;
using UnityEngine;
using Unity.Burst;

[BurstCompile]
public partial struct GetVictimJob : IJobEntity
{
    [ReadOnly]
    public PhysicsWorldSingleton _physicsWorld;
    public void Execute(in LocalTransform transform, ref Zombie zombie)
    {
        
        //TODO:
        //something to stop this from running for efficiency
        
        var input = new PointDistanceInput
        {
            Position = transform.Position,
            MaxDistance = 20f,
            Filter = new CollisionFilter
            {
                BelongsTo = uint.MaxValue,
                CollidesWith = PhysicsFilters.NPC,
                GroupIndex = 0
            }
        };

        if (_physicsWorld.CollisionWorld.CalculateDistance(
            input, out DistanceHit hit))
        {
            zombie.target = hit.Entity;
            return;
        }

        zombie.target = Entity.Null;
    }
}

public static class PhysicsFilters
{
    public const uint NPC = 1u << 8;
    public const uint Zombie = 1u << 9;
}