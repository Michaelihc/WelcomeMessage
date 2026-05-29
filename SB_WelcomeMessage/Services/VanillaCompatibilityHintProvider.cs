using LabApi.Features.Console;
using LabApi.Features.Wrappers;

namespace SB_WelcomeMessage.Services
{
    internal sealed class VanillaCompatibilityHintProvider : IHintDisplayProvider
    {
        private const string LogPrefix = "[SB_WelcomeMessage:Hints]";

        public void Enable()
        {
            Logger.Warn(LogPrefix + " SimpleHints is unavailable and hint compatibility mode is enabled. Falling back to vanilla hints.");
        }

        public void Disable()
        {
        }

        public void ShowNotice(Player player, string message, float duration)
        {
            if (player == null || player.IsDestroyed)
            {
                return;
            }

            player.SendHint(message, duration);
        }

        public void Clear(Player player)
        {
        }
    }
}
