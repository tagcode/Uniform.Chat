---
title: Log in
uid: Uniform.Matrix.Protocol.Client.LogIn.Article
---
# Log in

**[HomeserverDiscovery.DiscoverAsync](xref:Uniform.Matrix.Protocol.Client.HomeserverDiscovery.DiscoverAsync*)** follows [server discovery](https://spec.matrix.org/latest/client-server-api/#server-discovery): it reads `https://{server}/.well-known/matrix/client`, and falls back to `https://{server}/` when the file does not exist.

```csharp
using Uniform.Matrix.Protocol.Client;
using Uniform.Matrix.Protocol.Core;

using HttpClient http = new();

// Find the homeserver for the server part of the user ID
UserId userId = UserId.Parse("@alice:matrix.org");
Uri homeserver = await HomeserverDiscovery.DiscoverAsync(http, userId.ServerName);
MatrixClient client = new(http, homeserver);

// Log in with a full user ID or a localpart
await client.LoginWithPasswordAsync(userId.ToString(), password, deviceDisplayName: "My app");
```

[Session](xref:Uniform.Matrix.Protocol.Client.MatrixClient.Session) then holds a [MatrixSession](xref:Uniform.Matrix.Protocol.Client.MatrixSession): the homeserver, user ID, device ID and access token. Stored, it resumes the client without the password:

```csharp
MatrixClient resumed = new(http, storedSession);
```

[LogoutAsync](xref:Uniform.Matrix.Protocol.Client.MatrixClient.LogoutAsync*) invalidates the token and deletes the device.
