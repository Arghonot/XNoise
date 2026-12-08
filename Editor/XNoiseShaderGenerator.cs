using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CustomGraph;
using LibNoise;
using UnityEditor;
using UnityEngine;
using XNode;

namespace XNoise
{
    public enum XNoiseShaderGenerationStatus
    {
        /// <summary>The candidate compiled and was written and imported at the destination.</summary>
        Written,
        /// <summary>The destination already contained the exact candidate source; nothing was touched.</summary>
        Unchanged,
        /// <summary>Validation, compilation or publishing failed; any prior shader was left in place.</summary>
        Failed
    }

    public sealed class XNoiseShaderGenerationResult
    {
        public XNoiseShaderGenerationStatus Status { get; internal set; }
        public string AssetPath { get; internal set; }
        public string ShaderName { get; internal set; }
        public Shader Shader { get; internal set; }
        public IReadOnlyList<string> Diagnostics { get; internal set; } = Array.Empty<string>();
        public bool Succeeded => Status != XNoiseShaderGenerationStatus.Failed;

        public string DiagnosticsText => string.Join("\n", Diagnostics.Select(d => " - " + d));
    }

    public sealed class XNoiseShaderGenerationException : Exception
    {
        public IReadOnlyList<string> Diagnostics { get; }

        public XNoiseShaderGenerationException(string header, IReadOnlyList<string> diagnostics)
            : base(header + "\n" + string.Join("\n", diagnostics.Select(d => " - " + d)))
        {
            Diagnostics = diagnostics;
        }
    }

    /// <summary>
    /// Compiles an XNoise graph (from its root, or from a RendererNode) into a single-pass shader:
    /// validates every dependency reachable from the output, assembles the nodes' HLSL functions,
    /// uniforms and includes in dependency order, compiles the candidate in a staging asset and only
    /// then replaces the destination shader in place (keeping its GUID and material references).
    /// </summary>
    public static class XNoiseShaderGenerator
    {
        public const string OutputFolder = "Assets/XNoise/Shaders/Generated";
        public const string ShaderNamePrefix = "Xnoise/Generated/";

        // Uniforms declared by XnoiseCommon.cginc, which every generated shader includes.
        private static readonly HashSet<string> ReservedUniforms = new HashSet<string>
        {
            "_Radius", "_OffsetPosition", "_Scale", "_Rotation", "_TurbulenceMap", "_TurbulenceMap_ST",
            "_TurbulencePower", "_XNoiseSampleUV", "_XNoiseEuler"
        };

        private static readonly string[] BaseIncludes = { "LibnoiseUtils.cginc", "XnoiseCommon.cginc" };
        private static readonly Regex IdentifierRegex = new Regex("^[A-Za-z_][A-Za-z0-9_]*$");

        #region Entry points

        [MenuItem("Assets/XNoise/Generate Single-Pass Shader")]
        private static void GenerateFromSelection()
        {
            if (Selection.activeObject is not XnoiseGraph graph)
            {
                Debug.LogError("[XNoise] Select an XnoiseGraph asset first.");
                return;
            }

            var result = GenerateShaderAsset(graph);
            LogResult(result, graph, $"graph '{graph.name}'", LogType.Error);
            if (!result.Succeeded && !Application.isBatchMode)
                EditorUtility.DisplayDialog("XNoise shader generation failed",
                    $"Could not generate the shader for '{graph.name}'. The previous shader (if any) was kept.\n\n{result.DiagnosticsText}", "OK");
        }

        [MenuItem("Assets/XNoise/Generate Single-Pass Shader", true)]
        private static bool GenerateFromSelectionValidate() => Selection.activeObject is XnoiseGraph;

        /// <summary>
        /// Generates, validates and publishes the graph's shader. Returns the Shader.Find() name.
        /// Throws <see cref="XNoiseShaderGenerationException"/> with actionable diagnostics on failure;
        /// a previously generated shader is left untouched in that case.
        /// </summary>
        public static string GenerateAndSave(XnoiseGraph graph)
        {
            var result = GenerateShaderAsset(graph);
            if (!result.Succeeded)
                throw new XNoiseShaderGenerationException($"[XNoise] Shader generation failed for {DescribeGraph(graph)}.", result.Diagnostics);
            return result.ShaderName;
        }

