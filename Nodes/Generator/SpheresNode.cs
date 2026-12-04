using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Generator/Spheres")]
    [NodeTint(XNoiseNodeColors.Generator)]
    public class SpheresNode : XNoiseNode, IShaderEmitter
    {
        [Output(ShowBackingValue.Always, ConnectionType.Multiple, TypeConstraint.Strict)]
        public double frequency;

        public override object Run()
        {
            if (Application.isEditor && !Application.isPlaying)
                return new SpheresGenerator(this.frequency);
            return new SpheresGenerator(GetInputValue<double>("frequency", this.frequency));
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            string freq = frequency.ToString("F6", CultureInfo.InvariantCulture);
            return
            $@"float {funcName}(float3 coord)
            {{
                return GetSpheres(coord, {freq});
            }}";
        }

        public IEnumerable<ShaderUniform> Uniforms
        {
            get { yield break; }
        }

        public IEnumerable<string> RequiredIncludes => new[] { "LibnoiseUtils.cginc", "Spheres.cginc" };
    }
}
