# Uniform.MatrixRtc.Authorization

**Uniform.MatrixRtc.Authorization** is a MatrixRTC authorization service that behaves like lk-jwt-service:

- `MatrixRtcAuthorizer` verifies a Matrix OpenID token with the user's homeserver and issues an SFU access token for the call's room. Users of full-access homeservers may publish, and get the room created; others only join rooms that exist.
- `FederationOpenIdVerifier` asks the homeserver over the federation API, following `.well-known/matrix/server` delegation.

```bash
dotnet add package Uniform.MatrixRtc.Authorization
```

[Uniform.MatrixRtc.Hosting](https://www.nuget.org/packages/Uniform.MatrixRtc.Hosting) serves it in ASP.NET.

## About

Part of [Uniform.Chat](https://github.com/tagcode/Uniform.Chat), a pure .NET implementation of the [Matrix specification](https://spec.matrix.org/latest/). It is an early pre-release: APIs may still change. More in the [developer guide](https://github.com/tagcode/Uniform.Chat/blob/main/docs/Uniform.Chat/Uniform.MatrixRtc.Authorization/index.md).