        /// <summary>Same as <see cref="GenerateAndSave(XnoiseGraph)"/> for a shader scoped to a RendererNode.</summary>
        public static string GenerateAndSave(RendererNode node, XnoiseGraph graph, string shaderName)
        {
            var result = GenerateShaderAsset(node, graph, shaderName);
            if (!result.Succeeded)
                throw new XNoiseShaderGenerationException($"[XNoise] Shader generation failed for renderer node '{node?.name}' in {DescribeGraph(graph)}.", result.Diagnostics);
            return result.ShaderName;
        }

        /// <summary>Generates the graph's shader from its root. Never throws for invalid graphs; see the result.</summary>
        public static XNoiseShaderGenerationResult GenerateShaderAsset(XnoiseGraph graph)
        {
            var errors = ValidateGraphShell(graph);
            if (errors.Count > 0) return Failed(errors);

            var result = Compile(graph, graph.rootNode, $"root '{graph.rootNode.name}'", graph.name);
            if (result.Succeeded && graph.emittedShader != result.Shader)
            {
                graph.emittedShader = result.Shader;
                EditorUtility.SetDirty(graph);
            }
            return result;
        }

        /// <summary>Generates a shader scoped to a RendererNode. Never throws for invalid graphs; see the result.</summary>
        public static XNoiseShaderGenerationResult GenerateShaderAsset(RendererNode node, XnoiseGraph graph, string shaderName)
        {
            var errors = new List<string>();
            if (graph == null) errors.Add("No graph was provided (null). Select or pass an XnoiseGraph asset.");
            else if (node == null) errors.Add($"{DescribeGraph(graph)}: no renderer node was provided (null).");
            if (string.IsNullOrWhiteSpace(shaderName)) errors.Add("The shader name is empty.");
            if (errors.Count > 0) return Failed(errors);

            var result = Compile(graph, node, $"renderer node '{node.name}'", shaderName);
            if (result.Succeeded && node.emittedShader != result.Shader)
            {
                node.emittedShader = result.Shader;
                EditorUtility.SetDirty(node);
            }
            return result;
        }

        /// <summary>Builds the shader source for the graph. Throws <see cref="XNoiseShaderGenerationException"/> if the graph is invalid.</summary>
        public static string Generate(XnoiseGraph graph)
        {
            var errors = ValidateGraphShell(graph);
            if (errors.Count == 0 && TryBuildSource(graph, graph.rootNode, $"root '{graph.rootNode.name}'", graph.name, out var source, errors))
                return source;
            throw new XNoiseShaderGenerationException($"[XNoise] Shader generation failed for {DescribeGraph(graph)}.", errors);
        }

        /// <summary>Returns the diagnostics that would prevent the graph's shader from being generated (empty when valid).</summary>
        public static IReadOnlyList<string> Validate(XnoiseGraph graph)
        {
            var errors = ValidateGraphShell(graph);
            if (errors.Count == 0)
                CollectAndValidate(graph, graph.rootNode, $"root '{graph.rootNode.name}'", errors);
            return errors;
        }

        /// <summary>Logs a generation result with the diagnostics. Failures are logged with <paramref name="failureType"/>.</summary>
        public static void LogResult(XNoiseShaderGenerationResult result, UnityEngine.Object context, string what, LogType failureType)
        {
            switch (result.Status)
            {
                case XNoiseShaderGenerationStatus.Written:
                    Debug.Log($"[XNoise] Shader for {what} saved to {result.AssetPath}  —  use Shader.Find(\"{result.ShaderName}\")", context);
                    break;
                case XNoiseShaderGenerationStatus.Unchanged:
                    Debug.Log($"[XNoise] Shader for {what} is up to date ({result.AssetPath}); it was not rewritten.", context);
                    break;
                default:
                    var message = $"[XNoise] Could not generate the shader for {what}. The previous shader (if any) was kept.\n{result.DiagnosticsText}";
                    if (failureType == LogType.Warning) Debug.LogWarning(message, context);
                    else Debug.LogError(message, context);
                    break;
            }
        }

        #endregion

        #region Validation

