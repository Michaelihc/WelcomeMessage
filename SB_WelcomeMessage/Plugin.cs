using System;
using System.Collections.Generic;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Plugins;
using MEC;
using SB_WelcomeMessage.Services;

namespace SB_WelcomeMessage
{
    public class WelcomeMessagePlugin : Plugin<Config>
    {
        private static readonly Random Random = new Random();

        private IHintDisplayProvider _hintDisplayProvider;
        private bool _enabled;

        public override string Name { get; } = "SB_WelcomeMessage";

        public override string Description { get; } = "Shows a localized welcome broadcast or top hint to joining players.";

        public override string Author { get; } = "SpaceBuddy231, LabAPI migration by Codex";

        public override Version Version { get; } = new Version(2, 0, 0);

        public override Version RequiredApiVersion { get; } = LabApiProperties.CurrentVersion;

        public override LabApi.Loader.Features.Plugins.Enums.LoadPriority Priority => LabApi.Loader.Features.Plugins.Enums.LoadPriority.Low;

        public override void Enable()
        {
            if (!Config.IsEnabled)
            {
                Logger.Info("[SB_WelcomeMessage] Plugin is disabled by config.");
                return;
            }

            _enabled = true;
            _hintDisplayProvider = HintDisplayProviderFactory.Create(Config.HintDisplay);
            _hintDisplayProvider.Enable();

            PlayerEvents.Joined += OnPlayerJoined;
            Logger.Info("[SB_WelcomeMessage] Enabled.");
        }

        public override void Disable()
        {
            PlayerEvents.Joined -= OnPlayerJoined;

            _enabled = false;
            _hintDisplayProvider?.Disable();
            _hintDisplayProvider = null;

            Logger.Info("[SB_WelcomeMessage] Disabled.");
        }

        private void OnPlayerJoined(PlayerJoinedEventArgs ev)
        {
            if (!_enabled || ev.Player == null)
            {
                return;
            }

            Player player = ev.Player;
            Timing.CallDelayed(Math.Max(0f, Config.Delay), () => SendWelcomeMessage(player));
        }

        private void SendWelcomeMessage(Player player)
        {
            if (!_enabled || player == null || player.IsDestroyed)
            {
                return;
            }

            string language = Localization.ResolveLanguage(Config.Language, player);
            string rawMessage = PickMessage(language);
            if (string.IsNullOrWhiteSpace(rawMessage))
            {
                return;
            }

            string message = FormatPlayerMessage(rawMessage, player);
            if (Config.UseHint)
            {
                _hintDisplayProvider?.ShowNotice(player, message, Config.Duration);
                return;
            }

            player.SendBroadcast(message, ToBroadcastDuration(Config.Duration), shouldClearPrevious: false);
        }

        private string PickMessage(string language)
        {
            List<string> messages = language == Localization.English ? Config.JoinMessagesEn : Config.JoinMessagesCn;
            if (messages == null || messages.Count == 0)
            {
                messages = language == Localization.English ? Config.JoinMessagesCn : Config.JoinMessagesEn;
            }

            if (messages == null || messages.Count == 0)
            {
                return string.Empty;
            }

            lock (Random)
            {
                return messages[Random.Next(messages.Count)];
            }
        }

        private static string FormatPlayerMessage(string rawMessage, Player player)
        {
            return rawMessage
                .Replace("{name}", player.Nickname ?? string.Empty)
                .Replace("{userId}", player.UserId ?? string.Empty);
        }

        private static ushort ToBroadcastDuration(float duration)
        {
            if (duration <= 0f)
            {
                return 1;
            }

            if (duration >= ushort.MaxValue)
            {
                return ushort.MaxValue;
            }

            return (ushort)Math.Ceiling(duration);
        }
    }
}
