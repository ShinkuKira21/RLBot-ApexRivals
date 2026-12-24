using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using ApexRivals.LanTest;
using RLBot;
using RLBot.Flat;

Options options;
try
{
    options = Options.Parse(args);
}
catch (ArgumentException e)
{
    Console.Error.WriteLine(e.Message);
    Console.Error.WriteLine();
    Console.Error.WriteLine(Options.Usage);
    return 2;
}

try
{
    var rlbot = new RLBotInterface(connectionTimeout: 10);
    rlbot.ConnectAsMatchHost();

    // Start an ordinary offline match first: RLBot can only send console commands to a loaded game.
    Console.WriteLine("Starting Rocket League through RLBot. This can take a few minutes.");
    rlbot.StartMatch(BuildMatch(options, botsPerTeam: 0, ExistingMatchBehavior.Restart));
    Thread.Sleep(1000);

    // RLBot answers a new connection with the field of the match that is loading. The connection above
    // can be answered with a leftover from an earlier match, so it can't be used to wait.
    using var loaded = new ManualResetEventSlim();
    var watcher = new RLBotInterface(connectionTimeout: 10);
    var status = new MatchStatus();
    watcher.OnFieldInfoCallback += _ => loaded.Set();
    watcher.OnGamePacketCallback += status.Show;
    watcher.ConnectAsMatchHost();
    // RLBot sends no player updates until a client says it is ready.
    watcher.SendInitComplete();
    watcher.Run(backgroundThread: true);

    if (!loaded.Wait(TimeSpan.FromMinutes(5)))
        throw new TimeoutException("The game did not load a match within 5 minutes.");
    Thread.Sleep(2000);

    if (options.Mode == Mode.Host)
        Host(rlbot, options);
    else
        Join(rlbot, options);
}
catch (TimeoutException e)
{
    Console.Error.WriteLine($"Failed: {e.Message}");
    Environment.Exit(1);
}

// The watcher reads on a foreground thread, which would keep the program open.
Environment.Exit(0);
return 0;

static void Host(RLBotInterface rlbot, Options options)
{
    // A 4v4 room, because RLBot warns that bots can vanish after demolitions in smaller ones.
    // BotsNone stops the game filling empty places with bots of its own.
    const string rules = "game=TAGame.GameInfo_Soccar_TA?GameTags=BotsNone,PlayerCount8";
    const string network = "NumPublicConnections=10?NumOpenPublicConnections=10?Lan?Listen";

    Console.WriteLine();
    if (options.Route == HostRoute.Menu)
    {
        Console.WriteLine("In the game, leave the match, then create a LAN match under Play > Private Match.");
        Console.WriteLine("Choose 4v4 and set the password that others will join with.");
    }
    else
    {
        string verb = options.Route == HostRoute.Open ? "open" : "start";
        Send(rlbot, $"{verb} {options.Map}?Playtest?{rules}?Password={options.Password}?{network}");
        Console.WriteLine("If this worked, the arena reloads.");
    }
    Console.WriteLine("Others on your network can now join with: lan-test join <this PC's address> --password <password>");
    if (options.ShowAddresses)
    {
        foreach (var address in LocalAddresses())
            Console.WriteLine($"  {address}");
    }
    else
    {
        Console.WriteLine("Addresses are hidden in case you are streaming. Use --show-ip yes to list them.");
    }

    Pause("Once you are in the arena and everyone has joined, press Enter to add the bots.");
    rlbot.StartMatch(BuildMatch(options, options.BotsPerTeam, ExistingMatchBehavior.ContinueAndSpawn));
    Console.WriteLine($"Asked RLBot for {options.BotsPerTeam} bot(s) on each team.");

    Console.WriteLine("If the arena reloads now, RLBot did not see the LAN match and started an offline one.");

    Pause("Press Enter to end the match.");
    rlbot.StopMatch();
}

static void Join(RLBotInterface rlbot, Options options)
{
    Send(rlbot, $"open {options.Address}?Lan?Password={options.Password}");
    Pause("If this worked, you land in the host's arena. Press Enter to close this program.");
}

static void Send(RLBotInterface rlbot, string command)
{
    Console.WriteLine($"Sending to the game: {command}");
    rlbot.SendConsoleCommand(command);

    // RLBot v5.0.1 only queues console commands. An empty game state makes it send the queue.
    rlbot.SendGameState(new DesiredGameStateT { BallStates = [], CarStates = [] });
}

static void Pause(string message)
{
    Console.WriteLine();
    Console.WriteLine(message);
    Console.ReadLine();
}

static MatchConfigurationT BuildMatch(Options options, int botsPerTeam, ExistingMatchBehavior existing)
{
    var players = new List<PlayerConfigurationT>
    {
        new() { Team = 0, Variety = PlayerClassUnion.FromHuman(new HumanT()) },
    };
    for (uint team = 0; team < 2; team++)
    {
        for (int i = 0; i < botsPerTeam; i++)
        {
            // A blank name makes RLBot pick one of the game's own bot names.
            var bot = new PsyonixBotT { Name = "", BotSkill = PsyonixSkill.AllStar };
            players.Add(new() { Team = team, Variety = PlayerClassUnion.FromPsyonixBot(bot) });
        }
    }

    return new MatchConfigurationT
    {
        Launcher = options.Launcher,
        LauncherArg = options.LauncherArg,
        GameMapUpk = options.Map,
        GameMode = GameMode.Soccar,
        PlayerConfigurations = players,
        ScriptConfigurations = [],
        Mutators = new MutatorSettingsT(),
        ExistingMatchBehavior = existing,
    };
}

static IEnumerable<IPAddress> LocalAddresses() =>
    NetworkInterface
        .GetAllNetworkInterfaces()
        .Where(n => n.OperationalStatus == OperationalStatus.Up)
        .Where(n => n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
        .SelectMany(n => n.GetIPProperties().UnicastAddresses)
        .Select(a => a.Address)
        .Where(a => a.AddressFamily == AddressFamily.InterNetwork);
