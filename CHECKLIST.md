# CHECKLIST

- [x] Converted project to LabAPI `net48`.
- [x] Removed PluginAPI and `FormatWith` dependencies from source/project.
- [x] Replaced join handling with `PlayerEvents.Joined`.
- [x] Routed hint text through the SimpleHints-compatible `HintDisplayProvider` pattern.
- [x] Keeps welcome hints in a configurable top SimpleHints lane (`hint_display.position`, default `900`), separate from kill notices and the bottom HUD.
- [x] Added English/Chinese message config with `language: ""|"cn"|"en"` semantics.
- [x] Preserved SCP:SL rich/color text by leaving configured message markup unchanged.
- [x] Updated `README.md`.
- [x] Added `implementation-notes.md`.
- [x] Build verified in this checkpoint.
- [ ] Manual in-game verification on a visible test server.
- [ ] Multiplayer/language-client verification when LabAPI exposes per-client language.
