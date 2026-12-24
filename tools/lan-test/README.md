# LAN test

A small test program that answers one question: can one PC host a Rocket League
LAN match with bots through RLBot v5, without BakkesMod, and can others join it?

It uses the game's own built-in bots, so no ApexRival bot is needed yet.

**Status, 22 December 2026:** test 1 works on Linux (Steam, Proton Experimental,
RLBotServer v5.0.1) with the default route. The game opened UDP port 7777 and both
built-in bots joined. Windows hosting is untested.

**24 December 2026:** the first join from another PC reached the host, but the game
refused it with `InvalidPassword`. The host command had set no password, so the game
expected one of its own, while `join` sent a blank one. Both now take `--password`.
A join with a matching password hasn't been tested yet.

RLBot v5.0.1 only queues a console command. This program follows each one with an
empty game state message, which makes RLBot send it to the game.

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
   dotnet run -c Release -- host --password YourPassword1
   ```

3. The game loads an ordinary match, then the arena should reload as a LAN match.
4. Join a team, then press Enter in the program. One bot should join each team.

If the arena doesn't reload, try the other two routes, in this order. With `menu`, you
set the password in the game instead:

```bash
dotnet run -c Release -- host --route menu
```

```bash
dotnet run -c Release -- host --password YourPassword1 --route start
```

If the arena reloads when you press Enter, RLBot didn't see the LAN match and
started an offline one instead. That counts as a fail.

## Test 2: a friend on the same network

1. Choose a password, using only letters and digits, and give it to your friend.
2. Host as above with that password, but don't press Enter yet. Add `--show-ip yes`
   to list your addresses. They are hidden by default, in case you are streaming.
3. The other PC starts `RLBotServer`, then runs this with your address and password:

   ```bash
   dotnet run -c Release -- join 192.168.1.20 --password YourPassword1
   ```

4. Once they are in the arena, press Enter on the host to add the bots.
5. Play until each bot has been scored against and demolished, and check that both
   bots are still there.

If the friend stays in their own offline match, look for `password mismatch` in
`Launch.log` on the host. It is in `Documents/My Games/Rocket League/TAGame/Logs`,
which on Linux is inside the game's Proton prefix. This program doesn't show refused
joins.

If the log shows no attempt at all, allow Rocket League through the host's firewall. The
usual port is 7777, UDP.

## Test 3: a friend elsewhere

Repeat test 2 with both PCs on the same Tailscale network, using the host's
Tailscale address. RLBotServer also listens on TCP port 23234, so allow only UDP
7777 between the PCs, and only use a network whose members you trust.

## Options

| Option | Use |
| --- | --- |
| `--password YourPassword1` | The match password, needed to host. Host and join must use the same one |
| `--route open` | How to open the LAN match: `open` (default), `start` or `menu` |
| `--show-ip yes` | List the host PC's network addresses |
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
`lan-test.exe join 192.168.1.20 --password YourPassword1`.
