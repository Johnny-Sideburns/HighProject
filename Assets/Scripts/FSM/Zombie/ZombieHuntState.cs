using Unity.Burst;
using Unity.Transforms;
using Unity.Mathematics;
using Unity.Entities;

using UnityEngine;

[BurstCompile]
public static class ZombieHuntState
{
    //[BurstCompile]
    public static EZombieState GetNextState(in NPC npc, in LocalTransform transform, in Zombie zombie)
    {

        if (math.distance(transform.Position, npc.targetPosition) < 0.5f) return EZombieState.Bite;
        if (zombie.target == Entity.Null) return EZombieState.Idle;
        return EZombieState.Hunt;
    }

    //[BurstCompile]
    public static void EnterState(ref NPC npc)
    {
        npc.isRunning = true;
        npc.hasTarget = true;
    }

    //[BurstCompile]
    public static void UpdateState(ref NPC npc, ref Zombie zombie, in LocalTransform transform, ComponentLookup<LocalToWorld> transformLookup)
    {
        //update Target position
       if (transformLookup.TryGetComponent(zombie.target, out var targetTransform))
            {
                float3 targetPosition = targetTransform.Position;
                npc.targetPosition = targetPosition;
                float distance = math.distance(targetPosition, transform.Position);
                if (!npc.isRunning && distance < 5) npc.isRunning = true;
                else if (npc.isRunning && distance > 10) npc.isRunning = false;
            }
        else
        {
            zombie.target = Entity.Null;
            //Debug.Log("target doesn't exist");
        }
    }

    //[BurstCompile]
    public static void ExitState(ref NPC npc, ref Zombie zombie)
    {
        npc.hasTarget = false;
        npc.isRunning = false;
        zombie.target = Entity.Null;
        //Debug.Log("exit hunt");

    }
}