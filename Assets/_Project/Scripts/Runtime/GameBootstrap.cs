using UnityEngine;
using FoundationsOfWar.ECS;
using FoundationsOfWar.Rendering;
using FoundationsOfWar.World;

namespace FoundationsOfWar
{
    /// <summary>
    /// Builds the M0 test scene from code when play starts, so any scene (even an empty one) works
    /// and nothing depends on hand-edited scene files yet.
    /// </summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            if (Object.FindFirstObjectByType<StressTestSpawner>() != null) return;

            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;

            var root = new GameObject("GameRoot");

            if (Object.FindFirstObjectByType<Light>() == null)
            {
                var sun = new GameObject("Sun").AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.intensity = 1.2f;
                sun.shadows = LightShadows.Soft;
                sun.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            }
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.62f, 0.75f);
            RenderSettings.ambientEquatorColor = new Color(0.45f, 0.45f, 0.40f);
            RenderSettings.ambientGroundColor = new Color(0.20f, 0.18f, 0.15f);

            ProceduralTerrain.Create(MaterialFactory.CreateLit("Ground", new Color(0.33f, 0.42f, 0.22f)))
                .transform.SetParent(root.transform);

            new GameObject("CameraRig", typeof(RtsCamera)).transform.SetParent(root.transform);
            new GameObject("StressTest", typeof(StressTestSpawner)).transform.SetParent(root.transform);
            new GameObject("SoldierRenderer", typeof(SoldierRenderer)).transform.SetParent(root.transform);
            new GameObject("PerfHud", typeof(PerfHud)).transform.SetParent(root.transform);
        }
    }
}