        private static List<string> ValidateGraphShell(XnoiseGraph graph)
        {
            var errors = new List<string>();
            if (graph == null)
            {
                errors.Add("No graph was provided (null). Select or pass an XnoiseGraph asset.");
                return errors;
            }

            if (graph.rootNode == null || !graph.nodes.Contains(graph.rootNode))
            {
                errors.Add($"{DescribeGraph(graph)} has no root node. Open the graph in the XNoise graph editor so its root is created, then connect a noise node to it.");
                return errors;
            }

            bool hasNoiseNodes = graph.nodes.Any(n => n != null && n != graph.rootNode && n != graph.blackboard
                && n is not BlackBoardVariable && n is not RendererNode);
            if (!hasNoiseNodes)
                errors.Add($"{DescribeGraph(graph)} contains only its blackboard and root. Add a noise node (e.g. Perlin) and connect its Output to the root's Input.");

            return errors;
        }

        // Validates everything reachable from the output's Input port and returns the emitter nodes in
        // dependency order (children before parents), or null when validation failed.
        private static List<Node> CollectAndValidate(GraphBase graph, Node output, string outputLabel, List<string> errors)
        {
            var graphLabel = DescribeGraph(graph);
            var inputPort = output.GetInputPort("Input");
            if (inputPort == null)
            {
                errors.Add($"{graphLabel}: {outputLabel} ({output.GetType().Name}) has no 'Input' port.");
                return null;
            }
            var top = inputPort.IsConnected ? inputPort.Connection?.node : null;
            if (top == null)
            {
                errors.Add($"{graphLabel}: {outputLabel} has no connected Input. Connect a noise node's Output to its Input.");
                return null;
            }

            var ordered = new List<Node>();
            var state = new Dictionary<Node, int>(); // 1 = in progress, 2 = done
            var path = new List<Node> { output };
            var blackboardNames = new Dictionary<string, string>(); // uniform name -> guid
            Visit(graph, top, output, inputPort.fieldName, state, path, ordered, blackboardNames, errors);
            return errors.Count == 0 ? ordered : null;
        }

        private static void Visit(GraphBase graph, Node node, Node parent, string parentPort,
            Dictionary<Node, int> state, List<Node> path, List<Node> ordered,
            Dictionary<string, string> blackboardNames, List<string> errors)
        {
            var graphLabel = DescribeGraph(graph);
            state.TryGetValue(node, out var s);
            if (s == 1)
            {
                var cycleStart = path.IndexOf(node);
                var cycle = path.Skip(Math.Max(cycleStart, 0)).Append(node).Select(DescribeNode);
                errors.Add($"{graphLabel}: cycle detected: {string.Join(" -> ", cycle)}. Remove one of these connections; generated shaders require an acyclic graph.");
                return;
            }
            if (s == 2) return;

            if (node is not IShaderEmitter)
            {
                state[node] = 2;
                errors.Add($"{graphLabel}: node {DescribeNode(node)}, connected to {DescribeNode(parent)}.{parentPort}, is not supported by the shader compiler (no IShaderEmitter implementation). Remove it or replace it with a supported node.");
                return;
            }

            state[node] = 1;
            path.Add(node);
            foreach (var port in node.Ports)
            {
                if (!port.IsInput) continue;
                var source = port.IsConnected ? port.Connection : null;

                if (typeof(ModuleBase).IsAssignableFrom(port.ValueType))
                {
                    if (source?.node == null)
                    {
                        errors.Add($"{graphLabel}: required input {DescribeNode(node)}.{port.fieldName} is not connected. Connect a noise node's Output to it.");
                        continue;
                    }
                    Visit(graph, source.node, node, port.fieldName, state, path, ordered, blackboardNames, errors);
                }
                else if (port.IsConnected)
                {
                    if (source?.node is BlackBoardVariable bb)
                        ValidateBlackboardVariable(graph, bb, node, port.fieldName, blackboardNames, errors);
                    else if (source?.node == null)
                        errors.Add($"{graphLabel}: input {DescribeNode(node)}.{port.fieldName} has a broken connection. Reconnect or disconnect it.");
                    else
                        errors.Add($"{graphLabel}: input {DescribeNode(node)}.{port.fieldName} is driven by {DescribeNode(source.node)}, which the shader compiler does not support. Parameters can only come from the node's own value or a blackboard variable.");
                }
            }
            path.RemoveAt(path.Count - 1);
            state[node] = 2;
            ordered.Add(node);
        }

