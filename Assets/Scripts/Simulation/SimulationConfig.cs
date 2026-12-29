using Unity.Entities;

namespace HighProject.Simulation
{
    // How the simulation systems start their jobs. Read once at start.
    public enum JobMode : byte
    {
        // Split over all worker threads.
        ScheduleParallel = 0,

        // One worker thread.
        Schedule = 1,

        // On the main thread, waits until it is done.
        Run = 2
    }

    // The settings from simulation.json, one per world (server and client).
    public struct SimulationConfig : IComponentData
    {
        public int AgentCount;
        public int InfectedCount;
        public uint RandomSeed;

        // Side of the square around the map centre where agents spawn, in metres. 0 = the whole map.
        public float SpawnAreaSize;

        public JobMode JobMode;
    }
}
