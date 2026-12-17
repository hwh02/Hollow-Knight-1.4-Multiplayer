# HKMP Legacy 1.4

**English** | [简体中文](README.zh-CN.md)

Unofficial legacy fork of [HKMP](https://github.com/Extremelyd1/HKMP) for **Hollow Knight 1.4.3.2 (32-bit GOG build)**. It keeps the early HKMP multiplayer core, including PvP and teams, and rebuilds it against the community Modding API release `1.4.3.2-60`.

> This project is not affiliated with or endorsed by Team Cherry, GOG, or the current HKMP maintainers. No Hollow Knight game files are included.

## Status

| Item | Result |
| --- | --- |
| Build against Modding API `1.4.3.2-60` | Passed, 0 warnings / 0 errors |
| Load on GOG Hollow Knight `1.4.3.2`, 32-bit | Passed |
| Two isolated clients, host + guest handshake | Passed on Windows 11 |
| Both clients enter `Ruins2_08` and spawn the remote player | Passed |
| Server game setting `IsPvpEnabled` propagates to both clients | Passed |
| Long-session, scene-transition, Boss and PvP damage soak test | Not yet completed |

This is an experimental compatibility port. The inherited HKMP 0.5.0 code already contains player combat, projectile/effect synchronization, PvP damage values, body damage and teams. PvP is disabled by default; the host enables it under the server settings before or during a session.

## Requirements

- A legally obtained Hollow Knight **1.4.3.2 32-bit GOG** installation.
- [Hollow Knight Modding API release `1.4.3.2-60`](https://github.com/hk-modding/api/releases/tag/1.4.3.2-60), Windows package.
- To build from source: the .NET 8 SDK.
- For Internet play: a trusted virtual LAN such as Tailscale or ZeroTier, or port forwarding for **both TCP and UDP** on the chosen port.

The Steam `1.4.3.2` beta was not tested. Other 1.4.x builds and every 1.5.x build are unsupported.

## Install

Back up both the game and the save directory first:

```text
%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight
```

Use a separate copy of the game while testing.

1. Extract the Windows package for Modding API `1.4.3.2-60`.
2. Merge its `hollow_knight_Data` directory into the game directory. This replaces `hollow_knight_Data\Managed\Assembly-CSharp.dll` with the API-patched assembly. Keep a backup of the original DLL.
3. Copy the release `HKMP.dll` to:

   ```text
   <Game>\hollow_knight_Data\Managed\Mods\HKMP.dll
   ```

4. Start `hollow_knight.exe`. `ModLog.txt` should contain `HKMP - MOD`, `Initializing`, and `Scene changed ... Menu_Title`.

If the 32-bit build exits with `OutOfMemoryException` in `GameManager.SetHeapSize`, add the game's built-in `-noheap` argument to the shortcut or launch command:

```powershell
.\hollow_knight.exe -noheap
```

## Multiplayer

1. Load a save and pause the game.
2. Open the HKMP panel on the right side of the pause menu.
3. Under **Host**, enter a port such as `22000` and press **Start**.
4. In HKMP 0.5.0, **Start only starts the server**. The host becomes a visible player only after also joining it under **Join** with address `127.0.0.1`, the same port, and a username.
5. The guest enters the host's reachable IP and port under **Join**, enters a username, and presses **Connect**.

The same port must be reachable over **TCP and UDP**:

- LAN: use the host's LAN address.
- Different Wi-Fi / Internet: put both PCs on Tailscale or ZeroTier and use the host's virtual IP. This is the recommended setup because it avoids router port forwarding and keeps the legacy protocol off the public Internet.
- With port forwarding: forward both TCP and UDP from the router to the host PC and enter its public IP.

For PvP, the host opens **Settings**, enables **PvP**, optionally enables **body damage**, adjusts the per-weapon damage values, saves, and clicks **Start** again if needed. Co-op uses the same session with PvP left off.

## Security warning

The inherited HKMP 0.5.0 protocol uses unencrypted TCP and UDP and has no account authentication. Use it only with friends on a trusted LAN or private VPN. Do not expose the port directly to the public Internet. See [SECURITY.md](SECURITY.md).

## Build

Install the Modding API into the copy you will build against, then run:

```powershell
./scripts/build.ps1 `
  -ManagedDir "D:\Hollow Knight Legacy\hollow_knight_Data\Managed" `
  -ModsDirectory "D:\Hollow Knight Legacy\hollow_knight_Data\Managed\Mods"
```

Equivalent direct command:

```powershell
dotnet build .\HKMP\HKMP.csproj -c Release `
  -p:HollowKnightManagedDir="D:\Hollow Knight Legacy\hollow_knight_Data\Managed" `
  -p:ModsDirectory="D:\Hollow Knight Legacy\hollow_knight_Data\Managed\Mods"
```

Proprietary game and API assemblies are never committed. `HollowKnightManagedDir` must point to a game copy carrying the patched `Assembly-CSharp.dll` from API `1.4.3.2-60`.

## Automated smoke-test hooks

The following optional variables are inert unless set. They make a two-instance test reproducible:

| Variable | Meaning |
| --- | --- |
| `HKMP_LEGACY_AUTOLOAD_SLOT=1` | Load save slot 1 after the title screen appears |
| `HKMP_LEGACY_AUTOHOST_PORT=22000` | Start the embedded server |
| `HKMP_LEGACY_AUTOJOIN=127.0.0.1\|22000\|Host` | Join after a gameplay scene is active |
| `HKMP_LEGACY_AUTOPVP=1` | Enable PvP in the test server settings |

To run two clients on one Windows desktop, give the test copies separate ModLog files. The stock Modding API uses one exclusive `ModLog.txt` path and cannot run two instances under the same Windows profile unchanged. [docs/TESTING.md](docs/TESTING.md) records the exact verification performed.

## Publish your fork

This checkout is already initialized on branch `main` with the source staged. Set a repository-local Git identity, commit, then add your own GitHub repository as `origin`:

```powershell
git config --local user.name "Your Name"
git config --local user.email "YOUR_ID+YOUR_USERNAME@users.noreply.github.com"
git commit -m "Initial HKMP Legacy 1.4 port"
git remote add origin https://github.com/YOUR_USERNAME/HKMP-Legacy-1.4.git
git push -u origin main
```

The all-zero `user.email` is replaced by GitHub's noreply address from **GitHub Settings → Emails**. If the repository files were downloaded without `.git`, run `git init -b main`, `git add .`, and then the commands above.

Do not add the Hollow Knight game directory, Modding API assemblies, saves, or installer files to the repository. This project is ready to publish as a **pre-release**; community testing should precede a stable release.

## Origin and license

Based on HKMP tag [`v0.5.0`](https://github.com/Extremelyd1/HKMP/tree/v0.5.0), whose repository license at that tag is **GNU GPL v3.0**. This fork remains under GPL-3.0. See [LICENSE](LICENSE), [NOTICE.md](NOTICE.md), and [CHANGELOG.md](CHANGELOG.md).

