using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Physics;

[BurstCompile]
[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
[UpdateInGroup(typeof(GhostInputSystemGroup))]
public partial class GetPlayerInputSystem : SystemBase
{
    private InputAction _moveAction;
    private InputAction _sprintAction;
    private InputAction _dragAction;
    private InputAction _pointerAction;
    private static readonly UnityEngine.Plane GroundPlane = new UnityEngine.Plane(Vector3.up, Vector3.zero);
    private Vector3 _lastGroundPoint;
    private Vector2 _pressPointer;
    private bool _dragStarted;
    private Entity _selectedEntity = Entity.Null;
    private const float DragThreshold = 6f;

    protected override void OnCreate()
    {
        var actions = InputSystem.actions;

        _moveAction = actions.FindAction("Move", true);
        _sprintAction = actions.FindAction("Sprint", true);
        _dragAction = actions.FindAction("Drag", true);
        _pointerAction = actions.FindAction("Pointer", true);
    }
    
    protected override void OnUpdate()
    {
        Vector2 move = _moveAction.ReadValue<Vector2>();
        bool sprint = _sprintAction.IsPressed();

        //mouse drag

        Vector2 dragDelta = Vector2.zero;
        Vector2 pointer = _pointerAction.ReadValue<Vector2>();

        if (_dragAction.WasPressedThisFrame())
        {
            _pressPointer = pointer;
            _dragStarted = false;

            TryGetGroundPoint(pointer, out _lastGroundPoint);
        }

        if (_dragAction.IsPressed())
        {
            if (!_dragStarted &&
                (pointer - _pressPointer).sqrMagnitude >= DragThreshold * DragThreshold)
            {
                _dragStarted = true;
            }

            if (_dragStarted &&
                TryGetGroundPoint(pointer, out Vector3 currentGroundPoint))
            {
                Vector3 displacement = _lastGroundPoint - currentGroundPoint;

                dragDelta = new Vector2(displacement.x, displacement.z);
                _lastGroundPoint = currentGroundPoint;
            }
        }

        // This was a click, not a drag
        if (_dragAction.WasReleasedThisFrame() && !_dragStarted)
        {
            _selectedEntity = PickEntity(pointer);
        }
        int ghostId = 0;
        uint spawnTick = 0;
        bool hasTarget = false;

        if (_selectedEntity != Entity.Null &&
            EntityManager.Exists(_selectedEntity) &&
            EntityManager.HasComponent<GhostInstance>(_selectedEntity))
        {
            var ghost = EntityManager.GetComponentData<GhostInstance>(_selectedEntity);

            if (ghost.spawnTick.IsValid)
            {
                ghostId = ghost.ghostId;
                spawnTick = ghost.spawnTick.TickIndexForValidTick;
                hasTarget = true;
            }
        }

        //Use cameras direction to dictate direction
        Transform cameraTransform = Camera.main.transform;

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 worldMove = forward * move.y + right * move.x;
        worldMove = Vector3.ClampMagnitude(worldMove, 1f);

        foreach (var input in SystemAPI.Query<RefRW<PlayerInput>>().WithAll<GhostOwnerIsLocal>())
        {
            var playerInput = new PlayerInput
            {
                move = new float2(worldMove.x, worldMove.z),
                sprint = sprint ? (byte)1 : (byte)0,
                dragDelta = dragDelta,
                hasTarget = hasTarget,
                targetGhostId = ghostId,
                targetSpawnTick = spawnTick,
            };
            if (hasTarget) playerInput.interact.Set();
            input.ValueRW = playerInput;
        }


    
    }


    
    private bool TryGetGroundPoint(Vector2 screenPoint, out Vector3 point)
    {
        UnityEngine.Ray ray = Camera.main.ScreenPointToRay(screenPoint);

        if (GroundPlane.Raycast(ray, out float distance))
        {
            point = ray.GetPoint(distance);
            return true;
        }

        point = default;
        return false;
    }

    private Entity PickEntity(Vector2 pointer)
    {
        if (!SystemAPI.HasSingleton<PhysicsWorldSingleton>())
            return Entity.Null;

        UnityEngine.Ray ray = Camera.main.ScreenPointToRay(pointer);

        var input = new RaycastInput
        {
            Start = new float3(ray.origin.x, ray.origin.y, ray.origin.z), End = new float3(ray.GetPoint(1000f).x, ray.GetPoint(1000f).y, ray.GetPoint(1000f).z),

            Filter = new CollisionFilter
            {
                BelongsTo = uint.MaxValue,
                CollidesWith = PhysicsFilters.NPC,
                GroupIndex = 0
            }
        };

        var physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>();

        return physicsWorld.CollisionWorld.CastRay(input, out Unity.Physics.RaycastHit hit)? hit.Entity : Entity.Null;
    }
}