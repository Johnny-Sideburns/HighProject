using Unity.Entities;
using Unity.NetCode;

public enum EAgentState : byte
{
    Human = 0,
    Infected = 1,
    Zombie = 2
}

// Besides the position, the only thing clients get about an agent. Set by InfectionJob on the server.
public struct AgentState : IComponentData
{
    [GhostField] public EAgentState Value;
}
