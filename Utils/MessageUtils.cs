using System.Runtime.InteropServices;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Cvars;
using CounterStrikeSharp.API.Modules.Utils;
using RoundInfo.Providers;

namespace RoundInfo.Utils
{
    [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
    public delegate nint CNetworkSystemUpdatePublicIp(nint thisPtr);

    public static class MessageUtils
    {
        private static CNetworkSystemUpdatePublicIp? _networkSystemUpdatePublicIp;

        public static (int ttScore, int ctScore) GetTeamScores()
        {
            var ctScore = 0;
            var ttScore = 0;

            var teamManagers = Utilities.FindAllEntitiesByDesignerName<CCSTeam>("cs_team_manager");

            foreach (var teamManager in teamManagers)
            {
                if ((CsTeam)teamManager.TeamNum == CsTeam.Terrorist)
                {
                    ttScore += teamManager.Score;
                }

                if ((CsTeam)teamManager.TeamNum == CsTeam.CounterTerrorist)
                {
                    ctScore += teamManager.Score;
                }
            }

            return (ttScore, ctScore);
        }

        public static string GetServerIp()
        {
            var networkSystem = NativeAPI.GetValveInterface(0, "NetworkSystemVersion001");

            unsafe
            {
                if (_networkSystemUpdatePublicIp == null)
                {
                    var funcPtr = *(nint*)(*(nint*)networkSystem + 256);
                    _networkSystemUpdatePublicIp =
                        Marshal.GetDelegateForFunctionPointer<CNetworkSystemUpdatePublicIp>(
                            funcPtr
                        );
                }

                var ipBytes = (byte*)(_networkSystemUpdatePublicIp(networkSystem) + 4);
                return $"{ipBytes[0]}.{ipBytes[1]}.{ipBytes[2]}.{ipBytes[3]}";
            }
        }

        public static string ReplaceMessageParameters(
            string message,
            CCSPlayerController? player = null
        )
        {
            var hostname = ConVar.Find("hostname")?.StringValue ?? "Unknown";
            var maxRounds = ConVar.Find("mp_maxrounds")?.GetPrimitiveValue<int>() ?? 0;
            var ip = GetServerIp();
            var port = ConVar.Find("hostport")?.GetPrimitiveValue<int>() ?? 27015;
            var serverIp = $"{ip}:{port}";
            var (ttScore, ctScore) = GetTeamScores();
            var currentRound = ttScore + ctScore + 1;
            var connectedPlayers = Utilities.GetPlayers().Count(PlayerUtils.IsValidPlayer);
            var rawMapName = Server.MapName ?? "unknown";
            var beautifiedMapName = FormatMapName(rawMapName);



            // New placeholders are grouped to be easier to understand in language files.
            var result = message
                  .Replace("{Server.Hostname}", hostname)
                  .Replace("{Server.IP}", ip)
                  .Replace("{Server.Port}", port.ToString())
                  .Replace("{Server.Address}", serverIp)
                  .Replace("{Server.MapName}", rawMapName)
                  .Replace("{Server.BeautifiedMapName}", beautifiedMapName)
                  .Replace("{Server.Players}", connectedPlayers.ToString())
                  .Replace("{Server.MaxPlayers}", Server.MaxPlayers.ToString())
                  .Replace("{Server.CurrentRound}", currentRound.ToString())
                  .Replace("{Server.MaxRounds}", maxRounds.ToString())
                  .Replace("{Server.TScore}", ttScore.ToString())
                  .Replace("{Server.CTScore}", ctScore.ToString());

            if (player != null)
            {
                result = result
                    .Replace("{Player.Name}", PlayerUtils.GetPlayerNickname(player));
            }

            return result;
        }

        private static string FormatMapName(string? mapName)
        {
            if (string.IsNullOrWhiteSpace(mapName))
                return "Unknown";

            return MapNameProvider.GetDisplayName(mapName);
        }
    }
}
