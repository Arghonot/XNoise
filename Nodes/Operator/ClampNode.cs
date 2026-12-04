using System;
using System.Collections.Generic;
using System.Globalization;
using CustomGraph;
using LibNoise;
using LibNoise.Operator;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Modifier/Clamp")]
    [NodeTint(XNoiseNodeColors.Modifier)]
    public class ClampNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase Input;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double Minimum;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double Maximum;

        public override object Run()
        {
            Clamp clamp = new ClampModifier(GetInputValue<ModuleBase>("Input", this.Input));
            clamp.Minimum = GetInputValue<double>("Minimum", this.Minimum);
            clamp.Maximum = GetInputValue<double>("Maximum", this.Maximum);
            return clamp;
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
$@"float {funcName}(float3 coord)
{{
    return clamp({ChildFn("Input", childNames)}, {Param("Minimum", Minimum)}, {Param("Maximum", Maximum)});
}}";
        }

        public IEnumerable<ShaderUniform> Uniforms
        {
            get
            {
                foreach (var portName in new[] { "Minimum", "Maximum" })
                {
                    var port = GetInputPort(portName);
                    if (port != null && port.IsConnected && port.Connection.node is BlackBoardVariable bb)
                    {
                        var raw = ((GraphBase)graph).originalStorage.GetFromGUID(bb.guid);
                        float def = raw != null ? Convert.ToSingle(raw) : 0f;
                        yield return new ShaderUniform($"_{bb.variableName}", def);
                    }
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
