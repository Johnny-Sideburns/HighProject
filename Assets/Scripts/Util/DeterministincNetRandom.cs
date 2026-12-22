using Unity.Mathematics;
using Unity.NetCode;

public static class DeterministicNetRandom
{
    public static Random CreateNetRandom(uint sessionSeed, in GhostInstance ghost, NetworkTick tick, uint uniqueMutliplier)
    {
        uint seed = math.hash(new uint4(sessionSeed, (uint)ghost.ghostId, ghost.spawnTick.TickIndexForValidTick, tick.TickIndexForValidTick));

        seed = math.hash(new uint2(seed, uniqueMutliplier));

        if (seed == uint.MaxValue)
            seed--;

        return Random.CreateFromIndex(seed);
    }
}