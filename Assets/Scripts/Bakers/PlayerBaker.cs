using Unity.Entities;
using UnityEngine;
using Unity.Mathematics;
using Unity.Burst;
using Unity.NetCode;

[BurstCompile]
class PlayerBaker : MonoBehaviour
{
    [SerializeField] float speed;
    class Baker : Baker<PlayerBaker>
    {
        public override void Bake(PlayerBaker authoring)
        {
            Entity entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new PlayerInput());
        }
    }
    
}

public struct PlayerInput : IInputComponentData
{
    public float2 move;
    public byte sprint;
    public float2 dragDelta;

    public bool hasTarget;
    public int targetGhostId;
    public uint targetSpawnTick;
    public InputEvent interact;
}