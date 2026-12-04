# XNoise graph editing and CPU/GPU evaluation audit (XNOISE-002)

Status: **partial, mostly blocked**. No Unity Editor, asset database, CPU render or GPU render check was
executed in this session. Every finding below comes from **static source review** of the checked-out
code. Each one is marked as such and still needs a runtime reproduction.

## 1. Environment and setup

| Item | Value | Source |
|---|---|---|
| Unity demo checkout | `D:/WORK/UnityHarness/state/personal-overnight/xnoise-audit-unity` | ticket |
| XNoise checkout | `Assets/XNoise`, branch `harness/XNOISE-002` from `dev@3ba74cf4849b` | executor prompt (not independently verified: git commands were denied) |
| Unity version | **unknown**: `ProjectSettings/ProjectVersion.txt` is outside the permitted directory | blocked |
| GraphHelpers revision | **unknown**: the submodule gitdir (`.git/modules/Assets/XNoise/modules/Submodules/GraphHelpers`) is outside the permitted directory, and git commands were denied | blocked |
| XNode / LibNoise.Unity revisions | unknown (same reason) | blocked |
| Submodule URLs (`.gitmodules`) | XNode `github.com/Siccity/xNode`, GraphHelpers `github.com/Arghonot/CustomGraphs`, LibNoise.Unity `github.com/ricardojmendez/LibNoise.Unity` | read from file |
| Nested library ownership | `Assets/XNoise/.git` is a gitfile → `../../.git/modules/Assets/XNoise` (XNoise is a submodule of the demo). GraphHelpers is a nested submodule of XNoise. The layout looks intact. | read from file |

### Exact blockers for this session

1. **Shell denied.** Every `Bash` call was refused ("don't ask mode"). The session could not run Unity
   (batchmode or editor), `git` (including the configured validation `git show --check --format= HEAD`),
   or any script.
2. **File tools confined to `Assets/XNoise`.** The reference recipes at
   `D:/WORK/UnityHarness/harness/assets/libnoise-textures`, `ProjectSettings/`, and the demo's
   `.git/modules` are unreadable.
3. **No executor-owned Unity operation was offered** to this session, so the pipeline could not launch
   the asset checks or the CPU/GPU checks.

Result: the pipeline **could not be shown** to launch the required asset checks or CPU/GPU checks in
this configuration. A rerun needs either a Unity batchmode/editor execution step or shell access, plus
read access to the reference directory and the project settings.

No fixture graphs, scripts or images were created. The only file this audit added is this report.

## 2. Reference recipe inventory

The supplied C++ files **could not be opened** (see blocker 2), so the inventory below lists the seven
examples named in the ticket. The module lists come from the public libnoise tutorial and example
programs. They are **not** checked against the supplied files and must be re-confirmed against them.

| Example | Modules/workflow the libnoise recipe needs (public reference, unverified vs supplied files) | XNoise coverage (static) | Recreation status |
|---|---|---|---|
| Control (Perlin → Root) | Perlin | `PerlinNode` | **Untested** (blocked: no Unity) |
| granite | Billow, Voronoi (distance on), ScaleBias, Add, Turbulence with frequency + roughness | Turbulence node has only `Power` and `Seed`. **Frequency and Roughness are missing.** | **Blocked → at best partial** |
| jade | RidgedMulti, Perlin, Add, Rotate, Turbulence (frequency/power/roughness) ×2 | Turbulence frequency/roughness missing | **Blocked → at best partial** |
| sky (clouds) | Billow, ScaleBias, Turbulence (frequency/power/roughness) | Turbulence frequency/roughness missing | **Blocked → at best partial** |
| slime | Billow ×2, Select **with bounds** + edge falloff, ScaleBias, Turbulence | `SelectNode` exposes only `Falloff`. **Minimum/Maximum (SetBounds) are not exposed** and stay fixed at the LibNoise default −1..1. Turbulence frequency/roughness missing. | **Blocked → at best partial** |
| wood | Cylinders, Perlin, ScalePoint, Add, Turbulence (freq/power/roughness), Rotate | Scale (ScalePoint) node **drops its X/Y/Z values** (defect D1). Turbulence frequency/roughness missing. | **Blocked → at best partial** |
| complex planet | Very large graph: Perlin, Billow, RidgedMulti, Voronoi, Curve, Terrace, Select with bounds, Blend, Cache, Clamp, Exponent, Min/Max, ScaleBias, ScalePoint, Translate, Turbulence (freq/power/roughness), Displace, spherical rendering | No Cache node exists, and `CacheCombiner.GetValueGPU` returns `null`. Select bounds are not exposed. Scale drops its values (D1). Curve resets on reload (D2). Turbulence frequency/roughness missing. | **Blocked → at best partial** |
| worms | An interactive OpenGL program that steers "worm" segments with Perlin noise. It is not a module graph that renders to a noise map. | XNoise has no workflow for it | **Unsupported** (workflow, not a node) |

