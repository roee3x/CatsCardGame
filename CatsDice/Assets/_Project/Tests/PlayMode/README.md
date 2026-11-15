# CatsDice.Tests.PlayMode

Play Mode tests for what needs a panel or a player loop: the UI Toolkit screens and the boot-to-run flow over the
real scenes with the local services. They run in the Editor (assets load through `AssetDatabase` under
`UNITY_EDITOR`) and never touch the device save folder: the flow is composed with `AppInstaller` under a scratch
directory.

## Layout
- `Support/`: `PlayModeTestKit` (asset paths, `Until` waits, synthetic `Submit` taps, fresh runs), `InstantDelay`.
- `RunScreenTests`: the run screen bound to its UXML in a throwaway `UIDocument` (incl. the unlock lines on the run end, the dice faces as sprite classes, Sir Pounce's pose by bark mood, the Baron waking to speak, the hazard icon on the boss banner, and the pixel font resolving on text).
- `AppFlowTests`: Boot (test root scope) → Title (with the House strip) → New Run → opening roll → Home, and resume of a saved run.

## Running
`FULL=1 tools/gate.sh`, or against the open Editor:
`unity command test run --mode playmode --filter-type assembly --filter CatsDice.Tests.PlayMode --async-tests true`
then poll `unity command test status --detail failures`. The scenes and the `PanelSettings` asset come from
`AgentScripts/BuildScenes.cs` (`unity command script run --file AgentScripts/BuildScenes.cs --entry BuildScenes.All`).
