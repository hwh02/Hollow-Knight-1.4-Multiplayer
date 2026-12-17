# Contributing

Thank you for helping maintain the 1.4.3.2 compatibility fork.

## Ground rules

- Keep the repository under **GPL-3.0**. Files derived from HKMP must retain upstream attribution and license terms.
- Never commit Hollow Knight executables, DLLs, assets, saves, installer files, account data, or ModLogs.
- Test against a separate game copy and back up the save directory before running integration tests.
- Keep changes focused and describe the game build, architecture, API version, and test evidence in the pull request.

## Development

1. Install Modding API `1.4.3.2-60` into a disposable GOG 1.4.3.2 copy.
2. Build with `scripts/build.ps1`.
3. Check that `ModLog.txt` contains no `Exception` or `[ERROR]` lines during the changed scenario.
4. Run a same-scene two-instance handshake test for networking changes.
5. Remove `bin/`, `obj/`, local references, logs, and test artifacts before committing.

Use four-space indentation and follow the naming and brace style of the surrounding code.

