# Uniform.Chat

**Uniform.Chat** is a pure .NET implementation of the [Matrix](https://spec.matrix.org/latest/) chat protocol: chat apps for Android, Windows, Linux and the terminal, a homeserver, servers for calls, and the class libraries they are built from, each usable on its own.

> [!NOTE]
> This is an early pre-release. Expect changes, and don't rely on it for important conversations yet.

## Desktop and Android app

**`Uniform.Chat.Desktop`** and **`Uniform.Chat.Android`** are one app, built with [Avalonia](https://avaloniaui.net): rooms, messages with replies, reactions and edits, files with image, audio and video players, voice and video calls, notifications, and end-to-end encryption with recovery and emoji verification.

![The desktop app](user-docs/Uniform.Chat.Desktop/images/desktop.png)

- User guides: [Desktop](user-docs/Uniform.Chat.Desktop/index.md), [Android](user-docs/Uniform.Chat.Android/index.md)
- Developer guide: [Uniform.Chat.Avalonia](docs/Uniform.Chat/Uniform.Chat.Avalonia/index.md)

## Terminal client

**`Uniform.Chat.Terminal`** is an irssi-style client: rooms, messages, files with image previews and audio, voice calls, room and server administration, and end-to-end encryption.

<pre>
 File  Room  View  Help
┌Rooms─────────────────┐┌General — Welcome to the general chat────────────┐┌Members (3)──────┐
│ 1  General (2)       ││12:01 &lt;alice&gt; hi all                             ││alice            │
│ 2 @bob               ││12:02 &lt;bob&gt; hello! this is a long message that   ││bob              │
│ 3 +Secret project    ││            wraps under the text                 ││carol            │
│                      ││12:02 -!- carol joined                           ││                 │
│                      ││12:03  * alice waves                             ││                 │
│                      ││12:04 &lt;you&gt; on my way  [sending…]                ││                 │
└──────────────────────┘└─────────────────────────────────────────────────┘└─────────────────┘
 hello everyone_
 F1 Help │ Ctrl+N Rooms │ Ctrl+O Join │ Ctrl+Q Quit │ Connected as @you:matrix.org   bob typing…
</pre>

- User guide: [Uniform Chat Terminal](user-docs/Uniform.Chat.Terminal/index.md)
- Developer guide: [Uniform.Chat.Terminal](docs/Uniform.Chat/Uniform.Chat.Terminal/index.md)

## Server

**`Uniform.Chat.Server`** is a homeserver, run with a dashboard in the terminal or as a service: accounts, rooms, sync, media with thumbnails, push, the room directory, the end-to-end encryption relay, and built-in TURN and MatrixRTC services for calls. Federation is being built and is off by default.

<pre>
┌Matrix server localhost───────────────────────────────────────────────────────────┐
│ File  Server                                                                     │
│ Listening:  http://localhost:8008                                                │
│ Uptime:     0:12:31                                                              │
│ Requests:   1520 answered, 3 in progress, 2 failed                               │
│ Accounts:   4 users, 3 rooms                                                     │
│                                                                                  │
│ Data:       /home/alice/.local/share/uniform-chat-server                         │
│ Log:        /home/alice/.local/share/uniform-chat-server/logs/2026-10-26…        │
│                                                                                  │
│ F9 or Alt+F for the menu; Server → Users to create accounts. Ctrl+Q stops it.    │
└──────────────────────────────────────────────────────────────────────────────────┘
</pre>

- User guide: [Uniform Chat Server](user-docs/Uniform.Chat.Server/index.md)
- Developer guide: [Uniform.Matrix.Server](docs/Uniform.Chat/Uniform.Matrix.Server/index.md)

## Call servers

The homeserver has both built in; these run them beside another homeserver, such as Synapse.

- **`uniform-stun-server`** relays calls between people whose networks block direct connections, with credentials from the homeserver's shared secret. [User guide](user-docs/Uniform.Stun.Server/index.md), [developer guide](docs/Uniform.Chat/Uniform.Turn/index.md).
- **`uniform-matrixrtc-server`** gives Element X, Element Call and other MatrixRTC apps tokens of a LiveKit server, after checking their users with their homeservers; it replaces lk-jwt-service. [User guide](user-docs/Uniform.MatrixRtc.Server/index.md), [developer guide](docs/Uniform.Chat/Uniform.MatrixRtc.Authorization/index.md).

## Libraries

| Package | Contents |
|---|---|
| [`Uniform.Matrix.Protocol.Core`](https://www.nuget.org/packages/Uniform.Matrix.Protocol.Core) | Spec types shared by clients and servers: identifiers, events, API records, canonical JSON |
| [`Uniform.Matrix.Protocol.Client`](https://www.nuget.org/packages/Uniform.Matrix.Protocol.Client) | HTTP client of the Client-Server API |
| [`Uniform.Matrix.Protocol.Crypto`](https://www.nuget.org/packages/Uniform.Matrix.Protocol.Crypto) | End-to-end encryption: Olm and Megolm (a port of [vodozemac](https://github.com/matrix-org/vodozemac)), cross-signing, secret storage, key backup, emoji verification |
| [`Uniform.Matrix.Protocol.Server`](https://www.nuget.org/packages/Uniform.Matrix.Protocol.Server) | Homeserver protocol: room versions, event format, signing, authorization rules |
| [`Uniform.Matrix.Server`](https://www.nuget.org/packages/Uniform.Matrix.Server) | Homeserver engine on ASP.NET Core and SQLite |
| [`Uniform.Matrix.Client`](https://www.nuget.org/packages/Uniform.Matrix.Client) | Client engine with local SQLite storage: sync, outbox, media cache, encryption, room state |
| [`Uniform.Matrix.Calls`](https://www.nuget.org/packages/Uniform.Matrix.Calls) | 1:1 voice and video calls, through an SFU as Element X makes them, or directly |
| [`Uniform.Matrix.WebRtc`](https://www.nuget.org/packages/Uniform.Matrix.WebRtc) | WebRTC subset for calls: ICE, DTLS-SRTP, RTP, Opus audio and VP8 video |
| [`Uniform.Matrix.Audio`](https://www.nuget.org/packages/Uniform.Matrix.Audio) | Voice frames and Opus for calls; playing WAV, MP3, FLAC, Ogg Opus and Ogg Vorbis |
| [`Uniform.Matrix.Video`](https://www.nuget.org/packages/Uniform.Matrix.Video) | VP8 decoder and encoder, and a WebM reader |
| [`Uniform.Matrix.Hosting`](https://www.nuget.org/packages/Uniform.Matrix.Hosting) | Settings and logging for .NET host applications |
| [`Uniform.Matrix.Gui.Terminal`](https://www.nuget.org/packages/Uniform.Matrix.Gui.Terminal) | Terminal.Gui settings window, log window and dialogs |
| [`Uniform.Stun.Protocol`](https://www.nuget.org/packages/Uniform.Stun.Protocol) | STUN and TURN messages, channel data and time-limited TURN credentials |
| [`Uniform.Stun`](https://www.nuget.org/packages/Uniform.Stun) | STUN and TURN clients |
| [`Uniform.Turn`](https://www.nuget.org/packages/Uniform.Turn) | STUN and TURN server: relaying over UDP, TCP and TLS, credentials, quotas, peer filtering |
| [`Uniform.Stun.Hosting`](https://www.nuget.org/packages/Uniform.Stun.Hosting) | The TURN server in a .NET host, with settings |
| [`Uniform.MatrixRtc.Protocol`](https://www.nuget.org/packages/Uniform.MatrixRtc.Protocol) | SFU signalling and access tokens, MatrixRTC room names and identities, the authorization service's messages |
| [`Uniform.MatrixRtc`](https://www.nuget.org/packages/Uniform.MatrixRtc) | SFU client with end-to-end encrypted frames, and clients of the SFU's room service and of MatrixRTC authorization services |
| [`Uniform.MatrixRtc.Authorization`](https://www.nuget.org/packages/Uniform.MatrixRtc.Authorization) | MatrixRTC authorization service like lk-jwt-service: OpenID verification over federation, SFU tokens |
| [`Uniform.MatrixRtc.Hosting`](https://www.nuget.org/packages/Uniform.MatrixRtc.Hosting) | The authorization service in ASP.NET, with settings and lk-jwt-service's endpoints |
| [`Uniform`](https://www.nuget.org/packages/Uniform) | One reference for the server packages: the homeserver engine and hosting, and the TURN server |

## Building

With the [.NET 10 SDK](https://dotnet.microsoft.com/download):

```bash
dotnet build Uniform.Chat.slnx
dotnet test --solution Uniform.Chat.slnx
dotnet run --project src/Uniform.Chat.Server
dotnet run --project src/Uniform.Chat.Terminal -- --Matrix:UserId=@alice:localhost --Matrix:Homeserver=http://localhost:8008
```

[Building](docs/Uniform.Chat/building.md), [Testing](docs/Uniform.Chat/testing.md) and [Documentation](docs/Uniform.Chat/documentation.md) tell more.

## License

[MIT](LICENSE), with code ported from others under their own licences; see [third-party notices](THIRD-PARTY-NOTICES.md):

- `Uniform.Matrix.Protocol.Crypto`: Olm and Megolm, from vodozemac, under the [Apache License 2.0](LICENSES/Apache-2.0.txt).
- `Uniform.Matrix.Video`: the VP8 decoder, from the reference decoder of RFC 6386, under the [BSD 3-clause licence](LICENSES/VP8-reference-decoder.txt).
- `Uniform.MatrixRtc.Protocol`: the signalling messages, generated from LiveKit's protocol, under the [Apache License 2.0](LICENSES/Apache-2.0.txt).
