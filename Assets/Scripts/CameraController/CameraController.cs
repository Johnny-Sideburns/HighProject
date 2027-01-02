using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Entities;
using Unity.NetCode;
using Unity.Transforms;
using Unity.Mathematics;
using Unity.Collections;

// Based on the tutorial "Building a Camera Controller for a Strategy Game" by Game Dev Guide:
// https://www.youtube.com/watch?v=rnqF6S7PfFA
// Reworked to use the new Input System (rebindable actions) instead of the legacy Input class.
// Better naming conventions, encapsulation and frame-rate independent movement were used than in the tutorial.
public class CameraController : MonoBehaviour
{
    [Header("Input (assign the actions from the Camera map of InputSystem_Actions)")]
    [SerializeField] InputActionReference moveAction;
    [SerializeField] InputActionReference rotateAction;
    [SerializeField] InputActionReference zoomAction;
    [SerializeField] InputActionReference scrollZoomAction;
    [SerializeField] InputActionReference sprintAction;
    [SerializeField] InputActionReference dragAction;
    [SerializeField] InputActionReference rotateDragAction;
    [SerializeField] InputActionReference pointerAction;

    [Header("References")]
    [SerializeField] Transform cameraTransform;

    [Header("Panning (units per second)")]
    [SerializeField, Min(0f)] float panSpeed = 30f;
    [SerializeField, Min(0f)] float fastPanSpeed = 180f;

    [Header("Rotation (degrees)")]
    [Tooltip("Degrees per second while the rotate keys are held.")]
    [SerializeField, Min(0f)] float keyRotateSpeed = 60f;
    [Tooltip("Degrees per screen pixel while rotating with the mouse.")]
    [SerializeField, Min(0f)] float mouseRotateSensitivity = 0.2f;

    [Header("Zoom (distance from the rig to the camera)")]
    [Tooltip("Fraction of the current distance zoomed per mouse wheel notch.")]
    [SerializeField, Range(0f, 0.9f)] float scrollZoomFraction = 0.15f;
    [Tooltip("Zoom speed while the zoom keys are held, in multiples of the current distance per second.")]
    [SerializeField, Min(0f)] float keyZoomRate = 1.5f;
    [SerializeField, Min(0.1f)] float minZoomDistance = 5f;
    [Tooltip("Keep below the camera's far clip plane, or the ground disappears when zoomed out.")]
    [SerializeField, Min(0.1f)] float maxZoomDistance = 800f;
    [Tooltip("The camera never goes lower than this above the ground plane.")]
    [SerializeField, Min(0f)] float minHeightAboveGround = 2f;

    [Header("Pitch (degrees, follows the zoom)")]
    [Tooltip("Pitch when the camera is right at the rig. Zooming out raises it towards 90 (straight down).")]
    [SerializeField, Range(0f, 89f)] float closePitch = 20f;
    [Tooltip("Distance at which the pitch has covered half the way from closePitch to 90.")]
    [SerializeField, Min(0.1f)] float pitchHalfwayDistance = 125f;

    [Header("Smoothing")]
    [Tooltip("Higher values make the camera catch up with its target faster.")]
    [SerializeField, Min(0f)] float movementTime = 5f;

    static readonly Plane GroundPlane = new Plane(Vector3.up, Vector3.zero);

    Camera mainCamera;
    InputActionReference[] allActions;

    Vector3 targetPosition;
    Quaternion targetRotation;
    float targetZoomDistance;
    float zoomDistance;

    Vector3 dragStartPoint;
    Vector2 lastRotatePointer;

    //things to make it work with ecs
    private EntityManager entityManager;
    private EntityQuery playerQuery;

    void Awake()
    {
        mainCamera = Camera.main;

        allActions = new[]
        {
            moveAction, rotateAction, zoomAction, scrollZoomAction,
            sprintAction, dragAction, rotateDragAction, pointerAction
        };
    }

    void OnEnable()
    {
        foreach (InputActionReference reference in allActions)
        {
            reference.action.Enable();
        }
    }

