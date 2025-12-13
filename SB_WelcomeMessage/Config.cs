using System.Collections.Generic;
using System.ComponentModel;

namespace SB_WelcomeMessage
{
    public class Config
    {
        [Description("Is the plugin enabled?")]
        public bool IsEnabled { get; set; } = true;

        [Description("Delay in seconds before sending the message after the player joins.")]
        public float Delay { get; set; } = 2.0f;

        [Description("Duration in seconds for the message to be displayed.")]
        public ushort Duration { get; set; } = 5;

        [Description("If true, sends a Hint instead of a Broadcast.")]
        public bool UseHint { get; set; } = false;

        [Description("List of Join Messages. One is chosen randomly. ({name} = player name, {userId} = player UserID). For Rich Text Editing see: https://sites.google.com/view/scpsl-config/unity-rich-text")]
        public List<string> JoinMessages { get; set; } = new List<string>
        {
            "<b><color=#E8002A>Welcome to the YOUR COMMUNITY NAME Community</color>,</b> <i><color=#EB0079>{name}</color></i><b>!</b>"
        };
    }
}
