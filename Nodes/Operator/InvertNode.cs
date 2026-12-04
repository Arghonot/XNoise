using System.Collections.Generic;
using System.Linq;
using LibNoise;
using LibNoise.Operator;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Modifier/Invert")]
    [NodeTint(XNoiseNodeColors.Modifier)]
    public class InvertNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase Input;

        public override object Run()
        {
            return new InvertModifier(GetInputValue<ModuleBase>("Input", this.Input));
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
$@"float {funcName}(float3 coord)
{{
    return 1.0 - {ChildFn("Input", childNames)};
}}";
        }

        public IEnumerable<ShaderUniform> Uniforms => Enumerable.Empty<ShaderUniform>();
        public IEnumerable<string> RequiredIncludes => Enumerable.Empty<string>();

        private string ChildFn(string portName, IReadOnlyDictionary<Node, string> childNames, string coordVar = "coord")
        {
            var port = GetInputPort(portName);
            if (port != null && port.IsConnected && childNames.TryGetValue(port.Connection.node, out var fn))
                return $"{fn}({coordVar})";
            return "0.0";
        }
    }
}
