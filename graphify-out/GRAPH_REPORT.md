# Graph Report - XNoise  (2026-12-09)

## Corpus Check
- 95 files · ~18,417 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 866 nodes · 1141 edges · 82 communities (78 shown, 4 thin omitted)
- Extraction: 100% EXTRACTED · 0% INFERRED · 0% AMBIGUOUS
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `46543544`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- [[_COMMUNITY_Community 0|Community 0]]
- [[_COMMUNITY_Community 1|Community 1]]
- [[_COMMUNITY_Community 2|Community 2]]
- [[_COMMUNITY_Community 3|Community 3]]
- [[_COMMUNITY_Community 4|Community 4]]
- [[_COMMUNITY_Community 5|Community 5]]
- [[_COMMUNITY_Community 6|Community 6]]
- [[_COMMUNITY_Community 7|Community 7]]
- [[_COMMUNITY_Community 8|Community 8]]
- [[_COMMUNITY_Community 9|Community 9]]
- [[_COMMUNITY_Community 10|Community 10]]
- [[_COMMUNITY_Community 11|Community 11]]
- [[_COMMUNITY_Community 12|Community 12]]
- [[_COMMUNITY_Community 13|Community 13]]
- [[_COMMUNITY_Community 14|Community 14]]
- [[_COMMUNITY_Community 15|Community 15]]
- [[_COMMUNITY_Community 16|Community 16]]
- [[_COMMUNITY_Community 17|Community 17]]
- [[_COMMUNITY_Community 18|Community 18]]
- [[_COMMUNITY_Community 19|Community 19]]
- [[_COMMUNITY_Community 20|Community 20]]
- [[_COMMUNITY_Community 21|Community 21]]
- [[_COMMUNITY_Community 22|Community 22]]
- [[_COMMUNITY_Community 23|Community 23]]
- [[_COMMUNITY_Community 24|Community 24]]
- [[_COMMUNITY_Community 25|Community 25]]
- [[_COMMUNITY_Community 26|Community 26]]
- [[_COMMUNITY_Community 27|Community 27]]
- [[_COMMUNITY_Community 28|Community 28]]
- [[_COMMUNITY_Community 29|Community 29]]
- [[_COMMUNITY_Community 30|Community 30]]
- [[_COMMUNITY_Community 31|Community 31]]
- [[_COMMUNITY_Community 32|Community 32]]
- [[_COMMUNITY_Community 33|Community 33]]
- [[_COMMUNITY_Community 34|Community 34]]
- [[_COMMUNITY_Community 35|Community 35]]
- [[_COMMUNITY_Community 36|Community 36]]
- [[_COMMUNITY_Community 37|Community 37]]
- [[_COMMUNITY_Community 38|Community 38]]
- [[_COMMUNITY_Community 39|Community 39]]
- [[_COMMUNITY_Community 40|Community 40]]
- [[_COMMUNITY_Community 41|Community 41]]
- [[_COMMUNITY_Community 42|Community 42]]
- [[_COMMUNITY_Community 43|Community 43]]
- [[_COMMUNITY_Community 44|Community 44]]
- [[_COMMUNITY_Community 45|Community 45]]
- [[_COMMUNITY_Community 46|Community 46]]
- [[_COMMUNITY_Community 47|Community 47]]
- [[_COMMUNITY_Community 48|Community 48]]
- [[_COMMUNITY_Community 49|Community 49]]
- [[_COMMUNITY_Community 50|Community 50]]
- [[_COMMUNITY_Community 51|Community 51]]
- [[_COMMUNITY_Community 52|Community 52]]
- [[_COMMUNITY_Community 53|Community 53]]
- [[_COMMUNITY_Community 54|Community 54]]
- [[_COMMUNITY_Community 55|Community 55]]
- [[_COMMUNITY_Community 56|Community 56]]
- [[_COMMUNITY_Community 57|Community 57]]
- [[_COMMUNITY_Community 58|Community 58]]
- [[_COMMUNITY_Community 59|Community 59]]
- [[_COMMUNITY_Community 60|Community 60]]
- [[_COMMUNITY_Community 61|Community 61]]
- [[_COMMUNITY_Community 62|Community 62]]
- [[_COMMUNITY_Community 63|Community 63]]
- [[_COMMUNITY_Community 64|Community 64]]
- [[_COMMUNITY_Community 65|Community 65]]
- [[_COMMUNITY_Community 66|Community 66]]
- [[_COMMUNITY_Community 67|Community 67]]
- [[_COMMUNITY_Community 68|Community 68]]
- [[_COMMUNITY_Community 69|Community 69]]
- [[_COMMUNITY_Community 70|Community 70]]
- [[_COMMUNITY_Community 71|Community 71]]
- [[_COMMUNITY_Community 72|Community 72]]
- [[_COMMUNITY_Community 73|Community 73]]
- [[_COMMUNITY_Community 74|Community 74]]
- [[_COMMUNITY_Community 75|Community 75]]
- [[_COMMUNITY_Community 76|Community 76]]
- [[_COMMUNITY_Community 77|Community 77]]
- [[_COMMUNITY_Community 78|Community 78]]
- [[_COMMUNITY_Community 79|Community 79]]
- [[_COMMUNITY_Community 80|Community 80]]
- [[_COMMUNITY_Community 81|Community 81]]

