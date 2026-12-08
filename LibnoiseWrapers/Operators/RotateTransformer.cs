using UnityEngine;
using LibNoise;

namespace XNoise
{
    public class RotateTransformer : LibNoise.Operator.Rotate, INoiseStrategy
    {
        private readonly float _gpuZDegrees;

        public RotateTransformer(double x, double y, double z, ModuleBase input) : base(x, y, z, input)
        {
            _gpuZDegrees = (float)z;
        }
        public double GetValueCPU(double x, double y, double z) => GetValue(x, y, z);

        public RenderTexture GetValueGPU(GPURenderingDatas datas)
        {
            Vector3 tmpRotation = datas.rotation;

            datas.rotation = new Vector3(datas.rotation.x + (float)X, datas.rotation.y + (float)Y, datas.rotation.z + _gpuZDegrees);
            var input = ((INoiseStrategy)Modules[0]).GetValueGPU(datas);
            datas.rotation = tmpRotation;

            return input;
        }
    }
}
