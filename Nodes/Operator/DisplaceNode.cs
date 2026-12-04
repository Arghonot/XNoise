using System;
using System.Collections.Generic;
using System.Globalization;
using CustomGraph;
using LibNoise;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Transformer/Displace")]
    [NodeTint(XNoiseNodeColors.Transformer)]
    public class DisplaceNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase Source;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase ControllerA;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase ControllerB;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase ControllerC;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double Influence = 1;

        public override object Run()
        {
            return new DisplaceTransformer(
                GetInputValue<ModuleBase>("Source", this.Source),
                GetInputValue<ModuleBase>("ControllerA", this.ControllerA),
                GetInputValue<ModuleBase>("ControllerB", this.ControllerB),
                GetInputValue<ModuleBase>("ControllerC", this.ControllerC),
                GetInputValue<double>("Influence", this.Influence));
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
$@"float {funcName}(float3 coord)
{{
    float3 displaced = DisplaceCoord(coord, {ChildFn("ControllerA", childNames)}, {ChildFn("ControllerB", childNames)}, {ChildFn("ControllerC", childNames)}, {Param("Influence", Influence)});
    return {ChildFn("Source", childNames, "displaced")};
}}";
        }

        public IEnumerable<ShaderUniform> Uniforms
        {
            get
            {
                var port = GetInputPort("Influence");
                if (port != null && port.IsConnected && port.Connection.node is BlackBoardVariable bb)
                {
                    var raw = ((GraphBase)graph).originalStorage.GetFromGUID(bb.guid);
                    float def = raw != null ? Convert.ToSingle(raw) : 0f;
                    yield return new ShaderUniform($"_{bb.variableName}", def);
                }
            }
        }

        public IEnumerable<string> RequiredIncludes => new[] { "Displace.cginc" };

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