## God Nodes (most connected - your core abstractions)
1. `GPURenderingDatas` - 42 edges
2. `INoiseStrategy` - 34 edges
3. `XNoiseNode` - 33 edges
4. `IShaderEmitter` - 30 edges
5. `Renderer` - 26 edges
6. `XNoiseShaderGenerator` - 25 edges
7. `XNoiseShaderGeneratorTests` - 25 edges
8. `NoiseExecutor` - 18 edges
9. `GPUSurfaceNoiseExecutor` - 16 edges
10. `XnoiseGraph` - 14 edges

## Surprising Connections (you probably didn't know these)
- `XnoiseGraph` --references--> `Renderer`  [EXTRACTED]
  Graph/XnoiseGraph.cs → Utils/Renderer.cs
- `BillowGenerator` --implements--> `INoiseStrategy`  [EXTRACTED]
  LibnoiseWrapers/Generators/BillowGenerator.cs → Utils/INoiseStrategy.cs
- `CheckerGenerator` --implements--> `INoiseStrategy`  [EXTRACTED]
  LibnoiseWrapers/Generators/CheckerGenerator.cs → Utils/INoiseStrategy.cs
- `ConstGenerator` --implements--> `INoiseStrategy`  [EXTRACTED]
  LibnoiseWrapers/Generators/ConstGenerator.cs → Utils/INoiseStrategy.cs
- `CylindersGenerator` --implements--> `INoiseStrategy`  [EXTRACTED]
  LibnoiseWrapers/Generators/CylinderGenerator.cs → Utils/INoiseStrategy.cs

## Import Cycles
- None detected.

## Communities (82 total, 4 thin omitted)

### Community 0 - "Community 0"
Cohesion: 0.07
Nodes (31): BlackBoardVariable, Dictionary, GraphBase, IReadOnlyList, List, Node, Shader, string (+23 more)

### Community 1 - "Community 1"
Cohesion: 0.07
Nodes (23): AnimationCurve, IEnumerable, IReadOnlyDictionary, ModuleBase, Node, CurveNode, XNoise, bool (+15 more)

### Community 2 - "Community 2"
Cohesion: 0.07
Nodes (14): IDisposable, CPUNoiseExecutor, float, Texture2D, XNoise, bool, double, float (+6 more)

### Community 3 - "Community 3"
Cohesion: 0.14
Nodes (9): T, TearDown, Test, TestCase, IReadOnlyList, List, Node, XNoise.Tests (+1 more)

### Community 4 - "Community 4"
Cohesion: 0.09
Nodes (19): float, ModuleBase, Shader, RendererInspectorUI, XNoise, long, Rect, float (+11 more)

### Community 5 - "Community 5"
Cohesion: 0.08
Nodes (15): Displace, double, RenderTexture, DisplaceTransformer, XNoise, RenderTexture, MinCombiner, XNoise (+7 more)

### Community 6 - "Community 6"
Cohesion: 0.13
Nodes (11): BlendNode, IReadOnlyDictionary, ModuleBase, Node, XNoise, double, IReadOnlyDictionary, ModuleBase (+3 more)

### Community 7 - "Community 7"
Cohesion: 0.18
Nodes (6): Material, RenderTexture, Texture2D, Vector3, GPUSurfaceNoiseExecutor, Xnoise

### Community 8 - "Community 8"
Cohesion: 0.15
Nodes (10): float, RenderTexture, Vector2, Vector3, GPURenderingDatas, XNoise, ProjectionType, XNoise (+2 more)

