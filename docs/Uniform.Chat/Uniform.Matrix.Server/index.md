---
title: Uniform.Matrix.Server
uid: Uniform.Matrix.Server.Article
---
# Uniform.Matrix.Server

**`builder.AddMatrixServer()`** registers the homeserver's options, database and services, and `app.MapMatrixServer()` adds the middleware and maps the endpoints. The protocol code without storage is in [Uniform.Matrix.Protocol.Server](xref:Uniform.Matrix.Protocol.Server.Article), and the application with its dashboard in [Uniform.Chat.Server](xref:Uniform.Chat.Server.Article).

```csharp
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.AddSettings();
builder.AddMatrixServer();
WebApplication app = builder.Build();
app.MapMatrixServer();
await app.RunAsync();
```

## Not yet covered

Room upgrades, search, partial-state joins of large rooms, email pushers (stored but not sent), and PostgreSQL.
