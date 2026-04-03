using System.Reflection;
using System.Text.Json;

namespace RoundInfo.Providers
{
    public static class RoundInfoTextProvider
    {
        private const string DefaultLanguage = "en";
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
        };
        private static readonly Dictionary<string, string> Cache = new(
            StringComparer.OrdinalIgnoreCase
        );

        public static string GetRoundInfoText(string language)
        {
            // Try the player's language first, then fall back to English.
            return TryLoadLanguage(language, out var message) ? message
                : TryLoadLanguage(DefaultLanguage, out var fallbackMessage) ? fallbackMessage
                : "{lime}{Server.CurrentRound}. Round {default}| Harita: {red}{Server.BeautifiedMapName} {default}| Oyuncular: {yellow}{Server.Players}{default}/{yellow}{Server.MaxPlayers}";
        }

        private static bool TryLoadLanguage(string language, out string message)
        {
            var normalizedLanguage = string.IsNullOrWhiteSpace(language)
                ? DefaultLanguage
                : language.ToLowerInvariant();

            if (Cache.TryGetValue(normalizedLanguage, out message!))
            {
                return true;
            }

            var languageFilePath = Path.Combine(
                GetLanguageDirectory(),
                $"{normalizedLanguage}.json"
            );

            if (!File.Exists(languageFilePath))
            {
                message = string.Empty;
                return false;
            }

            try
            {
                // Each language file contains a single chat template with CounterStrikeSharp color tags.
                var json = File.ReadAllText(languageFilePath);
                var languageFile = JsonSerializer.Deserialize<LanguageFile>(json, JsonOptions);

                if (string.IsNullOrWhiteSpace(languageFile?.RoundInfo))
                {
                    message = string.Empty;
                    return false;
                }

                message = languageFile.RoundInfo;
                Cache[normalizedLanguage] = message;
                return true;
            }
            catch
            {
                message = string.Empty;
                return false;
            }
        }

        private static string GetLanguageDirectory()
        {
            var assemblyDirectory =
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
                ?? AppContext.BaseDirectory;

            return Path.Combine(assemblyDirectory, "lang");
        }

        private sealed class LanguageFile
        {
            public string RoundInfo { get; init; } = string.Empty;
        }
    }
}