### Community 9 - "Community 9"
Cohesion: 0.19
Nodes (8): FilterMode, RenderTextureFormat, TextureWrapMode, Material, RenderTexture, Texture2D, ImageFileHelpers, XNoise

### Community 10 - "Community 10"
Cohesion: 0.23
Nodes (6): Curve, AnimationCurve, RenderTexture, Texture2D, CurveModifier, XNoise

### Community 11 - "Community 11"
Cohesion: 0.23
Nodes (7): double, int, IReadOnlyDictionary, ModuleBase, Node, TurbulenceNode, XNoise

### Community 12 - "Community 12"
Cohesion: 0.20
Nodes (8): ContextMenu, double, int, Material, string, Texture2D, SimpleShaderRenderer, XNoise

### Community 13 - "Community 13"
Cohesion: 0.18
Nodes (10): 1. The legacy GPU Rotate ignores `ZDegrees` and uses `XDegrees` in its place, 2. A nonzero Rotate angle matches the legacy path closely but not exactly, 3. Other legacy behaviour the generated shader copies on purpose, Billow variable nodes display an empty cached name, Earlier implementation findings, Findings in the continuation from f995d13b0522, Graph-editing bugs, Graph findings during XNOISE-001 (edit-time shader compilation) (+2 more)

### Community 14 - "Community 14"
Cohesion: 0.20
Nodes (6): MonoBehaviour, Stack, RenderTexture, Vector2, RenderTextureCollection, XNoise

### Community 15 - "Community 15"
Cohesion: 0.20
Nodes (7): BillowNode, double, int, IReadOnlyDictionary, Node, QualityMode, XNoise

### Community 16 - "Community 16"
Cohesion: 0.18
Nodes (7): CheckerNode, IReadOnlyDictionary, Node, XNoise, IReadOnlyDictionary, Node, IShaderEmitter

### Community 17 - "Community 17"
Cohesion: 0.20
Nodes (7): double, int, IReadOnlyDictionary, Node, QualityMode, PerlinNode, XNoise

### Community 18 - "Community 18"
Cohesion: 0.20
Nodes (7): double, int, IReadOnlyDictionary, Node, QualityMode, RidgedMultifractalNode, XNoise

### Community 19 - "Community 19"
Cohesion: 0.20
Nodes (7): bool, double, int, IReadOnlyDictionary, Node, VoronoiNode, XNoise

### Community 20 - "Community 20"
Cohesion: 0.25
Nodes (6): ClampNode, double, IReadOnlyDictionary, ModuleBase, Node, XNoise

### Community 21 - "Community 21"
Cohesion: 0.25
Nodes (6): double, IReadOnlyDictionary, ModuleBase, Node, DisplaceNode, XNoise

### Community 22 - "Community 22"
Cohesion: 0.25
Nodes (6): double, IReadOnlyDictionary, ModuleBase, Node, RotateNode, XNoise

### Community 23 - "Community 23"
Cohesion: 0.25
Nodes (6): double, IReadOnlyDictionary, ModuleBase, Node, ScaleBiasNode, XNoise

### Community 24 - "Community 24"
Cohesion: 0.25
Nodes (6): double, IReadOnlyDictionary, ModuleBase, Node, ScaleNode, XNoise

### Community 25 - "Community 25"
Cohesion: 0.25
Nodes (6): float, IReadOnlyDictionary, ModuleBase, Node, SelectNode, XNoise

### Community 26 - "Community 26"
Cohesion: 0.25
Nodes (6): double, IReadOnlyDictionary, ModuleBase, Node, TranslateNode, XNoise

### Community 27 - "Community 27"
Cohesion: 0.22
Nodes (7): AnimationCurve, Gradient, int, List, Texture2D, UtilsFunctions, XNoise

### Community 28 - "Community 28"
Cohesion: 0.20
Nodes (6): Node, Texture2D, Type, XNoise, XnoiseGraphEditor, GraphBaseEditor

### Community 29 - "Community 29"
Cohesion: 0.24
Nodes (6): AnimationCurve, List, RenderTexture, TerraceModifier, XNoise, Terrace

### Community 30 - "Community 30"
Cohesion: 0.22
Nodes (6): Branch<ModuleBase>, XNoise, XNoiseNode, BinarizeModuleNode, ModuleBase, XNoise

### Community 31 - "Community 31"
Cohesion: 0.25
Nodes (5): ConstNode, double, IReadOnlyDictionary, Node, XNoise

### Community 32 - "Community 32"
Cohesion: 0.25
Nodes (5): double, IReadOnlyDictionary, Node, CylindersNode, XNoise