        private static void ValidateBlackboardVariable(GraphBase graph, BlackBoardVariable bb, Node node, string portName,
            Dictionary<string, string> blackboardNames, List<string> errors)
        {
            var where = $"{DescribeGraph(graph)}: blackboard variable '{bb.variableName}' connected to {DescribeNode(node)}.{portName}";
            var storage = graph.originalStorage;
            if (string.IsNullOrEmpty(bb.guid) || storage == null || !storage.ContainsGuid(bb.guid))
            {
                errors.Add($"{where} no longer exists in the graph's blackboard. Reselect a variable on that node or remove it.");
                return;
            }

            object value;
            try { value = storage.GetFromGUID(bb.guid); }
            catch (Exception e)
            {
                errors.Add($"{where} could not be read ({e.GetType().Name}: {e.Message}).");
                return;
            }

            try
            {
                var f = Convert.ToSingle(value, CultureInfo.InvariantCulture);
                if (float.IsNaN(f) || float.IsInfinity(f))
                    errors.Add($"{where} has a non-finite value ({value}). Set a finite number.");
            }
            catch (Exception)
            {
                errors.Add($"{where} has type {value?.GetType().Name ?? "null"}, which cannot become a float shader uniform. Use a numeric variable.");
            }

            var uniform = ShaderUniform.NameFor(bb);
            if (!IdentifierRegex.IsMatch(uniform))
                errors.Add($"{where}: the name '{bb.variableName}' is not a valid HLSL identifier. Rename it using letters, digits and '_' only.");
            else if (ReservedUniforms.Contains(uniform))
                errors.Add($"{where}: the name '{bb.variableName}' collides with the built-in uniform {uniform}. Rename the variable.");
            else if (blackboardNames.TryGetValue(uniform, out var otherGuid) && otherGuid != bb.guid)
                errors.Add($"{where}: another blackboard variable is also named '{bb.variableName}'. Give the variables distinct names.");
            else
                blackboardNames[uniform] = bb.guid;
        }

        #endregion

        #region Source assembly

        private static bool TryBuildSource(GraphBase graph, Node output, string outputLabel, string shaderName, out string source, List<string> errors)
        {
            source = null;
            var ordered = CollectAndValidate(graph, output, outputLabel, errors);
            if (ordered == null) return false;

            var graphLabel = DescribeGraph(graph);
            var fnNames = new Dictionary<Node, string>();
            for (int i = 0; i < ordered.Count; i++)
                fnNames[ordered[i]] = $"xn_{i}";

            var uniformsSeen = new HashSet<string>();
            var uniforms = new List<ShaderUniform>();
            var textureUniformsSeen = new HashSet<string>();
            var textureUniforms = new List<ShaderTextureUniform>();
            var includes = new List<string>(BaseIncludes);
            var includesSeen = new HashSet<string>(BaseIncludes);
            var functions = new StringBuilder();

            foreach (var node in ordered)
            {
                var emitter = (IShaderEmitter)node;
                try
                {
                    foreach (var u in emitter.Uniforms)
                        if (uniformsSeen.Add(u.Name)) uniforms.Add(u);
                    foreach (var inc in emitter.RequiredIncludes)
                        if (includesSeen.Add(inc)) includes.Add(inc);
                    if (node is IShaderTextureEmitter texEmitter)
                        foreach (var tu in texEmitter.GetTextureUniforms(fnNames[node]))
                            if (textureUniformsSeen.Add(tu.Name)) textureUniforms.Add(tu);

                    functions.AppendLine(emitter.EmitFunction(fnNames[node], fnNames));
                    functions.AppendLine();
                }
                catch (KeyNotFoundException e)
                {
                    // Emitter lookup boundary: a child function or blackboard entry the emitter expected is missing.
                    errors.Add($"{graphLabel}: the HLSL emitter of {DescribeNode(node)} looked up a dependency that was not generated ({e.Message}). Check that every input of this node is connected to a supported node.");
                }
                catch (Exception e)
                {
                    errors.Add($"{graphLabel}: the HLSL emitter of {DescribeNode(node)} failed ({e.GetType().Name}: {e.Message}).");
                }
            }

            foreach (var u in uniforms)
                if (float.IsNaN(u.Default) || float.IsInfinity(u.Default))
                    errors.Add($"{graphLabel}: uniform {u.Name} has a non-finite default ({u.Default}).");

            if (errors.Count > 0) return false;

            source = BuildShader(shaderName, includes, uniforms, textureUniforms, functions.ToString(), fnNames[ordered[ordered.Count - 1]]);
            return true;
        }

