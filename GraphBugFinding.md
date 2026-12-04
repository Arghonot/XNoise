# GraphBugFinding — XNOISE-001

Status: **BLOCKED at the pipeline preflight. No compiler changes were made. CPU/GPU and
legacy/generated shader parity is UNVERIFIED.**

Library revision inspected: `9b1860345bae` (`harness/XNOISE-001`, created from
`v2_ShaderCompilation`). GraphHelpers was not changed.

## 1. Pipeline preflight blocker

The ticket's first step asks whether the current pipeline can run Unity batch validation in the
disposable demo while keeping and committing changes in its nested XNoise library. From inside
this agent session, the answer is **no**.

### Evidence gathered (session 2026-12-04, first attempt)

| Probe | Result |
|---|---|
| `Assets/XNoise/.git` | `gitdir: ../../.git/modules/Assets/XNoise`. The library is a submodule of the Unity host at `xnoise-unity/` (two levels up), as the ticket says. |
| Bash, first call, run in the library | It succeeded once: `git status` was clean on `harness/XNOISE-001`, and the head was `9b18603`. |
| Bash on the host (`xnoise-unity/`) or harness root (`D:/WORK/UnityHarness`) | **Denied** (the session runs in "don't ask" mode). |
| Every later Bash call, including the configured validation command `git show --check --format= HEAD` run alone | **Denied**. |
| Read/Glob outside `Assets/XNoise` (host `ProjectSettings/ProjectVersion.txt`, harness config, `harness/assets/libnoise-textures`) | **Denied**: "`--restricted` confines the file tools to the working directory". |
| Unity editor or batch-mode launch | Not attempted. The ticket forbids launching Unity outside the harness's ownership and validation controls, and the session exposes no Unity or harness validation entry point. The only configured validation command is a git whitespace check. |

### Consequences

- This session cannot see the host project, the demo's Unity version declaration or the demo's
  `Assets/`. As a result:
  - The Perlin/Add fixture graph asset is unreachable. It is not in the library. Only the
    previously generated `Shaders/Generated/TestPerlinAdd*.shader` files are.
  - Unity 6000.0.64f1 can't be confirmed from `ProjectVersion.txt`.
  - I can't open, evaluate, save or reopen a graph with the legacy per-node GPU workflow.
  - I can't create the replacement minimal fixture. That needs the Unity editor or batch mode.
- No Unity import or shader compiler result exists for any change. Changing the compiler without
  those results would be unverifiable, and the ticket says to stop before broad compiler changes
  when the preflight fails.
- I didn't inspect the optional LibNoise texture recipes, because the folder is outside the
  permitted paths.

### What the operator or pipeline needs to provide

1. A harness-owned Unity 6000.0.64f1 batch step that runs on the disposable demo checkout with this
   library revision mounted at `Assets/XNoise`. For example, `-batchmode -executeMethod
   <validation entry> -logFile`. The agent must be able to call it, or the executor must run it
   after the session and return the log and its artifacts.
2. Read access to the host demo, at least `ProjectSettings/` and the Perlin/Add fixture asset, so
   the agent can inspect them.
3. Permission to run the configured validation command (`git show --check --format= HEAD`). In this
   session that command was denied even when run alone.

## 2. Static observations for the follow-up attempt (not verified in Unity)

These came from reading the code only. They're notes for the next attempt, not confirmed defects.

1. **The fixture name may not match the graph's contents.** The committed
   `Shaders/Generated/TestPerlinAdd.shader` contains only `xn_0` (Perlin) feeding `xn_1` (Rotate).
   It has no Add function. The shader is stale, or the snapshot graph isn't actually Perlin/Add.
   Check this before using it as the parity fixture.
2. **Possible Perlin semantics drift.** The emitted Perlin call is
   `Normalize(GetPerlin(coord, 0.000000, _Freq1, 2.0, 0.5, 6.0))`. The second argument is a
   literal `0`, which may be the seed. Its output also goes through `Normalize`. Both need checking
   against the legacy `PerlinSurfaceShader` pass before any parity claim.
3. **Property defaults lose precision.** `BuildShader` writes `Properties` defaults with format
   `"F2"`, and the fixture shows `_Freq1 = 0.00`. A blackboard value such as 0.005 would be
   truncated. That matters if the material relies on property defaults rather than values set at
   runtime.
4. **A failed import can still replace a usable shader.** Generation errors are thrown before
   `WriteShaderAsset`, so a usable shader survives those. But `WriteShaderAsset` overwrites the
   asset unconditionally, so text that is generated but fails to compile replaces a working shader.
   The ticket asks to preserve an existing usable shader when generation fails.
5. **The save hook does more than it should.** `XNoiseGraphSaveHook` regenerates the shaders for
   every saved `XnoiseGraph`, including every `RendererNode`. It catches exceptions and reports them
   only as warnings, so for an unsupported graph the diagnostic is a warning, not a clear failure.

## 3. Graph editing bugs

None observed. No graph could be opened in this session. Graph stability is **untested**.
