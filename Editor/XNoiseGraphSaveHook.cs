using System.Linq;
using UnityEditor;
using UnityEngine;

namespace XNoise
{
    class XNoiseGraphSaveHook : AssetModificationProcessor
    {
        private static string[] OnWillSaveAssets(string[] paths)
        {
            foreach (var path in paths)
            {
                if (!path.EndsWith(".asset")) continue;
                var graph = AssetDatabase.LoadAssetAtPath<XnoiseGraph>(path);
                if (graph == null) continue;

                try
                {
                    XNoiseShaderGenerator.GenerateAndSave(graph);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"[XNoise] Could not emit shader for '{graph.name}': {e.Message}");
                }

                var rendererNodes = graph.nodes.OfType<RendererNode>().ToList();
                for (int i = 0; i < rendererNodes.Count; i++)
                {
                    var shaderName = rendererNodes.Count == 1
                        ? $"{graph.name}_renderer"
                        : $"{graph.name}_renderer_{i}";
                    try
                    {
                        XNoiseShaderGenerator.GenerateAndSave(rendererNodes[i], graph, shaderName);
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogWarning($"[XNoise] Could not emit shader for renderer node in '{graph.name}': {e.Message}");
                    }
                }
            }
            return paths;
        }
    }
}