        private static string BuildShader(
            string shaderName,
            List<string> includes,
            List<ShaderUniform> uniforms,
            List<ShaderTextureUniform> textureUniforms,
            string nodeFunctions,
            string rootFn)
        {
            var sb = new StringBuilder();
            sb.AppendLine("// Auto-generated by XNoiseShaderGenerator — do not edit manually.");
            sb.AppendLine($"Shader \"{ShaderNamePrefix}{shaderName}\"");
            sb.AppendLine("{");

            // Coordinate properties: same defaults as the per-node generator shaders; renderers bind them
            // with GPUSurfaceNoiseExecutor.ApplyCoordinateUniforms.
            sb.AppendLine("    Properties");
            sb.AppendLine("    {");
            sb.AppendLine("        _Radius(\"Radius\", Float) = 1.0");
            sb.AppendLine("        _OffsetPosition(\"Offset\", Vector) = (0, 0, 0, 0)");
            sb.AppendLine("        _Rotation(\"Rotation\", Vector) = (0, 0, 0, 1)");
            sb.AppendLine("        [HideInInspector] _XNoiseEuler(\"Renderer Euler Angles\", Vector) = (0, 0, 0, 0)");
            sb.AppendLine("        _Scale(\"Scale\", Vector) = (1, 1, 1, 1)");
            sb.AppendLine("        _TurbulenceMap(\"Turbulence Map\", 2D) = \"black\" {}");
            foreach (var u in uniforms)
                sb.AppendLine($"        {u.Name}(\"{u.Name.TrimStart('_')}\", Float) = {ShaderLiteral.Float(u.Default)}");
            foreach (var tu in textureUniforms)
                sb.AppendLine($"        {tu.Name}(\"{tu.Name.TrimStart('_')}\", 2D) = \"black\" {{}}");
            sb.AppendLine("    }");

            sb.AppendLine("    SubShader");
            sb.AppendLine("    {");
            sb.AppendLine("        Cull Off ZWrite Off ZTest Always");
            sb.AppendLine("        Tags { \"RenderType\"=\"Opaque\" }");
            sb.AppendLine();
            sb.AppendLine("        CGINCLUDE");
            sb.AppendLine("        #include \"UnityCG.cginc\"");
            foreach (var inc in includes)
                sb.AppendLine($"        #include \"../CGINCs/{inc}\"");
            sb.AppendLine();

            foreach (var u in uniforms)
                sb.AppendLine($"        float {u.Name};");
            foreach (var tu in textureUniforms)
                sb.AppendLine($"        sampler2D {tu.Name};");
            if (uniforms.Count > 0 || textureUniforms.Count > 0) sb.AppendLine();

            sb.AppendLine("        struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };");
            sb.AppendLine("        struct v2f { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; };");
            sb.AppendLine();
            sb.AppendLine("        v2f vert(appdata v)");
            sb.AppendLine("        {");
            sb.AppendLine("            v2f o;");
            sb.AppendLine("            o.vertex = UnityObjectToClipPos(v.vertex);");
            sb.AppendLine("            o.uv = v.uv;");
            sb.AppendLine("            return o;");
            sb.AppendLine("        }");
            sb.AppendLine();

            foreach (var line in nodeFunctions.Replace("\r\n", "\n").TrimEnd().Split('\n'))
                sb.AppendLine(line.Trim().Length == 0 ? string.Empty : "        " + line.TrimEnd());

            sb.AppendLine("        ENDCG");
            sb.AppendLine();

            // Same coordinate mapping as the per-node generator shaders (XnoiseCommon.cginc).
            AppendPass(sb, "PLANAR", rootFn, "GetPointPlanarFromUV(i.uv)", 0);
            AppendPass(sb, "SPHERICAL", rootFn, "GetPointSphericalFromUV(i.uv)", 1);
            AppendPass(sb, "CYLINDRICAL", rootFn, "GetPointCylindricalFromUV(i.uv)", 2);

            sb.AppendLine("    }");
            sb.AppendLine("}");
            return sb.ToString().Replace("\r\n", "\n");
        }

