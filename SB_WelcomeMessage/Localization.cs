using LabApi.Features.Wrappers;

namespace SB_WelcomeMessage
{
    internal static class Localization
    {
        public const string Chinese = "cn";
        public const string English = "en";

        public static string ResolveLanguage(string configuredLanguage, Player player)
        {
            if (string.Equals(configuredLanguage, English, System.StringComparison.OrdinalIgnoreCase))
            {
                return English;
            }

            if (string.Equals(configuredLanguage, Chinese, System.StringComparison.OrdinalIgnoreCase))
            {
                return Chinese;
            }

            // LabAPI 1.1.1 does not expose a per-player client language on Player.
            return Chinese;
        }
    }
}
