using Unity.Entities;
using UnityEngine;
using Unity.Mathematics;
using Unity.Burst;
using Unity.Rendering;
using Unity.NetCode;

[BurstCompile]
public class NPCBaker : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _timer;
    class Baker : Baker<NPCBaker>
    {
        public override void Bake(NPCBaker authoring)
        {
            Color _color = authoring.GetComponent<Renderer>().sharedMaterial.color;

            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new NPC
            {
                speed = authoring._speed,
                timer = authoring._timer,
                hasTarget = false,
                isRunning = false,
                hold = false
            });
            AddComponent(entity, new NPCFSM
            {
                state = ENPCState.Idle,
                initiated = false
            });
            AddComponent(entity, new BaseColor
            {
                color = new float4(_color.r, _color.g, _color.b, _color.a) 
            });
            AddComponent(entity, new Infection
            {
                infection = 0,
                isInfected = false
            });
            AddComponent(entity, new Zombie
            {
                hasTarget = false,
                target = Entity.Null,
                biteCoolDown = 5f
            });
            AddComponent(entity, new ZombieFSM
            {
                state = EZombieState.Idle,
                initiated = false
            });
            AddComponent(entity, new Grappled());
            AddComponent(entity, new TargetAquisition());
            SetComponentEnabled<Zombie>(entity, false);
            SetComponentEnabled<Grappled>(entity, false);
            SetComponentEnabled<ZombieFSM>(entity, false);
            SetComponentEnabled<TargetAquisition>(entity, false);
        }
    }
}

[GhostEnabledBit]
public struct NPC : IComponentData, IEnableableComponent
{
    [GhostField] public float speed;
    [GhostField] public float timer;
    [GhostField] public bool hasTarget;
    [GhostField] public float3 targetPosition;
    [GhostField] public bool isRunning;
    [GhostField] public bool hold;
}

[MaterialProperty("_BaseColor")]
public struct BaseColor : IComponentData
{
    [GhostField]
    public float4 color;
}

[GhostEnabledBit]
public struct Infection : IComponentData, IEnableableComponent
{
    [GhostField] public float infection;
    [GhostField] public bool isInfected;
}

[GhostEnabledBit]
public struct Zombie : IComponentData, IEnableableComponent
{
    [GhostField] public bool hasTarget;
    [GhostField] 
    public Entity target;
    [GhostField]
    public float biteCoolDown;
}

[GhostEnabledBit]
public struct ZombieFSM : IComponentData, IEnableableComponent
{
    [GhostField]
    public EZombieState state;
    [GhostField]
    public bool initiated;
}

[GhostEnabledBit]
public struct NPCFSM : IComponentData, IEnableableComponent
{
    [GhostField]
    public ENPCState state;
    [GhostField]
    public bool initiated;
}

[GhostEnabledBit]
public struct Grappled : IComponentData, IEnableableComponent
{
    [GhostField] public float timer;
}

[GhostEnabledBit]
public struct TargetAquisition : IComponentData, IEnableableComponent {}