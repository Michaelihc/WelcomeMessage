# SB_WelcomeMessage

Language: [English](#english) | [中文](#中文)

## English

`SB_WelcomeMessage` is a LabAPI `net48` plugin that sends one configurable welcome message to each joining player after a short delay. Messages can be sent as a normal SCP:SL broadcast or as a top notice through the reusable SimpleHints-compatible hint provider.

### Installation

1. Build `SB_WelcomeMessage.dll`.
2. Place it in `%APPDATA%\SCP Secret Laboratory\LabAPI\plugins\<port>\` or `global`.
3. If `use_hint` is enabled, install `SimpleHints.dll` and `SimpleHints.Api.dll` before this plugin. With `hint_display.compatibility_mode: true`, the plugin falls back to vanilla hints when SimpleHints is missing.

### Configuration

LabAPI creates the config under `%APPDATA%\SCP Secret Laboratory\LabAPI\configs\<port>\SB_WelcomeMessage\config.yml`.

Key options:

- `is_enabled`: enable or disable the plugin.
- `language`: `""` matches the client when the API exposes it, then falls back to Chinese; `"cn"` forces Chinese; `"en"` forces English.
- `delay`: seconds after join before the message is sent.
- `duration`: display duration in seconds.
- `use_hint`: `true` uses the hint provider; `false` uses a broadcast.
- `hint_display.position`: SimpleHints vertical position for the welcome hint. `0` is near the bottom and `1000` is near the top; default `900`.
- `join_messages_en` / `join_messages_cn`: random message pools. `{name}` and `{userId}` are replaced, and SCP:SL rich text is preserved.

### Commands

No player console or RA commands are registered.

### Known Conflicts

Other broadcast or hint plugins can visually overlap this message. SimpleHints composes supported plugin hints to reduce overlap.

## 中文

`SB_WelcomeMessage` 是一个 LabAPI `net48` 插件，会在玩家加入后延迟发送一条可配置欢迎消息。消息可以使用 SCP:SL 原生广播，也可以通过可复用的 SimpleHints 兼容提示提供器显示为顶部提示。

### 安装

1. 构建 `SB_WelcomeMessage.dll`。
2. 放入 `%APPDATA%\SCP Secret Laboratory\LabAPI\plugins\<端口>\` 或 `global`。
3. 如果启用 `use_hint`，请先安装 `SimpleHints.dll` 和 `SimpleHints.Api.dll`。若 `hint_display.compatibility_mode: true`，缺少 SimpleHints 时会回退到原版提示。

### 配置

LabAPI 会在 `%APPDATA%\SCP Secret Laboratory\LabAPI\configs\<端口>\SB_WelcomeMessage\config.yml` 创建配置。

主要选项：

- `is_enabled`：启用或禁用插件。
- `language`：`""` 在 API 可用时匹配客户端语言，否则回退中文；`"cn"` 强制中文；`"en"` 强制英文。
- `delay`：玩家加入后延迟发送的秒数。
- `duration`：显示秒数。
- `use_hint`：`true` 使用提示提供器；`false` 使用广播。
- `hint_display.position`：欢迎提示的 SimpleHints 纵向位置。`0` 接近底部，`1000` 接近顶部；默认 `900`。
- `join_messages_en` / `join_messages_cn`：随机消息池。支持 `{name}`、`{userId}`，并保留 SCP:SL 富文本。

### 命令

不注册玩家控制台命令或 RA 命令。

### 已知冲突

其他广播或提示插件可能与本消息重叠。SimpleHints 会合成已适配插件的提示，以减少重叠。
