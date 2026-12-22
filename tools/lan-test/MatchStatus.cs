using RLBot.Flat;

namespace ApexRivals.LanTest;

/// <summary>Prints the match phase and players whenever they change, as the record of a test.</summary>
public sealed class MatchStatus
{
    private string _last = "";

    public void Show(GamePacketT packet)
    {
        var players = packet.Players.Select(p =>
            $"{p.Name} ({(p.Team == 0 ? "blue" : "orange")}{(p.IsBot ? ", bot" : "")})"
        );
        string now = $"{packet.MatchInfo.MatchPhase}: {string.Join(", ", players)}";
        if (now == _last)
            return;
        _last = now;
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {now}");
    }
}
