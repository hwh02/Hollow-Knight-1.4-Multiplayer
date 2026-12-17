# Changelog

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

- Ordinary enemies and Bosses are not synchronized by the v0.5.0 base. The experimental entity hook is disabled, and player projectiles/attacks are visual or PvP-only rather than damage to another client's enemies.
- Each player's world progression, Geo, Shade and Boss defeat state remain tied to that player's save.
- The inherited TCP/UDP protocol is unencrypted and has no account authentication; use only with trusted players on a private VPN.

