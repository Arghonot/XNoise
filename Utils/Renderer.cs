using LibNoise;
using System.Diagnostics;
using UnityEngine;
using Xnoise;

namespace XNoise
{
    public class Renderer
    {
        public enum RenderMode
        {
            CPU = 0,
            GPU = 1
        }
        public enum RenderMethod
        {
            HeightMap = 0,
            NormalMap = 1
        }
        public enum ProjectionMode
        {
            Planar = 0,
            Spherical = 1,
            Cylindrical = 2
        }

        [HideInInspector] public static int index = 0;
        // TODO move to a nested class for better clarity
        string DataPath = "/";
        [HideInInspector] public string PictureName = "Test";

        [HideInInspector] public int width = 512;
        [HideInInspector] public int Height = 0;
        [HideInInspector] public RenderTexture rtex = null;
        [HideInInspector] public Texture2D tex = null;
        [HideInInspector] public Gradient grad = new Gradient();

        [HideInInspector] public RenderMode renderMode;
        [HideInInspector] public RenderMethod renderMethod;
        [HideInInspector] public ProjectionMode projectionMode;

        [HideInInspector] public long RenderTime;

        public float intensity = 10f;

        [HideInInspector] public INoiseStrategy input;


        private NoiseExecutor _noise;

        public Renderer() { }

        public void Render(Shader overrideShader = null)
        {
            Stopwatch watch = new Stopwatch();
            watch.Start();

            if (overrideShader != null && renderMode == RenderMode.GPU)
            {
                _noise = null;
                RenderWithEmittedShader(overrideShader);
                if (renderMethod == RenderMethod.NormalMap) RenderNormalMapFromRtex();
            }
            else
            {
                CreateAppropriateNoiseExecutor();
                RenderHeightMap();
                if (renderMethod == RenderMethod.NormalMap) RenderNormalMap();
                if (renderMode == RenderMode.GPU) rtex = ((GPUSurfaceNoiseExecutor)_noise).renderTexture;
            }

            watch.Stop();
            RenderTime = watch.ElapsedMilliseconds;
        }

        private void RenderWithEmittedShader(Shader shader)
        {
            int h = Height == 0 ? width / 2 : Height;
            var mat = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            int passIndex = (int)projectionMode; // PLANAR=0, SPHERICAL=1, CYLINDRICAL=2

            // Same coordinate uniforms (origin, rotation, scale, turbulence map) as the per-node GPU path.
            var datas = new GPURenderingDatas(new Vector2(width, h), (ProjectionType)projectionMode, RenderingAreaData.standardCartesian);
            GPUSurfaceNoiseExecutor.ApplyCoordinateUniforms(mat, datas);

            rtex?.Release();
            rtex = new RenderTexture(width, h, 0, RenderTextureFormat.RFloat);
            Graphics.Blit(Texture2D.blackTexture, rtex, mat, passIndex);
            Object.DestroyImmediate(mat);
            datas.displacementMap?.Release();
        }

        private void RenderNormalMapFromRtex()
        {
            var mat = XNoiseShaderCache.GetMaterial(XNoiseShaderPaths.ToNormalMap);
            mat.SetTexture("_HeightMap", rtex);
            mat.SetFloat("_Intensity", intensity);
            mat.SetVector("_TexelSize", new Vector4(rtex.width, rtex.height, 0, 0));
            var preview = RenderTexture.GetTemporary(rtex.width, rtex.height, 0, RenderTextureFormat.ARGB32);
            var prevActive = RenderTexture.active;
            RenderTexture.active = preview;
            Graphics.Blit(rtex, preview, mat);
            tex = new Texture2D(rtex.width, rtex.height);
            tex.ReadPixels(new Rect(0, 0, rtex.width, rtex.height), 0, 0);
            tex.Apply();
            RenderTexture.active = prevActive;
            RenderTexture.ReleaseTemporary(preview);
        }

        private void CreateAppropriateNoiseExecutor()
        {
            if (renderMode == RenderMode.CPU) _noise = new CPUNoiseExecutor(width, Height == 0 ? width / 2 : Height, input);
            else if (renderMode == RenderMode.GPU) _noise = new GPUSurfaceNoiseExecutor(width, Height == 0 ? width / 2 : Height, input);
        }

        public void RenderHeightMap()
        {
            if (projectionMode == ProjectionMode.Planar)
            {
                _noise.GeneratePlanar(NoiseExecutor.Left, NoiseExecutor.Right, NoiseExecutor.Top, NoiseExecutor.Bottom);
            }
            else if (projectionMode == ProjectionMode.Spherical)
            {
                _noise.GenerateSpherical(NoiseExecutor.South, NoiseExecutor.North, NoiseExecutor.West, NoiseExecutor.East);
            }
            else if (projectionMode == ProjectionMode.Cylindrical)
            {
                _noise.GenerateCylindrical(NoiseExecutor.AngleMin, NoiseExecutor.AngleMax, NoiseExecutor.Top, NoiseExecutor.Bottom);
            }
        }

        public void RenderNormalMap()
        {
            tex = _noise.GetNormalMap(intensity);
        }

        public Texture2D GetNormalMap(float intensity) => _noise.GetNormalMap(intensity);

        public void StoreFinalizedTexture()
        {
            if (_noise == null)
            {
                if (rtex == null) return;
                var prevActive = RenderTexture.active;
                RenderTexture.active = rtex;
                tex = new Texture2D(rtex.width, rtex.height);
                tex.ReadPixels(new Rect(0, 0, rtex.width, rtex.height), 0, 0);
                tex.Apply();
                RenderTexture.active = prevActive;
                return;
            }
            tex = _noise.GetFinalizedTexture(GradientPresets.Grayscale);
            tex.Apply();
        }

        public void StoreRenderedTexture()
        {
            tex = _noise.GetTexture();
            tex.Apply();
        }

        public void Save(string savePictureName = "")
        {
            if (tex == null) return;
            ImageFileHelpers.SaveToPng(tex, DataPath, savePictureName == "" ? PictureName : savePictureName);
        }

        public void Save(Texture2D texture, string savePictureName = "")
        {
            if (tex == null) return;
            ImageFileHelpers.SaveToPng(texture, DataPath, savePictureName == "" ? PictureName : savePictureName);
        }
    }
}