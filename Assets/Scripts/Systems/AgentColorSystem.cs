using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

// Colours the agents on the client by the state the server sent. Humans keep the colour of the prefab.
[WorldSystemFilter(WorldSystemFilterFlags.ClientSimulation)]
partial struct AgentColorSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<AgentState>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        new AgentColorJob().ScheduleParallel();
    }

    [BurstCompile]
    [WithChangeFilter(typeof(AgentState))]
    partial struct AgentColorJob : IJobEntity
    {
        void Execute(in AgentState agentState, ref BaseColor baseColor)
        {
            if (agentState.Value == EAgentState.Infected) baseColor.color = new float4(1f, 0.6f, 0f, 1f);
            else if (agentState.Value == EAgentState.Zombie) baseColor.color = new float4(0f, 1f, 0f, 1f);
        }
    }
}
