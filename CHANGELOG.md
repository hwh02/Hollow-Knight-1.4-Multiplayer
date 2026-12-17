# Changelog

## 0.5.0-legacy.2

- Renamed the project presentation to **Hollow Knight 1.4 Multiplayer** while keeping HKMP v0.5.0 attribution and GPL-3.0 licensing.
- Localized the in-game connection, client settings, server settings and status messages into Simplified Chinese.
- Prefer the game's bundled `NotoSerifCJKsc-Regular` / CJK TextMeshPro fonts for the localized panel, with the original Trajan fonts as fallback.
- Expanded the UDP acknowledgement field from 32 to 64 bits and tuned send/congestion thresholds for private VPN links with higher jitter.
- Lowered routine packet-RTT expiration messages from info to debug to reduce log noise during unstable connections.
- Kept the experimental False Knight entity hook disabled; this release still does not claim Boss or ordinary-enemy synchronization.
- Compiles with zero warnings and zero errors against Modding API `1.4.3.2-60`.

**Protocol note:** the `legacy.2` UDP acknowledgement header is not compatible with `legacy.1`. Every player in a session must use the same release.

The feature set integrated into `legacy.2` was exercised with a local two-instance smoke test before the final version metadata bump: host/guest connection, same-scene player spawning, PvP setting propagation and Chinese UI font loading were observed. Long-running play, live PvP damage, WAN stability and Boss synchronization remain untested or unsupported.

## 0.5.0-legacy.1

- Forked upstream HKMP `v0.5.0` (GPL-3.0).
- Rebuilt against the Hollow Knight Modding API `1.4.3.2-60` assembly and the 32-bit GOG 1.4.3.2 Unity references.
- Replaced hard-coded `lib\*.dll` reference paths with the `HollowKnightManagedDir` MSBuild property.
- Added the .NET Framework 3.5 reference-assembly NuGet package so the project builds with modern `dotnet build`.
- Added optional `ModsDirectory` output copying.
- Added inert `HKMP_LEGACY_AUTO*` environment hooks for repeatable two-instance smoke tests.
- Delayed the first UDP update by 150 ms after TCP connect to avoid the legacy accept/register race that could drop the initial `HelloServer` update.
- Updated assembly metadata and exposed mod version to `0.5.0-legacy.1`.
- Verified compile, load, host/guest handshake, same-scene remote-player spawning, and PvP setting propagation.

## Known limitations

- Ordinary enemies and Bosses are not synchronized by the v0.5.0 base. The experimental entity hook remains disabled, and player projectiles/attacks are visual or PvP-only rather than damage to another client's enemies.
- Each player's world progression, Geo, Shade and Boss defeat state remain tied to that player's save.
- The inherited TCP/UDP protocol is unencrypted and has no account authentication; use only with trusted players on a private VPN.