        private static void AppendPass(StringBuilder sb, string name, string rootFn, string coordExpr, int projection)
        {
            var fragName = $"frag_{name.ToLowerInvariant()}";
            sb.AppendLine("        Pass");
            sb.AppendLine("        {");
            sb.AppendLine($"            Name \"{name}\"");
            sb.AppendLine("            CGPROGRAM");
            sb.AppendLine("            #pragma vertex vert");
            sb.AppendLine($"            #pragma fragment {fragName}");
            sb.AppendLine();
            sb.AppendLine($"            float {fragName}(v2f i) : SV_Target");
            sb.AppendLine("            {");
            sb.AppendLine("                _XNoiseSampleUV = i.uv;");
            sb.AppendLine($"                XNoiseBeginSample({projection}, i.uv);");
            sb.AppendLine($"                float3 coord = {coordExpr};");
            sb.AppendLine($"                return {rootFn}(coord);");
            sb.AppendLine("            }");
            sb.AppendLine("            ENDCG");
            sb.AppendLine("        }");
            sb.AppendLine();
        }

        #endregion

        #region Compile and publish

        private static XNoiseShaderGenerationResult Compile(GraphBase graph, Node output, string outputLabel, string shaderName)
        {
            var errors = new List<string>();
            var sanitized = SanitizeFileName(shaderName);
            var assetPath = $"{OutputFolder}/{sanitized}.shader";
            var fullName = ShaderNamePrefix + shaderName;

            if (shaderName.IndexOfAny(new[] { '"', '\r', '\n', '\\' }) >= 0)
                errors.Add($"{DescribeGraph(graph)}: the shader name '{shaderName}' contains quotes, backslashes or line breaks. Rename the graph.");
            if (errors.Count > 0 || !TryBuildSource(graph, output, outputLabel, shaderName, out var source, errors))
                return Failed(errors, assetPath, fullName);

            var fullPath = Path.GetFullPath(assetPath);
            bool hadPrior = File.Exists(fullPath);
            bool hadPriorMeta = File.Exists(fullPath + ".meta");
            byte[] priorBytes = hadPrior ? File.ReadAllBytes(fullPath) : null;
            string priorText = hadPrior ? File.ReadAllText(fullPath) : null;

            // Line endings are ignored: git (core.autocrlf) may check generated shaders out with CRLF.
            if (hadPrior && priorText.Replace("\r\n", "\n") == source)
            {
                return new XNoiseShaderGenerationResult
                {
                    Status = XNoiseShaderGenerationStatus.Unchanged,
                    AssetPath = assetPath,
                    ShaderName = fullName,
                    Shader = AssetDatabase.LoadAssetAtPath<Shader>(assetPath)
                };
            }

            EnsureOutputFolder();

            // 1. Compile the candidate under a staging path in the same folder (same include resolution).
            var stagingName = "XNoiseStaging_" + Guid.NewGuid().ToString("N");
            var stagingPath = $"{OutputFolder}/{stagingName}.shader";
            var stagingSource = source.Replace($"Shader \"{fullName}\"", $"Shader \"Hidden/{stagingName}\"");
            try
            {
                File.WriteAllText(Path.GetFullPath(stagingPath), stagingSource);
                AssetDatabase.ImportAsset(stagingPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                var staged = AssetDatabase.LoadAssetAtPath<Shader>(stagingPath);
                var compileErrors = CheckShader(staged, stagingPath);
                if (compileErrors.Count > 0)
                {
                    errors.Add($"{DescribeGraph(graph)}: the generated HLSL for {outputLabel} does not compile on {SystemInfo.graphicsDeviceType}; the destination shader was not modified.");
                    errors.AddRange(compileErrors);
                    return Failed(errors, assetPath, fullName);
                }
            }
            catch (Exception e)
            {
                errors.Add($"{DescribeGraph(graph)}: could not compile the candidate shader for {outputLabel} ({e.GetType().Name}: {e.Message}).");
                return Failed(errors, assetPath, fullName);
            }
            finally
            {
                if (AssetDatabase.LoadMainAssetAtPath(stagingPath) != null || File.Exists(Path.GetFullPath(stagingPath)))
                    AssetDatabase.DeleteAsset(stagingPath);
                if (File.Exists(Path.GetFullPath(stagingPath))) File.Delete(Path.GetFullPath(stagingPath));
                if (File.Exists(Path.GetFullPath(stagingPath + ".meta"))) File.Delete(Path.GetFullPath(stagingPath + ".meta"));
            }

            // 2. Publish in place so the asset keeps its GUID; roll back on failure.
            try
            {
                File.WriteAllText(fullPath, source);
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                var shader = AssetDatabase.LoadAssetAtPath<Shader>(assetPath);
                var publishErrors = CheckShader(shader, assetPath);
                if (publishErrors.Count > 0)
                    throw new InvalidOperationException(string.Join(" | ", publishErrors));

                return new XNoiseShaderGenerationResult
                {
                    Status = XNoiseShaderGenerationStatus.Written,
                    AssetPath = assetPath,
                    ShaderName = fullName,
                    Shader = shader
                };
            }
            catch (Exception e)
            {
                errors.Add($"{DescribeGraph(graph)}: writing or importing {assetPath} failed ({e.GetType().Name}: {e.Message}).");
                try
                {
                    if (hadPrior)
                    {
                        File.WriteAllBytes(fullPath, priorBytes);
                        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                        errors.Add($"The previous shader at {assetPath} was restored.");
                    }
                    else
                    {
                        if (!hadPriorMeta) AssetDatabase.DeleteAsset(assetPath);
                        if (File.Exists(fullPath)) File.Delete(fullPath);
                        if (!hadPriorMeta && File.Exists(fullPath + ".meta")) File.Delete(fullPath + ".meta");
                        errors.Add($"The partially written {assetPath} was removed.");
                    }
                }
                catch (Exception restoreError)
                {
                    errors.Add($"Restoring {assetPath} also failed ({restoreError.GetType().Name}: {restoreError.Message}); check the file manually.");
                }
                return Failed(errors, assetPath, fullName);
            }
        }

        // Compiles every pass for the active graphics backend and reports shader compiler errors.
        private static List<string> CheckShader(Shader shader, string assetPath)
        {
            var errors = new List<string>();
            if (shader == null)
            {
                errors.Add($"Unity did not import {assetPath} as a shader.");
                return errors;
            }

            var material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                for (int pass = 0; pass < material.passCount; pass++)
                    ShaderUtil.CompilePass(material, pass, true);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(material);
            }

            foreach (var message in ShaderUtil.GetShaderMessages(shader))
                if (message.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error)
                {
                    // First detail line names the pass/program; the rest is a list of platform defines.
                    var details = (message.messageDetails ?? string.Empty).Split('\n')[0].Trim();
                    errors.Add($"Shader compiler error ({message.platform}) line {message.line}: {message.message} {details}".TrimEnd());
                }

            if (errors.Count == 0 && ShaderUtil.ShaderHasError(shader))
                errors.Add($"Unity reports errors for {assetPath} (see the shader inspector).");
            if (errors.Count == 0 && !shader.isSupported)
                errors.Add($"{assetPath} is not supported on {SystemInfo.graphicsDeviceType}.");
            if (errors.Count == 0 && shader.passCount != 3)
                errors.Add($"{assetPath} has {shader.passCount} passes; expected PLANAR, SPHERICAL and CYLINDRICAL.");
            return errors;
        }