## 3. Example-by-example matrix

Statuses: Passed / Failed / Blocked / Untested. *Static-risk* means the source shows a defect that
would affect the case, but nothing was observed at runtime.

| Example | Graph creation | Editing (scripted) | Persistence (save/reload) | Editor UI (close/reopen, rename, undo/redo) | CPU output | GPU output |
|---|---|---|---|---|---|---|
| Control Perlin | Blocked | Blocked | Blocked | Untested (pending manual) | Blocked | Blocked |
| granite | Blocked (partial at best: Turbulence params) | Blocked | Blocked | Untested | Blocked | Blocked |
| jade | Blocked (partial at best) | Blocked | Blocked | Untested | Blocked | Blocked (static-risk D3) |
| sky | Blocked (partial at best) | Blocked | Blocked | Untested | Blocked | Blocked (static-risk D3) |
| slime | Blocked (partial at best: Select bounds) | Blocked | Blocked | Untested | Blocked | Blocked |
| wood | Blocked (partial at best) | Blocked | Blocked | Untested | Blocked (static-risk D1) | Blocked (static-risk D1) |
| complex planet | Blocked (partial at best: Cache, Select bounds) | Blocked | Blocked (static-risk D2) | Untested | Blocked (static-risk D1) | Blocked (static-risk D1, D4) |
| worms | Unsupported | n/a | n/a | n/a | n/a | n/a |

Planned settings for a rerun, taken from the code defaults: `Renderer.width = 512`, height = width/2 =
256, Planar projection over [-1,1]×[-1,1], seamless CPU planar, HeightMap method. The CPU path is
`CPUNoiseExecutor`. The GPU path is `GPUSurfaceNoiseExecutor` → per-node `GetValueGPU`. Both are
reachable from the XnoiseGraph inspector ("Graph Visualizer" foldout) and from the `Debug/Render` node.

## 4. Findings from static review (need runtime reproduction)

Graph editing defects, backend failures and unsupported recipe features are listed separately.
Reproducibility for all of them is **not established**: none was run. The expected behaviour comes from
the code paths cited.

### 4.1 Graph editing and persistence defects

**D2: Curve node resets its curve to linear every time it is enabled (asset load, domain reload, editor restart).**
- Evidence: `Nodes/Operator/CurveNode.cs:16-20` overrides `Init()` to assign
  `InputCurve = CurveModifier.CreateLinearCurve()`. In xNode, `Node.OnEnable()` calls `Init()` on every
  enable (`Submodules/XNode/Scripts/Node.cs:121-126`), and Unity runs that after deserialization.
- Preconditions: a graph containing a Curve node with a non-linear curve.
- Steps: add a Curve node, edit the curve, save, then trigger a reload (script recompile, `Resources.UnloadAsset` + reload, or an Editor restart).
- Expected: the edited curve persists. Likely actual: the curve becomes linear again. The serialized value may survive on disk until the next save, then get overwritten.
- Impact: high for any recipe that uses Curve (complex planet). Silent data loss.

**D5: Inspector throws when the root node is missing.**
- Evidence: `Editor/XNoiseGraphAssetCustomInspector.cs:24` calls `graph.GetGenerator()`, which dereferences
  `rootNode` (`Graph/XnoiseGraph.cs:23`) without a null check. `rootNode` is only created by
  `GraphBaseEditor.OnCreate` (`Submodules/GraphHelpers/Script/Editor/GraphBaseEditor.cs:56-68`), which
  runs when the graph window first opens the graph.
- Steps: Create → Xnoise → XnoiseGraph. Without opening the graph window, select the asset and expand "Graph Visualizer".
- Likely actual: `NullReferenceException` on every inspector repaint while the foldout is open.
- Impact: medium. It also applies to graphs created by script with `ScriptableObject.CreateInstance`, so scripted fixtures must call `Initialize()`.

**D6: Renderer settings are not serialized.**
- Evidence: `Utils/Renderer.cs:8` declares `class Renderer` without `[Serializable]`, yet it is held as
  `[SerializeField]` in `XnoiseGraph` (`Graph/XnoiseGraph.cs:12`) and `RendererNode` (`Utils/RendererNode.cs:11`).
  Unity does not serialize non-`[Serializable]` classes.
