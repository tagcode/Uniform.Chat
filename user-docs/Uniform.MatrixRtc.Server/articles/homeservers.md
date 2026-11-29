---
title: Homeservers
uid: Uniform.MatrixRtc.Server.Homeservers.Article
---
# Homeservers

**Apps** find the service through their homeserver, which announces it as a MatrixRTC focus: the address the reverse proxy serves, such as `https://example.org/livekit/jwt`.

## Synapse

**`/.well-known/matrix/client`** of your domain, which your web server usually serves for Synapse, names the focus:

```json
{
  "m.homeserver": { "base_url": "https://matrix.example.org" },
  "org.matrix.msc4143.rtc_foci": [
    { "type": "livekit", "livekit_service_url": "https://example.org/livekit/jwt" }
  ]
}
```

## Uniform Chat Server

**`Calls:MatrixRtcServiceUrl`** points Uniform Chat Server at a separate service, in place of its built-in one:

```json
{
  "Calls": {
    "MatrixRtcServiceUrl": "https://example.org/livekit/jwt"
  }
}
```

## Users of other homeservers

**`MatrixRtc:FullAccessHomeservers`** lists the homeservers whose users start calls. Users of other homeservers can join a call one of them started, but only to watch and listen, unless their servers are listed too, or `*`.

This service doesn't know who is in which room, so it gives a token to any verified user who asks for a room's call, as lk-jwt-service does. In encrypted rooms an outsider receives only encrypted media, as the apps send the call's keys to its members only. The service built into Uniform Chat Server also checks that the user is joined to the room.

## Leaving calls

**A call app** that disappears without hanging up, such as when its phone loses the network, has its call membership ended by its homeserver after a delay. Apps such as Element X hand that delayed leave to this service, which ends the membership as soon as the SFU no longer sees the app; the apps then renew it far less often, saving battery.

For this the service calls the homeserver of each such member, at the `https://` address its `/.well-known/matrix/client` names, so let it reach your homeservers on port 443.
