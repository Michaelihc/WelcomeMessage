using PluginAPI.Core;
using PluginAPI.Core.Attributes;
using PluginAPI.Enums;
using FormatWith;
using MEC;

namespace SB_WelcomeMessage
{
    public class Plugin
    {
        public static Plugin Singleton;

        [PluginConfig] public Config Config;

        public const string Version = "1.1.0";

        [PluginPriority(LoadPriority.Highest)]
        [PluginEntryPoint("JoinMessage-System", Version, "Shows a Broadcast Message or Hint in the top/bottom of the Screen of the joining player.", "SpaceBuddy")]
        void LoadPlugin()
        {
            Singleton = this;
            PluginAPI.Events.EventManager.RegisterEvents(this);
        }

        [PluginEvent(ServerEventType.PlayerJoined)]
        public void OnPlayerJoin(Player player)
        {
            if (!Config.IsEnabled || Config.JoinMessages == null || Config.JoinMessages.Count == 0)
                return;

            Timing.CallDelayed(Config.Delay, () =>
            {
                // Verify player still exists and is connected
                if (player == null || !player.GameObject) return;

                string rawMessage = Config.JoinMessages[UnityEngine.Random.Range(0, Config.JoinMessages.Count)];

                string joinText = rawMessage.FormatWith(new
                {
                    name = player.Nickname,
                    userId = player.UserId
                });

                if (Config.UseHint)
                {
                    player.ReceiveHint(joinText, Config.Duration);
                }
                else
                {
                    player.SendBroadcast(joinText, Config.Duration);
                }
            });
        }
    }
}
