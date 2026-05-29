using LabApi.Features.Wrappers;

namespace SB_WelcomeMessage.Services
{
    internal interface IHintDisplayProvider
    {
        void Enable();

        void Disable();

        void ShowNotice(Player player, string message, float duration);

        void Clear(Player player);
    }
}