- Likely actual: the CPU/GPU mode, projection, size and picture name reset to defaults after a reload or
  domain reload. The preview texture is lost as well.
- Impact: low. It is a usability issue and makes "same settings" CPU/GPU comparisons easy to get wrong.

**D7 (GraphHelpers, observation only): the `BlackBoardVariable` name refresh uses inverted logic.**
- Evidence: `Submodules/GraphHelpers/Script/Nodes/BlackBoardVariable.cs:18` defines `isGuidSet` as
  `string.IsNullOrWhiteSpace(_guid)`, which is true when the GUID is **not** set. `OnEnable` (lines 21-28)
  therefore refreshes `_variableName` only when no GUID exists, and calls `GetName("")`. So a blackboard
  variable rename does not refresh the node's cached name on reload. Separately, `ChooseFirstVariable`
  (line 36) indexes `getAllGuids()[0]`, which likely throws when you add a BlackboardVariable node while
  the blackboard is empty.
- Impact: medium for blackboard workflows. Per the ticket, GraphHelpers is not to be changed. This is reported only.

**Editor deletion guard (note, not a defect).** `Editor/XnoiseGraphEditor.cs:15` blocks deleting the
blackboard and any node whose type name contains "Root". It matches by string, so any future node type
whose name contains "Root" could not be deleted either. Duplicating the Root node is not blocked. That
creates a second `RootModuleBase`, and `GraphBase.CreateRoot` keeps using the first one. Both behaviours
still need confirmation in the UI.

### 4.2 Backend failures (CPU/GPU)

**D1: The Scale node ignores its X/Y/Z parameters, and CPU and GPU disagree.**
- Evidence: `LibnoiseWrapers/Operators/ScaleModifier.cs:8`: `ScaleModifier(double x, double y, double z, ModuleBase input) : base(input) { }`
  discards x, y and z. LibNoise `Scale` defaults to 1,1,1 (`Submodules/LibNoise.Unity/Operator/Scale.cs:13-15`).
  CPU: the result is an identity scale whatever the node values. GPU (`ScaleModifier.cs:16`): it adds the
  base properties (1,1,1) to `datas.scale`, which starts at (1,1,1), giving an effective ×2 scale whatever the node values.
- Steps: Perlin → Scale (X=Y=Z=4) → Root. Render on CPU, then GPU. Change X to 0.25 and render again.
- Expected: the output changes with X/Y/Z. Likely actual: neither CPU nor GPU output changes when you edit the parameters (stale-looking output), and GPU frequency differs from CPU by ×2.
- Impact: high. It breaks the wood and planet recipes (ScalePoint).

**D3: The Turbulence Seed only affects the GPU, and the two backends use different turbulence noise.**
- Evidence: `LibnoiseWrapers/Operators/TurbulenceTransformer.cs:26-29` stores the seed in `_perlinsSeed`
  and never sets the base `Turbulence.Seed` (`Submodules/LibNoise.Unity/Operator/Turbulence.cs:131-140`).
  The CPU path therefore ignores the node's Seed. The GPU path (lines 40-51) builds a default
  `PerlinGenerator()` (6 octaves), while the CPU internal Perlins use LibNoise's own defaults. Frequency
  and Roughness are not exposed on either backend.
- Steps: Perlin → Turbulence (Power 0.25) → Root. Render on CPU with Seed 0, then Seed 5. Repeat on GPU.
- Likely actual: CPU output is unchanged across seeds and GPU output changes.
- Impact: medium. This is a backend divergence, recorded as an observation and not a parity requirement. The missing Frequency/Roughness are an unsupported feature that blocks granite, jade, sky, slime and wood.

**D4: The Cache module has no GPU implementation, and the Binarize node is not a render strategy.**
- `LibnoiseWrapers/Operators/CacheCombiner.cs:10-14` returns `null` from `GetValueGPU`. Any GPU render reaching it would then dereference `_renderedTexture` (`GPUSurfaceNoiseExecutor.cs:115`) → `NullReferenceException`. No node currently exposes Cache, so this only matters once one is added (complex planet).
- `Own/BinarizeModule.cs` derives from `ModuleBase` and does **not** implement `INoiseStrategy`, yet `BinarizeModuleNode` is in the node menu (`Own/BinarizeModuleNode.cs:7`). If it is connected directly to Root, `RendererInspectorUI` (`Editor/RendererDrawer.cs:22`) casts it to `null`, and both CPU and GPU throw `ArgumentNullException("Generator is null")` (`Utils/Executors/NoiseExecutor.cs:129-132`). If it sits upstream of any wrapper, the GPU throws `InvalidCastException` at `((INoiseStrategy)Modules[i])`. The CPU should still work in that case.
- Impact: medium. Binarize is user-visible.

