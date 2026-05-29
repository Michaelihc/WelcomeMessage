using System.ComponentModel;

namespace SB_WelcomeMessage.Configs
{
    public sealed class HintDisplayConfig
    {
        [Description("If false, SimpleHints is required for hints and missing SimpleHints means no hints are displayed. If true, missing SimpleHints falls back to vanilla hints. / 若为 false，提示需要 SimpleHints；缺少 SimpleHints 时不显示提示。若为 true，缺少 SimpleHints 时回退到原版提示。")]
        public bool CompatibilityMode { get; set; } = true;

        [Description("SimpleHints vertical position for the welcome hint. Coordinates use about 0 at the bottom and 1000 at the top. / 欢迎提示的 SimpleHints 纵向位置。坐标约为 0 在底部、1000 在顶部。")]
        public float Position { get; set; } = 900f;
    }
}
