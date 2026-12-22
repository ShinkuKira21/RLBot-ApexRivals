# LAN test

A small test program that answers one question: can one PC host a Rocket League
LAN match with bots through RLBot v5, without BakkesMod, and can others join it?

It uses the game's own built-in bots, so no ApexRival bot is needed yet.

**Status:** not yet tried in the real game. The host command comes from another
project that sent it through BakkesMod, so sending it through RLBot may not work.

## What each PC needs

- Rocket League on Steam or Epic
- RLBot v5, from [rlbot.org](https://rlbot.org/), or just `RLBotServer` from its
  [releases](https://github.com/RLBot/core/releases)
- .NET 8 or newer, or the ready-made build below, which needs no .NET

RLBot starts the game without Easy Anti-Cheat. Close Rocket League before you
begin, and restart it normally before you play online again.

## Test 1: host alone

1. Start `RLBotServer` and leave it open.
2. In this folder, run:

   ```bash
   dotnet run -c Release -- host
   ```

3. The game loads an ordinary match, then the arena should reload as a LAN match.
4. Join a team, then press Enter in the program. One bot should join each team.

If the arena doesn't reload, create the LAN match from the game's own menus if it
offers one, then press Enter. RLBot should still add the bots.

## Test 2: a friend on the same network

1. Host as above, but don't press Enter yet. The program lists your addresses.
2. The other PC starts `RLBotServer`, then runs this with your address:

   ```bash
   dotnet run -c Release -- join 192.168.1.20
   ```

3. Once they are in the arena, press Enter on the host to add the bots.
4. Play until each bot has been scored against and demolished, and check that both
   bots are still there.

If the friend can't connect, allow Rocket League through the host's firewall. The
usual port is 7777, UDP.

## Test 3: a friend elsewhere

Repeat test 2 with both PCs on the same Tailscale network, using the host's
Tailscale address.

## Options

| Option | Use |
| --- | --- |
| `--launcher epic` | Epic on Windows. Also `heroic` or `legendary`. The default is `steam` |
| `--launcher none` | The game is already running, started by RLBot |
| `--bots 0` to `3` | Bots per team when hosting |
| `--map Stadium_P` | Map when hosting |

## What to write down

Keep the program's output: it logs the match phase and every player who joins or
leaves. Also note each PC's operating system, Steam or Epic, and the RLBot version.

## Ready-made Windows build

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o publish/win-x64
```

This makes `publish/win-x64/lan-test.exe`. Run it from a terminal, for example
`lan-test.exe join 192.168.1.20`.
