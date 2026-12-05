using Unity.Entities;
using Unity.Mathematics;

namespace FoundationsOfWar.ECS
{
    /// <summary>Which side a soldier fights for. Shared so each team renders in its own batches.</summary>
    public struct Team : ISharedComponentData
    {
        public byte Value;
    }

    /// <summary>Per-soldier simulation state for the M0 stress test.</summary>
    public struct Soldier : IComponentData
    {
        public float Speed;        // metres per second
        public float3 Target;      // where the soldier is marching to
        public float3 Home;        // where it came from; swapped with Target on arrival
        public float Phase;        // per-soldier offset for the march bob
    }
}
