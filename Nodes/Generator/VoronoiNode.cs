using System;
using System.Collections.Generic;
using System.Globalization;
using CustomGraph;
using LibNoise.Generator;
using UnityEngine;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Generator/Voronoi")]
    [NodeTint(XNoiseNodeColors.Generator)]
    public class VoronoiNode : XNoiseNode, IShaderEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double frequency;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public double displacement;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public int Seed;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public bool distance;

        public override object Run()
        {
            return new VoronoiGenerator(
                GetInputValue<double>("frequency", this.frequency),
                GetInputValue<double>("displacement", this.displacement),
                GetInputValue<int>("Seed", this.Seed),
                GetInputValue<bool>("distance", this.distance));
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            string distanceLiteral = distance ? "1.000000" : "0.000000";
            return
            $@"float {funcName}(float3 coord)
            {{
                return Normalize(VoronoiGetValue(coord, {Param("Seed", (double)Seed)}, {Param("frequency", frequency)}, {distanceLiteral}, {Param("displacement", displacement)}));
            }}";
        }

        public IEnumerable<ShaderUniform> Uniforms
        {
            get
            {
                foreach (var portName in new[] { "Seed", "frequency", "displacement" })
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

        public IEnumerable<string> RequiredIncludes => new[]
        {
            "noiseSimplex.cginc",
            "LibnoiseUtils.cginc",
            "Voronoi.cginc"
        };

        private string Param(string portName, double backingValue)
        {
            var port = GetInputPort(portName);
            if (port != null && port.IsConnected && port.Connection.node is BlackBoardVariable bb)
                return $"_{bb.variableName}";
            return backingValue.ToString("F6", CultureInfo.InvariantCulture);
        }
    }
}
