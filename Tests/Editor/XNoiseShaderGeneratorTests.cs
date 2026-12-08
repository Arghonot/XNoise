using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CustomGraph;
using NUnit.Framework;
using UnityEngine;
using XNode;

namespace XNoise.Tests
{
    public class XNoiseShaderGeneratorTests
    {
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _created)
                if (o != null) Object.DestroyImmediate(o);
            _created.Clear();
        }

        private XnoiseGraph NewGraph(string name)
        {
            var graph = ScriptableObject.CreateInstance<XnoiseGraph>();
            graph.name = name;
            graph.Initialize();
            _created.Add(graph);
            _created.AddRange(graph.nodes);
            return graph;
        }

        private T AddNode<T>(XnoiseGraph graph, string name) where T : Node
        {
            var node = graph.AddNode<T>();
            node.name = name;
            _created.Add(node);
            return node;
        }

        private static void Connect(Node from, Node to, string inputPort) =>
            from.GetOutputPort("Output").Connect(to.GetInputPort(inputPort));

        private XnoiseGraph PerlinGraph(string name = "UnitPerlin")
        {
            var graph = NewGraph(name);
            var perlin = AddNode<PerlinNode>(graph, "Perlin");
            perlin.frequency = 1.7; perlin.lacunarity = 2.1; perlin.persistence = 0.45; perlin.Octaves = 5; perlin.Seed = 7;
            Connect(perlin, graph.rootNode, "Input");
            return graph;
        }

        private static void AssertSingleDiagnostic(IReadOnlyList<string> diagnostics, params string[] fragments)
        {
            Assert.That(diagnostics, Is.Not.Empty, "expected a diagnostic");
            var joined = string.Join("\n", diagnostics);
            foreach (var fragment in fragments)
                StringAssert.Contains(fragment, joined);
        }

        // ---------- ShaderLiteral ----------

        [TestCase(0.005f, "0.005")]
        [TestCase(3f, "3.0")]
        [TestCase(1.7f, "1.7")]
        [TestCase(-2f, "-2.0")]
        [TestCase(0f, "0.0")]
        public void ShaderLiteral_FormatsInvariantRoundTrip(float value, string expected)
        {
            Assert.AreEqual(expected, ShaderLiteral.Float(value));
        }

        [TestCase(1e-7f)]
        [TestCase(123456.789f)]
        [TestCase(0.1f)]
        [TestCase(3.4e10f)]
        public void ShaderLiteral_ParsesBackToSameFloatWithoutExponent(float value)
        {
            var text = ShaderLiteral.Float(value);
            StringAssert.DoesNotContain("E", text);
            Assert.AreEqual(value, float.Parse(text, CultureInfo.InvariantCulture));
        }

        [Test]
        public void ShaderLiteral_IgnoresCurrentCulture()
        {
            var previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("fr-FR");
                Assert.AreEqual("0.005", ShaderLiteral.Float(0.005));
            }
            finally { CultureInfo.CurrentCulture = previous; }
        }

        [Test]
        public void ShaderLiteral_RejectsNonFinite()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => ShaderLiteral.Float(float.NaN));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => ShaderLiteral.Float(float.PositiveInfinity));
        }

        // ---------- validation ----------

        [Test]
        public void Validate_NullGraph_IsRejected()
        {
            AssertSingleDiagnostic(XNoiseShaderGenerator.Validate(null), "null");
            Assert.IsFalse(XNoiseShaderGenerator.GenerateShaderAsset((XnoiseGraph)null).Succeeded);
        }

        [Test]
        public void Validate_BlackboardAndRootOnly_IsRejected()
        {
            var graph = NewGraph("UnitEmpty");
            AssertSingleDiagnostic(XNoiseShaderGenerator.Validate(graph), "UnitEmpty", "only its blackboard and root");
        }

        [Test]
        public void Validate_DisconnectedRoot_IsRejected()
        {
            var graph = NewGraph("UnitDisconnected");
            AddNode<PerlinNode>(graph, "Perlin");
            AssertSingleDiagnostic(XNoiseShaderGenerator.Validate(graph), "UnitDisconnected", "has no connected Input");
        }

        [Test]
        public void Validate_UnsupportedNode_NamesGraphNodeTypeAndConnection()
        {
            var graph = NewGraph("UnitUnsupported");
            var rotate = AddNode<RotateNode>(graph, "Rotate");
            var image = AddNode<ImageReaderNode>(graph, "Image Reader");
            Connect(image, rotate, "Input");
            Connect(rotate, graph.rootNode, "Input");
            AssertSingleDiagnostic(XNoiseShaderGenerator.Validate(graph),
                "UnitUnsupported", "'Image Reader' (ImageReaderNode)", "'Rotate' (RotateNode).Input", "not supported");
        }

        [Test]
        public void Validate_Cycle_IsRejected()
        {
            var graph = NewGraph("UnitCycle");
            var perlin = AddNode<PerlinNode>(graph, "Perlin");
            var rotate = AddNode<RotateNode>(graph, "Rotate");
            var add = AddNode<AddNode>(graph, "Add");
            Connect(add, rotate, "Input");
            Connect(rotate, add, "SourceA");
            Connect(perlin, add, "SourceB");
            Connect(rotate, graph.rootNode, "Input");
            AssertSingleDiagnostic(XNoiseShaderGenerator.Validate(graph), "cycle detected", "'Rotate' (RotateNode)", "'Add' (AddNode)");
        }

        [Test]
        public void Validate_MissingRequiredInput_IsRejected()
        {
            var graph = NewGraph("UnitMissingInput");
            var perlin = AddNode<PerlinNode>(graph, "Perlin");
            var add = AddNode<AddNode>(graph, "Add");
            Connect(perlin, add, "SourceA");
            Connect(add, graph.rootNode, "Input");
            AssertSingleDiagnostic(XNoiseShaderGenerator.Validate(graph), "required input 'Add' (AddNode).SourceB is not connected");
        }

        [Test]
        public void Generate_InvalidGraph_ThrowsActionableException()
        {
            var graph = NewGraph("UnitThrows");
            var ex = Assert.Throws<XNoiseShaderGenerationException>(() => XNoiseShaderGenerator.Generate(graph));
            StringAssert.Contains("UnitThrows", ex.Message);
            Assert.That(ex.Diagnostics, Is.Not.Empty);
        }

        // ---------- source assembly ----------

        [Test]
        public void Generate_ValidGraph_UsesLegacyCoordinateMappingAndParameters()
        {
            var graph = PerlinGraph();
            Assert.That(XNoiseShaderGenerator.Validate(graph), Is.Empty);
            var source = XNoiseShaderGenerator.Generate(graph);

            StringAssert.Contains("Shader \"Xnoise/Generated/UnitPerlin\"", source);
            StringAssert.Contains("#include \"../CGINCs/LibnoiseUtils.cginc\"", source);
            StringAssert.Contains("#include \"../CGINCs/XnoiseCommon.cginc\"", source);
            StringAssert.Contains("_XNoiseSampleUV = i.uv;", source);
            StringAssert.Contains("float3 coord = GetPointPlanarFromUV(i.uv);", source);
            StringAssert.Contains("float3 coord = GetPointSphericalFromUV(i.uv);", source);
            StringAssert.Contains("float3 coord = GetPointCylindricalFromUV(i.uv);", source);
            StringAssert.Contains("return Normalize(GetPerlin(coord, 7.0, 1.7, 2.1, 0.45, 5.0));", source);
            Assert.Less(source.IndexOf("LibnoiseUtils.cginc"), source.IndexOf("XnoiseCommon.cginc"), "LibnoiseUtils must precede XnoiseCommon");
        }

        [Test]
        public void Generate_IsDeterministic()
        {
            var graph = PerlinGraph();
            Assert.AreEqual(XNoiseShaderGenerator.Generate(graph), XNoiseShaderGenerator.Generate(graph));
        }

        [Test]
        public void Generate_EmitsDependenciesBeforeDependents()
        {
            var graph = NewGraph("UnitOrder");
            var perlin = AddNode<PerlinNode>(graph, "Perlin");
            var rotate = AddNode<RotateNode>(graph, "Rotate");
            rotate.XDegrees = 12.5;
            Connect(perlin, rotate, "Input");
            Connect(rotate, graph.rootNode, "Input");
            var source = XNoiseShaderGenerator.Generate(graph);

            Assert.Less(source.IndexOf("float xn_0(float3 coord)"), source.IndexOf("float xn_1(float3 coord)"));
            StringAssert.Contains("XNoiseRotateSample(coord, float3(12.5, 0.0, 0.0))", source);
            StringAssert.Contains("float value = xn_0(rcoord);", source);
            StringAssert.Contains("_XNoiseSampleEuler = previous;", source);
            StringAssert.Contains("return xn_1(coord);", source);
        }

        [Test]
        public void Generate_BlackboardDefault_KeepsFractionalPrecision()
        {
            var graph = PerlinGraph("UnitBlackboard");
            graph.blackboard.InitializeBlackboard();
            var guid = graph.originalStorage.Add(typeof(double), "Freq");
            graph.originalStorage.SetValue(guid, 0.005);
            var variable = AddNode<BlackBoardVariable>(graph, "Freq variable");
            variable.SetVariable("Freq", guid, 0);
            var perlin = graph.nodes.OfType<PerlinNode>().Single();
            variable.GetOutputPort("Output").Connect(perlin.GetInputPort("frequency"));

            var source = XNoiseShaderGenerator.Generate(graph);
            StringAssert.Contains("_Freq(\"Freq\", Float) = 0.005", source);
            StringAssert.Contains("float _Freq;", source);
            StringAssert.Contains("GetPerlin(coord, 7.0, _Freq, 2.1, 0.45, 5.0)", source);
        }

        [Test]
        public void Generate_UsesStorageNameWhenCachedBlackboardNameIsEmpty()
        {
            var graph = PerlinGraph();
            graph.blackboard.InitializeBlackboard();
            var guid = graph.originalStorage.Add(typeof(double), "Frequency");
            graph.originalStorage.SetValue(guid, 0.005);
            var variable = AddNode<BlackBoardVariable>(graph, "Frequency variable");
            variable.SetVariable("", guid, 0);
            Connect(variable, graph.nodes.OfType<PerlinNode>().Single(), "frequency");

            var source = XNoiseShaderGenerator.Generate(graph);
            StringAssert.Contains("_Frequency(\"Frequency\", Float) = 0.005", source);
            StringAssert.Contains("GetPerlin(coord, 7.0, _Frequency, 2.1, 0.45, 5.0)", source);
        }

        [Test]
        public void Generate_ConstEmitsRawValue()
        {
            var graph = NewGraph("UnitConst");
            var constant = AddNode<ConstNode>(graph, "Const");
            constant.value = 0.125;
            Connect(constant, graph.rootNode, "Input");

            StringAssert.Contains("return 0.125;", XNoiseShaderGenerator.Generate(graph));
        }
    }
}
