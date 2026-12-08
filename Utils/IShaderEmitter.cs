using System.Collections.Generic;
using System.Linq;
using CustomGraph;
using XNode;

namespace XNoise
{
    /// <summary>
    /// Stores one HLSL uniform that a node needs in the generated shader.
    /// Name is the HLSL identifier (with leading underscore, e.g. "_Freq1").
    /// Default is the value from the blackboard's originalStorage, used for the Properties block.
    /// </summary>
    public readonly struct ShaderUniform
    {
        public readonly string Name;
        public readonly float Default;
        public ShaderUniform(string name, float defaultValue) { Name = name; Default = defaultValue; }

        public static string NameFor(BlackBoardVariable variable)
        {
            var storage = ((GraphBase)variable.graph).originalStorage;
            var name = storage.GetName(variable.guid);
            if (!string.IsNullOrEmpty(name) && storage.GetAllNames().Count(other => other == name) == 1)
                return "_" + name;

            return "_XNoiseVariable_" + variable.guid.Replace("-", "_");
        }
    }

    /// <summary>
    /// Stores one sampler2D uniform that a node needs in the generated shader.
    /// Name is the HLSL identifier (e.g. "_CurveMap_xn_3"). Default is "black".
    /// </summary>
    public readonly struct ShaderTextureUniform
    {
        public readonly string Name;
        public ShaderTextureUniform(string name) { Name = name; }
    }

    /// <summary>
    /// Implemented by XNode nodes that can participate in single-pass shader compilation.
    /// All emitted functions take float3 coord — coordinate mapping happens once in the frag.
    /// </summary>
    public interface IShaderEmitter
    {
        /// <summary>
        /// Emits a complete HLSL function: float funcName(float3 coord) { ... }
        /// childNames maps each input XNode.Node child to its assigned function name.
        /// </summary>
        string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames);

        /// <summary>
        /// Uniform variables this node contributes (blackboard-connected parameters).
        /// The generator deduplicates across all nodes.
        /// </summary>
        IEnumerable<ShaderUniform> Uniforms { get; }

        /// <summary>
        /// Filenames within Assets/XNoise/Shaders/CGINCs/ needed by this node.
        /// </summary>
        IEnumerable<string> RequiredIncludes { get; }
    }

    /// <summary>
    /// Implemented by nodes that require sampler2D uniforms (Curve, Terrace).
    /// Kept separate from IShaderEmitter so existing nodes need no changes.
    /// </summary>
    public interface IShaderTextureEmitter
    {
        /// <summary>
        /// Returns the sampler2D uniforms this node needs, keyed by funcName for uniqueness.
        /// </summary>
        IEnumerable<ShaderTextureUniform> GetTextureUniforms(string funcName);
    }
}
