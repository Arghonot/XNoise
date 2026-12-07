using System;
using System.Collections.Generic;
using CustomGraph;
using LibNoise;
using LibNoise.Operator;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Modifier/ScaleBias")]
    [NodeTint(XNoiseNodeColors.Modifier)]
    public class ScaleBiasNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase Input;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double Bias;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double Scale;

        public override object Run()
        {
            ScaleBias bias = new ScaleBiasModifier(GetInputValue<ModuleBase>("Input", this.Input));
            bias.Scale = GetInputValue<double>("Scale", this.Scale);
            bias.Bias = GetInputValue<double>("Bias", this.Bias);
            return bias;
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
$@"float {funcName}(float3 coord)
{{
    precise float value = {ChildFn("Input", childNames)} * {Param("Scale", Scale)} + {Param("Bias", Bias)};
    return value;
}}";
        }

        public IEnumerable<ShaderUniform> Uniforms
        {
            get
            {
                foreach (var portName in new[] { "Scale", "Bias" })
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

        public IEnumerable<string> RequiredIncludes => new string[0];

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