    void OnDisable()
    {
        foreach (InputActionReference reference in allActions)
        {
            reference.action.Disable();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetPosition = transform.position;
        targetRotation = transform.rotation;
        zoomDistance = Mathf.Clamp(cameraTransform.localPosition.magnitude, minZoomDistance, maxZoomDistance);
        targetZoomDistance = zoomDistance;

        //get the entity from the client world
        var world = ClientServerBootstrap.ClientWorld;
        entityManager = world.EntityManager;

        playerQuery = entityManager.CreateEntityQuery(ComponentType.ReadOnly<GhostOwnerIsLocal>(), ComponentType.ReadOnly<PlayerInput>(),  ComponentType.ReadOnly<LocalTransform>());
    }

    // Update is called once per frame
    void Update()
    {
        float deltaTime = Time.deltaTime;

        //replaced movement with the player entity position
        using var players = playerQuery.ToEntityArray(Allocator.Temp);

        if (players.Length == 1)
        {
            Entity player = players[0];

            float3 position =
                entityManager.GetComponentData<LocalTransform>(player).Position;

            targetPosition = new Vector3(position.x, position.y, position.z);
        }


        ReadKeyboardInput(deltaTime);
       
        ReadMouseInput();

        ApplySmoothing(deltaTime);
    }

    void ReadMouseInput()
    {
        // Scroll units are platform dependent (e.g. 120 per notch on Windows), so only the direction is used.
        float scroll = scrollZoomAction.action.ReadValue<float>();
        if (scroll != 0f)
        {
            // Scrolling up zooms in. Zooming by a fraction of the distance feels the same at every height.
            targetZoomDistance *= 1f - scrollZoomFraction * Mathf.Sign(scroll);
        }

        Vector2 pointer = pointerAction.action.ReadValue<Vector2>();
        /*
        if (dragAction.action.WasPressedThisFrame())
        {
            TryGetGroundPoint(pointer, out dragStartPoint);
        }
        else if (dragAction.action.IsPressed() && TryGetGroundPoint(pointer, out Vector3 dragCurrentPoint))
        {
            targetPosition = transform.position + dragStartPoint - dragCurrentPoint;
        }
        */

        if (rotateDragAction.action.WasPressedThisFrame())
        {
            lastRotatePointer = pointer;
        }
        else if (rotateDragAction.action.IsPressed())
        {
            float deltaX = pointer.x - lastRotatePointer.x;
            lastRotatePointer = pointer;

            targetRotation *= Quaternion.Euler(0f, deltaX * mouseRotateSensitivity, 0f);
        }
    }
    
    void ReadKeyboardInput(float deltaTime)
    {
         /*
        float speed = sprintAction.action.IsPressed() ? fastPanSpeed : panSpeed;

        Vector2 move = moveAction.action.ReadValue<Vector2>();
        targetPosition += (transform.forward * move.y + transform.right * move.x) * (speed * deltaTime);

        */

        float rotate = rotateAction.action.ReadValue<float>();
        targetRotation *= Quaternion.Euler(0f, rotate * keyRotateSpeed * deltaTime, 0f);

        
        // Positive zoom input zooms in.
        targetZoomDistance *= Mathf.Exp(-keyZoomRate * zoomAction.action.ReadValue<float>() * deltaTime);
    }

    bool TryGetGroundPoint(Vector2 screenPoint, out Vector3 point)
    {
        Ray ray = mainCamera.ScreenPointToRay(screenPoint);

        if (GroundPlane.Raycast(ray, out float distance))
        {
            point = ray.GetPoint(distance);
            return true;
        }

        point = default;
        return false;
    }

    void ApplySmoothing(float deltaTime)
    {
        // Frame-rate independent equivalent of Lerp(current, target, rate * deltaTime).
        float t = 1f - Mathf.Exp(-movementTime * deltaTime);

        transform.position = Vector3.Lerp(transform.position, targetPosition, t);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, t);

        targetZoomDistance = Mathf.Clamp(targetZoomDistance, LowestZoomDistance(), maxZoomDistance);
        zoomDistance = Mathf.Lerp(zoomDistance, targetZoomDistance, t);
        // Smoothing can lag behind the target, so the current distance is clamped too.
        zoomDistance = Mathf.Max(zoomDistance, LowestZoomDistance());

        // The camera sits on a sphere around the rig and always looks at it, tilted by the zoom's pitch.
        Quaternion pitch = Quaternion.Euler(PitchAt(zoomDistance), 0f, 0f);
        cameraTransform.localRotation = pitch;
        cameraTransform.localPosition = pitch * new Vector3(0f, 0f, -zoomDistance);
    }

    // Rises from closePitch at distance 0 towards 90 degrees, reaching it only at infinite distance.
    float PitchAt(float distance)
    {
        return 90f - (90f - closePitch) * pitchHalfwayDistance / (pitchHalfwayDistance + distance);
    }

    float HeightAboveGroundAt(float distance)
    {
        float rigHeight = transform.position.y + GroundPlane.distance;
        return rigHeight + distance * Mathf.Sin(PitchAt(distance) * Mathf.Deg2Rad);
    }

    // The smallest zoom distance that keeps the camera minHeightAboveGround over the ground plane.
    // The height only grows with distance, so a bisection finds it.
    float LowestZoomDistance()
    {
        float low = minZoomDistance;
        if (HeightAboveGroundAt(low) >= minHeightAboveGround)
        {
            return low;
        }

        float high = maxZoomDistance;
        for (int i = 0; i < 24; i++)
        {
            float middle = 0.5f * (low + high);
            if (HeightAboveGroundAt(middle) >= minHeightAboveGround)
            {
                high = middle;
            }
            else
            {
                low = middle;
            }
        }

        return high;
    }
}
