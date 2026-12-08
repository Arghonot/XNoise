using System;
using System.Collections.Generic;
using CustomGraph;
using LibNoise;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Transformer/Turbulence")]
    [NodeTint(XNoiseNodeColors.Transformer)]
    public class TurbulenceNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.InheritedAny)]
        public ModuleBase Input;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double Power;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public int Seed;

        public override object Run()
        {
            return new TurbulenceTransformer(GetInputValue<double>("Power", this.Power), GetInputValue<ModuleBase>("Input", this.Input), GetInputValue<int>("Seed", this.Seed));
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
$@"float {funcName}(float3 coord)
{{
    float3 previous = _XNoiseDisplacement;
    _XNoiseDisplacement = XNoiseTurbulenceDisplacement({Param("Power", Power)}, {Param("Seed", (double)Seed)});
    float value = {ChildFn("Input", childNames, "XNoiseSamplePoint(_XNoiseOrigin)")};
    _XNoiseDisplacement = previous;
    return value;
}}";
        }

        public IEnumerable<ShaderUniform> Uniforms
        {
            get
            {
                foreach (var portName in new[] { "Power", "Seed" })
                {
                    var port = GetInputPort(portName);
                    if (port != null && port.IsConnected && port.Connection.node is BlackBoardVariable bb)
                    {
                        var raw = ((GraphBase)graph).originalStorage.GetFromGUID(bb.guid);
                        float def = raw != null ? Convert.ToSingle(raw) : 0f;
                        yield return new ShaderUniform(ShaderUniform.NameFor(bb), def);
                    }
                }
            }
        }

        public IEnumerable<string> RequiredIncludes => new[]
        {
            "noiseSimplex.cginc",
            "LibnoiseUtils.cginc",
            "Perlin.cginc",
            "Turbulence.cginc"
        };

        private string Param(string portName, double backingValue)
        {
            var port = GetInputPort(portName);
            if (port != null && port.IsConnected && port.Connection.node is BlackBoardVariable bb)
                return ShaderUniform.NameFor(bb);
            return ShaderLiteral.Float(backingValue);
        }

        private string ChildFn(string portName, IReadOnlyDictionary<Node, string> childNames, string coordVar = "coord")
        {
            var port = GetInputPort(portName);
            if (port != null && port.IsConnected && childNames.TryGetValue(port.Connection.node, out var fn))
                return $"{fn}({coordVar})";
            return "0.0";
        }
    }
}
