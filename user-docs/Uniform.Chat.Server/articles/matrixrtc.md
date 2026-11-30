---
title: Video calls in Element X
uid: Uniform.Chat.Server.MatrixRtc.Article
---
# Video calls in Element X

**Element X**, Element Call and other MatrixRTC apps don't call each other directly: they all join a room on a LiveKit server, a media server that forwards everyone's audio and video. To join, an app gets an SFU token from the homeserver's authorization service, proving who it is with a Matrix OpenID token. The homeserver has that service built in; you run LiveKit next to it.

Uniform Chat's apps call this way too when the homeserver has a LiveKit server, so that Element X users can answer; without one, they call directly, see [Calls through firewalls](xref:Uniform.Chat.Server.Turn.Article).

## LiveKit server

**LiveKit**, a single program from [livekit.io](https://docs.livekit.io/home/self-hosting/local/), reads `livekit.yaml`, with an API key and a secret of at least 32 characters:

```yaml
port: 7880
rtc:
  tcp_port: 7881
  port_range_start: 50000
  port_range_end: 60000
  use_external_ip: true
keys:
  homeserver: a-long-random-secret-of-at-least-32-characters
room:
  auto_create: false
```

`auto_create: false` lets only your users start calls; the authorization service creates each call's room for them. Run it with `livekit-server --config livekit.yaml`.

If lk-jwt-service also uses this LiveKit, give it a key file of its own with just its key, as it reads only one key from the file.

These ports must be reachable from the internet; behind a home router, forward them to LiveKit's computer:

| Port | Protocol | Use |
|---|---|---|
| 443 | TCP | The apps' WebSocket, through a reverse proxy with a certificate, to LiveKit's 7880 |
| 7881 | TCP | Media over TCP, for networks that block UDP |
| 50000–60000 | UDP | Media |

The apps connect to `wss://`, so put a reverse proxy with a certificate in front of port 7880, at a name such as `livekit.example.org`. With Caddy:

```text
livekit.example.org {
    reverse_proxy localhost:7880
}
```

## Homeserver

**`MatrixRtc:Enabled`** turns the authorization service on, pointed at LiveKit. Keep the secret in the settings file or an environment variable, not on the command line:

```json
{
  "MatrixRtc": {
    "Enabled": true,
    "Url": "wss://livekit.example.org",
    "ApiKey": "homeserver",
    "ApiSecret": "a-long-random-secret-of-at-least-32-characters"
  }
}
```

The server reads its settings file only at start, so restart it after editing; the dashboard's **Apply** changes the running server at once.

The service is then at `/livekit/jwt` of `Server:PublicBaseUrl`, and the homeserver announces it to the apps. Only users joined to the call's room get in. Your users can start calls and send audio and video; users of other homeservers can join calls already going, but only to watch and listen, unless `MatrixRtc:FullAccessHomeservers` lists their servers. [Settings](xref:Uniform.Chat.Server.Settings.Article) lists every `MatrixRtc` setting.

A reverse proxy in front of the homeserver must pass `/livekit/jwt` to it as well; with the [nginx example](xref:Uniform.Chat.Server.Internet.Article#nginx), add it to the `location` line:

```nginx
location ~ ^/(_matrix|livekit/jwt|\.well-known/matrix)/ {
```

`https://example.org/livekit/jwt/healthz`, at your server's address, answers with an empty page and status 200 when the service is on, and 404 when it is off.

## Another service

**lk-jwt-service**, or a separate [`uniform-matrixrtc-server`](xref:Uniform.MatrixRtc.Server.Article), replaces the built-in service: leave `MatrixRtc:Enabled` off, and set `Calls:MatrixRtcServiceUrl` to its address, such as `https://example.org/livekit/jwt`, which the homeserver then announces.
