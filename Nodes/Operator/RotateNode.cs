using System;
using System.Collections.Generic;
using CustomGraph;
using LibNoise;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Transformer/Rotate")]
    [NodeTint(XNoiseNodeColors.Transformer)]
    public class RotateNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase Input;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double XDegrees;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double YDegrees;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double ZDegrees;

        public override object Run()
        {
            return new RotateTransformer(GetInputValue<double>("XDegrees", this.XDegrees),
                GetInputValue<double>("YDegrees", this.YDegrees),
                GetInputValue<double>("ZDegrees", this.ZDegrees),
                GetInputValue<ModuleBase>("Input", this.Input));
        }

        // Matches the legacy per-node GPU path (RotateTransformer.GetValueGPU), which adds the angles
        // to the rendering rotation applied by ApplyTransformOperations (see Rotate.cginc).
        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
$@"float {funcName}(float3 coord)
{{
    float4 previous = _XNoiseSampleEuler;
    float3 rcoord = XNoiseRotateSample(coord, float3({Param("XDegrees", XDegrees)}, {Param("YDegrees", YDegrees)}, {Param("ZDegrees", ZDegrees)}));
    float value = {ChildFn("Input", childNames, "rcoord")};
    _XNoiseSampleEuler = previous;
    return value;
}}";
        }

        public IEnumerable<ShaderUniform> Uniforms
        {
            get
            {
                foreach (var portName in new[] { "XDegrees", "YDegrees", "ZDegrees" })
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

        public IEnumerable<string> RequiredIncludes => new[] { "Rotate.cginc" };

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