### Community 33 - "Community 33"
Cohesion: 0.31
Nodes (5): AbsNode, IReadOnlyDictionary, ModuleBase, Node, XNoise

### Community 34 - "Community 34"
Cohesion: 0.31
Nodes (5): AddNode, IReadOnlyDictionary, ModuleBase, Node, XNoise

### Community 35 - "Community 35"
Cohesion: 0.31
Nodes (5): IReadOnlyDictionary, ModuleBase, Node, InvertNode, XNoise

### Community 36 - "Community 36"
Cohesion: 0.31
Nodes (5): IReadOnlyDictionary, ModuleBase, Node, MaxNode, XNoise

### Community 37 - "Community 37"
Cohesion: 0.31
Nodes (5): IReadOnlyDictionary, ModuleBase, Node, MinNode, XNoise

### Community 38 - "Community 38"
Cohesion: 0.31
Nodes (5): IReadOnlyDictionary, ModuleBase, Node, MultiplyNode, XNoise

### Community 39 - "Community 39"
Cohesion: 0.31
Nodes (5): IReadOnlyDictionary, ModuleBase, Node, PowerNode, XNoise

### Community 40 - "Community 40"
Cohesion: 0.31
Nodes (5): IReadOnlyDictionary, ModuleBase, Node, SubtractNode, XNoise

### Community 41 - "Community 41"
Cohesion: 0.25
Nodes (5): Dictionary, Material, Shader, XNoise, XNoiseShaderCache

### Community 42 - "Community 42"
Cohesion: 0.25
Nodes (5): ModuleBase, RenderTexture, RootModuleBase, XNoise, Root

### Community 43 - "Community 43"
Cohesion: 0.25
Nodes (5): float, RenderTexture, RotateTransformer, XNoise, Rotate

### Community 44 - "Community 44"
Cohesion: 0.25
Nodes (5): double, IReadOnlyDictionary, Node, SpheresNode, XNoise

### Community 45 - "Community 45"
Cohesion: 0.25
Nodes (7): example:, Folder layout, Quick start, Requirements, What you don’t get (yet), XNoise is a glue layer that, XNoise (MIT)

### Community 46 - "Community 46"
Cohesion: 0.29
Nodes (4): Abs, AbsModifier, RenderTexture, XNoise

### Community 47 - "Community 47"
Cohesion: 0.29
Nodes (4): Add, AddCombiner, RenderTexture, XNoise

### Community 48 - "Community 48"
Cohesion: 0.29
Nodes (4): Billow, BillowGenerator, RenderTexture, XNoise

### Community 49 - "Community 49"
Cohesion: 0.29
Nodes (4): Blend, BlendSelector, RenderTexture, XNoise

### Community 50 - "Community 50"
Cohesion: 0.29
Nodes (4): Cache, CacheCombiner, RenderTexture, XNoise

### Community 51 - "Community 51"
Cohesion: 0.29
Nodes (4): Checker, CheckerGenerator, RenderTexture, XNoise

### Community 52 - "Community 52"
Cohesion: 0.29
Nodes (4): Clamp, ClampModifier, RenderTexture, XNoise

### Community 53 - "Community 53"
Cohesion: 0.29
Nodes (4): Const, ConstGenerator, RenderTexture, XNoise

### Community 54 - "Community 54"
Cohesion: 0.29
Nodes (4): Cylinders, RenderTexture, CylindersGenerator, XNoise

### Community 55 - "Community 55"
Cohesion: 0.29
Nodes (4): Exponent, RenderTexture, ExponentModifier, XNoise

### Community 56 - "Community 56"
Cohesion: 0.29
Nodes (4): Invert, RenderTexture, InvertModifier, XNoise

### Community 57 - "Community 57"
Cohesion: 0.29
Nodes (4): RenderTexture, PerlinGenerator, XNoise, Perlin

### Community 58 - "Community 58"
Cohesion: 0.29
Nodes (4): RenderTexture, RidgedMultifractalGenerator, XNoise, RidgedMultifractal

### Community 59 - "Community 59"
Cohesion: 0.29
Nodes (4): RenderTexture, SpheresGenerator, XNoise, Spheres

### Community 60 - "Community 60"
Cohesion: 0.29
Nodes (4): RenderTexture, VoronoiGenerator, XNoise, Voronoi

### Community 61 - "Community 61"
Cohesion: 0.29
Nodes (4): RenderTexture, MaxCombiner, XNoise, Max

