using System.Collections.Generic;
using System.Linq;
using LibNoise;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Selector/Blend")]
    [NodeTint(XNoiseNodeColors.Selector)]
    public class BlendNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase SourceA;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase SourceB;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase Controller;

        public override object Run()
        {
            return new BlendSelector(
                GetInputValue<ModuleBase>("SourceA", this.SourceA),
                GetInputValue<ModuleBase>("SourceB", this.SourceB),
                GetInputValue<ModuleBase>("Controller", this.Controller));
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
$@"float {funcName}(float3 coord)
{{
    return lerp({ChildFn("SourceA", childNames)}, {ChildFn("SourceB", childNames)}, {ChildFn("Controller", childNames)});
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
