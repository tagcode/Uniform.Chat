# Uniform.MatrixRtc.Protocol

**Uniform.MatrixRtc.Protocol** has the messages of MatrixRTC calls through an SFU, in pure C#:

- The SFU's signalling messages, generated from [LiveKit's protocol](https://github.com/livekit/protocol).
- `AccessToken` and `VideoGrant`: the SFU's HS256 JWT, to sign and to check.
- `MatrixRtcNames`: the SFU room names and participant identities of MatrixRTC calls, as lk-jwt-service makes them.
- `TokenRequest`, `LegacySfuRequest` and `SfuResponse`: the JSON of the authorization service's `/get_token` and `/sfu/get`.

```bash
dotnet add package Uniform.MatrixRtc.Protocol
```

## Licence

`MIT AND Apache-2.0`: the signalling messages are generated from LiveKit's protocol definitions, Copyright 2023 LiveKit, Inc., under the Apache License 2.0. The licence and the [third-party notices](https://github.com/tagcode/Uniform.Chat/blob/main/THIRD-PARTY-NOTICES.md#livekit-protocol) are in the package.

## About

Part of [Uniform.Chat](https://github.com/tagcode/Uniform.Chat), a pure .NET implementation of the [Matrix specification](https://spec.matrix.org/latest/). It is an early pre-release: APIs may still change. More in the [developer guide](https://github.com/tagcode/Uniform.Chat/blob/main/docs/Uniform.Chat/Uniform.MatrixRtc.Protocol/index.md).
