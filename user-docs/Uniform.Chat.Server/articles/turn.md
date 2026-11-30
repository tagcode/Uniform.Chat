---
title: Calls through firewalls
uid: Uniform.Chat.Server.Turn.Article
---
# Calls through firewalls

**Direct calls** between two devices fail on many networks: mobile networks, office firewalls and some home routers block such traffic, and the call connects but nobody hears anything. A TURN server relays such calls. The server has one built in, which your users' calls use as soon as it is on. Element X and other apps that call through Element Call use a LiveKit server instead; see [Video calls in Element X](xref:Uniform.Chat.Server.MatrixRtc.Article).

## Turning it on

**These ports** must be reachable from the internet; behind a home router, forward them to the server's computer:

| Port | Protocol | Use |
|---|---|---|
| 3478 | UDP and TCP | STUN and TURN, `Turn:Port` |
| 49152–65535 | UDP | Relayed calls, `Turn:MinRelayPort` to `Turn:MaxRelayPort` |
| 5349, if set | TCP | TURN over TLS, `Turn:TlsPort` |

Each call uses one or two relay ports, so a smaller range, easier to forward, suits a small server:

```bash
./uniform-chat-server --Turn:Enabled=true --Turn:MinRelayPort=50000 --Turn:MaxRelayPort=50099
```

The server then hands every call credentials for its TURN server, at the host name of `Server:PublicBaseUrl`. Relayed calls are sent to `Turn:ExternalAddress`, which is looked up from that host name when not set; that is right when the name points at your router. Set it when the name points elsewhere, such as at a proxy on another machine:

```bash
./uniform-chat-server --Turn:Enabled=true --Turn:ExternalAddress=203.0.113.5
```

The log tells where it listens. When a setting is wrong, the log says so, and the homeserver runs on without the TURN server.

```text
TURN server listening on udp 0.0.0.0:3478, tcp 0.0.0.0:3478, relaying from 203.0.113.5 ports 50000-50099
```

## Changing addresses

**Home connections** get a new public address now and then, such as when the router renews its DHCP lease or restarts. The server checks every minute, and whenever the computer's own addresses change; a host name in `Turn:ExternalAddress`, as of a dynamic DNS service, is resolved again then. Relays made after a change get the new address. Calls going on at the change break, as the old address no longer reaches your router, and the apps connect them again.

A dynamic DNS name can lag behind a change. `Turn:ExternalAddress=stun:stun.example.org:3478` asks a STUN server you trust instead, which sees the new address at once.

Listening on `0.0.0.0`, the default, the server also starts listening on a new address of the computer, and stops on one that is gone.

## Over TLS

**TURN over TLS** gets through networks that let only web traffic through, especially on port 443 when nothing else uses that port on the address:

```bash
./uniform-chat-server --Turn:Enabled=true --Turn:TlsPort=5349
```

It uses the certificate of `Turn:CertificatePath` and `Turn:KeyPath`, or else of `Tls:CertificatePath` and `Tls:KeyPath`. A renewed certificate is used without a restart.

## Safety

**Only your users** can use the relay: each call gets credentials that expire after `Calls:TurnUserLifetime`. The server refuses to relay to private, loopback and link-local addresses, so nobody reaches your local network through it, and limits the relays of each user and of the whole server. `Turn:AllowedPeers` lets calls reach chosen private addresses anyway, such as when the users of a local network call each other through it.

## Another TURN server

**coturn**, or [`uniform-stun-server`](xref:Uniform.Stun.Server.Article), the standalone TURN server of this project, replaces the built-in one: leave `Turn:Enabled` off, and set `Calls:TurnUris` and `Calls:TurnSharedSecret`. The secret must be the same on both servers: coturn's `static-auth-secret`, or `Turn:SharedSecrets` of `uniform-stun-server`.
