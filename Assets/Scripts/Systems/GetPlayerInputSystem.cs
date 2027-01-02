using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using UnityEngine;
using UnityEngine.InputSystem;

[BurstCompile]
[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
[UpdateInGroup(typeof(GhostInputSystemGroup))]
public partial class GetPlayerInputSystem : SystemBase
{
    private InputAction _moveAction;
    private InputAction _sprintAction;
    private InputAction _dragAction;
    private InputAction _pointerAction;
    private Vector2 _lastPointer;
    private static readonly Plane GroundPlane = new Plane(Vector3.up, Vector3.zero);
    private Vector3 _lastGroundPoint;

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
            TryGetGroundPoint(pointer, out _lastGroundPoint);
        }
        else if (_dragAction.IsPressed() &&
                TryGetGroundPoint(pointer, out Vector3 currentGroundPoint))
        {
            Vector3 displacement = _lastGroundPoint - currentGroundPoint;

            dragDelta = new Vector2(displacement.x, displacement.z);

            _lastGroundPoint = currentGroundPoint;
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

        foreach (var input in SystemAPI.Query<RefRW<PlayerInput>>()
                     .WithAll<GhostOwnerIsLocal>())
        {
            input.ValueRW = new PlayerInput
            {
                move = new float2(worldMove.x, worldMove.z),
                sprint = sprint ? (byte)1 : (byte)0,
                dragDelta = dragDelta
            };
        }
    
    }


    
    private bool TryGetGroundPoint(Vector2 screenPoint, out Vector3 point)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPoint);

        if (GroundPlane.Raycast(ray, out float distance))
        {
            point = ray.GetPoint(distance);
            return true;
        }

        point = default;
        return false;
    }
}