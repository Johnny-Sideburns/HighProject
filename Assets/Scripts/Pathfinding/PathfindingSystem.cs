using HighProject.Map;
using HighProject.Simulation;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.NetCode;

namespace HighProject.Pathfinding
{
    [WorldSystemFilter(
    WorldSystemFilterFlags.ServerSimulation //| WorldSystemFilterFlags.ClientSimulation
    )]
    [UpdateInGroup(typeof(PredictedSimulationSystemGroup))]

    /*
    [WorldSystemFilter(WorldSystemFilterFlags.LocalSimulation)]
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    */
    // Answers every enabled PathRequest with a grid A* search, one agent per job iteration.
    // The job mode in simulation.json decides whether it is spread over all cores.
    [BurstCompile]
    public partial struct PathfindingSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<MapSingleton>();
            state.RequireForUpdate<PathRequest>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var job = new FindPathJob
            {
                Map = SystemAPI.GetSingleton<MapSingleton>().Blob
            };

            // Without a config the mode is ScheduleParallel, the default value.
            SystemAPI.TryGetSingleton(out SimulationConfig config);
            switch (config.JobMode)
            {
                case JobMode.Run:
                    state.CompleteDependency();
                    job.Run();
                    break;
                case JobMode.Schedule:
                    job.Schedule();
                    break;
                default:
                    job.ScheduleParallel();
                    break;
            }
        }
    }

    // Only visits entities whose PathRequest is enabled.
    [BurstCompile]
    [WithAll(typeof(Simulate))]
    partial struct FindPathJob : IJobEntity
    {
        public BlobAssetReference<MapBlob> Map;

        // The request is only read, but it is taken by ref: EnabledRefRW already needs write access to
        // PathRequest, and the safety system does not allow a read-only and a writable handle to the same type.
        void Execute(ref PathRequest request, EnabledRefRW<PathRequest> requestEnabled, ref PathResult result,
                     DynamicBuffer<PathWaypoint> waypoints)
        {
            ref MapBlob map = ref Map.Value;
            requestEnabled.ValueRW = false;
            waypoints.Clear();
            result.Status = PathStatus.NotFound;
            result.NextWaypoint = 0;

            if (!map.TryGetCell(request.Start, out int startX, out int startZ)
                || !map.TryGetCell(request.Goal, out int goalX, out int goalZ))
            {
                return;
            }

            var cells = new NativeList<int2>(256, Allocator.Temp);
            if (GridAStar.FindPath(ref map, new int2(startX, startZ), new int2(goalX, goalZ), cells))
            {
                AddWaypoints(ref map, cells, request.Goal, waypoints);
                result.Status = PathStatus.Found;
            }

            cells.Dispose();
        }

        // Keeps only the cells where the path turns, so a straight stretch becomes a single waypoint.
        static void AddWaypoints(ref MapBlob map, NativeList<int2> cells, float2 goal, DynamicBuffer<PathWaypoint> waypoints)
        {
            for (int i = 1; i < cells.Length - 1; i++)
            {
                int2 incoming = cells[i] - cells[i - 1];
                int2 outgoing = cells[i + 1] - cells[i];
                if (math.any(incoming != outgoing))
                {
                    waypoints.Add(new PathWaypoint { Position = map.CellCenter(cells[i].x, cells[i].y) });
                }
            }

            waypoints.Add(new PathWaypoint { Position = goal });
        }
    }
}
