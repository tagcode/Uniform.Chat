# Uniform.Stun.Protocol

**Uniform.Stun.Protocol** has STUN and TURN messages in pure C#, without sockets:

- `StunMessage`: parse and encode messages of [RFC 8489](https://www.rfc-editor.org/rfc/rfc8489) and [RFC 8656](https://www.rfc-editor.org/rfc/rfc8656), with MESSAGE-INTEGRITY and FINGERPRINT, and long-term credential keys.
- `StunAttributeTypes`, `StunErrorCodes`: the attribute types and error codes of STUN, TURN and ICE.
- `StunAddress`: XOR'ed address attributes.
- `ChannelData`: TURN channel data, and framing of STUN and channel data on TCP and TLS streams.
- `TurnCredentials`: time-limited TURN credentials from a shared secret, as Matrix homeservers and coturn's `use-auth-secret` use.

```bash
dotnet add package Uniform.Stun.Protocol
```

Time-limited credentials, as a homeserver hands them to a user for a day:

```csharp
(string username, string password) = TurnCredentials.Create(secret, "@alice:example.org", DateTimeOffset.UtcNow.AddDays(1));
```

The clients are in [Uniform.Stun](https://www.nuget.org/packages/Uniform.Stun), the TURN server in [Uniform.Turn](https://www.nuget.org/packages/Uniform.Turn).

## About

Part of [Uniform.Chat](https://github.com/tagcode/Uniform.Chat), a pure .NET implementation of the [Matrix specification](https://spec.matrix.org/latest/). It is an early pre-release: APIs may still change. More in the [developer guide](https://github.com/tagcode/Uniform.Chat/blob/main/docs/Uniform.Chat/Uniform.Stun.Protocol/index.md).
