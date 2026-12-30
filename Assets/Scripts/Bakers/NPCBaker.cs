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
            AddComponent(entity, new AgentState { Value = EAgentState.Human });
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
            AddComponent(entity, new Targeting());
            SetComponentEnabled<Zombie>(entity, false);
            SetComponentEnabled<Grappled>(entity, false);
            SetComponentEnabled<ZombieFSM>(entity, false);
            SetComponentEnabled<Targeting>(entity, false);
        }
    }
}

[GhostComponent(PrefabType = GhostPrefabType.Server)]
public struct NPC : IComponentData, IEnableableComponent
{
    public float speed;
    public float timer;
    public bool hasTarget;
    public float3 targetPosition;
    public bool isRunning;
    public bool hold;
}

[MaterialProperty("_BaseColor")]
public struct BaseColor : IComponentData
{
    public float4 color;
}

[GhostComponent(PrefabType = GhostPrefabType.Server)]
public struct Infection : IComponentData, IEnableableComponent
{
    public float infection;
    public bool isInfected;
}

[GhostComponent(PrefabType = GhostPrefabType.Server)]
public struct Zombie : IComponentData, IEnableableComponent
{
    public bool hasTarget;
    public Entity target;
    public float biteCoolDown;
}

[GhostComponent(PrefabType = GhostPrefabType.Server)]
public struct ZombieFSM : IComponentData, IEnableableComponent
{
    public EZombieState state;
    public bool initiated;
}

[GhostComponent(PrefabType = GhostPrefabType.Server)]
public struct NPCFSM : IComponentData, IEnableableComponent
{
    public ENPCState state;
    public bool initiated;
}

[GhostComponent(PrefabType = GhostPrefabType.Server)]
public struct Grappled : IComponentData, IEnableableComponent
{
    public float timer;
}

[GhostComponent(PrefabType = GhostPrefabType.Server)]
public struct Targeting : IComponentData, IEnableableComponent {}