**D8: GPU render textures are never released (observation).** `Utils/RenderTextureCollection.cs:17-43`
creates a new `RenderTexture` for every node evaluation. `AddToStack` is a no-op, and nothing calls
`Release()`. `GPURenderingDatas` (lines 28-32) and `GPUSurfaceNoiseExecutor.GetNormalMap/GetFinalizedTexture`
also allocate fresh RTs. Repeated GPU renders of large graphs should grow GPU memory. Not measured.

**D9: The RidgedMultifractal Quality input port is never read (observation).**
`Nodes/Generator/RidgedMultifractalNode.cs:29` reads port `"QualityMode"`, but the field and port are
named `Quality`. A connected Quality input is silently ignored, and only the backing value is used.
Also, the node's defaults are `frequency = 0`, `lacunarity = 0`, `Octaves = 0`. A freshly added node
therefore probably renders a constant or degenerate output on both backends until you edit it. The same
applies to Voronoi and Cylinders/Spheres (`frequency = 0`) and ScaleBias (`Scale = 0`).

### 4.3 Unsupported recipe features (not defects)

- Turbulence: Frequency and Roughness are not exposed (granite, jade, sky, slime, wood, planet).
- Select: Minimum/Maximum bounds are not exposed (slime, planet). The GPU shader hardcodes −1..1 (`Shaders/Selectors/Select.shader:68-69`), which matches the CPU default.
- No Cache node (planet). The GPU side is also unimplemented (D4).
- The worms example is a non-graph workflow.
- `ImageReaderNode` and `LibNoiseSubGraph` are hidden and marked "TODO finish me for V2".

## 5. Pending manual verification (editor UI)

None of these were observed. Run each one on a disposable copy of a graph (start with the control
Perlin graph). After each step, check node count, port connections, parameter values and sub-assets
(expand the asset in the Project window).

1. **Close/reopen:** open the graph, add Perlin → Root, change frequency to 1.5, save (Ctrl+S), close the graph window, then double-click the asset. Expect identical nodes, values and connection.
2. **Rename via UI:** with the window closed, rename the asset in the Project window (F2), then reopen it. Expect the window title to match the new name (`XnoiseGraphEditor.GetGridTexture` sets it), and the nodes and links to be intact.
3. **Undo/redo:** add a node, then Ctrl+Z / Ctrl+Y. Connect two nodes, then undo/redo. Delete a connected node, then undo. The connection should come back. Edit a value, then undo.
4. **Connected-node deletion:** delete the Perlin node feeding Root, save, and reopen. Expect Root's input to be disconnected and no orphan sub-asset.
5. **Duplicate:** duplicate a connected Perlin node (Ctrl+D). Expect a new sub-asset with its own `Output` port and no shared connections.
6. **Switch graphs:** open graph A, then graph B, then A again. Expect the window title and contents to follow the active graph.
7. **Editor restart:** save a fixture with a Curve node (custom curve) and a Scale node (X=4), restart Unity, and reopen. Check D2 (curve reset) and the Scale values.
8. **Blackboard:** add a variable, add a BlackboardVariable node, connect it to Perlin.frequency, rename the variable, then save and reload (D7). Also try adding a BlackboardVariable node while the blackboard is empty.
9. **Root protection:** try to delete Root and the blackboard (should be refused), and try to duplicate Root.

## 6. Scripted checks to run once Unity is available

For each usable example, use an editor script on a disposable asset under a temporary folder to:
`ScriptableObject.CreateInstance<XnoiseGraph>()` → `AssetDatabase.CreateAsset` → `graph.Initialize()` →
`AddObjectToAsset` for the root and blackboard → `graph.AddNode<T>()` + `AddObjectToAsset` → connect with
`NodePort.Connect` → set values → `EditorUtility.SetDirty` + `SaveAssets` → `Resources.UnloadAsset` /
`AssetDatabase.ImportAsset(ForceUpdate)` → reload → assert node types, port connections and field values.
Then call `graph.GetGenerator()`, wrap it in `Renderer { renderMode = CPU/GPU, width = 512 }`, call
`Render()` and then `StoreFinalizedTexture()`, and record exceptions, NaN/Inf counts, min/max and
render time for each backend. Delete the disposable folder afterwards.
