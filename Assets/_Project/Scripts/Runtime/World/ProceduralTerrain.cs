using UnityEngine;
using UnityEngine.Rendering;
using Unity.Mathematics;

namespace FoundationsOfWar.World
{
    /// <summary>Builds a simple height-mapped ground mesh from <see cref="TerrainHeight"/>.</summary>
    public static class ProceduralTerrain
    {
        public static GameObject Create(Material material, int resolution = 200)
        {
            var mesh = new Mesh { name = "TestMapTerrain", indexFormat = IndexFormat.UInt32 };
            int vertsPerSide = resolution + 1;
            var vertices = new Vector3[vertsPerSide * vertsPerSide];
            var uvs = new Vector2[vertices.Length];
            float half = TerrainHeight.Size * 0.5f;
            float step = TerrainHeight.Size / resolution;

            for (int z = 0; z < vertsPerSide; z++)
            for (int x = 0; x < vertsPerSide; x++)
            {
                float px = -half + x * step;
                float pz = -half + z * step;
                int i = z * vertsPerSide + x;
                vertices[i] = new Vector3(px, TerrainHeight.Sample(new float2(px, pz)), pz);
                uvs[i] = new Vector2(x / (float)resolution, z / (float)resolution);
            }

            var triangles = new int[resolution * resolution * 6];
            int t = 0;
            for (int z = 0; z < resolution; z++)
            for (int x = 0; x < resolution; x++)
            {
                int i = z * vertsPerSide + x;
                triangles[t++] = i;
                triangles[t++] = i + vertsPerSide;
                triangles[t++] = i + 1;
                triangles[t++] = i + 1;
                triangles[t++] = i + vertsPerSide;
                triangles[t++] = i + vertsPerSide + 1;
            }

            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var go = new GameObject("Terrain");
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }
    }
}
