using UnityEngine;
using FoundationsOfWar.ECS;

namespace FoundationsOfWar
{
    /// <summary>On-screen frame time and unit count for the M0 performance gate.</summary>
    public class PerfHud : MonoBehaviour
    {
        StressTestSpawner _spawner;
        float _smoothedDt = 1f / 60f;
        GUIStyle _style;

        void Start() => _spawner = FindFirstObjectByType<StressTestSpawner>();

        void Update() => _smoothedDt = Mathf.Lerp(_smoothedDt, Time.unscaledDeltaTime, 0.05f);

        void OnGUI()
        {
            _style ??= new GUIStyle(GUI.skin.box) { fontSize = 16, alignment = TextAnchor.UpperLeft };
            float fps = 1f / Mathf.Max(_smoothedDt, 0.0001f);
            int units = _spawner != null ? _spawner.CurrentCount : 0;
            string gate = fps >= 60f && units >= 2000 ? "PASS" : "below target";
            GUI.Box(new Rect(12, 12, 380, 104),
                $"Foundations of War - M0 stress test\n" +
                $"Soldiers: {units:N0}    FPS: {fps:F0} ({_smoothedDt * 1000f:F1} ms)\n" +
                $"Gate (2,000 at 60 fps): {gate}\n" +
                $"1-5: 1k/2k/5k/10k/20k   WASD/edges pan, wheel zoom, Q/E rotate",
                _style);
        }
    }
}