        private static void EnsureOutputFolder()
        {
            if (!AssetDatabase.IsValidFolder(OutputFolder))
                AssetDatabase.CreateFolder(Path.GetDirectoryName(OutputFolder).Replace('\\', '/'), Path.GetFileName(OutputFolder));
        }

        #endregion

        #region Helpers

        private static XNoiseShaderGenerationResult Failed(List<string> errors, string assetPath = null, string shaderName = null) =>
            new XNoiseShaderGenerationResult
            {
                Status = XNoiseShaderGenerationStatus.Failed,
                AssetPath = assetPath,
                ShaderName = shaderName,
                Shader = assetPath != null ? AssetDatabase.LoadAssetAtPath<Shader>(assetPath) : null,
                Diagnostics = errors.ToArray()
            };

        private static string SanitizeFileName(string name)
        {
            var sanitized = name.Replace(" ", "_");
            foreach (var c in Path.GetInvalidFileNameChars())
                sanitized = sanitized.Replace(c, '_');
            return sanitized;
        }

        private static string DescribeGraph(GraphBase graph)
        {
            if (graph == null) return "graph <null>";
            var path = AssetDatabase.GetAssetPath(graph);
            return string.IsNullOrEmpty(path) ? $"graph '{graph.name}'" : $"graph '{graph.name}' ({path})";
        }

        private static string DescribeNode(Node node) =>
            node == null ? "<missing node>" : $"'{node.name}' ({node.GetType().Name})";

        #endregion
    }
}
