using System.Reflection;
using System.Text.Json;

namespace RoundInfo.Providers
{
    public static class MapNameProvider
    {
        private static readonly Lazy<IReadOnlyDictionary<string, string>> MapNames = new(
            LoadMapNames
        );

        public static string GetDisplayName(string mapName)
        {
            var normalizedMapName = mapName.ToLowerInvariant();
            return MapNames.Value.TryGetValue(normalizedMapName, out var displayName)
                ? displayName
                : FormatFallbackMapName(mapName);
        }

        private static IReadOnlyDictionary<string, string> LoadMapNames()
        {
            var candidatePaths = GetCandidatePaths()
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var mapFilePath = candidatePaths.FirstOrDefault(File.Exists);

            if (string.IsNullOrWhiteSpace(mapFilePath))
            {
                mapFilePath = FindMapFileBySearch();
            }

            if (string.IsNullOrWhiteSpace(mapFilePath))
            {
                RoundInfoPlugin.LogWarning(
                    "[RoundInfo] maps.json was not found. Falling back to generated map names."
                );
                RoundInfoPlugin.LogWarning(
                    $"[RoundInfo] Checked paths: {string.Join(" | ", candidatePaths)}"
                );
                return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }

            try
            {
                // maps.json lets server owners override friendly names without recompiling.
                var json = File.ReadAllText(mapFilePath);
                var mapNames = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                RoundInfoPlugin.LogDebug($"[RoundInfo] Loaded maps.json from: {mapFilePath}");

                return mapNames is null
                    ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    : new Dictionary<string, string>(mapNames, StringComparer.OrdinalIgnoreCase);
            }
            catch (Exception exception)
            {
                RoundInfoPlugin.LogWarning(
                    $"[RoundInfo] Failed to read maps.json at '{mapFilePath}': {exception.Message}"
                );
                return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        private static IEnumerable<string> GetCandidatePaths()
        {
            var assemblyDirectory =
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
                ?? AppContext.BaseDirectory;

            yield return Path.Combine(assemblyDirectory, "maps.json");
            yield return Path.Combine(AppContext.BaseDirectory, "maps.json");
            yield return Path.Combine(Directory.GetCurrentDirectory(), "maps.json");

            foreach (var pluginDirectory in GetPluginDirectories())
            {
                yield return Path.Combine(pluginDirectory, "maps.json");
            }

            foreach (var rootDirectory in GetSearchRoots())
            {
                yield return Path.Combine(
                    rootDirectory,
                    "addons",
                    "counterstrikesharp",
                    "plugins",
                    "RoundInfo",
                    "maps.json"
                );
                yield return Path.Combine(
                    rootDirectory,
                    "addons",
                    "counterstrikesharp",
                    "plugins",
                    "roundinfo",
                    "maps.json"
                );
                yield return Path.Combine(
                    rootDirectory,
                    "counterstrikesharp",
                    "plugins",
                    "RoundInfo",
                    "maps.json"
                );
                yield return Path.Combine(
                    rootDirectory,
                    "counterstrikesharp",
                    "plugins",
                    "roundinfo",
                    "maps.json"
                );
            }
        }

        private static IEnumerable<string> GetPluginDirectories()
        {
            var plugin = RoundInfoPlugin.Instance;

            if (plugin is null)
            {
                yield break;
            }

            var pluginType = plugin.GetType();
            var propertyNames = new[] { "ModuleDirectory", "ModulePath", "Path" };

            foreach (var propertyName in propertyNames)
            {
                var property = pluginType.GetProperty(
                    propertyName,
                    BindingFlags.Public | BindingFlags.Instance
                );
                var value = property?.GetValue(plugin) as string;

                if (string.IsNullOrWhiteSpace(value))
                    continue;

                if (Directory.Exists(value))
                {
                    yield return value;
                    continue;
                }

                var directory = Path.GetDirectoryName(value);

                if (!string.IsNullOrWhiteSpace(directory))
                {
                    yield return directory;
                }
            }
        }

        private static IEnumerable<string> GetSearchRoots()
        {
            yield return AppContext.BaseDirectory;
            yield return Directory.GetCurrentDirectory();

            var assemblyDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            if (!string.IsNullOrWhiteSpace(assemblyDirectory))
            {
                yield return assemblyDirectory;
            }
        }

        private static string? FindMapFileBySearch()
        {
            foreach (var root in GetSearchRoots().Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (!Directory.Exists(root))
                    continue;

                try
                {
                    var match = Directory
                        .EnumerateFiles(root, "maps.json", SearchOption.AllDirectories)
                        .FirstOrDefault(path =>
                            path.Contains(
                                $"{Path.DirectorySeparatorChar}counterstrikesharp{Path.DirectorySeparatorChar}plugins{Path.DirectorySeparatorChar}",
                                StringComparison.OrdinalIgnoreCase
                            )
                            || path.Contains(
                                $"{Path.DirectorySeparatorChar}plugins{Path.DirectorySeparatorChar}",
                                StringComparison.OrdinalIgnoreCase
                            )
                        );

                    if (!string.IsNullOrWhiteSpace(match))
                    {
                        RoundInfoPlugin.LogInformation(
                            $"[RoundInfo] maps.json found by search: {match}"
                        );
                        return match;
                    }
                }
                catch (Exception exception)
                {
                    RoundInfoPlugin.LogWarning(
                        $"[RoundInfo] Failed to search for maps.json under '{root}': {exception.Message}"
                    );
                }
            }

            return null;
        }

        private static string FormatFallbackMapName(string mapName)
        {
            var normalized = mapName.Replace('-', '_');
            var parts = normalized.Split('_', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
                return mapName;

            for (var i = 1; i < parts.Length; i++)
            {
                if (parts[i].Length == 0)
                    continue;

                parts[i] = char.ToUpperInvariant(parts[i][0]) + parts[i][1..];
            }

            return string.Join("_", parts);
        }
    }
}
