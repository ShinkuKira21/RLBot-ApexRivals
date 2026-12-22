using System.Text.RegularExpressions;
using RLBot.Flat;

namespace ApexRivals.LanTest;

public enum Mode
{
    Host,
    Join,
}

/// <summary>What the user asked for on the command line.</summary>
public sealed partial record Options(
    Mode Mode,
    string Address,
    string Map,
    int BotsPerTeam,
    Launcher Launcher,
    string LauncherArg
)
{
    public const string Usage = """
        Usage:
          lan-test host [--map Stadium_P] [--bots 1] [--launcher steam]
          lan-test join <address>[:port] [--launcher steam]

        --bots      built-in bots to add to each team, 0 to 3
        --launcher  steam, epic, heroic, legendary, or none if the game is already running

        RLBotServer must already be running on this computer.
        """;

    public static Options Parse(string[] args)
    {
        if (args.Length == 0)
            throw new ArgumentException("Say whether to host or join.");

        var mode = args[0] switch
        {
            "host" => Mode.Host,
            "join" => Mode.Join,
            _ => throw new ArgumentException($"Unknown command '{args[0]}'."),
        };

        int next = 1;
        string address = "";
        if (mode == Mode.Join)
        {
            if (args.Length < 2 || !AddressPattern().IsMatch(args[1]))
                throw new ArgumentException("Give the host's address, for example 192.168.1.20.");
            address = args[1];
            next = 2;
        }

        string map = "Stadium_P";
        int bots = 1;
        string launcher = "steam";
        for (; next < args.Length; next += 2)
        {
            if (next + 1 >= args.Length)
                throw new ArgumentException($"{args[next]} needs a value.");
            string value = args[next + 1];
            switch (args[next])
            {
                case "--map" when mode == Mode.Host && MapPattern().IsMatch(value):
                    map = value;
                    break;
                case "--bots" when mode == Mode.Host && int.TryParse(value, out bots) && bots is >= 0 and <= 3:
                    break;
                case "--launcher":
                    launcher = value;
                    break;
                default:
                    throw new ArgumentException($"Can't use '{args[next]} {value}' here.");
            }
        }

        var (kind, arg) = launcher switch
        {
            "steam" => (Launcher.Steam, ""),
            "epic" => (Launcher.Epic, ""),
            "heroic" or "legendary" => (Launcher.Custom, launcher),
            "none" => (Launcher.NoLaunch, ""),
            _ => throw new ArgumentException($"Unknown launcher '{launcher}'."),
        };
        return new Options(mode, address, map, bots, kind, arg);
    }

    // Both values end up inside a game console command, so only plain names and addresses get through.
    [GeneratedRegex(@"^[A-Za-z0-9.\-]+(:[0-9]{1,5})?\z")]
    private static partial Regex AddressPattern();

    [GeneratedRegex(@"^[A-Za-z0-9_]+\z")]
    private static partial Regex MapPattern();
}
