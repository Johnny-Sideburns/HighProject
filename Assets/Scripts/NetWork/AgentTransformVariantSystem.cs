using System.Collections.Generic;
using Unity.Entities;
using Unity.NetCode;
using Unity.Transforms;

// Agents never rotate or change size, so only the position of a ghost is sent.
[CreateBefore(typeof(TransformDefaultVariantSystem))]
sealed partial class AgentTransformVariantSystem : DefaultVariantSystemBase
{
    protected override void RegisterDefaultVariants(Dictionary<ComponentType, Rule> defaultVariants)
    {
        defaultVariants.Add(typeof(LocalTransform), Rule.OnlyParents(typeof(PositionOnlyVariant)));
    }
}
