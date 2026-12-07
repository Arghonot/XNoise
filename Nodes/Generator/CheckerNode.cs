using System.Collections.Generic;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Generator/Checker")]
    [NodeTint(XNoiseNodeColors.Generator)]
    public class CheckerNode : XNoiseNode, IShaderEmitter
    {
        public override object Run()
        {
            return new CheckerGenerator();
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
            $@"float {funcName}(float3 coord)
            {{
                return GetChecker(coord * 2.0);
            }}";
        }

        public IEnumerable<ShaderUniform> Uniforms
        {
            get { yield break; }
        }

        public IEnumerable<string> RequiredIncludes => new[] { "Checker.cginc" };
    }
}
