using System;
using System.Collections.Generic;
using CustomGraph;
using LibNoise.Generator;
using UnityEngine;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Generator/Cylinders")]
    [NodeTint(XNoiseNodeColors.Generator)]
    public class CylindersNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double frequency;

        public override object Run()
        {
            if (Application.isEditor && !Application.isPlaying)
                return new CylindersGenerator(this.frequency);
            return new CylindersGenerator(GetInputValue<double>("frequency", this.frequency));
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
            $@"float {funcName}(float3 coord)
            {{
                if (_XNoiseProjection == 1 && length(coord) <= 2.0)
                    coord += float3(10.0, 0.0, 0.0);
                return GetCylinders(coord, {Param("frequency", frequency)});
            }}";
        }

        public IEnumerable<ShaderUniform> Uniforms
        {
            get
            {
                var port = GetInputPort("frequency");
                if (port != null && port.IsConnected && port.Connection.node is BlackBoardVariable bb)
                {
                    var raw = ((GraphBase)graph).originalStorage.GetFromGUID(bb.guid);
                    float def = raw != null ? Convert.ToSingle(raw) : 0f;
                    yield return new ShaderUniform(ShaderUniform.NameFor(bb), def);
                }
            }
        }

        public IEnumerable<string> RequiredIncludes => new[] { "LibnoiseUtils.cginc", "Cylinders.cginc" };

        private string Param(string portName, double backingValue)
        {
            var port = GetInputPort(portName);
            if (port != null && port.IsConnected && port.Connection.node is BlackBoardVariable bb)
                return ShaderUniform.NameFor(bb);
            return ShaderLiteral.Float(backingValue);
        }
    }
}
