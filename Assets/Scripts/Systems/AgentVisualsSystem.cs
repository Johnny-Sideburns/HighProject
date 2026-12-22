using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;
using Unity.Transforms;
using UnityEngine;

// Keeps agents readable from far away, touching only how they are drawn:
// - colours each agent by state (healthy, infected, zombie),
// - widens each agent through PostTransformMatrix so it never gets narrower than a few pixels on screen.
// PostTransformMatrix only feeds LocalToWorld for rendering; LocalTransform, physics and the simulation are unchanged.
[WorldSystemFilter(
    WorldSystemFilterFlags.ServerSimulation |
    WorldSystemFilterFlags.ClientSimulation)]
[UpdateInGroup(typeof(PredictedSimulationSystemGroup))]
//[UpdateInGroup(typeof(SimulationSystemGroup))]
[UpdateBefore(typeof(TransformSystemGroup))]
partial struct AgentVisualsSystem : ISystem
{
    // Smallest on-screen width of an agent.
    const float MinScreenPixels = 4f;
    // Width of the agent mesh at scale 1 (the placeholder capsule is 1 unit wide).
    const float AgentWorldWidth = 1f;

    static readonly float4 HealthyColor = new float4(0.2f, 0.5f, 1f, 1f);
    static readonly float4 InfectedColor = new float4(1f, 0.6f, 0f, 1f);
    static readonly float4 ZombieColor = new float4(0f, 1f, 0f, 1f);

    EntityQuery agentsWithoutPostTransform;

    public void OnCreate(ref SystemState state)
    {
        agentsWithoutPostTransform = new EntityQueryBuilder(Allocator.Temp)
            .WithAll<BaseColor, LocalTransform>()
            .WithNone<PostTransformMatrix>()
            .Build(ref state);

        state.RequireForUpdate<BaseColor>();
        state.RequireForUpdate<DonTDoThisFlag>();
    }

    // Not Burst compiled: it reads the managed main camera. The jobs it schedules are.
    public void OnUpdate(ref SystemState state)
    {
        // Agents are spawned without a PostTransformMatrix; adding it to whole chunks at once is cheap.
        if (!agentsWithoutPostTransform.IsEmpty)
        {
            state.EntityManager.AddComponent<PostTransformMatrix>(agentsWithoutPostTransform);
        }

        new HealthyColorJob { Color = HealthyColor }.ScheduleParallel();
        new InfectedColorJob { Color = InfectedColor }.ScheduleParallel();
        new ZombieColorJob { Color = ZombieColor }.ScheduleParallel();

        Camera camera = Camera.main;
        if (camera == null || Screen.height <= 0)
        {
            return;
        }

        // World units covered by one screen pixel, per unit of distance from the camera.
        float worldPerPixelPerDistance = 2f * math.tan(math.radians(camera.fieldOfView) * 0.5f) / Screen.height;

        new ScaleWithDistanceJob
        {
            CameraPosition = camera.transform.position,
            MinWidthPerDistance = MinScreenPixels * worldPerPixelPerDistance / AgentWorldWidth
        }.ScheduleParallel();
    }

    [BurstCompile]
    [WithAll(typeof(NPC))]
    [WithNone(typeof(Infection), typeof(Zombie))]
    partial struct HealthyColorJob : IJobEntity
    {
        public float4 Color;

        void Execute(ref BaseColor baseColor) => baseColor.color = Color;
    }

    [BurstCompile]
    [WithAll(typeof(Infection))]
    partial struct InfectedColorJob : IJobEntity
    {
        public float4 Color;

        void Execute(ref BaseColor baseColor) => baseColor.color = Color;
    }

    [BurstCompile]
    [WithAll(typeof(Zombie))]
    partial struct ZombieColorJob : IJobEntity
    {
        public float4 Color;

        void Execute(ref BaseColor baseColor) => baseColor.color = Color;
    }

    [BurstCompile]
    [WithAll(typeof(BaseColor))]
    partial struct ScaleWithDistanceJob : IJobEntity
    {
        public float3 CameraPosition;
        public float MinWidthPerDistance;

        void Execute(in LocalTransform transform, ref PostTransformMatrix postTransform)
        {
            float distance = math.distance(transform.Position, CameraPosition);
            float scale = math.max(1f, distance * MinWidthPerDistance);

            // Widen only, so agents read as dots from above without growing into tall pillars.
            postTransform.Value = float4x4.Scale(scale, 1f, scale);
        }
    }
}

public struct DonTDoThisFlag : IComponentData {}