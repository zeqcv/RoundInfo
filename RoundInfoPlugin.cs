using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Translations;
using CounterStrikeSharp.API.Modules.Extensions;
using Microsoft.Extensions.Logging;
using RoundInfo.Providers;
using RoundInfo.Utils;

namespace RoundInfo
{
    public class RoundInfoPlugin : BasePlugin
    {
        public static RoundInfoPlugin? Instance { get; private set; }

        public override string ModuleName => "RoundInfo";
        public override string ModuleVersion => "1.0";
        public override string ModuleAuthor => "zeqcv";
        public override string ModuleDescription => "https://github.com/zeqcv";

        public override void Load(bool hotReload)
        {
            base.Load(hotReload);
            Instance = this;

            // We only listen for round starts and generate the chat line on demand.
            RegisterEventHandler<EventRoundStart>(RoundStartHandler);
        }

        public override void Unload(bool hotReload)
        {
            DeregisterEventHandler<EventRoundStart>(RoundStartHandler);
            Instance = null;
        }

        public HookResult RoundStartHandler(EventRoundStart @event, GameEventInfo info)
        {
            if (@event == null)
                return HookResult.Continue;

            var players = Utilities.GetPlayers().Where(PlayerUtils.IsValidPlayer);

            foreach (var player in players)
            {
                var language = player.GetLanguage().TwoLetterISOLanguageName ?? "en";
                // Language text comes from lang/<code>.json and falls back to English.
                var messageTemplate = RoundInfoTextProvider.GetRoundInfoText(language);
                var message = MessageUtils.ReplaceMessageParameters(messageTemplate, player);

                player.PrintToChat(StringExtensions.ReplaceColorTags(message));
            }

            return HookResult.Continue;
        }

        public static void LogDebug(string message)
        {
            Instance?.Logger.LogInformation(message);
        }

        public static void LogInformation(string message)
        {
            Instance?.Logger.LogInformation(message);
        }

        public static void LogWarning(string message)
        {
            Instance?.Logger.LogWarning(message);
        }
    }
}
