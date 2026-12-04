using System;
using System.Collections.Generic;
using System.Globalization;
using CustomGraph;
using LibNoise.Generator;
using UnityEngine;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Generator/Const")]
    [NodeTint(ColorProfile.Input)]
    public class ConstNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double value;

        public override object Run()
        {
            return new ConstGenerator(GetInputValue<double>("value", this.value));
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
            $@"float {funcName}(float3 coord)
            {{
                return Normalize({Param("value", value)});
            }}";
        }

        public IEnumerable<ShaderUniform> Uniforms
        {
            get
            {
                var port = GetInputPort("value");
                if (port != null && port.IsConnected && port.Connection.node is BlackBoardVariable bb)
                {
                    var raw = ((GraphBase)graph).originalStorage.GetFromGUID(bb.guid);
                    float def = raw != null ? Convert.ToSingle(raw) : 0f;
                    yield return new ShaderUniform($"_{bb.variableName}", def);
                }
            }
        }

        public IEnumerable<string> RequiredIncludes => new[] { "LibnoiseUtils.cginc" };

        private string Param(string portName, double backingValue)
        {
            var port = GetInputPort(portName);
            if (port != null && port.IsConnected && port.Connection.node is BlackBoardVariable bb)
                return $"_{bb.variableName}";
            return backingValue.ToString("F6", CultureInfo.InvariantCulture);
        }
    }
}
