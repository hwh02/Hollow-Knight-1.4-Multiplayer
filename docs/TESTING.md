# Integration test record

Date: 2026-12-17 – 2026-12-18

## Environment

- Windows 11 x64
- Hollow Knight GOG `1.4.3.2`, 32-bit monolithic Unity build
- Hollow Knight Modding API `1.4.3.2-60` Windows release
- HKMP Legacy `0.5.0-legacy.1`
- Two disposable copies of the game and two simultaneous clients

## Build

The project was restored and compiled with the .NET 8 SDK against the API-patched `Assembly-CSharp.dll` and the 32-bit GOG Unity assemblies:

```text
0 warnings
0 errors
```

## Runtime

Both clients loaded save slot 1 in the same gameplay scene (`Ruins2_08`). One process started the embedded TCP/UDP server on port 34567 and joined it as client ID 0. A second process joined as client ID 1.

Observed host-side output:

```text
[INFO]:[HKMP.Game.Server.ServerManager] Received HelloServer data from ID 0
[INFO]:[HKMP.Game.Server.ServerManager] Received HelloServer data from ID 1
[INFO]:[HKMP.Game.Server.ServerManager] Sending EnterScene data to 0
[INFO]:[HKMP.Game.Server.ServerManager] Sending that 0 is already in scene to 1
[INFO]:[HKMP.Game.Client.ClientManager] Received PlayerConnect data for ID: 1
[INFO]:[HKMP.Game.Client.ClientManager] Player 1 entered scene, spawning player
```

Observed guest-side output:

```text
[INFO]:[HKMP.Game.Client.ClientManager] Received AlreadyInScene packet
[INFO]:[HKMP.Game.Client.ClientManager] Updating already in scene player with ID: 0
[INFO]:[HKMP.Game.Client.ClientManager] Player 0 entered scene, spawning player
[INFO]:[HKMP.Game.Client.ClientManager] PvP is now enabled
```

The host also reported `PvP is now enabled`. No `[ERROR]` or `Exception` entries were present in either process log after the session stabilized.

## Not covered by this test run

- Physical movement, animation and attack packets over a WAN link
- PvP damage application in a live exchange
- Boss-arena entry, Boss health synchronization and scene transitions
- Four or more players, skins, teams and map sharing
- Long-running memory, reconnect and NAT behavior

These remain part of the soak-test checklist before advertising the fork as a complete HKMP replacement.

## 0.5.0-legacy.2 localization and transport-tuning candidate

- Built on Windows with the .NET 8 SDK against Modding API `1.4.3.2-60` and the 32-bit GOG Unity references: `0 warnings`, `0 errors`.
- The final `v0.5.0-legacy.2` binary was rebuilt after the version metadata bump and packaged with SHA-256 `8D9DD31DC7E0F88487E07B7962D547C7E81E52346EF4383F9720D64A384DAD96`.
- Before that metadata-only final bump, the same feature set was loaded into two disposable 1.4.3.2 instances. Both processes selected the Chinese fonts (`NotoSerifCJKsc-Regular` for UI and `chinese_body_bold` for player names), connected through the revised 64-bit UDP ACK header, spawned the remote player in the same scene, and propagated PvP map/combat settings. Host-side logs showed client IDs 0 and 1 with `PvP 已启用` and `地图位置已始终显示`.
- The local smoke run emitted UDP receive warnings while the short-lived test clients were tearing down, but no `[ERROR]` or managed `Exception` entries appeared in the relevant 23:57 run log.
- The experimental False Knight entity hook was deliberately disabled before the final build because it was not part of the verified scenario.
- Still not verified: physical WAN play, long sessions, live PvP damage, Boss synchronization, and safe public-internet hosting.

