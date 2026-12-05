using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using FoundationsOfWar.World;

namespace FoundationsOfWar.ECS
{
    /// <summary>
    /// M0 stress test: two armies of regiments march across the field and back.
    /// Number keys 1 to 5 respawn with 1,000 / 2,000 / 5,000 / 10,000 / 20,000 soldiers.
    /// </summary>
    public class StressTestSpawner : MonoBehaviour
    {
        public int soldierCount = 2000;
        public int regimentWidth = 12;
        public int regimentDepth = 5;
        public float spacing = 1.4f;
        public float armyGap = 160f;

        public int CurrentCount { get; private set; }

        static readonly int[] Presets = { 1000, 2000, 5000, 10000, 20000 };

        EntityManager _em;
        EntityArchetype _archetype;
        EntityQuery _soldiers;

        void Start()
        {
            var world = Unity.Entities.World.DefaultGameObjectInjectionWorld;
            if (world == null)
            {
                Debug.LogError("No default ECS world. Check that the Entities package is installed.");
                enabled = false;
                return;
            }
            _em = world.EntityManager;
            _archetype = _em.CreateArchetype(typeof(LocalTransform), typeof(Soldier));
            _soldiers = _em.CreateEntityQuery(typeof(Soldier));
            Spawn(soldierCount);
        }

        void Update()
        {
            for (int i = 0; i < Presets.Length; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                    Spawn(Presets[i]);
        }

        public void Spawn(int total)
        {
            _em.DestroyEntity(_soldiers);
            int perTeam = total / 2;
            SpawnArmy(0, perTeam, new float3(0f, 0f, -armyGap * 0.5f), new float3(0f, 0f, armyGap * 0.5f));
            SpawnArmy(1, total - perTeam, new float3(0f, 0f, armyGap * 0.5f), new float3(0f, 0f, -armyGap * 0.5f));
            CurrentCount = total;
        }

        void SpawnArmy(byte team, int count, float3 origin, float3 destination)
        {
            int perRegiment = regimentWidth * regimentDepth;
            int regiments = (count + perRegiment - 1) / perRegiment;
            int regimentsPerRow = math.max(1, (int)math.ceil(math.sqrt(regiments * 2f)));
            float regimentSpanX = regimentWidth * spacing + 6f;
            float regimentSpanZ = regimentDepth * spacing + 8f;
            float facing = destination.z > origin.z ? 1f : -1f;
            var rng = new Unity.Mathematics.Random((uint)(1234 + team * 7919));

            using var entities = _em.CreateEntity(_archetype, count, Allocator.Temp);
            _em.AddSharedComponent(entities, new Team { Value = team });

            for (int i = 0; i < count; i++)
            {
                int r = i / perRegiment;
                int s = i % perRegiment;
                float rx = (r % regimentsPerRow - (regimentsPerRow - 1) * 0.5f) * regimentSpanX;
                float rz = -(r / regimentsPerRow) * regimentSpanZ * facing;
                float sx = (s % regimentWidth - (regimentWidth - 1) * 0.5f) * spacing;
                float sz = -(s / regimentWidth) * spacing * facing;

                var offset = new float3(rx + sx, 0f, rz + sz);
                var start = origin + offset;
                start.y = TerrainHeight.Sample(start.xz);
                var end = destination + offset;

                _em.SetComponentData(entities[i], LocalTransform.FromPositionRotation(
                    start, quaternion.LookRotationSafe(new float3(0f, 0f, facing), math.up())));
                _em.SetComponentData(entities[i], new Soldier
                {
                    Speed = rng.NextFloat(3.2f, 3.6f),
                    Target = end,
                    Home = start,
                    Phase = rng.NextFloat(0f, 6.28f)
                });
            }
        }
    }
}
