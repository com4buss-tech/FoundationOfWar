using Unity.Mathematics;

namespace FoundationsOfWar.World
{
    /// <summary>
    /// Pure height function for the test map. Shared by the terrain mesh and by Burst jobs,
    /// so soldiers always stand on the ground without physics raycasts.
    /// </summary>
    public static class TerrainHeight
    {
        public const float Size = 400f;       // metres per side, centred on the origin
        public const float MaxHeight = 14f;

        public static float Sample(float2 p)
        {
            float2 q = p * 0.004f;
            float h = noise.snoise(q) * 0.6f
                    + noise.snoise(q * 2.3f + 17.1f) * 0.25f
                    + noise.snoise(q * 6.1f - 3.7f) * 0.08f;

            // Flatten a band through the middle so the armies have a battlefield.
            float field = math.saturate(math.abs(p.y) / 120f);
            return h * MaxHeight * math.lerp(0.15f, 1f, field);
        }
    }
}
