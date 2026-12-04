using System;
using System.Collections.Generic;
using System.Globalization;
using CustomGraph;
using LibNoise;
using LibNoise.Operator;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Selector/Select")]
    [NodeTint(XNoiseNodeColors.Selector)]
    public class SelectNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase SourceA;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase SourceB;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase Controller;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public float Falloff;

        public override object Run()
        {
            Select select = new SelectSelector(
                GetInputValue<ModuleBase>("SourceA", this.SourceA),
                GetInputValue<ModuleBase>("SourceB", this.SourceB),
                GetInputValue<ModuleBase>("Controller", this.Controller));
            select.FallOff = GetInputValue<float>("Falloff", this.Falloff);
            return select;
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            // Threshold at 0.5 in [0,1] space; Falloff controls the smooth blend width.
            return
$@"float {funcName}(float3 coord)
{{
    float ctrl = {ChildFn("Controller", childNames)};
    float half_falloff = {Param("Falloff", Falloff)} * 0.5;
    float alpha = smoothstep(0.5 - half_falloff, 0.5 + half_falloff, ctrl);
    return lerp({ChildFn("SourceA", childNames)}, {ChildFn("SourceB", childNames)}, alpha);
}}";
        }

        public IEnumerable<ShaderUniform> Uniforms
        {
            get
            {
                var port = GetInputPort("Falloff");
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
