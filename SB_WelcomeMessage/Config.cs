using System.Collections.Generic;
using System.ComponentModel;
using SB_WelcomeMessage.Configs;

namespace SB_WelcomeMessage
{
    public class Config
    {
        [Description("Is the plugin enabled? / 是否启用插件？")]
        public bool IsEnabled { get; set; } = true;

        [Description("Language for player-facing text: empty matches client when available, then falls back to Chinese; cn forces Chinese; en forces English. / 玩家文本语言：留空在可用时匹配客户端，否则回退中文；cn 强制中文；en 强制英文。")]
        public string Language { get; set; } = string.Empty;

        [Description("Delay in seconds before sending the message after the player joins. / 玩家加入后延迟发送消息的秒数。")]
        public float Delay { get; set; } = 2.0f;

        [Description("Duration in seconds for the message to be displayed. / 消息显示秒数。")]
        public float Duration { get; set; } = 5f;

        [Description("If true, sends a SimpleHints/vanilla hint instead of a broadcast. / 若为 true，则发送 SimpleHints/原版提示而不是广播。")]
        public bool UseHint { get; set; } = true;

        [Description("Hint display behavior. / 提示显示行为。")]
        public HintDisplayConfig HintDisplay { get; set; } = new HintDisplayConfig();

        [Description("English join messages. Supports {name}, {userId}, and SCP:SL rich text. / 英文加入消息。支持 {name}、{userId} 和 SCP:SL 富文本。")]
        public List<string> JoinMessagesEn { get; set; } = new List<string>
        {
            "<b><color=#E8002A>Welcome to the YOUR COMMUNITY NAME Community</color>,</b> <i><color=#EB0079>{name}</color></i><b>!</b>"
        };

        [Description("Chinese join messages. Supports {name}, {userId}, and SCP:SL rich text. / 中文加入消息。支持 {name}、{userId} 和 SCP:SL 富文本。")]
        public List<string> JoinMessagesCn { get; set; } = new List<string>
        {
            "<b><color=#E8002A>欢迎来到 YOUR COMMUNITY NAME 社区</color>，</b><i><color=#EB0079>{name}</color></i><b>！</b>"
        };
    }
}
