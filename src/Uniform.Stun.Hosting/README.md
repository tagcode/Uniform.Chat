# Uniform.Stun.Hosting

**Uniform.Stun.Hosting** runs the [Uniform.Turn](https://www.nuget.org/packages/Uniform.Turn) STUN and TURN server in a .NET host:

```bash
dotnet add package Uniform.Stun.Hosting
```


```csharp
HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
builder.AddTurnServer();
await builder.Build().RunAsync();
```

It starts when `Turn:Enabled` is true, with the settings of section `Turn`: ports, the external address, relay ports, limits, TLS certificate files, and credentials from shared secrets (`Turn:SharedSecrets`) or fixed users (`Turn:Users`). Register an `ITurnAuthenticator` in the host to add credentials of its own, as Uniform Chat Server does for its homeserver.

## About

Part of [Uniform.Chat](https://github.com/tagcode/Uniform.Chat), a pure .NET implementation of the [Matrix specification](https://spec.matrix.org/latest/). It is an early pre-release: APIs may still change. More in the [developer guide](https://github.com/tagcode/Uniform.Chat/blob/main/docs/Uniform.Chat/Uniform.Stun.Hosting/index.md).
