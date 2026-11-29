---
title: Errors
uid: Uniform.Matrix.Protocol.Client.Errors.Article
---
# Errors

```csharp
try
{
    await client.JoinRoomAsync("#missing:matrix.org");
}
catch (MatrixException ex) when (ex.Errcode == ErrorCodes.NotFound)
{
    Console.Error.WriteLine("No such room");
}
catch (MatrixException ex) when (ex.Errcode == ErrorCodes.Forbidden)
{
    Console.Error.WriteLine($"Not allowed: {ex.Error}");
}
```

**[MatrixException](xref:Uniform.Matrix.Protocol.Core.MatrixException)** is thrown for a [standard error](https://spec.matrix.org/latest/client-server-api/#standard-error-response) body. Other failures, such as an HTML error page from a proxy, throw [`HttpRequestException`](xref:System.Net.Http.HttpRequestException) with the HTTP status code.

## Rate limits

**[Rate-limited](https://spec.matrix.org/latest/client-server-api/#rate-limiting)** requests are retried up to [MaxRateLimitRetries](xref:Uniform.Matrix.Protocol.Client.MatrixClient.MaxRateLimitRetries) times, waiting as long as the server asks, unless that is longer than [MaxRateLimitDelay](xref:Uniform.Matrix.Protocol.Client.MatrixClient.MaxRateLimitDelay), 30 seconds; then the exception's `RetryAfter` says how long to wait.

## User-interactive auth

**Some endpoints**, such as deleting devices, answer the first request with 401 and a body listing the accepted [auth flows](https://spec.matrix.org/latest/client-server-api/#user-interactive-authentication-api) and a session ID. Such bodies have no `errcode`, so they become [UserInteractiveAuthException](xref:Uniform.Matrix.Protocol.Client.UserInteractiveAuthException) before ordinary Matrix errors. Methods that need it take a password and answer an `m.login.password` challenge themselves; without a password the exception reaches the caller, who can ask the user and call again, as in [Files and devices](xref:Uniform.Matrix.Protocol.Client.FilesAndDevices.Article).
