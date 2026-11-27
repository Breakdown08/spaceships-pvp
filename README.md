# SpaceShips PvP

A small multiplayer 2D space shooter on **Godot 4.7 with C# (.NET 8)**: an authoritative
dedicated server and a client, talking over WebSocket RPC.

I wrote it solo, by hand, in October–November 2023 on Godot 4.1 (.NET 6/7). In November 2026 I
ported it to Godot 4.7 / .NET 8 and finished the playable slice with an AI coding agent (Claude
Code): two clients fly and shoot each other, the server decides every hit. I accepted that work
by running it, not by reading a green build: the smoke test and CI below. The commit history
keeps both parts with their real dates.

## What it shows

- **Authoritative server.** Clients send only input (thrust, yaw, fire). The server runs the
  physics (`RigidBody2D`), checks the weapon cooldown, simulates projectiles, detects hits,
  applies damage and respawns ships. Clients render the state and smooth positions.
- **Input as held state.** A client sends the state of its keys once per physics tick; the server
  keeps the last value and applies it once per tick, so turning and thrust do not depend on the
  client's frame rate or on how many messages it sends.
- **Service layer.** `Server` is an autoload node; game logic lives in plain C# services
  (`PlayerService`, `CombatService`, `StorageService`, `PeerService`). Each service file also holds
  its part of the `partial class Server` with the RPCs it needs, so networking and logic for one
  feature sit side by side.
- **Type-safe RPC calls.** `Server.Instance.RPC(Server.Instance.SpawnPlayer, id, position)` takes
  the method itself instead of a string name (`Extensions.cs`).
- **Abilities as components.** A ship is a body with ability nodes (`MovableAbility`,
  `WeaponAbility`, ...) registered as custom node types by an editor plugin; a designer adds and
  tunes them in the inspector.
- **Designer knobs via `[Export]`:** engine and rotation speed, weapon cooldown, projectile speed,
  damage and lifetime, max health, client interpolation speed.
- **Checks:** an end-to-end smoke test runs a headless server and two bot clients that shoot each
  other; CI also verifies that server and client declare the same RPC set (Godot 4 matches RPCs
  by method names on the node, so a mismatch silently breaks networking).

## Architecture

```mermaid
flowchart LR
    subgraph Client["client/ (one per player)"]
        CI[Input or --bot pilot] --> CS[Server node: RPC stubs]
        CS --> CV[Ships, projectiles, health bars]
    end
    subgraph Srv["server/ (authoritative)"]
        SS[Server node] --> PS[PlayerService]
        SS --> CB[CombatService]
        PS --> SH[Ship: RigidBody2D + abilities]
        CB --> PR[Projectile: Area2D]
        SH --> WA[WeaponAbility]
        WA --> CB
    end
    CS -- "SetPlayerShipYaw / SetPlayerShipEngineThrust / Fire" --> SS
    SS -- "SpawnPlayer / RemovePlayer / UpdatePlayerTransform" --> CS
    SS -- "SpawnProjectile / DespawnProjectile / UpdateShipHealth / RespawnShip" --> CS
```

| RPC | Direction | Purpose |
| --- | --- | --- |
| `SetPlayerShipYaw`, `SetPlayerShipEngineThrust` | client → server | held input, sent every physics tick; the server clamps values and ignores unknown peers |
| `Fire` | client → server | request a shot; cooldown is checked on the server |
| `SpawnPlayer`, `RemovePlayer` | server → clients | ship lifecycle; a late joiner gets the ships already in the game |
| `UpdatePlayerTransform` | server → clients | position and rotation every physics tick (unreliable) |
| `SpawnProjectile`, `DespawnProjectile` | server → clients | projectiles fly on clients between these two messages |
| `UpdateShipHealth`, `RespawnShip` | server → clients | damage, destruction and respawn |

## Layout

```
server/                      Godot project, dedicated server
  Singletons/Server/         Server node and services (RPC parts next to each service)
  addons/Entities/           SpaceBody, ships, abilities (+ editor plugin), projectile
  addons/Storage/            scene registries: type -> PackedScene
  map.tscn                   arena, borders, spawn points
client/                      Godot project, player client
  Singletons/Server/         the same Server/service structure, client side
  addons/Entities/           ship views, bot pilot, projectile, star shader
scripts/smoke.sh             headless server + two bot clients, passes when both hit each other
scripts/check-rpc.sh         server and client RPC sets must match
```

Both projects use the shared `SpaceShipsPvP.*` namespaces: `Core`, `Network`, `Ships`,
`Abilities`, `Entities`, `Storage`.

## Run

Requirements: [Godot 4.7 .NET](https://godotengine.org/download) and the .NET 8 SDK.

**In the editor:** open `server/` and run it, then open `client/` and run one or more instances
(Debug → Customize Run Instances). Controls: arrows to thrust and turn, Space or Enter to fire.

**From the command line:**

```sh
godot-mono --headless --path server                  # server on port 5005
godot-mono --path client                             # a player
godot-mono --path client -- --address=192.168.0.10   # connect to another host
godot-mono --headless --path client -- --bot         # a bot that aims and fires
```

**Checks:**

```sh
dotnet build server/SpaceShipsServer.csproj
dotnet build client/SpaceShipsClient.csproj
scripts/check-rpc.sh
scripts/smoke.sh 30        # GODOT=/path/to/godot to use another binary
```

Run the projects once in the editor (or `godot-mono --headless --path <side> --import`) before
the smoke test, so Godot imports the assets.
