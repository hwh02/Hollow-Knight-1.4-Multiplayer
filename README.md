# HKMP Legacy 1.4

**English** | [简体中文](README.zh-CN.md)

A multiplayer mod for the **32-bit GOG version of Hollow Knight 1.4.3.2**. It brings HKMP-style online co-op and PvP to players who want to keep using this legacy release.

> Unofficial community project. Not affiliated with or endorsed by Team Cherry, GOG, or the current HKMP maintainers.

## Download

[Download HKMP Legacy 1.4 v0.5.0-legacy.1](https://github.com/hwh02/HKMP-Legacy-1.4/releases/download/v0.5.0-legacy.1/HKMP-Legacy-1.4-v0.5.0-legacy.1.zip)

The ZIP contains `HKMP.dll` and the English and Chinese README files.

## Features

- Online player presence, movement and actions in the same room
- PvP with configurable nail, spell and charm damage
- PvP body-contact damage and teams
- Player skins, names and map sharing
- Player movement, animation and combat-effect synchronization
- Built-in host mode: one player runs the server while playing

**Release status:** experimental pre-release. Build, loading, two-client connection, same-scene spawning and PvP setting synchronization have been verified. Long play sessions and live PvP combat still need broader testing.

**Current Boss limitation:** HKMP 0.5.0 does not yet synchronize ordinary enemies or Boss health, phases, hits and damage. Enemies remain tied to each player's save. If you have already defeated a Boss, you cannot currently join or damage that Boss on a friend's save. Co-op Boss support still requires further porting.

## Supported game

- Hollow Knight **1.4.3.2**
- **32-bit GOG build**
- Hollow Knight Modding API **1.4.3.2-60**

Other 1.4.x builds, the 64-bit 1.5 branch and Hollow Knight: Silksong are not supported.

## Install

Back up your save folder before installing:

```text
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight
```

1. Download the Windows package from [Modding API 1.4.3.2-60](https://github.com/hk-modding/api/releases/tag/1.4.3.2-60).
2. Extract its `hollow_knight_Data` folder into your game folder, allowing it to replace `hollow_knight_Data\Managed\Assembly-CSharp.dll`.
3. Open the release ZIP above and copy `HKMP.dll` to:

   ```text
   <Game folder>\hollow_knight_Data\Managed\Mods\HKMP.dll
   ```

4. Start the game and load a save. The multiplayer panel appears on the right side of the pause menu.

### Recommended launch option

The legacy 32-bit game may fail to reserve its 1 GB heap on modern systems. If the game closes with `OutOfMemoryException` in `output_log.txt`, add the built-in argument:

```text
-noheap
```

For example, make a shortcut whose target is:

```text
"D:\Hollow Knight\GOG Games\Hollow Knight\hollow_knight.exe" -noheap
```

## Play with a friend

Both players must install Modding API `1.4.3.2-60` and the same version of `HKMP.dll`.

### 1. Host a game

1. Load a save and pause the game.
2. In the HKMP panel under **Host**, enter a port such as `22000` and press **Start**.
3. Press **Connect** in the **Join** section with:

   - Address: `127.0.0.1`
   - Port: the same port, for example `22000`
   - Username: your name

   **Start only launches the server.** The host must also connect locally to appear as a player.

### 2. Join from the other PC

In the HKMP panel under **Join**, enter the host's IP address, the same port and a username, then press **Connect**.

For a quick test, the guest can use the host's LAN IP while both PCs are on the same Wi-Fi.

## Different Wi-Fi or different locations

The legacy HKMP protocol uses **TCP and UDP on the same port**. If the two PCs are not on the same LAN:

- **Recommended:** install Tailscale or ZeroTier on both PCs. The host connects locally to `127.0.0.1:22000`; the guest connects to the host's virtual IP on port `22000`.
- **Alternative:** forward both TCP and UDP port `22000` on the host's router and give the guest the host's public IP.

Use a private VPN or trusted LAN. HKMP 0.5.0 uses an unencrypted legacy protocol without account authentication; do not expose the port to the public Internet.

## Enable PvP

PvP is off by default.

1. The host opens **Settings** in the HKMP panel.
2. Enable **PvP**.
3. Optionally enable **body damage**, choose whether teams are allowed, and adjust damage values for nail attacks, spells, Nail Arts and charms.
4. Save and start the server again if the settings do not apply to an existing session.

Leave PvP disabled for normal co-op Boss fights.

## Troubleshooting

**Run the read-only diagnostic**

Start the modded game, load a save, and pause it. From a source checkout run:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\diagnose.ps1
```

If you extracted the release ZIP, `diagnose.ps1` is in the same folder:

```powershell
powershell -ExecutionPolicy Bypass -File .\diagnose.ps1
```

The script detects the running game and checks the EXE, Modding API-patched `Assembly-CSharp.dll`, `Mods\HKMP.dll`, enabled state, Right Alt binding, and current `ModLog.txt`. It does not modify any files. To check a game that is not running, pass `-GameDir "D:\path\to\Hollow Knight"`.

**HKMP does not appear**

- Confirm `HKMP.dll` is directly inside `hollow_knight_Data\Managed\Mods`.
- Confirm the game uses the patched `Assembly-CSharp.dll` from Modding API `1.4.3.2-60`.
- Check `%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\ModLog.txt` for `HKMP - MOD` and `Initializing`.

**The game closes at startup**

- Look for `OutOfMemoryException` and launch with `-noheap`.
**Connection failed**

- The host must press **Start**, and the same port must be open for both TCP and UDP.
- The host must press **Connect** to `127.0.0.1` to join their own room as a player.
- With Tailscale or ZeroTier, confirm both PCs show the same virtual network and use the host's virtual IP, not `127.0.0.1`, on the guest.
- Allow `hollow_knight.exe` through Windows Firewall on private networks.

**Only one player is visible**

- The host has started the server but has not joined it yet. Connect locally as described above.
- Both players should be in the same game scene before expecting to see each other.

## Credits and license

Based on HKMP `v0.5.0`. This fork is distributed under GPL-3.0; see [LICENSE](LICENSE) and [NOTICE.md](NOTICE.md).

Development, build and contribution details are in [CONTRIBUTING.md](CONTRIBUTING.md).