### Community 62 - "Community 62"
Cohesion: 0.29
Nodes (4): RenderTexture, MultiplyCombiner, XNoise, Multiply

### Community 63 - "Community 63"
Cohesion: 0.29
Nodes (4): RenderTexture, PowerCombiner, XNoise, Power

### Community 64 - "Community 64"
Cohesion: 0.29
Nodes (4): RenderTexture, ScaleBiasModifier, XNoise, ScaleBias

### Community 65 - "Community 65"
Cohesion: 0.29
Nodes (4): RenderTexture, ScaleModifier, XNoise, Scale

### Community 66 - "Community 66"
Cohesion: 0.29
Nodes (4): RenderTexture, SelectSelector, XNoise, Select

### Community 67 - "Community 67"
Cohesion: 0.29
Nodes (4): RenderTexture, SubtractCombiner, XNoise, Subtract

### Community 68 - "Community 68"
Cohesion: 0.29
Nodes (4): RenderTexture, TranslateTransformer, XNoise, Translate

### Community 69 - "Community 69"
Cohesion: 0.33
Nodes (4): NodePort, Texture2D, ImageReaderNode, XNoise

### Community 70 - "Community 70"
Cohesion: 0.33
Nodes (4): Editor, bool, XNoise, XNoiseGraphAssetCustomInspector

### Community 71 - "Community 71"
Cohesion: 0.33
Nodes (4): SubGraphNode, ModuleBase, LibNoiseSubGraph, XNoise

### Community 72 - "Community 72"
Cohesion: 0.33
Nodes (3): RenderTexture, INoiseStrategy, XNoise

### Community 73 - "Community 73"
Cohesion: 0.40
Nodes (3): AssetModificationProcessor, XNoise, XNoiseGraphSaveHook

### Community 74 - "Community 74"
Cohesion: 0.40
Nodes (3): RendererNodeEditor, XNoise.Editor, NodeEditor

### Community 75 - "Community 75"
Cohesion: 0.40
Nodes (4): Leaf, QualityMode, QualityNode, XNoise

### Community 77 - "Community 77"
Cohesion: 0.50
Nodes (3): string, XNoise, XNoiseShaderPaths

### Community 79 - "Community 79"
Cohesion: 0.50
Nodes (3): string, XNoise, XNoiseNodeColors

## Knowledge Gaps
- **106 isolated node(s):** `XNoise`, `XNoise.Editor`, `XNoise`, `XNoise`, `XNoiseShaderCacheCleaner` (+101 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **4 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Renderer` connect `Community 4` to `Community 0`, `Community 2`, `Community 72`?**
  _High betweenness centrality (0.383) - this node is a cross-community bridge._
- **Why does `IShaderEmitter` connect `Community 16` to `Community 1`, `Community 6`, `Community 11`, `Community 15`, `Community 17`, `Community 18`, `Community 19`, `Community 20`, `Community 21`, `Community 22`, `Community 23`, `Community 24`, `Community 25`, `Community 26`, `Community 31`, `Community 32`, `Community 33`, `Community 34`, `Community 35`, `Community 36`, `Community 37`, `Community 38`, `Community 39`, `Community 40`, `Community 44`?**
  _High betweenness centrality (0.355) - this node is a cross-community bridge._
- **Why does `INoiseStrategy` connect `Community 72` to `Community 2`, `Community 4`, `Community 5`, `Community 10`, `Community 29`, `Community 43`, `Community 46`, `Community 47`, `Community 48`, `Community 49`, `Community 50`, `Community 51`, `Community 52`, `Community 53`, `Community 54`, `Community 55`, `Community 56`, `Community 57`, `Community 58`, `Community 59`, `Community 60`, `Community 61`, `Community 62`, `Community 63`, `Community 64`, `Community 65`, `Community 66`, `Community 67`, `Community 68`?**
  _High betweenness centrality (0.340) - this node is a cross-community bridge._
- **What connects `XNoise`, `XNoise.Editor`, `XNoise` to the rest of the system?**
  _106 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Community 0` be split into smaller, more focused modules?**
  _Cohesion score 0.07268170426065163 - nodes in this community are weakly interconnected._
- **Should `Community 1` be split into smaller, more focused modules?**
  _Cohesion score 0.06827880512091039 - nodes in this community are weakly interconnected._
- **Should `Community 2` be split into smaller, more focused modules?**
  _Cohesion score 0.06507936507936508 - nodes in this community are weakly interconnected._