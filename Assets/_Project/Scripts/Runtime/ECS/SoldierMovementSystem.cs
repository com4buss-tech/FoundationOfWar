using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using FoundationsOfWar.World;

namespace FoundationsOfWar.ECS
{
    /// <summary>
    /// Marches every soldier toward its target, follows the ground, and turns it round on arrival.
    /// Runs as a parallel Burst job, which is what lets thousands of units stay cheap.
    /// </summary>
    [BurstCompile]
    public partial struct SoldierMovementSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Soldier>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            new SoldierMoveJob
            {
                DeltaTime = SystemAPI.Time.DeltaTime,
                ElapsedTime = (float)SystemAPI.Time.ElapsedTime
            }.ScheduleParallel();
        }
    }

    [BurstCompile]
    public partial struct SoldierMoveJob : IJobEntity
    {
        public float DeltaTime;
        public float ElapsedTime;

        void Execute(ref LocalTransform transform, ref Soldier soldier)
        {
            float3 toTarget = soldier.Target - transform.Position;
            toTarget.y = 0f;
            float distance = math.length(toTarget);

            if (distance < 0.5f)
            {
                (soldier.Target, soldier.Home) = (soldier.Home, soldier.Target);
                return;
            }

            float3 dir = toTarget / distance;
            float3 pos = transform.Position + dir * math.min(soldier.Speed * DeltaTime, distance);
            float bob = math.abs(math.sin(ElapsedTime * 9f + soldier.Phase)) * 0.06f;
            pos.y = TerrainHeight.Sample(pos.xz) + bob;

            transform.Position = pos;
            transform.Rotation = math.slerp(transform.Rotation, quaternion.LookRotationSafe(dir, math.up()),
                math.saturate(DeltaTime * 8f));
        }
    }
}
