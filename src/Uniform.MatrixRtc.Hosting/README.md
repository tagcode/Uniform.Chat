# Uniform.MatrixRtc.Hosting

**Uniform.MatrixRtc.Hosting** runs the [Uniform.MatrixRtc.Authorization](https://www.nuget.org/packages/Uniform.MatrixRtc.Authorization) service in an ASP.NET host, with the endpoints of lk-jwt-service:

```bash
dotnet add package Uniform.MatrixRtc.Hosting
```


```csharp
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddMatrixRtcAuthorization(); // section MatrixRtc
WebApplication app = builder.Build();
app.MapMatrixRtcAuthorization("/livekit/jwt"); // /sfu/get, /get_token, /healthz
await app.RunAsync();
```

## About

Part of [Uniform.Chat](https://github.com/tagcode/Uniform.Chat), a pure .NET implementation of the [Matrix specification](https://spec.matrix.org/latest/). It is an early pre-release: APIs may still change. More in the [developer guide](https://github.com/tagcode/Uniform.Chat/blob/main/docs/Uniform.Chat/Uniform.MatrixRtc.Hosting/index.md).
