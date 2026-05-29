using LabApi.Features.Console;
using LabApi.Features.Wrappers;

namespace SB_WelcomeMessage.Services
{
    internal sealed class NullHintDisplayProvider : IHintDisplayProvider
    {
        private const string LogPrefix = "[SB_WelcomeMessage:Hints]";

        private readonly string _reason;
        private bool _logged;

        public NullHintDisplayProvider(string reason)
        {
            _reason = reason;
        }

        public void Enable()
        {
            LogOnce();
        }

        public void Disable()
        {
        }

        public void ShowNotice(Player player, string message, float duration)
        {
            LogOnce();
        }

        public void Clear(Player player)
        {
        }

        private void LogOnce()
        {
            if (_logged)
            {
                return;
            }

            _logged = true;
            Logger.Error(LogPrefix + " " + _reason + " No hint text will be displayed.");
        }
    }
}
