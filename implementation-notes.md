# Implementation Notes

## Current Migration

- Converted from Northwood PluginAPI attributes to LabAPI `Plugin<Config>` targeting `net48`.
- Uses `LabApi.Events.Handlers.PlayerEvents.Joined` and `LabApi.Features.Wrappers.Player`.
- Removed the `FormatWith` dependency; placeholders are intentionally simple string replacements for `{name}` and `{userId}` so rich/color formatting is left untouched.
- Player-facing hint text goes through the copied `IHintDisplayProvider` pattern from `..\.templates\HintDisplayProvider`. SimpleHints is preferred when ready; vanilla compatibility mode uses `Player.SendHint` only inside the provider.
- SimpleHints welcome notices use configurable `hint_display.position`, defaulting to `900`, with owner `sb-welcomemessage` and id `welcome`.
- LabAPI 1.1.1 does not expose a per-player client language on `Player`; `language: ""` currently falls back to Chinese. Forced `"cn"` and `"en"` work.

## Source Evidence

- LabAPI plugin model: `..\.references\LabAPI\LabApi\Loader\Features\Plugins\Plugin{TConfig}.cs`
- Joined event: `..\.references\LabAPI\LabApi\Events\Handlers\PlayerEvents.EventHandlers.cs`
- Player wrapper broadcast and hint APIs: `..\.references\LabAPI\LabApi\Features\Wrappers\Players\Player.cs`

## Open Questions

- Manual in-game verification is still needed for exact SimpleHints top-notice placement and broadcast overlap with other server plugins.
