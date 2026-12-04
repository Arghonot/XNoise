using System.Collections.Generic;
using System.Linq;
using LibNoise;
using LibNoise.Operator;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Modifier/Abs")]
    [NodeTint(XNoiseNodeColors.Modifier)]
    public class AbsNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Never, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase Controller;

        public override object Run()
        {
            return new AbsModifier(GetInputValue<ModuleBase>("Controller", this.Controller));
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
$@"float {funcName}(float3 coord)
{{
    return abs({ChildFn("Controller", childNames)});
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
