using UnityEngine;

namespace FoundationsOfWar.Rendering
{
    /// <summary>Creates simple lit materials that work in URP, falling back to the built-in pipeline.</summary>
    public static class MaterialFactory
    {
        public static Material CreateLit(string name, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(shader) { name = name, enableInstancing = true };
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.15f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.15f);
            return mat;
        }
    }
}
