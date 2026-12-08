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

                // Generation never throws for invalid graphs: it reports diagnostics and keeps the
                // previously generated shader untouched.
                var result = XNoiseShaderGenerator.GenerateShaderAsset(graph);
                XNoiseShaderGenerator.LogResult(result, graph, $"graph '{graph.name}' ({path})", LogType.Error);

                var rendererNodes = graph.nodes.OfType<RendererNode>().ToList();
                for (int i = 0; i < rendererNodes.Count; i++)
                {
                    var shaderName = rendererNodes.Count == 1
                        ? $"{graph.name}_renderer"
                        : $"{graph.name}_renderer_{i}";
                    var rendererResult = XNoiseShaderGenerator.GenerateShaderAsset(rendererNodes[i], graph, shaderName);
                    XNoiseShaderGenerator.LogResult(rendererResult, graph,
                        $"renderer node '{rendererNodes[i].name}' in graph '{graph.name}' ({path})", LogType.Warning);
                }
            }
            return paths;
        }
    }
}
