using System.Collections.Generic;
using System.Linq;
using LibNoise;
using UnityEngine;
using XNode;

namespace XNoise
{
    [System.Serializable]
    [CreateNodeMenu("NoiseGraph/Modifier/Curve")]
    [NodeTint(XNoiseNodeColors.Modifier)]
    public class CurveNode : XNoiseNode, IShaderEmitter, IShaderTextureEmitter
    {
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public ModuleBase Input;
        [Input(ShowBackingValue.Always, ConnectionType.Override, TypeConstraint.Strict)]
        public AnimationCurve InputCurve;

        protected override void Init()
        {
            base.Init();
            InputCurve = CurveModifier.CreateLinearCurve();
        }

        public override object Run()
        {
            return new CurveModifier(GetInputValue<ModuleBase>("Input", this.Input), GetInputValue<AnimationCurve>("InputCurve", this.InputCurve));
        }

        public string EmitFunction(string funcName, IReadOnlyDictionary<Node, string> childNames)
        {
            return
$@"float {funcName}(float3 coord)
{{
    return ApplyCurve({ChildFn("Input", childNames)}, _{funcName}_CurveMap);
}}";
        }

        public IEnumerable<ShaderUniform> Uniforms => Enumerable.Empty<ShaderUniform>();
        public IEnumerable<string> RequiredIncludes => new[] { "Curve.cginc" };

        public IEnumerable<ShaderTextureUniform> GetTextureUniforms(string funcName)
        {
            yield return new ShaderTextureUniform($"_{funcName}_CurveMap");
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
