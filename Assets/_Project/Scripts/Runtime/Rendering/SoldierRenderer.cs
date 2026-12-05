using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.Rendering;
using FoundationsOfWar.ECS;

namespace FoundationsOfWar.Rendering
{
    /// <summary>
    /// Draws every soldier with GPU instancing straight from ECS data.
    /// M0 uses a placeholder capsule; later milestones swap in skinned soldiers baked to
    /// vertex-animation textures, which keeps the same one-draw-per-1023-units cost.
    /// </summary>
    public class SoldierRenderer : MonoBehaviour
    {
        const int BatchSize = 1023;

        public Color[] teamColors = { new Color(0.20f, 0.35f, 0.75f), new Color(0.75f, 0.20f, 0.18f) };
        public Vector3 soldierScale = new Vector3(0.55f, 0.9f, 0.55f);

        Mesh _mesh;
        Material[] _materials;
        EntityQuery _query;
        bool _ready;

        void Start()
        {
            var world = Unity.Entities.World.DefaultGameObjectInjectionWorld;
            if (world == null) { enabled = false; return; }

            var tmp = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            _mesh = tmp.GetComponent<MeshFilter>().sharedMesh;
            Destroy(tmp);

            _materials = new Material[teamColors.Length];
            for (int i = 0; i < teamColors.Length; i++)
                _materials[i] = MaterialFactory.CreateLit($"Team{i}", teamColors[i]);

            _query = world.EntityManager.CreateEntityQuery(
                ComponentType.ReadOnly<LocalTransform>(), ComponentType.ReadOnly<Team>());
            _ready = true;
        }

        void LateUpdate()
        {
            if (!_ready) return;

            for (int team = 0; team < _materials.Length; team++)
            {
                _query.SetSharedComponentFilter(new Team { Value = (byte)team });
                using var transforms = _query.ToComponentDataArray<LocalTransform>(Allocator.TempJob);
                int count = transforms.Length;
                if (count == 0) continue;

                var matrices = new NativeArray<float4x4>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
                new BuildMatricesJob
                {
                    Transforms = transforms,
                    Matrices = matrices,
                    Scale = soldierScale,
                    YOffset = soldierScale.y
                }.Schedule(count, 256).Complete();

                var rp = new RenderParams(_materials[team])
                {
                    shadowCastingMode = ShadowCastingMode.On,
                    receiveShadows = true,
                    worldBounds = new Bounds(Vector3.zero, Vector3.one * 2000f)
                };

                for (int start = 0; start < count; start += BatchSize)
                    Graphics.RenderMeshInstanced(rp, _mesh, 0, matrices, math.min(BatchSize, count - start), start);

                matrices.Dispose();
            }
            _query.ResetFilter();
        }

        void OnDestroy()
        {
            if (_materials == null) return;
            foreach (var m in _materials) if (m != null) Destroy(m);
        }

        [BurstCompile]
        struct BuildMatricesJob : IJobParallelFor
        {
            [ReadOnly] public NativeArray<LocalTransform> Transforms;
            [WriteOnly] public NativeArray<float4x4> Matrices;
            public float3 Scale;
            public float YOffset;

            public void Execute(int i)
            {
                var t = Transforms[i];
                Matrices[i] = float4x4.TRS(t.Position + new float3(0f, YOffset, 0f), t.Rotation, Scale);
            }
        }
    }
}
