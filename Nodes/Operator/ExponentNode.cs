using System;
using System.Collections.Generic;
using System.Globalization;
using CustomGraph;
using LibNoise;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Modifier/Exponent")]
    [NodeTint(XNoiseNodeColors.Modifier)]
    public class ExponentNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase Input;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double exponent;

        public override object Run()
        {
            var exp = new ExponentModifier(GetInputValue<ModuleBase>("Input", this.Input));
            exp.Value = GetInputValue<double>("exponent", this.exponent);
            return exp;
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
$@"float {funcName}(float3 coord)
{{
    return pow({ChildFn("Input", childNames)}, {Param("exponent", exponent)});
}}";
        }

        public IEnumerable<ShaderUniform> Uniforms
        {
            get
            {
                var port = GetInputPort("exponent");
                if (port != null && port.IsConnected && port.Connection.node is BlackBoardVariable bb)
                {
                    var raw = ((GraphBase)graph).originalStorage.GetFromGUID(bb.guid);
                    float def = raw != null ? Convert.ToSingle(raw) : 0f;
                    yield return new ShaderUniform($"_{bb.variableName}", def);
                }
            }
        }

        public IEnumerable<string> RequiredIncludes => new string[0];

        private string Param(string portName, double backingValue)
        {
            var port = GetInputPort(portName);
            if (port != null && port.IsConnected && port.Connection.node is BlackBoardVariable bb)
                return $"_{bb.variableName}";
            return backingValue.ToString("F6", CultureInfo.InvariantCulture);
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
