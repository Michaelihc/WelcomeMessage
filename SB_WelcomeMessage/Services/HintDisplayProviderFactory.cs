using SB_WelcomeMessage.Configs;
using SimpleHints.Api;

namespace SB_WelcomeMessage.Services
{
    internal static class HintDisplayProviderFactory
    {
        public static IHintDisplayProvider Create(HintDisplayConfig config)
        {
            float position = config != null ? config.Position : 900f;
            if (SimpleHintsApi.IsReady)
            {
                return new SimpleHintsDisplayProvider(position);
            }

            if (config != null && config.CompatibilityMode)
            {
                return new VanillaCompatibilityHintProvider();
            }

            return new NullHintDisplayProvider("SimpleHints is disabled or missing.");
        }
    }
}
