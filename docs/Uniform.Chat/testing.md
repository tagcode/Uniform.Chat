---
title: Testing
uid: Uniform.Matrix.Testing.Article
---
# Testing

**xUnit v3** runs on Microsoft.Testing.Platform, enabled in `global.json`. The same file pins the newest .NET 10 SDK, as a newer SDK on a build machine, such as .NET 11 on GitHub's runners, would run instead, and .NET 11's `dotnet test` stops to ask which device to run the Android app on.

```bash
dotnet test                                         # all tests
dotnet test -- --filter-not-trait "Category=Live"   # without the tests against a real server
```

## Test projects

| Project | Covers |
|---|---|
| `Uniform.Matrix.Protocol.Tests` | API records, canonical JSON, links, discovery and `MatrixClient`, against `StubHandler`, which records requests and returns canned responses; live tests against a real server |
| `Uniform.Matrix.Protocol.Crypto.Tests` | Olm, Megolm and `OlmMachine`; differential tests against native vodozemac; live encryption and recovery |
| `Uniform.Matrix.Protocol.Server.Tests` | Event format, authorization rules, state resolution, room version 12, push rules, server ACLs, DNS SRV |
| `Uniform.Matrix.Server.Tests` | The server through its own client, in memory; see [Testing the server](xref:Uniform.Matrix.Server.Testing.Article) |
| `Uniform.Matrix.Hosting.Tests` | Settings, log files, app directories and version, plural rules, image orientation |
| `Uniform.Matrix.Client.Tests` | Room state, stores, the encryption store, services, rich text, event lines, translations |
| `Uniform.Matrix.Audio.Tests` | Opus voice, audio file decoding and playback, speakers, PipeWire, ring tones |
| `Uniform.Matrix.Video.Tests` | The VP8 decoder against libvpx's test vectors, the encoder, frames, WebM |
| `Uniform.Stun.Tests`, `Uniform.Turn.Tests` | STUN and TURN clients against a fake server, and the TURN server and its hosting |
| `Uniform.Matrix.WebRtc.Tests` | SDP, ICE, DTLS, SRTP, RTP and peer connections, also against Chromium |
| `Uniform.MatrixRtc.Tests` | Frame encryption, the authorization service and its hosting, delayed leaves, the protocol, SFU rooms |
| `Uniform.Matrix.Calls.Tests` | Voice and video calls, and ring expiry, with fake audio |
| `Uniform.Chat.Terminal.Tests` | Options, the message log, image previews, dropped files, formatting, translations |
| `Uniform.Chat.Avalonia.Tests` | View models against the in-memory server, rendered headless |
| `Uniform.Chat.Desktop.Tests` | Video playback and cameras |
| `Uniform.Chat.Server.Tests` | The built-in MatrixRTC service, calls through it, and `manage` |
| `Uniform.Matrix.Docs.Tests` | Front matter of the documentation, the settings tables against the code, and third-party notices |

`tests/Shared` has helpers linked into several projects: photos with Exif orientation, and the translation checks.

## Live tests

**`Category=Live`** tests log in to a real homeserver with the accounts in `testclient.txt` at the repository root, which share one password; without the file they are skipped:

```text
@localpart:server
@localpart2:server
@localpart3:server
password: ...
```

Most use the first account. `LiveSecurityTests` use the second and third: the first run sets up cross-signing, key backup and a recovery key on them, and saves the recovery keys in `testclient-recovery.txt` (user ID, tab, key); later runs recover with those keys. Both files are in `.gitignore`. Every live test logs out at the end, so no stale devices are left, and verification requests name the test device, so the account's other sessions are not asked.

## Encryption

**`OlmTests`** round-trip and tamper with the managed Olm and Megolm. `OracleTests` compare them with native vodozemac: messages, out-of-order delivery, Megolm ratchet positions up to 2^32 − 1, backup encryption, SAS, and pickles in both directions. In protocol tests several [`OlmMachine`](xref:Uniform.Matrix.Protocol.Crypto.OlmMachine)s talk through `FakeKeyServer`, an in-memory stand-in for the key, cross-signing, account data, backup and to-device endpoints; `SecurityTests` cover recovery on a new device, key forwarding between own devices, and SAS verification. `Uniform.Matrix.Server.Tests` run the same flows against the in-memory server, with no accounts.

**The native oracle** is vodozemac built from Rust into `vodozemac_ffi`; the apps need no native code. Without it `OracleTests` are skipped:

```bash
# Once: Rust in your home directory, the version of native/vodozemac-ffi/rust-toolchain.toml
curl -sSf https://sh.rustup.rs | sh -s -- -y --no-modify-path --profile minimal --default-toolchain 1.99.0

# Build for this machine
native/build.sh
```

The library lands in `tests/Uniform.Matrix.Protocol.Crypto.Tests/runtimes/<rid>/native/`, which is not in git.

## Avalonia

**Avalonia's headless platform** with Skia rendering runs `Uniform.Chat.Avalonia.Tests` without a display. `UNIFORM_MATRIX_SCREENSHOTS` names a folder to save the rendered chat window in. The project pins xUnit v3 3.2, as `Avalonia.Headless.XUnit` 12 does not run on xUnit 4.
