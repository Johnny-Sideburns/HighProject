using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace HighProject.Simulation
{
    // The contents of simulation.json (Assets/StreamingAssets). Edit the file, or use Tools > Simulation Settings, to
    // change the size of the simulation without touching code. Fields that are missing from the file keep the values below.
    // Plain data: the fields are public because Unity's JSON reader needs that.
    [Serializable]
    public sealed class SimulationConfigData
    {
        public const string FileName = "simulation.json";
        public const int MaxAgents = 5000000;
        public const float MinSpawnAreaSize = 20f;
        public const float MaxSpawnAreaSize = 100000f;

        [Tooltip("How many agents are created at the start (the scale of the simulation).")]
        public int agentCount = 200;

        [Tooltip("How many of them start infected.")]
        public int infectedCount = 1;

        [Tooltip("Same seed, same starting positions.")]
        public int randomSeed = 1234;

        [Tooltip("Side of the square around the map centre where agents spawn, in metres. 0 = the whole map.")]
        public float spawnAreaSize = 100f;

        // Run, Schedule or ScheduleParallel (see JobMode). Text, because Unity's JSON reader stores enums as numbers.
        public string jobMode = nameof(JobMode.ScheduleParallel);

        // Fixes values that cannot work and says what it changed. Never throws.
        public List<string> Sanitize()
        {
            var notes = new List<string>();

            agentCount = Clamp(agentCount, 0, MaxAgents, nameof(agentCount), notes);
            infectedCount = Clamp(infectedCount, 0, agentCount, nameof(infectedCount), notes);
            randomSeed = Clamp(randomSeed, 1, int.MaxValue, nameof(randomSeed), notes);
            if (spawnAreaSize != 0f)
            {
                spawnAreaSize = Clamp(spawnAreaSize, MinSpawnAreaSize, MaxSpawnAreaSize, nameof(spawnAreaSize), notes);
            }

            if (!TryParseJobMode(jobMode, out _))
            {
                notes.Add($"{nameof(jobMode)} was \"{jobMode}\", changed to {nameof(JobMode.ScheduleParallel)} (allowed: {string.Join(", ", Enum.GetNames(typeof(JobMode)))}).");
                jobMode = nameof(JobMode.ScheduleParallel);
            }

            return notes;
        }

        public SimulationConfig ToComponent()
        {
            TryParseJobMode(jobMode, out JobMode mode);
            return new SimulationConfig
            {
                AgentCount = agentCount,
                InfectedCount = infectedCount,
                RandomSeed = (uint)randomSeed,
                SpawnAreaSize = spawnAreaSize,
                JobMode = mode
            };
        }

        static bool TryParseJobMode(string text, out JobMode mode)
        {
            return Enum.TryParse(text, true, out mode) && Enum.IsDefined(typeof(JobMode), mode);
        }

        static T Clamp<T>(T value, T min, T max, string name, List<string> notes) where T : IComparable<T>
        {
            T clamped = value.CompareTo(min) < 0 ? min : value.CompareTo(max) > 0 ? max : value;
            if (clamped.CompareTo(value) != 0)
            {
                notes.Add(string.Format(CultureInfo.InvariantCulture, "{0} was {1}, changed to {2} (allowed {3} to {4}).", name, value, clamped, min, max));
            }

            return clamped;
        }
    }
}
