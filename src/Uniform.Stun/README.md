# Uniform.Stun

**Uniform.Stun** has STUN and TURN clients in pure C#, on a UDP socket the caller owns and reads:

- `StunClient`: STUN transactions with the retransmissions of [RFC 8489](https://www.rfc-editor.org/rfc/rfc8489), such as Binding requests to learn the public address.
- `TurnClient`: allocates a relayed address on a TURN server, permits peers, binds channels, relays data both ways, and refreshes everything until disposed.
- `StunDiscovery`: the public address as a STUN server sees it, such as the router's behind NAT, on a socket of its own.

```bash
dotnet add package Uniform.Stun
```

```csharp
IPAddress? publicAddress = await StunDiscovery.GetPublicAddressAsync(new IPEndPoint(IPAddress.Parse("203.0.113.1"), 3478));
```

The messages are in [Uniform.Stun.Protocol](https://www.nuget.org/packages/Uniform.Stun.Protocol). [Uniform.Matrix.WebRtc](https://www.nuget.org/packages/Uniform.Matrix.WebRtc) uses these for ICE.

## About

Part of [Uniform.Chat](https://github.com/tagcode/Uniform.Chat), a pure .NET implementation of the [Matrix specification](https://spec.matrix.org/latest/). It is an early pre-release: APIs may still change. More in the [developer guide](https://github.com/tagcode/Uniform.Chat/blob/main/docs/Uniform.Chat/Uniform.Stun/index.md).
