# Graph findings during XNOISE-001 (edit-time shader compilation)

## Findings in the continuation from f995d13b0522

### Billow variable nodes display an empty cached name

1. Load `Assets/Graphs/Billow.asset` in the demo project.
2. Read the cached `variableName` on the variable nodes connected to Billow's
   inputs. Look up the same nodes' GUIDs in the graph's original blackboard.

The node names should identify the variables selected by GUID. The serialized
cached names are empty even though the GUIDs resolve to values and names in
the blackboard. The previous shader generator attempted to use the same
uniform name for those distinct variables and rejected the graph. The generator
now reads names from the blackboard by GUID. No changes were made to the
variable node editor or the asset. The interactive display was not inspected.

The following sections record observations from the earlier implementation.
In the current demo checkout, the original `Assets/Graphs/TestPerlinAdd.asset`
is absent. The generated shader still records the Perlin-to-Rotate output
topology. The current batch probe used a temporary graph with that topology.

## Earlier implementation findings

Scope: the problems found while I verified the single-pass shader compiler against the legacy
per-node GPU evaluator. I did not fix any graph-editing problems here because that is outside this
ticket. Every check below ran in batch mode (Unity 6000.0.64f1, Direct3D11). I could not open the
graph editor window, so I have not checked interactive graph editing at all.

## Pipeline preflight

- The harness `unity agent-run` command can start a fresh batch-mode Editor with a graphics
  device on the demo project, and the nested `Assets/XNoise` repository holds the changes.
  First probe: `Unity 6000.0.64f1, device Direct3D11, RFloat render textures supported`.
- The existing `Assets/Graphs/TestPerlinAdd.asset` opened and evaluated through the legacy GPU
  path (`graph.Run()` → `INoiseStrategy.GetValueGPU`) with no graph instability. I did not need
  a replacement fixture.

## Graph-editing bugs

I found no graph-editing bugs. Batch mode cannot exercise the interactive editor (creating nodes
by hand, connecting ports with the mouse, undo), so that still needs a manual check.

The `TestPerlinAdd` fixture can mislead without being broken:

- **Topology.** The graph is named Perlin/Add, but the root gets its input from `Rotate`, and
  `Rotate` gets its input from `Perlin` (seed 0, frequency taken from blackboard `Freq1`; X/Y/Z
  degrees taken from blackboard `x`, `y`, `z`). That `Perlin` also feeds `Add.SourceA`. Nothing
  from the root reaches `Add`, `Turbulence` or the second `Perlin` (seed 22, `Freq2`). The second
  `Perlin` feeds the `Renderer` node, and the save hook compiles that node to
  `TestPerlinAdd_renderer.shader`.
- **Blackboard defaults.** Every blackboard variable defaults to 0. `Freq1 = 0` makes the
  root's output a constant (0.09424168) everywhere. To get a field that actually varies, the
  parity runs also override `Freq1` (and the angles). The legacy path gets the override through
  runtime storage, the generated shader through material uniforms.

## Legacy evaluator defects that affect parity (not graph editing)

### 1. The legacy GPU Rotate ignores `ZDegrees` and uses `XDegrees` in its place

- **Cause:** `Submodules/LibNoise.Unity/Operator/Rotate.cs`, line 92. The `Z` property getter
  returns `_x`. `RotateTransformer.GetValueGPU` reads `X`, `Y`, `Z` and so ends up with
  `(X, Y, X)`.
- **Reproduction:** in `TestPerlinAdd`, set `Freq1 = 3`, `x = 30`, `y = 45`, `z = 60` and
  evaluate with the legacy GPU path. Then render the generated shader with `_z = 60` and with
  `_z = 30`.
- **Expected:** the legacy output uses Z = 60.
- **Observed:** the legacy output does not match the generated shader at `_z = 60` (4096 of 4096
  samples differ, largest difference 0.968). It matches the generated shader at `_z = 30` within
  3e-4.
- **Effect on verification:** the generated shader keeps `ZDegrees` as authored, so it disagrees
  with the legacy path whenever Z ≠ X. I compared nonzero angles only with Z = X. LibNoise is a
  separate submodule, and I left it unchanged.

### 2. A nonzero Rotate angle matches the legacy path closely but not exactly

- The legacy path builds the quaternion on the CPU (`Quaternion.Euler`). The generated shader
  has to build it on the GPU, because the angles can come from blackboard uniforms. In the
  legacy coordinate pipeline, the black turbulence map adds a −100 offset to every axis. At that
  magnitude, the small difference between CPU and GPU sin/cos shows up in the result.
- **Observed (Z = X; angles (30,45,30), (−20,10,−20) and (90,0,90); origins 0 and (3.25,−1.5,0.75)):**
  largest absolute difference 2.4e-4 to 6.1e-4, and 2618 to 4014 of 4096 samples exceed 1e-6.
  One case, (90,0,90) at the nonzero origin, matched exactly.
- **Status:** at the strict 1e-6 tolerance this is a **parity failure**. With zero angles
  (the fixture's defaults), the outputs are bit-identical at every origin I tested.

### 3. Other legacy behaviour the generated shader copies on purpose

- `GetPointPlanarFromUV` adds `_OffsetPosition` twice: once in `GetPlanarCartesianFromUV` and
  again in `ApplyTransformOperations`. The black turbulence map
  (`GPURenderingDatas.GetBlackTexture`) adds −100 to every axis. The generated shader uses the
  same functions and the same uniform binding
  (`GPUSurfaceNoiseExecutor.ApplyCoordinateUniforms`), so both paths produce the same
  coordinates.
- The legacy `GPURenderingDatas` constructor sets `origin = (1,1,1)` and allocates a render
  texture that is never released.
- The Perlin output is not clamped to [0,1]. The observed range is roughly −0.17 to 1.29.
