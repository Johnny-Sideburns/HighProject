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
    private InputAction _rotateAction;

    protected override void OnCreate()
    {
        var actions = InputSystem.actions;

        _moveAction = actions.FindAction("Move", true);
        _sprintAction = actions.FindAction("Sprint", true);
    }
    
    protected override void OnUpdate()
    {
        Vector2 move = _moveAction.ReadValue<Vector2>();
        bool sprint = _sprintAction.IsPressed();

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
            };
        }
    
    }

}