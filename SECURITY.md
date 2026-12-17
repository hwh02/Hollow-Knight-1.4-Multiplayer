# Security policy

## Supported state

`Hollow-Knight-1.4-Multiplayer` is an unofficial experimental port of HKMP 0.5.0. It is suitable only for trusted private sessions.

## Known transport limitations

- Gameplay traffic uses the legacy unencrypted TCP + UDP protocol.
- There is no account authentication, encryption, replay protection, rate limiting for gameplay packets, or hardened public-server boundary.
- The server binds all interfaces on the selected TCP and UDP port.
- A malicious client on the same reachable network may be able to crash or disrupt a session or impersonate another username.

Use Tailscale, ZeroTier, or another private VPN. Restrict the chosen port with the operating-system firewall. Do not expose it through a public VPS or router port forward unless you accept that trusted friends are effectively on the same local network as the host process.

There is no encrypted-transport claim for this release. A future release should replace the legacy transport with an authenticated DTLS design before supporting untrusted public sessions.

## Reporting

Do not publish working exploit details in a public issue. Open a minimal private report to the repository owner after publication, including the affected version, reproduction steps, and impact.

