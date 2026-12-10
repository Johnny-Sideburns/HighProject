using Unity.Entities;
using UnityEngine;

namespace HighProject.Pathfinding
{
    // Put this on an agent prefab to give it the pathfinding components (PathRequest starts disabled).
    [DisallowMultipleComponent]
    public sealed class PathAgentAuthoring : MonoBehaviour
    {
        sealed class PathAgentBaker : Baker<PathAgentAuthoring>
        {
            public override void Bake(PathAgentAuthoring authoring)
            {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent<PathRequest>(entity);
                SetComponentEnabled<PathRequest>(entity, false);
                AddComponent<PathResult>(entity);
                AddBuffer<PathWaypoint>(entity);
            }
        }
    }
}
