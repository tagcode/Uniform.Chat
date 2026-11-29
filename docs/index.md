---
title: Uniform.Matrix
uid: Uniform.Matrix.Home.Article
---
# Uniform.Matrix

**.NET 10** libraries and applications for the [Matrix](https://spec.matrix.org/latest/) chat protocol. Every library is a NuGet package; the `Uniform.Chat.*` projects are the apps.

| Layer | Project | Contents |
|---|---|---|
| Protocol | [`Uniform.Matrix.Protocol.Core`](xref:Uniform.Matrix.Protocol.Core.Article) | Spec types shared by clients and servers: identifiers, events, API records, canonical JSON |
|  | [`Uniform.Matrix.Protocol.Client`](xref:Uniform.Matrix.Protocol.Client.Article) | HTTP client of the Client-Server API |
|  | [`Uniform.Matrix.Protocol.Crypto`](xref:Uniform.Matrix.Protocol.Crypto.Article) | End-to-end encryption in pure .NET: Olm, Megolm, cross-signing, secret storage, key backup, SAS |
|  | [`Uniform.Matrix.Protocol.Server`](xref:Uniform.Matrix.Protocol.Server.Article) | Homeserver protocol without storage: room versions 10–12, event format, signing, authorization rules |
| Hosting | [`Uniform.Matrix.Hosting`](xref:Uniform.Matrix.Hosting.Article) | Settings layers, option catalog and editor, session logs, languages, image orientation |
|  | [`Uniform.Matrix.Gui.Terminal`](xref:Uniform.Matrix.Gui.Terminal.Article) | Terminal.Gui settings window, log window and dialogs |
| Media and calls | [`Uniform.Matrix.Audio`](xref:Uniform.Matrix.Audio.Article) | Microphone and speaker, Opus, and audio files |
|  | [`Uniform.Matrix.Video`](xref:Uniform.Matrix.Video.Article) | VP8 decoder and encoder, WebM reader |
|  | [`Uniform.Stun.Protocol`](xref:Uniform.Stun.Protocol.Article) | STUN and TURN messages and credentials |
|  | [`Uniform.Stun`](xref:Uniform.Stun.Article) | STUN and TURN clients |
|  | [`Uniform.Matrix.WebRtc`](xref:Uniform.Matrix.WebRtc.Article) | WebRTC subset of 1:1 calls: ICE, DTLS-SRTP, RTP, SDP |
|  | [`Uniform.MatrixRtc.Protocol`](xref:Uniform.MatrixRtc.Protocol.Article) | SFU signalling and tokens, MatrixRTC names and authorization messages |
|  | [`Uniform.MatrixRtc`](xref:Uniform.MatrixRtc.Article) | SFU client with frame encryption, and clients of the SFU's and authorization services |
|  | [`Uniform.Matrix.Calls`](xref:Uniform.Matrix.Calls.Article) | 1:1 voice and video calls, MatrixRTC and legacy |
| Client apps | [`Uniform.Matrix.Client`](xref:Uniform.Matrix.Client.Article) | Headless client engine with local SQLite storage: session, sync, outbox, media, encryption, room state |
|  | [`Uniform.Chat.Terminal`](xref:Uniform.Chat.Terminal.Article) | Terminal client |
|  | [`Uniform.Chat.Avalonia`](xref:Uniform.Chat.Avalonia.Article) | Graphical app shared by desktop and Android |
|  | [`Uniform.Chat.Desktop`](xref:Uniform.Chat.Desktop.Article) | Windows and Linux entry point |
|  | [`Uniform.Chat.Android`](xref:Uniform.Chat.Android.Article) | Android entry point |
| Servers | [`Uniform.Matrix.Server`](xref:Uniform.Matrix.Server.Article) | Homeserver engine on ASP.NET Core and SQLite |
|  | [`Uniform.Chat.Server`](xref:Uniform.Chat.Server.Article) | Homeserver app, with or without the dashboard |
|  | [`Uniform.Turn`](xref:Uniform.Turn.Article) | STUN and TURN server |
|  | [`Uniform.Stun.Hosting`](xref:Uniform.Stun.Hosting.Article) | The TURN server in a .NET host |
|  | [`Uniform.Stun.Server`](xref:Uniform.Stun.Server.Article) | Standalone STUN and TURN server |
|  | [`Uniform.MatrixRtc.Authorization`](xref:Uniform.MatrixRtc.Authorization.Article) | MatrixRTC authorization service, like lk-jwt-service |
|  | [`Uniform.MatrixRtc.Hosting`](xref:Uniform.MatrixRtc.Hosting.Article) | The authorization service in ASP.NET |
|  | [`Uniform.MatrixRtc.Server`](xref:Uniform.MatrixRtc.Server.Article) | Standalone MatrixRTC authorization server |

[Building](xref:Uniform.Matrix.Building.Article), [Testing](xref:Uniform.Matrix.Testing.Article), [Localization](xref:Uniform.Matrix.Localization.Article) and [Documentation](xref:Uniform.Matrix.Documentation.Article) cover the whole solution; the [API reference](api/index.md) is generated from the XML doc comments.

## Dependencies

**Dependencies point down**: the protocol libraries know nothing of storage, hosting or user interfaces, and none of the libraries knows an app.

```text
Uniform.Chat.Desktop, Uniform.Chat.Android ──► Uniform.Chat.Avalonia ──► Uniform.Matrix.Calls
Uniform.Chat.Terminal ──► Uniform.Matrix.Calls, Uniform.Matrix.Gui.Terminal ──► Uniform.Matrix.Hosting

Uniform.Matrix.Calls ──► Uniform.Matrix.Audio, Uniform.Matrix.Video
  ├──► Uniform.MatrixRtc ──► Uniform.MatrixRtc.Protocol
  │      └──► Uniform.Matrix.WebRtc ──► Uniform.Stun ──► Uniform.Stun.Protocol
  └──► Uniform.Matrix.Client ──► Uniform.Matrix.Hosting
         ├──► Uniform.Matrix.Protocol.Client ──► Uniform.Matrix.Protocol.Core
         └──► Uniform.Matrix.Protocol.Crypto ──► Uniform.Matrix.Protocol.Core
```

```text
Uniform.Chat.Server ──► Uniform.Matrix.Server ──► Uniform.Matrix.Protocol.Server ──► Uniform.Matrix.Protocol.Crypto
    │                      └► Uniform.Stun.Protocol, Uniform.Matrix.Hosting
    ├► Uniform.Stun.Hosting ──► Uniform.Turn, Uniform.Stun
    ├► Uniform.MatrixRtc.Hosting ──► Uniform.MatrixRtc.Authorization ──► Uniform.MatrixRtc
    └► Uniform.Matrix.Gui.Terminal, Uniform.Matrix.Protocol.Client
Uniform.Stun.Server ──► Uniform.Stun.Hosting
Uniform.MatrixRtc.Server ──► Uniform.MatrixRtc.Hosting
```

The server checks key signatures with Crypto, and its settings and log windows are the client's, from Gui.Terminal.

## Repository

| Folder | Contents |
|---|---|
| `src/` | One folder per project, named as the project |
| `tests/` | One test project per tested project; `Shared/` has helpers linked into several |
| `docs/` | This site: one folder per project under `Uniform.Chat/`, and the generated API reference in `api/` |
| `user-docs/` | The user guides; see [Documentation](xref:Uniform.Matrix.Documentation.Article) |
| `theme/` | Changes to DocFX's `statictoc` template, for all sites |
| `packaging/linux/` | The Debian packages and the apt index |
| `fastlane/`, `fdroid/` | The Android store listing and the F-Droid entry |
| `native/` | vodozemac for the tests' encryption oracle |
| `tools/` | `ThirdPartyNotices.cs`, which writes the licences of bundled packages |
| `LICENSES/`, `THIRD-PARTY-NOTICES.md` | Licence texts, and the attribution of ported code and bundled packages |
