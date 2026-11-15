using Unity.Entities;
using UnityEngine;
using Unity.Mathematics;
using Unity.Burst;

[BurstCompile]
public class NPCBaker : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _timer;
    class Baker : Baker<NPCBaker>
    {
        public override void Bake(NPCBaker authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new NPC
            {
                speed = authoring._speed,
                timer = authoring._timer
            });
            AddComponent(entity, new NPCFSM
            {
                state = ENPCState.Idle,
                initiated = false
            });
            AddComponent(entity, new NPCRandom());
        }
    }
}

public struct NPC : IComponentData
{
    public float speed;
    public float timer;
    public float3 target;
}

