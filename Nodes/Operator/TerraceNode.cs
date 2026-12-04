using System.Collections.Generic;
using System.Linq;
using LibNoise;
using XNode;

namespace XNoise
{
    [CreateNodeMenu("NoiseGraph/Modifier/Terrace")]
    [NodeTint(XNoiseNodeColors.Modifier)]
    public class TerraceNode : XNoiseNode, IShaderEmitter, IShaderTextureEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase InputModule;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict, true)]
        public double[] controlPoints;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public bool inverted;

        public override object Run()
        {
            if (controlPoints.Length == 0)
                return GetInputValue<ModuleBase>("InputModule", this.InputModule);

            TerraceModifier terrace = new TerraceModifier(inverted, GetInputValue<ModuleBase>("InputModule", this.InputModule));
            for (int i = 0; i < controlPoints.Length; i++)
                terrace.Add(GetInputValue(i));
            return terrace;
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
$@"float {funcName}(float3 coord)
{{
    return ApplyTerrace({ChildFn("InputModule", childNames)}, _{funcName}_TerraceMap);
}}";
        }

        public IEnumerable<ShaderUniform> Uniforms => Enumerable.Empty<ShaderUniform>();
        public IEnumerable<string> RequiredIncludes => new[] { "Terrace.cginc" };

        public IEnumerable<ShaderTextureUniform> GetTextureUniforms(string funcName)
        {
            yield return new ShaderTextureUniform($"_{funcName}_TerraceMap");
        }

        private double GetInputValue(int index)
        {
            if (!GetPort("controlPoints " + index.ToString()).IsConnected)
                return controlPoints[index];
            return GetPort("controlPoints " + index.ToString()).GetInputValue<double>();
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
