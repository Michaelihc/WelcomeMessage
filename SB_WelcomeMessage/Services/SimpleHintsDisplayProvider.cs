using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using SimpleHints.Api;

namespace SB_WelcomeMessage.Services
{
    internal sealed class SimpleHintsDisplayProvider : IHintDisplayProvider
    {
        private const string Owner = "sb-welcomemessage";
        private const string NoticeId = "welcome";
        private const string LogPrefix = "[SB_WelcomeMessage:Hints]";
        private readonly float _position;

        public SimpleHintsDisplayProvider(float position)
        {
            _position = position;
        }

        public void Enable()
        {
            Logger.Info(LogPrefix + " SimpleHints detected; welcome hints will use SimpleHints.");
        }

        public void Disable()
        {
        }

        public void ShowNotice(Player player, string message, float duration)
        {
            if (player == null || player.IsDestroyed || !SimpleHintsApi.IsReady)
            {
                return;
            }

            SimpleHintsApi.Show(player, NoticeId, message, duration, _position, 100, Owner);
        }

        public void Clear(Player player)
        {
            if (player == null || player.IsDestroyed || !SimpleHintsApi.IsReady)
            {
                return;
            }

            SimpleHintsApi.ClearOwner(player, Owner);
        }
    }
}
